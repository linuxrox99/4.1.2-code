using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200028F RID: 655
public class GachaResultsUI : MonoBehaviour
{
	// Token: 0x06001208 RID: 4616 RVA: 0x0006CFCC File Offset: 0x0006B1CC
	public void SetResult(FastGachaManager.GachaResult result)
	{
		this.canClose = true;
		this.gachaResult = result;
		string text = result.rewardName;
		if (result.rewardType == "hc" || result.rewardType == "lc")
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.transform.parent.parent.gameObject, "GachaSpinnerHolder");
			Animation animation = Util.FindComponent<Animation>(objectExactMatch);
			animation.Play();
		}
		else if (result.rewardType.StartsWith("all_"))
		{
			string text2 = result.rewardType.Substring(4);
			int num = 0;
			int.TryParse(text2, out num);
			CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(num);
			if (visualUpgradeMetaData != null)
			{
				text = "ID_VISUAL_UPGRADE_" + visualUpgradeMetaData.VisualUpgradeCategory.ToString();
			}
		}
		else if (result.rewardType.Contains("ecl_"))
		{
			text = "ID_UI_RACEWARS_PROMO_LICENSE";
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Description");
		this.descriptionLabel = Util.FindComponent<UILabel>(objectExactMatch2);
		string text3;
		if (result.rewardCount > 1)
		{
			text3 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_MULTIPLE", new object[] { result.rewardCount, text });
		}
		else
		{
			text3 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_SINGLE", new object[] { text });
		}
		this.descriptionLabel.text = text3;
		this.popupAnim.Play();
		this.checkingForPopupAnimEnd = true;
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x0006D150 File Offset: 0x0006B350
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "DoneButton");
		UIEventListener.Get(objectExactMatch).onClick = new UIEventListener.VoidDelegate(this.OnDoneClicked);
		this.vipStampContainer = Util.GetObjectExactMatch(base.gameObject, "VipStampContainer");
		this.vipStampContainer.SetActive(false);
		this.popupAnim = Util.FindComponent<Animation>(base.gameObject);
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x0006D1B8 File Offset: 0x0006B3B8
	private void Start()
	{
		base.StartCoroutine(this.DoFlareAnimation());
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x0006D1C8 File Offset: 0x0006B3C8
	private IEnumerator DoFlareAnimation()
	{
		yield return new WaitForSeconds(1f);
		GameObject flare = Util.GetObjectExactMatch(base.gameObject, "Flare");
		Animation flareAnim = Util.FindComponent<Animation>(flare);
		flareAnim.Play();
		yield break;
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x0006D1E4 File Offset: 0x0006B3E4
	private void Update()
	{
		if (this.checkingForPopupAnimEnd && !this.popupAnim.isPlaying)
		{
			this.checkingForPopupAnimEnd = false;
			if (this.gachaResult.rewardType == "sc" && PremiumAccountManager.Instance.IsMember() && Tuning.Instance.ShowGachaVIPBonus)
			{
				this.vipStampContainer.SetActive(true);
				string text = Localizer.Format("ID_UI_CURRENCY_STORE_SALE_BONUS", new object[] { Tuning.Instance.PremiumAccountCoinsBonus * 100f });
				UIUtils.SetLabelContents(this.vipStampContainer, "Label", text);
				StampAnimation stampAnimation = Util.FindComponent<StampAnimation>(this.vipStampContainer);
				stampAnimation.OnAnimationFinishedDelegate = new global::EB.Action<EZAnimation>(this.StampAnimComplete);
				stampAnimation.Begin(1f, false);
			}
		}
	}

	// Token: 0x0600120D RID: 4621 RVA: 0x0006D2BC File Offset: 0x0006B4BC
	private void OnDoneClicked(GameObject caller)
	{
		if (this.canClose)
		{
			this.canClose = false;
			if (this.closeCallback != null)
			{
				this.closeCallback();
			}
			Coroutines.Run(this.AnimateOut());
		}
	}

	// Token: 0x0600120E RID: 4622 RVA: 0x0006D300 File Offset: 0x0006B500
	private IEnumerator AnimateOut()
	{
		this.popupAnim.Play("GachaResultsAnimOut");
		this.vipStampContainer.SetActive(false);
		while (this.popupAnim.isPlaying)
		{
			yield return null;
		}
		GameObject parentScreen = ScreenManager.Instance.GetScreen("GachaUI");
		GachaUI gachaUi = Util.FindComponent<GachaUI>(parentScreen);
		if (gachaUi != null)
		{
			gachaUi.OnClosingResultsUi();
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "GachaResultsClosed", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.ClosePopup();
		yield break;
	}

	// Token: 0x0600120F RID: 4623 RVA: 0x0006D31C File Offset: 0x0006B51C
	private void StampAnimComplete(EZAnimation eza)
	{
		int rewardCount = this.gachaResult.rewardCount;
		int num = Mathf.RoundToInt((float)this.gachaResult.rewardCount * (1f + Tuning.Instance.PremiumAccountCoinsBonus));
		string text = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_MULTIPLE", new object[]
		{
			"{0:F0}",
			this.gachaResult.rewardName
		});
		AnimateText.Do(this.descriptionLabel, (float)rewardCount, (float)num, text, null, AnimateText.Formatting.CustomFormat, 0.4f, 0f, null, null);
	}

	// Token: 0x040011EB RID: 4587
	public global::EB.Action closeCallback;

	// Token: 0x040011EC RID: 4588
	private Animation popupAnim;

	// Token: 0x040011ED RID: 4589
	private bool canClose;

	// Token: 0x040011EE RID: 4590
	private bool checkingForPopupAnimEnd;

	// Token: 0x040011EF RID: 4591
	private FastGachaManager.GachaResult gachaResult;

	// Token: 0x040011F0 RID: 4592
	private GameObject vipStampContainer;

	// Token: 0x040011F1 RID: 4593
	private UILabel descriptionLabel;
}
