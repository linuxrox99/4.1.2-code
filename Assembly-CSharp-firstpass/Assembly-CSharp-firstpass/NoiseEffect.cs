using System;
using EB;
using UnityEngine;

// Token: 0x02000330 RID: 816
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Noise")]
public class NoiseEffect : MonoBehaviour
{
	// Token: 0x060017D4 RID: 6100 RVA: 0x00074CB0 File Offset: 0x00072EB0
	protected void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.shaderRGB == null || this.shaderYUV == null)
		{
			global::EB.Debug.Log("Noise shaders are not set up! Disabling noise effect.", new object[0]);
			base.enabled = false;
		}
		else if (!this.shaderRGB.isSupported)
		{
			base.enabled = false;
		}
		else if (!this.shaderYUV.isSupported)
		{
			this.rgbFallback = true;
		}
	}

	// Token: 0x170003F9 RID: 1017
	// (get) Token: 0x060017D5 RID: 6101 RVA: 0x00074D40 File Offset: 0x00072F40
	protected Material material
	{
		get
		{
			if (this.m_MaterialRGB == null)
			{
				this.m_MaterialRGB = new Material(this.shaderRGB);
				this.m_MaterialRGB.hideFlags = HideFlags.HideAndDontSave;
			}
			if (this.m_MaterialYUV == null && !this.rgbFallback)
			{
				this.m_MaterialYUV = new Material(this.shaderYUV);
				this.m_MaterialYUV.hideFlags = HideFlags.HideAndDontSave;
			}
			return (this.rgbFallback || this.monochrome) ? this.m_MaterialRGB : this.m_MaterialYUV;
		}
	}

	// Token: 0x060017D6 RID: 6102 RVA: 0x00074DE0 File Offset: 0x00072FE0
	protected void OnDisable()
	{
		if (this.m_MaterialRGB)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_MaterialRGB);
		}
		if (this.m_MaterialYUV)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_MaterialYUV);
		}
	}

	// Token: 0x060017D7 RID: 6103 RVA: 0x00074E24 File Offset: 0x00073024
	private void SanitizeParameters()
	{
		this.grainIntensityMin = Mathf.Clamp(this.grainIntensityMin, 0f, 5f);
		this.grainIntensityMax = Mathf.Clamp(this.grainIntensityMax, 0f, 5f);
		this.scratchIntensityMin = Mathf.Clamp(this.scratchIntensityMin, 0f, 5f);
		this.scratchIntensityMax = Mathf.Clamp(this.scratchIntensityMax, 0f, 5f);
		this.scratchFPS = Mathf.Clamp(this.scratchFPS, 1f, 30f);
		this.scratchJitter = Mathf.Clamp(this.scratchJitter, 0f, 1f);
		this.grainSize = Mathf.Clamp(this.grainSize, 0.1f, 50f);
	}

	// Token: 0x060017D8 RID: 6104 RVA: 0x00074EF0 File Offset: 0x000730F0
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.SanitizeParameters();
		if (this.scratchTimeLeft <= 0f)
		{
			this.scratchTimeLeft = global::UnityEngine.Random.value * 2f / this.scratchFPS;
			this.scratchX = global::UnityEngine.Random.value;
			this.scratchY = global::UnityEngine.Random.value;
		}
		this.scratchTimeLeft -= global::UnityEngine.Time.deltaTime;
		Material material = this.material;
		material.SetTexture("_GrainTex", this.grainTexture);
		material.SetTexture("_ScratchTex", this.scratchTexture);
		float num = 1f / this.grainSize;
		material.SetVector("_GrainOffsetScale", new Vector4(global::UnityEngine.Random.value, global::UnityEngine.Random.value, (float)Screen.width / (float)this.grainTexture.width * num, (float)Screen.height / (float)this.grainTexture.height * num));
		material.SetVector("_ScratchOffsetScale", new Vector4(this.scratchX + global::UnityEngine.Random.value * this.scratchJitter, this.scratchY + global::UnityEngine.Random.value * this.scratchJitter, (float)Screen.width / (float)this.scratchTexture.width, (float)Screen.height / (float)this.scratchTexture.height));
		material.SetVector("_Intensity", new Vector4(global::UnityEngine.Random.Range(this.grainIntensityMin, this.grainIntensityMax), global::UnityEngine.Random.Range(this.scratchIntensityMin, this.scratchIntensityMax), 0f, 0f));
		Graphics.Blit(source, destination, material);
	}

	// Token: 0x04001046 RID: 4166
	public bool monochrome = true;

	// Token: 0x04001047 RID: 4167
	private bool rgbFallback;

	// Token: 0x04001048 RID: 4168
	public float grainIntensityMin = 0.1f;

	// Token: 0x04001049 RID: 4169
	public float grainIntensityMax = 0.2f;

	// Token: 0x0400104A RID: 4170
	public float grainSize = 2f;

	// Token: 0x0400104B RID: 4171
	public float scratchIntensityMin = 0.05f;

	// Token: 0x0400104C RID: 4172
	public float scratchIntensityMax = 0.25f;

	// Token: 0x0400104D RID: 4173
	public float scratchFPS = 10f;

	// Token: 0x0400104E RID: 4174
	public float scratchJitter = 0.01f;

	// Token: 0x0400104F RID: 4175
	public Texture grainTexture;

	// Token: 0x04001050 RID: 4176
	public Texture scratchTexture;

	// Token: 0x04001051 RID: 4177
	public Shader shaderRGB;

	// Token: 0x04001052 RID: 4178
	public Shader shaderYUV;

	// Token: 0x04001053 RID: 4179
	private Material m_MaterialRGB;

	// Token: 0x04001054 RID: 4180
	private Material m_MaterialYUV;

	// Token: 0x04001055 RID: 4181
	private float scratchTimeLeft;

	// Token: 0x04001056 RID: 4182
	private float scratchX;

	// Token: 0x04001057 RID: 4183
	private float scratchY;
}
