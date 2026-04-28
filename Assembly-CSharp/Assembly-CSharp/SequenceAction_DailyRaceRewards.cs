using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B1 RID: 177
[MenuItem(Path = "Actions/Daily Race Rewards")]
public class SequenceAction_DailyRaceRewards : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000550 RID: 1360 RVA: 0x00021D0C File Offset: 0x0001FF0C
	[Entry]
	public void CheckReward()
	{
		if (DailyRaceManager.Instance.TodaysRacesComplete())
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("PurchaseConfirmUI", true);
			if (gameObject != null)
			{
				PurchaseConfirmUI component = gameObject.GetComponent<PurchaseConfirmUI>();
				if (component != null)
				{
					bool flag = true;
					int num = DailyRaceManager.Instance.GetJackpotSize(flag);
					int num2 = DailyRaceManager.Instance.GetNextJackpotSize(flag);
					bool flag2 = PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountCoinsBonus > 0f;
					if (flag2)
					{
						num += Mathf.RoundToInt((float)num * Tuning.Instance.PremiumAccountCoinsBonus);
						num2 += Mathf.RoundToInt((float)num2 * Tuning.Instance.PremiumAccountCoinsBonus);
					}
					string text = string.Empty;
					string text2 = string.Empty;
					string text3 = string.Empty;
					if (DailyRaceManager.Instance.JackpotWon())
					{
						text = "ID_UI_DAILYRACE_REWARD_TITLE";
						text2 = "ID_UI_DAILYRACE_REWARD_SUB";
						text3 = Localizer.Format("ID_UI_DAILYRACE_REWARD_DESC", new object[] { num2 });
					}
					else
					{
						text = "ID_UI_DAILYRACE_FAIL_TITLE";
						text2 = "ID_UI_DAILYRACE_FAIL_SUB";
						text3 = Localizer.Format("ID_UI_DAILYRACE_FAIL_DESC", new object[] { num2 });
						num = 0;
					}
					component.SetParam(text, text2, text3, this.TextureName, 0, num, delegate(PopupScript.CALLBACK_BUTTON button)
					{
						this.Out.Invoke();
					});
					if (flag2)
					{
						component.BeginStamp();
					}
				}
			}
		}
		else
		{
			this.Out.Invoke();
		}
	}

	// Token: 0x040004EA RID: 1258
	[Property]
	public string TextureName;

	// Token: 0x040004EB RID: 1259
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
