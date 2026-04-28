using System;
using UnityEngine;

// Token: 0x020002B5 RID: 693
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Texture")]
public class UITexture : UIWidget
{
	// Token: 0x1700037B RID: 891
	// (get) Token: 0x060014AB RID: 5291 RVA: 0x00061838 File Offset: 0x0005FA38
	// (set) Token: 0x060014AC RID: 5292 RVA: 0x00061840 File Offset: 0x0005FA40
	public Rect uvRect
	{
		get
		{
			return this.mRect;
		}
		set
		{
			if (this.mRect != value)
			{
				this.mRect = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x1700037C RID: 892
	// (get) Token: 0x060014AD RID: 5293 RVA: 0x00061860 File Offset: 0x0005FA60
	// (set) Token: 0x060014AE RID: 5294 RVA: 0x000618C4 File Offset: 0x0005FAC4
	public Shader shader
	{
		get
		{
			if (this.mShader == null)
			{
				Material material = this.material;
				if (material != null)
				{
					this.mShader = material.shader;
				}
				if (this.mShader == null)
				{
					this.mShader = Shader.Find("Unlit/Texture");
				}
			}
			return this.mShader;
		}
		set
		{
			if (this.mShader != value)
			{
				this.mShader = value;
				Material material = this.material;
				if (material != null)
				{
					material.shader = value;
				}
				this.mPMA = -1;
			}
		}
	}

	// Token: 0x1700037D RID: 893
	// (get) Token: 0x060014AF RID: 5295 RVA: 0x0006190C File Offset: 0x0005FB0C
	public bool hasDynamicMaterial
	{
		get
		{
			return this.mDynamicMat != null;
		}
	}

	// Token: 0x1700037E RID: 894
	// (get) Token: 0x060014B0 RID: 5296 RVA: 0x0006191C File Offset: 0x0005FB1C
	public override bool keepMaterial
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700037F RID: 895
	// (get) Token: 0x060014B1 RID: 5297 RVA: 0x00061920 File Offset: 0x0005FB20
	// (set) Token: 0x060014B2 RID: 5298 RVA: 0x000619D0 File Offset: 0x0005FBD0
	public override Material material
	{
		get
		{
			if (!this.mCreatingMat && this.mMat == null)
			{
				this.mCreatingMat = true;
				if (this.mainTexture != null)
				{
					if (this.mShader == null)
					{
						this.mShader = Shader.Find("Unlit/Texture");
					}
					this.mDynamicMat = new Material(this.mShader);
					this.mDynamicMat.hideFlags = HideFlags.DontSave;
					this.mDynamicMat.mainTexture = this.mainTexture;
					base.material = this.mDynamicMat;
					this.mPMA = 0;
				}
				this.mCreatingMat = false;
			}
			return this.mMat;
		}
		set
		{
			if (this.mDynamicMat != value && this.mDynamicMat != null)
			{
				NGUITools.Destroy(this.mDynamicMat);
				this.mDynamicMat = null;
			}
			base.material = value;
			this.mPMA = -1;
		}
	}

	// Token: 0x17000380 RID: 896
	// (get) Token: 0x060014B3 RID: 5299 RVA: 0x00061A20 File Offset: 0x0005FC20
	public bool premultipliedAlpha
	{
		get
		{
			if (this.mPMA == -1)
			{
				Material material = this.material;
				this.mPMA = ((!(material != null) || !(material.shader != null) || !material.shader.name.Contains("Premultiplied")) ? 0 : 1);
			}
			return this.mPMA == 1;
		}
	}

	// Token: 0x17000381 RID: 897
	// (get) Token: 0x060014B4 RID: 5300 RVA: 0x00061A90 File Offset: 0x0005FC90
	// (set) Token: 0x060014B5 RID: 5301 RVA: 0x00061AC0 File Offset: 0x0005FCC0
	public override Texture mainTexture
	{
		get
		{
			return (!(this.mTexture != null)) ? base.mainTexture : this.mTexture;
		}
		set
		{
			if (this.mPanel != null && this.mMat != null)
			{
				this.mPanel.RemoveWidget(this);
			}
			if (this.mMat == null)
			{
				this.mDynamicMat = new Material(this.shader);
				this.mDynamicMat.hideFlags = HideFlags.DontSave;
				this.mMat = this.mDynamicMat;
			}
			this.mPanel = null;
			this.mTex = value;
			this.mTexture = value;
			this.mMat.mainTexture = value;
			if (base.enabled)
			{
				base.CreatePanel();
			}
		}
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x00061B68 File Offset: 0x0005FD68
	private void OnDestroy()
	{
		NGUITools.Destroy(this.mDynamicMat);
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x00061B78 File Offset: 0x0005FD78
	public override void MakePixelPerfect()
	{
		Texture mainTexture = this.mainTexture;
		if (mainTexture != null)
		{
			Vector3 localScale = base.cachedTransform.localScale;
			localScale.x = (float)mainTexture.width * this.uvRect.width;
			localScale.y = (float)mainTexture.height * this.uvRect.height;
			localScale.z = 1f;
			base.cachedTransform.localScale = localScale;
		}
		base.MakePixelPerfect();
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x00061BFC File Offset: 0x0005FDFC
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		Color color = base.color;
		color.a *= this.mPanel.alpha;
		Color32 color2 = ((!this.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color));
		verts.Add(new Vector3(1f, 0f, 0f));
		verts.Add(new Vector3(1f, -1f, 0f));
		verts.Add(new Vector3(0f, -1f, 0f));
		verts.Add(new Vector3(0f, 0f, 0f));
		uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMax));
		uvs.Add(new Vector2(this.mRect.xMax, this.mRect.yMin));
		uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMin));
		uvs.Add(new Vector2(this.mRect.xMin, this.mRect.yMax));
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
		cols.Add(color2);
	}

	// Token: 0x04000CD6 RID: 3286
	[SerializeField]
	[HideInInspector]
	private Rect mRect = new Rect(0f, 0f, 1f, 1f);

	// Token: 0x04000CD7 RID: 3287
	[SerializeField]
	[HideInInspector]
	private Shader mShader;

	// Token: 0x04000CD8 RID: 3288
	[HideInInspector]
	[SerializeField]
	private Texture mTexture;

	// Token: 0x04000CD9 RID: 3289
	private Material mDynamicMat;

	// Token: 0x04000CDA RID: 3290
	private bool mCreatingMat;

	// Token: 0x04000CDB RID: 3291
	private int mPMA = -1;
}
