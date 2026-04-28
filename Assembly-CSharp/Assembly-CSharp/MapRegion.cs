using System;
using EB;
using UnityEngine;

// Token: 0x020001C5 RID: 453
public class MapRegion : MonoBehaviour
{
	// Token: 0x06000AEE RID: 2798 RVA: 0x00043E6C File Offset: 0x0004206C
	private void Awake()
	{
		Material[] materials = base.renderer.materials;
		for (int i = 0; i < materials.Length; i++)
		{
			Material material = materials[i];
			if (material.name.Contains(this.MaterialName))
			{
				this._material = material;
			}
			this.materialIndex = i;
		}
		if (this._material == null)
		{
			global::EB.Debug.LogError("Could not find material " + this.MaterialName, new object[0]);
		}
	}

	// Token: 0x06000AEF RID: 2799 RVA: 0x00043EF0 File Offset: 0x000420F0
	private void Start()
	{
		this.SetColor(MapManager.Instance.Neutral);
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x00043F04 File Offset: 0x00042104
	public Color GetColor()
	{
		Color colorFromClass = MapManager.Instance.GetColorFromClass(this.Class);
		colorFromClass.a = ((!MapManager.Instance.IsUnlocked(this.Class)) ? MapManager.Instance.LockedAlpha : MapManager.Instance.UnlockedAlpha);
		return colorFromClass;
	}

	// Token: 0x06000AF1 RID: 2801 RVA: 0x00043F58 File Offset: 0x00042158
	private void SetColor(Color color)
	{
		this._color = color;
		if (this._material != null)
		{
			this._material.SetColor("_TintColor", color);
		}
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x00043F84 File Offset: 0x00042184
	public void LerpColor(bool zoomingOut, float time)
	{
		if (this._material != null)
		{
			Color color = Color.black;
			if (zoomingOut)
			{
				color = Color.Lerp(this._color, this.GetColor(), time);
			}
			else
			{
				color = Color.Lerp(this._color, MapManager.Instance.Neutral, time);
			}
			this.SetColor(color);
		}
	}

	// Token: 0x04000ACD RID: 2765
	public string MaterialName = string.Empty;

	// Token: 0x04000ACE RID: 2766
	private Material _material;

	// Token: 0x04000ACF RID: 2767
	private Color _color;

	// Token: 0x04000AD0 RID: 2768
	public MapManager.Class Class;

	// Token: 0x04000AD1 RID: 2769
	private int materialIndex;
}
