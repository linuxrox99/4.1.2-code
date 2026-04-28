using System;
using UnityEngine;

// Token: 0x02000237 RID: 567
[AddComponentMenu("NGUI/Examples/Shader Quality")]
[ExecuteInEditMode]
public class ShaderQuality : MonoBehaviour
{
	// Token: 0x0600111F RID: 4383 RVA: 0x00047F5C File Offset: 0x0004615C
	private void Update()
	{
		int num = (QualitySettings.GetQualityLevel() + 1) * 100;
		if (this.mCurrent != num)
		{
			this.mCurrent = num;
			Shader.globalMaximumLOD = this.mCurrent;
		}
	}

	// Token: 0x0400095D RID: 2397
	private int mCurrent = 600;
}
