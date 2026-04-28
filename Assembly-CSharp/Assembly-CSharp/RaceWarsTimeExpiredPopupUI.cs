using System;
using EB;
using UnityEngine;

// Token: 0x020002F5 RID: 757
public class RaceWarsTimeExpiredPopupUI : PopupScript
{
	// Token: 0x060016E9 RID: 5865 RVA: 0x000979D0 File Offset: 0x00095BD0
	protected override void OnAwake()
	{
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this.currentStreakLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_Streak"));
		this.updatedStreakLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_UpdatedStreak"));
		this.currentStreakLabel.text = this._playerInfo.currentStreak.ToString();
		int num = Mathf.FloorToInt((float)this._playerInfo.currentStreak / 3f) * 3;
		this.updatedStreakLabel.text = num.ToString();
		base.OnAwake();
	}

	// Token: 0x060016EA RID: 5866 RVA: 0x00097A88 File Offset: 0x00095C88
	protected override void OnStart()
	{
		if (ScreenManager.Instance.IsScreenOpen("RaceWarsChallengePopupUI"))
		{
			ScreenManager.Instance.CloseScreen("RaceWarsChallengePopupUI");
			UICameraController.Instance.ToggleEnableInput(true);
		}
		base.OnStart();
	}

	// Token: 0x060016EB RID: 5867 RVA: 0x00097ACC File Offset: 0x00095CCC
	private void OnOkClicked()
	{
		RaceWarsManager.Instance.ReportTimeOut();
		this.OnClose();
	}

	// Token: 0x060016EC RID: 5868 RVA: 0x00097AE0 File Offset: 0x00095CE0
	protected override void OnClose()
	{
		base.OnClose();
	}

	// Token: 0x04001700 RID: 5888
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x04001701 RID: 5889
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x04001702 RID: 5890
	private UILabel currentStreakLabel;

	// Token: 0x04001703 RID: 5891
	private UILabel updatedStreakLabel;

	// Token: 0x04001704 RID: 5892
	public static bool _timeoutOpen;
}
