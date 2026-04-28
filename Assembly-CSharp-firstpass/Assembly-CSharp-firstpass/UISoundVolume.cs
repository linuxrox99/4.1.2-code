using System;
using UnityEngine;

// Token: 0x02000267 RID: 615
[RequireComponent(typeof(UISlider))]
[AddComponentMenu("NGUI/Interaction/Sound Volume")]
public class UISoundVolume : MonoBehaviour
{
	// Token: 0x0600122E RID: 4654 RVA: 0x0004F4B8 File Offset: 0x0004D6B8
	private void Awake()
	{
		this.mSlider = base.GetComponent<UISlider>();
		this.mSlider.sliderValue = NGUITools.soundVolume;
		this.mSlider.eventReceiver = base.gameObject;
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x0004F4F4 File Offset: 0x0004D6F4
	private void OnSliderChange(float val)
	{
		NGUITools.soundVolume = val;
	}

	// Token: 0x04000A9A RID: 2714
	private UISlider mSlider;
}
