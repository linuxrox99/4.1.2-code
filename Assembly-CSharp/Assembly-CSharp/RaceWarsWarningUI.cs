using System;
using EB;
using UnityEngine;

// Token: 0x020002F7 RID: 759
public class RaceWarsWarningUI : PopupScript
{
	// Token: 0x060016F2 RID: 5874 RVA: 0x00097C30 File Offset: 0x00095E30
	private void Awake()
	{
		base.OnAwake();
		NGUITools.SetActive(this._boostBtn, false);
		NGUITools.SetActive(this._upgradeBtn, false);
		NGUITools.SetActive(this._raceBtn, false);
		NGUITools.SetActive(this._infoHolder, false);
	}

	// Token: 0x060016F3 RID: 5875 RVA: 0x00097C74 File Offset: 0x00095E74
	private void Start()
	{
		base.OnStart();
	}

	// Token: 0x060016F4 RID: 5876 RVA: 0x00097C7C File Offset: 0x00095E7C
	public void OnOpenAnimationComplete()
	{
		if (this.parentScreen != null)
		{
			this._challengeUI = this.parentScreen.GetComponent<RaceWarsChallengePopupUI>();
			this._difficulty = this._challengeUI.ChallengeDifficulty;
			float num = Mathf.Clamp(this._difficulty * 310f - 155f, -155f, 155f);
			this._difficultyArrow.transform.localPosition = new Vector3(num, this._difficultyArrow.transform.localPosition.y, this._difficultyArrow.transform.localPosition.z);
		}
		NGUITools.SetActive(this._boostBtn, true);
		NGUITools.SetActive(this._upgradeBtn, true);
		NGUITools.SetActive(this._raceBtn, true);
		NGUITools.SetActive(this._infoHolder, true);
		UILabel component = Util.GetObjectExactMatch(this._raceBtn, "Label_Streak").GetComponent<UILabel>();
		component.text = Localizer.Format("ID_UI_CHALLENGE_PROGRESS", new object[] { RaceWarsManager.Instance.PlayerInfo.currentStreak % 3 });
		this._allowInput = true;
	}

	// Token: 0x060016F5 RID: 5877 RVA: 0x00097DAC File Offset: 0x00095FAC
	public void OnUpgradeClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
		this.OnClose();
	}

	// Token: 0x060016F6 RID: 5878 RVA: 0x00097DD4 File Offset: 0x00095FD4
	public void OnBoostClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClose();
	}

	// Token: 0x060016F7 RID: 5879 RVA: 0x00097DE8 File Offset: 0x00095FE8
	public void OnRaceClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		if (this._challengeUI != null)
		{
			this._challengeUI.StartRace();
			this.OnClose();
		}
	}

	// Token: 0x060016F8 RID: 5880 RVA: 0x00097E24 File Offset: 0x00096024
	protected override void OnClose()
	{
		base.OnClose();
	}

	// Token: 0x04001707 RID: 5895
	public GameObject _boostBtn;

	// Token: 0x04001708 RID: 5896
	public GameObject _upgradeBtn;

	// Token: 0x04001709 RID: 5897
	public GameObject _raceBtn;

	// Token: 0x0400170A RID: 5898
	public GameObject _infoHolder;

	// Token: 0x0400170B RID: 5899
	public GameObject _difficultyArrow;

	// Token: 0x0400170C RID: 5900
	private float _difficulty;

	// Token: 0x0400170D RID: 5901
	private RaceWarsChallengePopupUI _challengeUI;

	// Token: 0x0400170E RID: 5902
	private bool _allowInput;
}
