using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000281 RID: 641
[AddComponentMenu("NGUI/Internal/Update Manager")]
[ExecuteInEditMode]
public class UpdateManager : MonoBehaviour
{
	// Token: 0x06001328 RID: 4904 RVA: 0x00054D7C File Offset: 0x00052F7C
	private static int Compare(UpdateManager.UpdateEntry a, UpdateManager.UpdateEntry b)
	{
		if (a.index < b.index)
		{
			return 1;
		}
		if (a.index > b.index)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x00054DA8 File Offset: 0x00052FA8
	private static void CreateInstance()
	{
		if (UpdateManager.mInst == null)
		{
			UpdateManager.mInst = global::UnityEngine.Object.FindObjectOfType(typeof(UpdateManager)) as UpdateManager;
			if (UpdateManager.mInst == null && Application.isPlaying)
			{
				GameObject gameObject = new GameObject("_UpdateManager");
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				UpdateManager.mInst = gameObject.AddComponent<UpdateManager>();
			}
		}
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x00054E14 File Offset: 0x00053014
	private void UpdateList(List<UpdateManager.UpdateEntry> list, float delta)
	{
		int i = list.Count;
		while (i > 0)
		{
			UpdateManager.UpdateEntry updateEntry = list[--i];
			if (updateEntry.isMonoBehaviour)
			{
				if (updateEntry.mb == null)
				{
					list.RemoveAt(i);
					continue;
				}
				if (!updateEntry.mb.enabled || !NGUITools.GetActive(updateEntry.mb.gameObject))
				{
					continue;
				}
			}
			updateEntry.func(delta);
		}
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x00054EA0 File Offset: 0x000530A0
	private void Start()
	{
		if (Application.isPlaying)
		{
			this.mTime = Time.realtimeSinceStartup;
			base.StartCoroutine(this.CoroutineFunction());
		}
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x00054ED0 File Offset: 0x000530D0
	private void OnApplicationQuit()
	{
		global::UnityEngine.Object.DestroyImmediate(base.gameObject);
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x00054EE0 File Offset: 0x000530E0
	private void Update()
	{
		if (UpdateManager.mInst != this)
		{
			NGUITools.Destroy(base.gameObject);
		}
		else
		{
			this.UpdateList(this.mOnUpdate, Time.deltaTime);
		}
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x00054F20 File Offset: 0x00053120
	private void LateUpdate()
	{
		this.UpdateList(this.mOnLate, Time.deltaTime);
		if (!Application.isPlaying)
		{
			this.CoroutineUpdate();
		}
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x00054F50 File Offset: 0x00053150
	private bool CoroutineUpdate()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = realtimeSinceStartup - this.mTime;
		if (num < 0.001f)
		{
			return true;
		}
		this.mTime = realtimeSinceStartup;
		this.UpdateList(this.mOnCoro, num);
		bool isPlaying = Application.isPlaying;
		int i = this.mDest.size;
		while (i > 0)
		{
			UpdateManager.DestroyEntry destroyEntry = this.mDest.buffer[--i];
			if (!isPlaying || destroyEntry.time < this.mTime)
			{
				if (destroyEntry.obj != null)
				{
					NGUITools.Destroy(destroyEntry.obj);
					destroyEntry.obj = null;
				}
				this.mDest.RemoveAt(i);
			}
		}
		if (this.mOnUpdate.Count == 0 && this.mOnLate.Count == 0 && this.mOnCoro.Count == 0 && this.mDest.size == 0)
		{
			NGUITools.Destroy(base.gameObject);
			return false;
		}
		return true;
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x00055058 File Offset: 0x00053258
	private IEnumerator CoroutineFunction()
	{
		while (Application.isPlaying)
		{
			if (!this.CoroutineUpdate())
			{
				break;
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001331 RID: 4913 RVA: 0x00055074 File Offset: 0x00053274
	private void Add(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func, List<UpdateManager.UpdateEntry> list)
	{
		int i = 0;
		int count = list.Count;
		while (i < count)
		{
			UpdateManager.UpdateEntry updateEntry = list[i];
			if (updateEntry.func == func)
			{
				return;
			}
			i++;
		}
		list.Add(new UpdateManager.UpdateEntry
		{
			index = updateOrder,
			func = func,
			mb = mb,
			isMonoBehaviour = (mb != null)
		});
		if (updateOrder != 0)
		{
			list.Sort(new Comparison<UpdateManager.UpdateEntry>(UpdateManager.Compare));
		}
	}

	// Token: 0x06001332 RID: 4914 RVA: 0x00055100 File Offset: 0x00053300
	public static void AddUpdate(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func)
	{
		UpdateManager.CreateInstance();
		UpdateManager.mInst.Add(mb, updateOrder, func, UpdateManager.mInst.mOnUpdate);
	}

	// Token: 0x06001333 RID: 4915 RVA: 0x00055120 File Offset: 0x00053320
	public static void AddLateUpdate(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func)
	{
		UpdateManager.CreateInstance();
		UpdateManager.mInst.Add(mb, updateOrder, func, UpdateManager.mInst.mOnLate);
	}

	// Token: 0x06001334 RID: 4916 RVA: 0x00055140 File Offset: 0x00053340
	public static void AddCoroutine(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func)
	{
		UpdateManager.CreateInstance();
		UpdateManager.mInst.Add(mb, updateOrder, func, UpdateManager.mInst.mOnCoro);
	}

	// Token: 0x06001335 RID: 4917 RVA: 0x00055160 File Offset: 0x00053360
	public static void AddDestroy(global::UnityEngine.Object obj, float delay)
	{
		if (obj == null)
		{
			return;
		}
		if (Application.isPlaying)
		{
			if (delay > 0f)
			{
				UpdateManager.CreateInstance();
				UpdateManager.DestroyEntry destroyEntry = new UpdateManager.DestroyEntry();
				destroyEntry.obj = obj;
				destroyEntry.time = Time.realtimeSinceStartup + delay;
				UpdateManager.mInst.mDest.Add(destroyEntry);
			}
			else
			{
				global::UnityEngine.Object.Destroy(obj);
			}
		}
		else
		{
			global::UnityEngine.Object.DestroyImmediate(obj);
		}
	}

	// Token: 0x04000B47 RID: 2887
	private static UpdateManager mInst;

	// Token: 0x04000B48 RID: 2888
	private List<UpdateManager.UpdateEntry> mOnUpdate = new List<UpdateManager.UpdateEntry>();

	// Token: 0x04000B49 RID: 2889
	private List<UpdateManager.UpdateEntry> mOnLate = new List<UpdateManager.UpdateEntry>();

	// Token: 0x04000B4A RID: 2890
	private List<UpdateManager.UpdateEntry> mOnCoro = new List<UpdateManager.UpdateEntry>();

	// Token: 0x04000B4B RID: 2891
	private BetterList<UpdateManager.DestroyEntry> mDest = new BetterList<UpdateManager.DestroyEntry>();

	// Token: 0x04000B4C RID: 2892
	private float mTime;

	// Token: 0x02000282 RID: 642
	public class UpdateEntry
	{
		// Token: 0x04000B4D RID: 2893
		public int index;

		// Token: 0x04000B4E RID: 2894
		public UpdateManager.OnUpdate func;

		// Token: 0x04000B4F RID: 2895
		public MonoBehaviour mb;

		// Token: 0x04000B50 RID: 2896
		public bool isMonoBehaviour;
	}

	// Token: 0x02000283 RID: 643
	public class DestroyEntry
	{
		// Token: 0x04000B51 RID: 2897
		public global::UnityEngine.Object obj;

		// Token: 0x04000B52 RID: 2898
		public float time;
	}

	// Token: 0x02000349 RID: 841
	// (Invoke) Token: 0x0600183A RID: 6202
	public delegate void OnUpdate(float delta);
}
