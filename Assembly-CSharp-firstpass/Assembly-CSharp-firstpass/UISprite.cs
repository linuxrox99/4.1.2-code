using System;
using EB;
using UnityEngine;

// Token: 0x020002AE RID: 686
[AddComponentMenu("NGUI/UI/Sprite (Basic)")]
[ExecuteInEditMode]
public class UISprite : UIWidget
{
	// Token: 0x1700036F RID: 879
	// (get) Token: 0x06001480 RID: 5248 RVA: 0x000603C4 File Offset: 0x0005E5C4
	public Rect outerUV
	{
		get
		{
			this.UpdateUVs(false);
			return this.mOuterUV;
		}
	}

	// Token: 0x17000370 RID: 880
	// (get) Token: 0x06001481 RID: 5249 RVA: 0x000603D4 File Offset: 0x0005E5D4
	// (set) Token: 0x06001482 RID: 5250 RVA: 0x000603DC File Offset: 0x0005E5DC
	public UIAtlas atlas
	{
		get
		{
			return this.mAtlas;
		}
		set
		{
			if (this.mAtlas != value)
			{
				this.mAtlas = value;
				this.mSpriteSet = false;
				this.mSprite = null;
				this.material = ((!(this.mAtlas != null)) ? null : this.mAtlas.spriteMaterial);
				if (string.IsNullOrEmpty(this.mSpriteName) && this.mAtlas != null && this.mAtlas.spriteList.Count > 0)
				{
					this.SetAtlasSprite(this.mAtlas.spriteList[0]);
					this.mSpriteName = this.mSprite.name;
				}
				if (!string.IsNullOrEmpty(this.mSpriteName))
				{
					string text = this.mSpriteName;
					this.mSpriteName = string.Empty;
					this.spriteName = text;
					this.mChanged = true;
					this.UpdateUVs(true);
				}
			}
		}
	}

	// Token: 0x17000371 RID: 881
	// (get) Token: 0x06001483 RID: 5251 RVA: 0x000604D0 File Offset: 0x0005E6D0
	// (set) Token: 0x06001484 RID: 5252 RVA: 0x000604D8 File Offset: 0x0005E6D8
	public string spriteName
	{
		get
		{
			return this.mSpriteName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				if (string.IsNullOrEmpty(this.mSpriteName))
				{
					return;
				}
				this.mSpriteName = string.Empty;
				this.mSprite = null;
				this.mChanged = true;
			}
			else if (this.mSpriteName != value)
			{
				this.mSpriteName = value;
				this.mSprite = null;
				this.mChanged = true;
				if (this.isValid)
				{
					this.UpdateUVs(true);
				}
			}
		}
	}

	// Token: 0x17000372 RID: 882
	// (get) Token: 0x06001485 RID: 5253 RVA: 0x00060558 File Offset: 0x0005E758
	public bool isValid
	{
		get
		{
			return this.GetAtlasSprite() != null;
		}
	}

	// Token: 0x06001486 RID: 5254 RVA: 0x00060568 File Offset: 0x0005E768
	public UIAtlas.Sprite GetAtlasSprite()
	{
		if (!this.mSpriteSet)
		{
			this.mSprite = null;
		}
		if (this.mSprite == null && this.mAtlas != null)
		{
			if (!string.IsNullOrEmpty(this.mSpriteName))
			{
				UIAtlas.Sprite sprite = this.mAtlas.GetSprite(this.mSpriteName);
				if (sprite == null)
				{
					return null;
				}
				this.SetAtlasSprite(sprite);
			}
			if (this.mSprite == null && this.mAtlas.spriteList.Count > 0)
			{
				UIAtlas.Sprite sprite2 = this.mAtlas.spriteList[0];
				if (sprite2 == null)
				{
					return null;
				}
				this.SetAtlasSprite(sprite2);
				if (this.mSprite == null)
				{
					global::EB.Debug.LogError(this.mAtlas.name + " seems to have a null sprite!", new object[0]);
					return null;
				}
				this.mSpriteName = this.mSprite.name;
			}
			if (this.mSprite != null)
			{
				this.material = this.mAtlas.spriteMaterial;
			}
		}
		return this.mSprite;
	}

	// Token: 0x06001487 RID: 5255 RVA: 0x00060678 File Offset: 0x0005E878
	protected void SetAtlasSprite(UIAtlas.Sprite sp)
	{
		this.mChanged = true;
		this.mSpriteSet = true;
		if (sp != null)
		{
			this.mSprite = sp;
			this.mSpriteName = this.mSprite.name;
		}
		else
		{
			this.mSpriteName = ((this.mSprite == null) ? string.Empty : this.mSprite.name);
			this.mSprite = sp;
		}
	}

	// Token: 0x17000373 RID: 883
	// (get) Token: 0x06001488 RID: 5256 RVA: 0x000606E4 File Offset: 0x0005E8E4
	public override Vector2 pivotOffset
	{
		get
		{
			Vector2 zero = Vector2.zero;
			if (this.isValid)
			{
				UIWidget.Pivot pivot = base.pivot;
				if (pivot == UIWidget.Pivot.Top || pivot == UIWidget.Pivot.Center || pivot == UIWidget.Pivot.Bottom)
				{
					zero.x = (-1f - this.mSprite.paddingRight + this.mSprite.paddingLeft) * 0.5f;
				}
				else if (pivot == UIWidget.Pivot.TopRight || pivot == UIWidget.Pivot.Right || pivot == UIWidget.Pivot.BottomRight)
				{
					zero.x = -1f - this.mSprite.paddingRight;
				}
				else
				{
					zero.x = this.mSprite.paddingLeft;
				}
				if (pivot == UIWidget.Pivot.Left || pivot == UIWidget.Pivot.Center || pivot == UIWidget.Pivot.Right)
				{
					zero.y = (1f + this.mSprite.paddingBottom - this.mSprite.paddingTop) * 0.5f;
				}
				else if (pivot == UIWidget.Pivot.BottomLeft || pivot == UIWidget.Pivot.Bottom || pivot == UIWidget.Pivot.BottomRight)
				{
					zero.y = 1f + this.mSprite.paddingBottom;
				}
				else
				{
					zero.y = -this.mSprite.paddingTop;
				}
			}
			return zero;
		}
	}

	// Token: 0x17000374 RID: 884
	// (get) Token: 0x06001489 RID: 5257 RVA: 0x0006081C File Offset: 0x0005EA1C
	public override Material material
	{
		get
		{
			Material material = base.material;
			if (material == null)
			{
				material = ((!(this.mAtlas != null)) ? null : this.mAtlas.spriteMaterial);
				this.mSprite = null;
				this.material = material;
				if (material != null)
				{
					this.UpdateUVs(true);
				}
			}
			return material;
		}
	}

	// Token: 0x17000375 RID: 885
	// (get) Token: 0x0600148A RID: 5258 RVA: 0x00060884 File Offset: 0x0005EA84
	public virtual Vector4 border
	{
		get
		{
			return Vector4.zero;
		}
	}

	// Token: 0x0600148B RID: 5259 RVA: 0x0006088C File Offset: 0x0005EA8C
	public virtual void UpdateUVs(bool force)
	{
		if (this.isValid && (force || this.mOuter != this.mSprite.outer))
		{
			Texture mainTexture = this.mainTexture;
			if (mainTexture != null)
			{
				this.mOuter = this.mSprite.outer;
				this.mOuterUV = this.mOuter;
				if (this.mAtlas.coordinates == UIAtlas.Coordinates.Pixels)
				{
					this.mOuterUV = NGUIMath.ConvertToTexCoords(this.mOuterUV, mainTexture.width, mainTexture.height);
				}
				this.mChanged = true;
			}
		}
	}

	// Token: 0x0600148C RID: 5260 RVA: 0x0006092C File Offset: 0x0005EB2C
	public override void MakePixelPerfect()
	{
		if (!this.isValid)
		{
			return;
		}
		Texture mainTexture = this.mainTexture;
		Vector3 localScale = base.cachedTransform.localScale;
		if (mainTexture != null)
		{
			Rect rect = NGUIMath.ConvertToPixels(this.outerUV, mainTexture.width, mainTexture.height, true);
			float pixelSize = this.atlas.pixelSize;
			localScale.x = (float)Mathf.RoundToInt(rect.width * pixelSize) * Mathf.Sign(localScale.x);
			localScale.y = (float)Mathf.RoundToInt(rect.height * pixelSize) * Mathf.Sign(localScale.y);
			localScale.z = 1f;
			base.cachedTransform.localScale = localScale;
		}
		int num = Mathf.RoundToInt(Mathf.Abs(localScale.x) * (1f + this.mSprite.paddingLeft + this.mSprite.paddingRight));
		int num2 = Mathf.RoundToInt(Mathf.Abs(localScale.y) * (1f + this.mSprite.paddingTop + this.mSprite.paddingBottom));
		Vector3 localPosition = base.cachedTransform.localPosition;
		localPosition.x = (float)(Mathf.CeilToInt(localPosition.x * 4f) >> 2);
		localPosition.y = (float)(Mathf.CeilToInt(localPosition.y * 4f) >> 2);
		localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
		if (num % 2 == 1 && (base.pivot == UIWidget.Pivot.Top || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Bottom))
		{
			localPosition.x += 0.5f;
		}
		if (num2 % 2 == 1 && (base.pivot == UIWidget.Pivot.Left || base.pivot == UIWidget.Pivot.Center || base.pivot == UIWidget.Pivot.Right))
		{
			localPosition.y += 0.5f;
		}
		base.cachedTransform.localPosition = localPosition;
	}

	// Token: 0x0600148D RID: 5261 RVA: 0x00060B34 File Offset: 0x0005ED34
	protected override void OnStart()
	{
		if (this.mAtlas != null)
		{
			this.UpdateUVs(true);
		}
	}

	// Token: 0x0600148E RID: 5262 RVA: 0x00060B50 File Offset: 0x0005ED50
	public override bool OnUpdate()
	{
		if (this.mLastName != this.mSpriteName)
		{
			this.mSprite = null;
			this.mChanged = true;
			this.mLastName = this.mSpriteName;
			this.UpdateUVs(false);
			return true;
		}
		this.UpdateUVs(false);
		return false;
	}

	// Token: 0x0600148F RID: 5263 RVA: 0x00060BA0 File Offset: 0x0005EDA0
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		Vector2 vector = new Vector2(this.mOuterUV.xMin, this.mOuterUV.yMin);
		Vector2 vector2 = new Vector2(this.mOuterUV.xMax, this.mOuterUV.yMax);
		verts.Add(new Vector3(1f, 0f, 0f));
		verts.Add(new Vector3(1f, -1f, 0f));
		verts.Add(new Vector3(0f, -1f, 0f));
		verts.Add(new Vector3(0f, 0f, 0f));
		uvs.Add(vector2);
		uvs.Add(new Vector2(vector2.x, vector.y));
		uvs.Add(vector);
		uvs.Add(new Vector2(vector.x, vector2.y));
		Color color = base.color;
		color.a *= this.mPanel.alpha;
		Color32 color2 = ((!this.atlas.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color));
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
	}

	// Token: 0x04000CA9 RID: 3241
	[SerializeField]
	[HideInInspector]
	private UIAtlas mAtlas;

	// Token: 0x04000CAA RID: 3242
	[SerializeField]
	[HideInInspector]
	private string mSpriteName;

	// Token: 0x04000CAB RID: 3243
	protected UIAtlas.Sprite mSprite;

	// Token: 0x04000CAC RID: 3244
	protected Rect mOuter;

	// Token: 0x04000CAD RID: 3245
	protected Rect mOuterUV;

	// Token: 0x04000CAE RID: 3246
	private bool mSpriteSet;

	// Token: 0x04000CAF RID: 3247
	private string mLastName = string.Empty;
}
