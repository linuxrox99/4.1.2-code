using System;
using EB;
using UnityEngine;

// Token: 0x020002F6 RID: 758
public class RaceWarsTimerHelper : MonoBehaviour
{
	// Token: 0x060016EE RID: 5870 RVA: 0x00097AF0 File Offset: 0x00095CF0
	private void Start()
	{
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this._timerLabel = ((!(base.gameObject.GetComponent<UILabel>() != null)) ? Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Timer_Label")) : base.gameObject.GetComponent<UILabel>());
	}

	// Token: 0x060016EF RID: 5871 RVA: 0x00097B50 File Offset: 0x00095D50
	private void Update()
	{
		this.UpdateTimerLabel();
	}

	// Token: 0x060016F0 RID: 5872 RVA: 0x00097B58 File Offset: 0x00095D58
	private void UpdateTimerLabel()
	{
		if (RaceWarsManager.Instance.RWChallengeInfo == null)
		{
			return;
		}
		if (RaceWarsManager.Instance.RWChallengeInfo.GetChallengeTimeRemaining() > 0)
		{
			string text = Localizer.FormatTime(this._challengeInfo.GetChallengeTimeRemaining(), true);
			if (this._timerLabel != null && !string.IsNullOrEmpty(text))
			{
				UIUtils.SetLabelContents(this._timerLabel.gameObject, text);
			}
		}
		else if (!ScreenManager.Instance.IsScreenOpen("RaceWarsChallengePopupUI"))
		{
			NGUITools.SetActive(base.gameObject, false);
		}
		else
		{
			string text2 = Localizer.FormatTime(0, true);
			if (this._timerLabel != null && !string.IsNullOrEmpty(text2))
			{
				UIUtils.SetLabelContents(this._timerLabel.gameObject, text2);
			}
		}
	}

	// Token: 0x04001705 RID: 5893
	private UILabel _timerLabel;

	// Token: 0x04001706 RID: 5894
	private RaceWarsManager.ChallengeInfo _challengeInfo;
}
