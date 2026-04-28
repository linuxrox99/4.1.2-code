using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002AB RID: 683
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Root")]
public class UIRoot : MonoBehaviour
{
	// Token: 0x17000368 RID: 872
	// (get) Token: 0x0600146B RID: 5227 RVA: 0x0005F604 File Offset: 0x0005D804
	public static List<UIRoot> list
	{
		get
		{
			return UIRoot.mRoots;
		}
	}

	// Token: 0x17000369 RID: 873
	// (get) Token: 0x0600146C RID: 5228 RVA: 0x0005F60C File Offset: 0x0005D80C
	public int activeHeight
	{
		get
		{
			int num = Mathf.Max(2, Screen.height);
			if (this.scalingStyle == UIRoot.Scaling.FixedSize)
			{
				return this.manualHeight;
			}
			if (this.scalingStyle == UIRoot.Scaling.FixedSizeOnMobiles)
			{
				return this.manualHeight;
			}
			if (num < this.minimumHeight)
			{
				return this.minimumHeight;
			}
			if (num > this.maximumHeight)
			{
				return this.maximumHeight;
			}
			return num;
		}
	}

	// Token: 0x1700036A RID: 874
	// (get) Token: 0x0600146D RID: 5229 RVA: 0x0005F674 File Offset: 0x0005D874
	public float pixelSizeAdjustment
	{
		get
		{
			return this.GetPixelSizeAdjustment(Screen.height);
		}
	}

	// Token: 0x0600146E RID: 5230 RVA: 0x0005F684 File Offset: 0x0005D884
	public static float GetPixelSizeAdjustment(GameObject go)
	{
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(go);
		return (!(uiroot != null)) ? 1f : uiroot.pixelSizeAdjustment;
	}

	// Token: 0x0600146F RID: 5231 RVA: 0x0005F6B4 File Offset: 0x0005D8B4
	public float GetPixelSizeAdjustment(int height)
	{
		height = Mathf.Max(2, height);
		if (this.scalingStyle == UIRoot.Scaling.FixedSize)
		{
			return (float)this.manualHeight / (float)height;
		}
		if (this.scalingStyle == UIRoot.Scaling.FixedSizeOnMobiles)
		{
			return (float)this.manualHeight / (float)height;
		}
		if (height < this.minimumHeight)
		{
			return (float)this.minimumHeight / (float)height;
		}
		if (height > this.maximumHeight)
		{
			return (float)this.maximumHeight / (float)height;
		}
		return 1f;
	}

	// Token: 0x06001470 RID: 5232 RVA: 0x0005F72C File Offset: 0x0005D92C
	private void Awake()
	{
		this.mTrans = base.transform;
		UIRoot.mRoots.Add(this);
		if (this.automatic)
		{
			this.scalingStyle = UIRoot.Scaling.PixelPerfect;
			this.automatic = false;
		}
	}

	// Token: 0x06001471 RID: 5233 RVA: 0x0005F76C File Offset: 0x0005D96C
	private void OnDestroy()
	{
		UIRoot.mRoots.Remove(this);
	}

	// Token: 0x06001472 RID: 5234 RVA: 0x0005F77C File Offset: 0x0005D97C
	private void Start()
	{
		UIOrthoCamera componentInChildren = base.GetComponentInChildren<UIOrthoCamera>();
		if (componentInChildren != null)
		{
			global::EB.Debug.LogWarning("UIRoot should not be active at the same time as UIOrthoCamera. Disabling UIOrthoCamera.", new object[] { componentInChildren });
			Camera component = componentInChildren.gameObject.GetComponent<Camera>();
			componentInChildren.enabled = false;
			if (component != null)
			{
				component.orthographicSize = 1f;
			}
		}
	}

	// Token: 0x06001473 RID: 5235 RVA: 0x0005F7DC File Offset: 0x0005D9DC
	private void Update()
	{
		if (this.mTrans != null)
		{
			float num = (float)this.activeHeight;
			if (num > 0f)
			{
				float num2 = 2f / num;
				Vector3 localScale = this.mTrans.localScale;
				if (Mathf.Abs(localScale.x - num2) > 1.401298E-45f || Mathf.Abs(localScale.y - num2) > 1.401298E-45f || Mathf.Abs(localScale.z - num2) > 1.401298E-45f)
				{
					this.mTrans.localScale = new Vector3(num2, num2, num2);
				}
			}
		}
	}

	// Token: 0x06001474 RID: 5236 RVA: 0x0005F87C File Offset: 0x0005DA7C
	public static void Broadcast(string funcName)
	{
		int i = 0;
		int count = UIRoot.mRoots.Count;
		while (i < count)
		{
			UIRoot uiroot = UIRoot.mRoots[i];
			if (uiroot != null)
			{
				uiroot.BroadcastMessage(funcName, SendMessageOptions.DontRequireReceiver);
			}
			i++;
		}
	}

	// Token: 0x06001475 RID: 5237 RVA: 0x0005F8C8 File Offset: 0x0005DAC8
	public static void Broadcast(string funcName, object param)
	{
		if (param == null)
		{
			global::EB.Debug.LogError("SendMessage is bugged when you try to pass 'null' in the parameter field. It behaves as if no parameter was specified.", new object[0]);
		}
		else
		{
			int i = 0;
			int count = UIRoot.mRoots.Count;
			while (i < count)
			{
				UIRoot uiroot = UIRoot.mRoots[i];
				if (uiroot != null)
				{
					uiroot.BroadcastMessage(funcName, param, SendMessageOptions.DontRequireReceiver);
				}
				i++;
			}
		}
	}

	// Token: 0x04000C9A RID: 3226
	private static List<UIRoot> mRoots = new List<UIRoot>();

	// Token: 0x04000C9B RID: 3227
	public UIRoot.Scaling scalingStyle = UIRoot.Scaling.FixedSize;

	// Token: 0x04000C9C RID: 3228
	[HideInInspector]
	public bool automatic;

	// Token: 0x04000C9D RID: 3229
	public int manualHeight = 720;

	// Token: 0x04000C9E RID: 3230
	public int minimumHeight = 320;

	// Token: 0x04000C9F RID: 3231
	public int maximumHeight = 1536;

	// Token: 0x04000CA0 RID: 3232
	private Transform mTrans;

	// Token: 0x020002AC RID: 684
	public enum Scaling
	{
		// Token: 0x04000CA2 RID: 3234
		PixelPerfect,
		// Token: 0x04000CA3 RID: 3235
		FixedSize,
		// Token: 0x04000CA4 RID: 3236
		FixedSizeOnMobiles
	}
}
