using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000218 RID: 536
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class BlockCull : MonoBehaviour
{
	// Token: 0x06000DFC RID: 3580 RVA: 0x0005263C File Offset: 0x0005083C
	private void Start()
	{
	}

	// Token: 0x06000DFD RID: 3581 RVA: 0x00052640 File Offset: 0x00050840
	private void OnPreRender()
	{
		if (this.isDisabled)
		{
			return;
		}
		Plane[] array = GeometryUtility.CalculateFrustumPlanes(base.camera);
		foreach (BlockCull.BlockInfo blockInfo in this.gameBlockInfo)
		{
			bool flag = GeometryUtility.TestPlanesAABB(array, blockInfo.bounds);
			if (blockInfo.enabled != flag)
			{
				foreach (MeshRenderer meshRenderer in blockInfo.meshRenderers)
				{
					if (meshRenderer)
					{
						meshRenderer.enabled = flag;
					}
				}
				blockInfo.enabled = flag;
			}
		}
	}

	// Token: 0x06000DFE RID: 3582 RVA: 0x0005273C File Offset: 0x0005093C
	public void EnableAllForAFrame()
	{
		if (this.isDisabled)
		{
			return;
		}
		foreach (BlockCull.BlockInfo blockInfo in this.gameBlockInfo)
		{
			if (!blockInfo.enabled)
			{
				foreach (MeshRenderer meshRenderer in blockInfo.meshRenderers)
				{
					if (meshRenderer)
					{
						meshRenderer.enabled = true;
					}
				}
				blockInfo.enabled = true;
			}
		}
	}

	// Token: 0x06000DFF RID: 3583 RVA: 0x0005281C File Offset: 0x00050A1C
	public void AddBlock(GameObject block)
	{
		Transform transform = block.transform.Find("z_merged");
		if (!transform || !transform.gameObject)
		{
			return;
		}
		GameObject gameObject = transform.gameObject;
		BlockCull.BlockInfo blockInfo = new BlockCull.BlockInfo();
		blockInfo.enabled = true;
		blockInfo.bounds = default(Bounds);
		blockInfo.meshRenderers = new List<MeshRenderer>();
		MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
		bool flag = false;
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			if (!this.ObjectIsOnHiddenLayer(meshRenderer.transform))
			{
				if (!flag)
				{
					blockInfo.bounds = meshRenderer.bounds;
					flag = true;
				}
				else
				{
					blockInfo.bounds.Encapsulate(meshRenderer.bounds);
				}
				blockInfo.meshRenderers.Add(meshRenderer);
			}
		}
		this.gameBlockInfo.Add(blockInfo);
		foreach (Transform transform2 in block.GetComponentsInChildren<Transform>())
		{
			if (this.ObjectIsOnHiddenLayer(transform2))
			{
				transform2.gameObject.SetActive(false);
			}
		}
		if (RenderQualitySettings.IsSlowDevice())
		{
			foreach (ParticleSystem particleSystem in block.GetComponentsInChildren<ParticleSystem>())
			{
				particleSystem.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06000E00 RID: 3584 RVA: 0x0005298C File Offset: 0x00050B8C
	public void WorldLoaded()
	{
		GameObject gameObject = GameObject.Find("WorldPainterData");
		if (gameObject != null)
		{
			EBWorldPainterData component = gameObject.GetComponent<EBWorldPainterData>();
			GameObject gameObject2 = GameObject.Find("z_track");
			if (component != null && gameObject2 != null)
			{
				this.isDisabled = true;
				return;
			}
		}
		this.isDisabled = false;
	}

	// Token: 0x06000E01 RID: 3585 RVA: 0x000529EC File Offset: 0x00050BEC
	public void TrackUnloaded()
	{
		this.gameBlockInfo.Clear();
	}

	// Token: 0x06000E02 RID: 3586 RVA: 0x000529FC File Offset: 0x00050BFC
	private bool ObjectIsOnHiddenLayer(Transform t)
	{
		return t.gameObject && ((1 << t.gameObject.layer) & RenderQualitySettings.m_platformHiddenLayerMask) != 0;
	}

	// Token: 0x04000CD5 RID: 3285
	private List<BlockCull.BlockInfo> gameBlockInfo = new List<BlockCull.BlockInfo>();

	// Token: 0x04000CD6 RID: 3286
	private bool isDisabled;

	// Token: 0x02000219 RID: 537
	private class BlockInfo
	{
		// Token: 0x04000CD7 RID: 3287
		public bool enabled;

		// Token: 0x04000CD8 RID: 3288
		public Bounds bounds;

		// Token: 0x04000CD9 RID: 3289
		public List<MeshRenderer> meshRenderers;
	}
}
