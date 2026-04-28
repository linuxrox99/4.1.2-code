using System;
using EB;
using UnityEngine;

// Token: 0x0200022C RID: 556
public class SnowManager : MonoBehaviour
{
	// Token: 0x1700025B RID: 603
	// (get) Token: 0x06000E48 RID: 3656 RVA: 0x00054B84 File Offset: 0x00052D84
	// (set) Token: 0x06000E47 RID: 3655 RVA: 0x00054B78 File Offset: 0x00052D78
	public bool DoHoliday
	{
		get
		{
			return this._doHoliday;
		}
		set
		{
			this._doHoliday = value;
		}
	}

	// Token: 0x1700025C RID: 604
	// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00054B8C File Offset: 0x00052D8C
	public static SnowManager Instance
	{
		get
		{
			if (SnowManager._this == null)
			{
				GameObject gameObject = new GameObject("SnowManager");
				SnowManager._this = gameObject.AddComponent<SnowManager>();
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return SnowManager._this;
		}
	}

	// Token: 0x06000E4A RID: 3658 RVA: 0x00054BCC File Offset: 0x00052DCC
	public void Init()
	{
		this.holidayLightAnimator = Assets.Load<HolidayLightAnimator>("Holiday/HolidayLightsAnimations");
		this.holidayLayer = 1 << LayerMask.NameToLayer("holiday");
		if (this.holidayLightAnimator != null)
		{
			this.holidayLightAnimator.Init();
		}
	}

	// Token: 0x06000E4B RID: 3659 RVA: 0x00054C1C File Offset: 0x00052E1C
	public void SetDCCamera(GameObject go)
	{
		this.snowParticleSystem = go.GetComponentInChildren<ParticleSystem>();
		this.player = go.transform.parent.gameObject;
		if (this.snowParticleSystem != null)
		{
			this.snowParticleSystem.enableEmission = false;
		}
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x00054C68 File Offset: 0x00052E68
	public bool IsSnowing()
	{
		RenderQualitySettings instance = RenderQualitySettings.Instance;
		return this._doHoliday && instance.CurrentLOD() >= RenderQualitySettings.EBG_LOD._200 && (instance.CurrentEnvironment() == RenderQualitySettings.EBG_ENV.CITY || instance.CurrentEnvironment() == RenderQualitySettings.EBG_ENV.RUNWAY);
	}

	// Token: 0x06000E4D RID: 3661 RVA: 0x00054CB4 File Offset: 0x00052EB4
	public bool IsHolidayLights()
	{
		RenderQualitySettings instance = RenderQualitySettings.Instance;
		return this._doHoliday && instance.CurrentLOD() >= RenderQualitySettings.EBG_LOD._100 && instance.CurrentEnvironment() == RenderQualitySettings.EBG_ENV.GARAGE;
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x00054CEC File Offset: 0x00052EEC
	public void Update()
	{
		if (this.IsSnowing() && this.snowParticleSystem != null)
		{
			Vector3 position = this.player.transform.position;
			Vector3 vector = position - this.lastPosition;
			if (global::UnityEngine.Time.smoothDeltaTime > 0f)
			{
				float num = vector.magnitude / global::UnityEngine.Time.smoothDeltaTime;
				float num2 = Mathf.Min(num, 40f) / 40f;
				this.snowParticleSystem.startLifetime = Mathf.Lerp(2f, 1.3f, num2);
				this.snowParticleSystem.emissionRate = Mathf.Lerp(500f, 1500f, num2);
				this.snowParticleSystem.gravityModifier = Mathf.Lerp(0.1f, 0.2f, num2);
				this.snowParticleSystem.transform.position = position + vector.normalized * num + new Vector3(0f, 4f, 0f);
				this.lastPosition = position;
			}
		}
		if (this.IsHolidayLights() && this.holidayLightAnimator != null)
		{
			this.holidayLightAnimator.DoUpdate();
		}
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x00054E20 File Offset: 0x00053020
	public RenderQualitySettings.EBG_LOD RemapLOD(RenderQualitySettings.EBG_LOD lod)
	{
		if (!this._doHoliday || !this.IsSnowing())
		{
			return lod;
		}
		if (lod >= RenderQualitySettings.EBG_LOD._500)
		{
			return RenderQualitySettings.EBG_LOD._700;
		}
		if (lod >= RenderQualitySettings.EBG_LOD._200)
		{
			return RenderQualitySettings.EBG_LOD._600;
		}
		return lod;
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x00054E60 File Offset: 0x00053060
	public void SwitchEnvironment()
	{
		RenderQualitySettings.EBG_ENV ebg_ENV = RenderQualitySettings.Instance.CurrentEnvironment();
		if (ebg_ENV == RenderQualitySettings.EBG_ENV.RUNWAY)
		{
			Shader.EnableKeyword("INV_SNOW_REF_ALPHA");
			Shader.DisableKeyword("SNOW_REF_ALPHA");
		}
		else
		{
			Shader.EnableKeyword("SNOW_REF_ALPHA");
			Shader.DisableKeyword("INV_SNOW_REF_ALPHA");
		}
		if (this.snowParticleSystem != null)
		{
			this.snowParticleSystem.enableEmission = this.IsSnowing();
			this.lastPosition = Vector3.zero;
			if (this.IsSnowing())
			{
				this.snowParticleSystem.Simulate(5f);
				this.snowParticleSystem.Play();
			}
		}
		Camera main = Camera.main;
		if (main != null)
		{
			if (this.IsHolidayLights())
			{
				if (main.cullingMask != 0)
				{
					main.cullingMask |= this.holidayLayer;
				}
			}
			else if (ebg_ENV == RenderQualitySettings.EBG_ENV.GARAGE)
			{
				main.cullingMask &= ~this.holidayLayer;
			}
		}
	}

	// Token: 0x04000D8D RID: 3469
	private static SnowManager _this;

	// Token: 0x04000D8E RID: 3470
	private bool _doHoliday;

	// Token: 0x04000D8F RID: 3471
	private GameObject player;

	// Token: 0x04000D90 RID: 3472
	private ParticleSystem snowParticleSystem;

	// Token: 0x04000D91 RID: 3473
	private HolidayLightAnimator holidayLightAnimator;

	// Token: 0x04000D92 RID: 3474
	private int holidayLayer;

	// Token: 0x04000D93 RID: 3475
	private Vector3 lastPosition = Vector3.zero;
}
