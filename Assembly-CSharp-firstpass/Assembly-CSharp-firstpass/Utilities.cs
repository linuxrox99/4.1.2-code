using System;
using UnityEngine;

// Token: 0x02000041 RID: 65
public static class Utilities
{
	// Token: 0x06000263 RID: 611 RVA: 0x0000D3B4 File Offset: 0x0000B5B4
	public static float VolumeScalarToDecibels(float VolumeScalar)
	{
		return 20f * Mathf.Log10(Mathf.Clamp(VolumeScalar, 0.0001f, 1f));
	}

	// Token: 0x06000264 RID: 612 RVA: 0x0000D3D4 File Offset: 0x0000B5D4
	public static float VolumeDecibelsToScalar(float VolumeDecibels)
	{
		return Mathf.Pow(10f, Mathf.Clamp(VolumeDecibels, -80f, 0f) / 20f);
	}

	// Token: 0x06000265 RID: 613 RVA: 0x0000D404 File Offset: 0x0000B604
	public static float PitchScalarToSemitones(float PitchScalar)
	{
		return 12f * (Mathf.Log10(Mathf.Clamp(PitchScalar, 0.0625f, 16f)) / 0.30103f);
	}

	// Token: 0x06000266 RID: 614 RVA: 0x0000D428 File Offset: 0x0000B628
	public static float PitchSemitonesToScalar(float PitchSemitones)
	{
		return Mathf.Pow(2f, Mathf.Clamp(PitchSemitones, -48f, 48f) / 12f);
	}

	// Token: 0x06000267 RID: 615 RVA: 0x0000D458 File Offset: 0x0000B658
	public static bool AreFloatsEqual(float A, float B)
	{
		return Mathf.Abs(A - B) <= float.Epsilon;
	}
}
