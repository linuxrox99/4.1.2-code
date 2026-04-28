using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200021F RID: 543
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class PartitionCull : MonoBehaviour
{
	// Token: 0x06000E15 RID: 3605 RVA: 0x00052E94 File Offset: 0x00051094
	private void Start()
	{
		this.regionInfos = new List<PartitionCull.RegionInfo>();
	}

	// Token: 0x06000E16 RID: 3606 RVA: 0x00052EA4 File Offset: 0x000510A4
	private void OnPreRender()
	{
		if (this.regionInfos.Count == 0)
		{
			return;
		}
		EBWorldPainterData.Region[] array = this.worldPainterData.RegionsPointIsInside(new EBWorldPainterData.Point(base.transform.position.x, base.transform.position.z));
		int num = ((array.Length <= 0) ? (-1) : array[0].id);
		Plane[] array2 = GeometryUtility.CalculateFrustumPlanes(base.camera);
		for (int i = 0; i < this.regionInfos.Count; i++)
		{
			PartitionCull.RegionInfo regionInfo = this.regionInfos[i];
			bool flag = array.Length == 0 || array[0].SeesRegion(regionInfo.region);
			bool flag2 = GeometryUtility.TestPlanesAABB(array2, regionInfo.region.bounds);
			bool flag3 = num == regionInfo.region.id || (flag && flag2);
			if (regionInfo.enabled != flag3)
			{
				regionInfo.partition.SetActive(flag3);
				regionInfo.enabled = flag3;
			}
		}
	}

	// Token: 0x06000E17 RID: 3607 RVA: 0x00052FC4 File Offset: 0x000511C4
	public void EnableAllForAFrame()
	{
		if (this.regionInfos.Count == 0)
		{
			return;
		}
		foreach (PartitionCull.RegionInfo regionInfo in this.regionInfos)
		{
			if (!regionInfo.enabled != base.enabled)
			{
				regionInfo.partition.SetActive(true);
				regionInfo.enabled = true;
			}
		}
	}

	// Token: 0x06000E18 RID: 3608 RVA: 0x0005305C File Offset: 0x0005125C
	public void WorldLoaded()
	{
		this.regionInfos.Clear();
		GameObject gameObject = GameObject.Find("WorldPainterData");
		if (gameObject == null)
		{
			return;
		}
		this.worldPainterData = gameObject.GetComponent<EBWorldPainterData>();
		GameObject gameObject2 = GameObject.Find("z_track");
		if (this.worldPainterData == null || gameObject2 == null)
		{
			return;
		}
		this.worldPainterData.Unpack();
		for (int i = 0; i < this.worldPainterData.regions.Count; i++)
		{
			PartitionCull.RegionInfo regionInfo = new PartitionCull.RegionInfo();
			regionInfo.region = this.worldPainterData.regions[i];
			regionInfo.partition = Util.GetObjectExactMatch(gameObject2, "Partition_" + regionInfo.region.id);
			if (regionInfo.partition != null)
			{
				regionInfo.partition.SetActive(true);
				regionInfo.enabled = true;
				this.regionInfos.Add(regionInfo);
			}
		}
		this.KillHiddenChildren(gameObject2.transform);
		if (RenderQualitySettings.IsSlowDevice())
		{
			foreach (PartitionCull.RegionInfo regionInfo2 in this.regionInfos)
			{
				foreach (ParticleSystem particleSystem in regionInfo2.partition.GetComponentsInChildren<ParticleSystem>())
				{
					particleSystem.gameObject.SetActive(false);
				}
			}
		}
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x00053208 File Offset: 0x00051408
	private void KillHiddenChildren(Transform t)
	{
		foreach (object obj in t)
		{
			Transform transform = (Transform)obj;
			if (this.ObjectIsOnHiddenLayer(transform))
			{
				t.gameObject.SetActive(false);
			}
			else
			{
				this.KillHiddenChildren(transform);
			}
		}
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x00053290 File Offset: 0x00051490
	private bool ObjectIsOnHiddenLayer(Transform t)
	{
		return t.gameObject && ((1 << t.gameObject.layer) & RenderQualitySettings.m_platformHiddenLayerMask) != 0;
	}

	// Token: 0x04000CE3 RID: 3299
	private EBWorldPainterData worldPainterData;

	// Token: 0x04000CE4 RID: 3300
	private List<PartitionCull.RegionInfo> regionInfos;

	// Token: 0x02000220 RID: 544
	private class RegionInfo
	{
		// Token: 0x04000CE5 RID: 3301
		public EBWorldPainterData.Region region;

		// Token: 0x04000CE6 RID: 3302
		public bool enabled;

		// Token: 0x04000CE7 RID: 3303
		public GameObject partition;
	}
}
