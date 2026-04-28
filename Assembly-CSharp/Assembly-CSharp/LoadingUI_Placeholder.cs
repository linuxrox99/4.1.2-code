using System;
using System.Collections;
using UnityEngine;

// Token: 0x020002B3 RID: 691
public class LoadingUI_Placeholder : MonoBehaviour
{
	// Token: 0x06001396 RID: 5014 RVA: 0x00079824 File Offset: 0x00077A24
	private void Start()
	{
		base.transform.localScale = Vector3.one;
		this._startOrigPos = this._startTip.transform.localPosition;
		this._shiftOrigPos = this._shiftTip.transform.localPosition;
		this._driftOrigPos = this._driftTip.transform.localPosition;
		this._startTip.transform.localPosition = this._startOrigPos + new Vector3(-600f, 0f, 0f);
		this._shiftTip.transform.localPosition = this._shiftOrigPos + new Vector3(-600f, 0f, 0f);
		this._driftTip.transform.localPosition = this._driftOrigPos + new Vector3(-600f, 0f, 0f);
		if (RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType == RaceDB.RACE_TYPE.DRAG)
		{
			NGUITools.SetActive(this._driftTip, false);
		}
		this.ShowTips();
	}

	// Token: 0x06001397 RID: 5015 RVA: 0x0007993C File Offset: 0x00077B3C
	private void Update()
	{
		if (RaceManager.Instance.LocalPlayerController.TotalRaceTime > 0f && !this._destroying)
		{
			this._destroying = true;
			this.HideTips();
		}
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x00079970 File Offset: 0x00077B70
	private void ShowTips()
	{
		AnimatePosition.Do(this._startTip, EZAnimation.ANIM_MODE.To, this._startOrigPos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0f, 0f, null, null);
		AnimatePosition.Do(this._shiftTip, EZAnimation.ANIM_MODE.To, this._shiftOrigPos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0f, 0.5f, null, null);
		AnimatePosition.Do(this._driftTip, EZAnimation.ANIM_MODE.To, this._driftOrigPos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0f, 1f, null, null);
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x00079A00 File Offset: 0x00077C00
	private void HideTips()
	{
		AnimatePosition.Do(this._startTip, EZAnimation.ANIM_MODE.By, new Vector3(-600f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
		AnimatePosition.Do(this._shiftTip, EZAnimation.ANIM_MODE.By, new Vector3(-600f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
		AnimatePosition.Do(this._driftTip, EZAnimation.ANIM_MODE.By, new Vector3(-600f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
		base.StartCoroutine("WaitToDestroy");
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x00079AC4 File Offset: 0x00077CC4
	private IEnumerator WaitToDestroy()
	{
		yield return new WaitForSeconds(0.5f);
		ScreenManager.Instance.ClearPersistentScreens();
		yield break;
	}

	// Token: 0x040013C7 RID: 5063
	public GameObject _startTip;

	// Token: 0x040013C8 RID: 5064
	public GameObject _shiftTip;

	// Token: 0x040013C9 RID: 5065
	public GameObject _driftTip;

	// Token: 0x040013CA RID: 5066
	private bool _destroying;

	// Token: 0x040013CB RID: 5067
	private Vector3 _startOrigPos;

	// Token: 0x040013CC RID: 5068
	private Vector3 _shiftOrigPos;

	// Token: 0x040013CD RID: 5069
	private Vector3 _driftOrigPos;
}
