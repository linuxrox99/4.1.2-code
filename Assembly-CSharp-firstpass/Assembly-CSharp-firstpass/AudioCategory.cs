using System;
using EB;
using UnityEngine;

// Token: 0x02000026 RID: 38
public class AudioCategory : MonoBehaviour
{
	// Token: 0x0600017B RID: 379 RVA: 0x00009854 File Offset: 0x00007A54
	public void SetUp()
	{
		if (!this.m_IsSetUp)
		{
			this.m_VolumeScalarLerper.Lerp(Utilities.VolumeDecibelsToScalar(this.m_VolumeDB), 0f);
			this.m_IsSetUp = true;
		}
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00009884 File Offset: 0x00007A84
	public void ShutDown()
	{
		this.m_IsSetUp = false;
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00009890 File Offset: 0x00007A90
	public void UpdateLerpers(float DeltaTime)
	{
		this.SetUp();
		this.m_VolumeScalarLerper.Update(DeltaTime);
	}

	// Token: 0x0600017E RID: 382 RVA: 0x000098A4 File Offset: 0x00007AA4
	public float GetVolumeScalar()
	{
		this.SetUp();
		return this.m_VolumeScalarLerper.GetValue() * this._modulate;
	}

	// Token: 0x0600017F RID: 383 RVA: 0x000098C0 File Offset: 0x00007AC0
	public void SetVolumeScalar(float VolumeScalar, float TransitionTime)
	{
		this.SetUp();
		this.m_VolumeScalarLerper.Lerp(Mathf.Clamp(VolumeScalar, 0.0001f, 1f), TransitionTime);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x000098F0 File Offset: 0x00007AF0
	public void SetVolumeScalar(float VolumeScalar)
	{
		this.SetVolumeScalar(VolumeScalar, 0f);
	}

	// Token: 0x1700001A RID: 26
	// (set) Token: 0x06000181 RID: 385 RVA: 0x00009900 File Offset: 0x00007B00
	public float Modulate
	{
		set
		{
			this._modulate = value;
			this.SetVolumeScalar(this.m_VolumeScalarLerper.GetValue(), 0f);
		}
	}

	// Token: 0x1700001B RID: 27
	// (get) Token: 0x06000182 RID: 386 RVA: 0x00009920 File Offset: 0x00007B20
	// (set) Token: 0x06000183 RID: 387 RVA: 0x00009928 File Offset: 0x00007B28
	public bool Muted
	{
		get
		{
			return this._muted;
		}
		set
		{
			this._muted = value;
			global::EB.Debug.Log("****** : " + this._muted, new object[0]);
		}
	}

	// Token: 0x040000FD RID: 253
	[HideInInspector]
	public float m_VolumeDB;

	// Token: 0x040000FE RID: 254
	[NonSerialized]
	private bool m_IsSetUp;

	// Token: 0x040000FF RID: 255
	[NonSerialized]
	private AudioLerper m_VolumeScalarLerper = new AudioLerper();

	// Token: 0x04000100 RID: 256
	private float _modulate = 1f;

	// Token: 0x04000101 RID: 257
	private bool _muted;
}
