using System;
using EB;
using UnityEngine;

// Token: 0x0200032F RID: 815
[AddComponentMenu("Image Effects/Glow")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class GlowEffect : MonoBehaviour
{
	// Token: 0x170003F6 RID: 1014
	// (get) Token: 0x060017CA RID: 6090 RVA: 0x00074844 File Offset: 0x00072A44
	protected Material compositeMaterial
	{
		get
		{
			if (this.m_CompositeMaterial == null)
			{
				this.m_CompositeMaterial = new Material(this.compositeShader);
				this.m_CompositeMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_CompositeMaterial;
		}
	}

	// Token: 0x170003F7 RID: 1015
	// (get) Token: 0x060017CB RID: 6091 RVA: 0x0007487C File Offset: 0x00072A7C
	protected Material blurMaterial
	{
		get
		{
			if (this.m_BlurMaterial == null)
			{
				this.m_BlurMaterial = new Material(this.blurShader);
				this.m_BlurMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_BlurMaterial;
		}
	}

	// Token: 0x170003F8 RID: 1016
	// (get) Token: 0x060017CC RID: 6092 RVA: 0x000748B4 File Offset: 0x00072AB4
	protected Material downsampleMaterial
	{
		get
		{
			if (this.m_DownsampleMaterial == null)
			{
				this.m_DownsampleMaterial = new Material(this.downsampleShader);
				this.m_DownsampleMaterial.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_DownsampleMaterial;
		}
	}

	// Token: 0x060017CD RID: 6093 RVA: 0x000748EC File Offset: 0x00072AEC
	protected void OnDisable()
	{
		if (this.m_CompositeMaterial)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_CompositeMaterial);
		}
		if (this.m_BlurMaterial)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_BlurMaterial);
		}
		if (this.m_DownsampleMaterial)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_DownsampleMaterial);
		}
	}

	// Token: 0x060017CE RID: 6094 RVA: 0x0007494C File Offset: 0x00072B4C
	protected void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.downsampleShader == null)
		{
			global::EB.Debug.Log("No downsample shader assigned! Disabling glow.", new object[0]);
			base.enabled = false;
		}
		else
		{
			if (!this.blurMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
			if (!this.compositeMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
			if (!this.downsampleMaterial.shader.isSupported)
			{
				base.enabled = false;
			}
		}
	}

	// Token: 0x060017CF RID: 6095 RVA: 0x000749EC File Offset: 0x00072BEC
	public void FourTapCone(RenderTexture source, RenderTexture dest, int iteration)
	{
		float num = 0.5f + (float)iteration * this.blurSpread;
		Graphics.BlitMultiTap(source, dest, this.blurMaterial, new Vector2[]
		{
			new Vector2(num, num),
			new Vector2(-num, num),
			new Vector2(num, -num),
			new Vector2(-num, -num)
		});
	}

	// Token: 0x060017D0 RID: 6096 RVA: 0x00074A6C File Offset: 0x00072C6C
	private void DownSample4x(RenderTexture source, RenderTexture dest)
	{
		this.downsampleMaterial.color = new Color(this.glowTint.r, this.glowTint.g, this.glowTint.b, this.glowTint.a / 4f);
		Graphics.Blit(source, dest, this.downsampleMaterial);
	}

	// Token: 0x060017D1 RID: 6097 RVA: 0x00074AC8 File Offset: 0x00072CC8
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.glowIntensity = Mathf.Clamp(this.glowIntensity, 0f, 10f);
		this.blurIterations = Mathf.Clamp(this.blurIterations, 0, 30);
		this.blurSpread = Mathf.Clamp(this.blurSpread, 0.5f, 1f);
		RenderTexture temporary = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0);
		RenderTexture temporary2 = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0);
		this.DownSample4x(source, temporary);
		float num = Mathf.Clamp01((this.glowIntensity - 1f) / 4f);
		this.blurMaterial.color = new Color(1f, 1f, 1f, 0.25f + num);
		bool flag = true;
		for (int i = 0; i < this.blurIterations; i++)
		{
			if (flag)
			{
				this.FourTapCone(temporary, temporary2, i);
			}
			else
			{
				this.FourTapCone(temporary2, temporary, i);
			}
			flag = !flag;
		}
		Graphics.Blit(source, destination);
		if (flag)
		{
			this.BlitGlow(temporary, destination);
		}
		else
		{
			this.BlitGlow(temporary2, destination);
		}
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	// Token: 0x060017D2 RID: 6098 RVA: 0x00074C04 File Offset: 0x00072E04
	public void BlitGlow(RenderTexture source, RenderTexture dest)
	{
		this.compositeMaterial.color = new Color(1f, 1f, 1f, Mathf.Clamp01(this.glowIntensity));
		Graphics.Blit(source, dest, this.compositeMaterial);
	}

	// Token: 0x0400103C RID: 4156
	public float glowIntensity = 1.5f;

	// Token: 0x0400103D RID: 4157
	public int blurIterations = 3;

	// Token: 0x0400103E RID: 4158
	public float blurSpread = 0.7f;

	// Token: 0x0400103F RID: 4159
	public Color glowTint = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04001040 RID: 4160
	public Shader compositeShader;

	// Token: 0x04001041 RID: 4161
	private Material m_CompositeMaterial;

	// Token: 0x04001042 RID: 4162
	public Shader blurShader;

	// Token: 0x04001043 RID: 4163
	private Material m_BlurMaterial;

	// Token: 0x04001044 RID: 4164
	public Shader downsampleShader;

	// Token: 0x04001045 RID: 4165
	private Material m_DownsampleMaterial;
}
