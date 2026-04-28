using System;
using EB;

// Token: 0x0200026E RID: 622
public class ConfirmationPerformanceUI : PopupScript
{
	// Token: 0x060010CD RID: 4301 RVA: 0x000644E4 File Offset: 0x000626E4
	public void SetParameters(CarDB.ENGINE_UPGRADE_CATEGORY upgradeCategory, string title, string desc, PopupScript.POPUP_TYPE popupType, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		base.SetParameters(title, string.Empty, desc, popupType, null);
		this._callback = callback;
		int num = Profile.Instance.Recipe._engineUpgradeList[(int)upgradeCategory];
		int num2 = num + 1;
		CarDB.Recipe recipe = Profile.Instance.Recipe.Clone();
		int pifromRecipe = CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
		recipe.SetUpgrade(upgradeCategory, num2);
		int piafterUpgrade = CarStatsDisplayHelper.Instance.GetPIAfterUpgrade(recipe);
		UILabel component = Util.GetObjectExactMatch(base.gameObject, "LabelCurrentPI").GetComponent<UILabel>();
		UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "LabelUpdatedPI").GetComponent<UILabel>();
		if (component != null)
		{
			component.text = pifromRecipe.ToString();
		}
		if (component2 != null)
		{
			component2.text = piafterUpgrade.ToString();
		}
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x000645C0 File Offset: 0x000627C0
	private void OnOk()
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x000645D0 File Offset: 0x000627D0
	protected override void OnBackClicked()
	{
		this.OnCancel();
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x000645D8 File Offset: 0x000627D8
	private void OnCancel()
	{
		if (this._popupType == PopupScript.POPUP_TYPE.OK)
		{
			this.OnOk();
			return;
		}
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}
}
