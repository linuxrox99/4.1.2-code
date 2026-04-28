using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003F RID: 63
public class PrefabPointer : MonoBehaviour
{
	// Token: 0x0600024C RID: 588 RVA: 0x0000D05C File Offset: 0x0000B25C
	public void Awake()
	{
		PrefabPointer.BuildPrefabPointers(false);
		this.BuildGUIDIfNecessary();
	}

	// Token: 0x0600024D RID: 589 RVA: 0x0000D06C File Offset: 0x0000B26C
	public static void BuildPrefabPointers(bool ForceRebuild)
	{
		if (ForceRebuild || PrefabPointer.s_PrefabPointers == null)
		{
			global::UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(typeof(PrefabPointer));
			global::UnityEngine.Object[] array2 = global::UnityEngine.Object.FindObjectsOfType(typeof(PrefabPointer));
			foreach (global::UnityEngine.Object @object in array)
			{
				if (Array.IndexOf<global::UnityEngine.Object>(array2, @object) < 0)
				{
					PrefabPointer prefabPointer = @object as PrefabPointer;
					prefabPointer.BuildGUIDIfNecessary();
				}
			}
		}
	}

	// Token: 0x0600024E RID: 590 RVA: 0x0000D0EC File Offset: 0x0000B2EC
	public static void BuildPrefabPointers()
	{
		PrefabPointer.BuildPrefabPointers(false);
	}

	// Token: 0x0600024F RID: 591 RVA: 0x0000D0F4 File Offset: 0x0000B2F4
	public GameObject GetPrefab()
	{
		if (null == this.m_Prefab)
		{
			PrefabPointer.BuildPrefabPointers(false);
			foreach (global::UnityEngine.Object @object in PrefabPointer.s_PrefabPointers)
			{
				PrefabPointer prefabPointer = @object as PrefabPointer;
				if (this.Is(prefabPointer))
				{
					this.m_Prefab = prefabPointer.gameObject;
					break;
				}
			}
		}
		return this.m_Prefab;
	}

	// Token: 0x06000250 RID: 592 RVA: 0x0000D190 File Offset: 0x0000B390
	public bool Is(PrefabPointer TestPrefabPointer)
	{
		if (null == TestPrefabPointer)
		{
			return false;
		}
		this.BuildGUIDIfNecessary();
		TestPrefabPointer.BuildGUIDIfNecessary();
		return this.m_GUID == TestPrefabPointer.m_GUID;
	}

	// Token: 0x06000251 RID: 593 RVA: 0x0000D1C8 File Offset: 0x0000B3C8
	public void GenerateGUID()
	{
		this.m_GUID = Guid.NewGuid();
		this.m_GUIDSerialized = this.m_GUID.ToString();
	}

	// Token: 0x06000252 RID: 594 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
	public string GetGUIDAsString()
	{
		this.BuildGUIDIfNecessary();
		return this.m_GUID.ToString();
	}

	// Token: 0x06000253 RID: 595 RVA: 0x0000D1FC File Offset: 0x0000B3FC
	public bool IsGUIDEmpty()
	{
		this.BuildGUIDIfNecessary();
		return this.m_GUID == Guid.Empty;
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000D214 File Offset: 0x0000B414
	private void BuildGUIDIfNecessary()
	{
		if (Guid.Empty == this.m_GUID)
		{
			this.m_GUID = new Guid(this.m_GUIDSerialized);
		}
	}

	// Token: 0x04000194 RID: 404
	[SerializeField]
	private string m_GUIDSerialized = Guid.Empty.ToString();

	// Token: 0x04000195 RID: 405
	private Guid m_GUID;

	// Token: 0x04000196 RID: 406
	private GameObject m_Prefab;

	// Token: 0x04000197 RID: 407
	private static IEnumerable<global::UnityEngine.Object> s_PrefabPointers;
}
