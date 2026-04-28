using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000288 RID: 648
public class GachaBoxObject : MonoBehaviour
{
	// Token: 0x170002C4 RID: 708
	// (get) Token: 0x060011D5 RID: 4565 RVA: 0x0006B7B8 File Offset: 0x000699B8
	// (set) Token: 0x060011D6 RID: 4566 RVA: 0x0006B7C0 File Offset: 0x000699C0
	public GachaBox _box { get; private set; }

	// Token: 0x170002C5 RID: 709
	// (get) Token: 0x060011D7 RID: 4567 RVA: 0x0006B7CC File Offset: 0x000699CC
	// (set) Token: 0x060011D8 RID: 4568 RVA: 0x0006B7D4 File Offset: 0x000699D4
	public GachaBoxObject.Selection Selected
	{
		get
		{
			return this._selected;
		}
		set
		{
			if (this._gachaUI == null || !this._gachaUI.AllowInput)
			{
				return;
			}
			this._selected = value;
			if (this._selected != GachaBoxObject.Selection.Unselected)
			{
				this._gachaUI.SetSelectedBox(this);
			}
		}
	}

	// Token: 0x060011D9 RID: 4569 RVA: 0x0006B824 File Offset: 0x00069A24
	public void ToggleButton(bool enable)
	{
		this._buyUIButton.isEnabled = enable;
	}

	// Token: 0x060011DA RID: 4570 RVA: 0x0006B834 File Offset: 0x00069A34
	public void InitBox(GachaBox box, int index)
	{
		if (box == null)
		{
			return;
		}
		this._box = box;
		this._boxNameLbl.text = this._box.DisplayName;
		this._boxNameLbl.color = this._box.BannerColor;
		this._timerRedWarning = Tuning.Instance.GachaRedWarningTime;
		this._timerYellowWarning = Tuning.Instance.GachaYellowWarningTime;
		string boxIconPath = this.GetBoxIconPath(this._box);
		this._loadedTextures.Add(boxIconPath);
		TexturePoolManager.Instance.LoadTexture(boxIconPath, this, new global::EB.Action<Texture2D>(this.OnBoxTextureLoaded));
		string backgroundPath = this.GetBackgroundPath(this._box);
		this._loadedTextures.Add(backgroundPath);
		TexturePoolManager.Instance.LoadTexture(backgroundPath, this, new global::EB.Action<Texture2D>(this.OnBackgroundTextureLoaded));
		this.SetHeroCarMultiplierInfo(this._box.Multiplier);
		this.RefreshCost();
		if (this.Type == GachaBoxObject.BOX_TYPE.EVENT)
		{
			this.SetFeaturedPrizes(this._box);
		}
		this._timeLeft = (float)(this._box.EndTime - global::EB.Time.Now);
		TutorialHook component = base.gameObject.GetComponent<TutorialHook>();
		if (component != null)
		{
			component._tutorialId = box.Name;
		}
		UITutorialArrow component2 = base.gameObject.GetComponent<UITutorialArrow>();
		if (component2 != null)
		{
			component2.tutorialId = box.Name;
		}
	}

	// Token: 0x060011DB RID: 4571 RVA: 0x0006B98C File Offset: 0x00069B8C
	private void Awake()
	{
		if (this._globalHolder == null)
		{
			this._globalHolder = Util.GetObjectExactMatch(base.gameObject, "Holder_Global");
		}
		this._boxNameLbl = Util.GetObjectExactMatch(base.gameObject, "Label_BoxName").GetComponent<UILabel>();
		this._buyBtnHolder = Util.GetObjectExactMatch(base.gameObject, "Panel_Button");
		this._buyUIButton = this._buyBtnHolder.GetComponent<UIButton>();
		this._expBonusHolder = Util.GetObjectExactMatch(base.gameObject, "Bonus");
		this._heroCarInfoHolder = Util.GetObjectExactMatch(base.gameObject, "Panel_HeroCar");
		this._bannerLbl = Util.GetObjectExactMatch(this._heroCarInfoHolder, "Label_HeroChance").GetComponent<UILabel>();
		this._mutliplierLbl = Util.GetObjectExactMatch(this._heroCarInfoHolder, "Label_Multiplier").GetComponent<UILabel>();
		this._saleBannerHolder = Util.GetObjectExactMatch(this._buyBtnHolder, "SaleBannerHard");
		this._freeSpinLabel = Util.GetObjectExactMatch(this._buyBtnHolder, "Label_FreeSpin").GetComponent<UILabel>();
		this._boxTexture = Util.GetObjectExactMatch(base.gameObject, "Texture_GachaBox").GetComponent<UITexture>();
		this._bgTexture = Util.GetObjectExactMatch(base.gameObject, "Texture_BG").GetComponent<UITexture>();
		this._tokenTexture = Util.GetObjectExactMatch(this._buyBtnHolder, "Texture_Token").GetComponent<UITexture>();
		if (this.Type == GachaBoxObject.BOX_TYPE.EVENT)
		{
			this._prizeDisplayHolder = Util.GetObjectExactMatch(base.gameObject, "Panel_PrizeItems");
			this._prizeTextures = this._prizeDisplayHolder.GetComponentsInChildren<UITexture>();
			this._timerLbl = Util.GetObjectExactMatch(base.gameObject, "Label_Timer").GetComponent<UILabel>();
			this._clockIcon = Util.GetObjectExactMatch(base.gameObject, "Sprite_ClockIcon").GetComponent<UISprite>();
		}
	}

	// Token: 0x060011DC RID: 4572 RVA: 0x0006BB50 File Offset: 0x00069D50
	public void RefreshCost()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._buyBtnHolder, "Sprite_IconSoft");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._buyBtnHolder, "Sprite_IconHard");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._buyBtnHolder, "FreeSpinBG");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(this._buyBtnHolder, "Bonus");
		this._availableTokens = FastGachaManager.Instance.GetTokenCount(this._box.Token);
		this._isHardSale = this._box.HardCurrency.IsOnSale;
		NGUITools.SetActive(this._saleBannerHolder, this._isHardSale);
		NGUITools.SetActive(this._buyBtnHolder, true);
		GachaBoxObject.Selection targetSelection = GachaBoxObject.Selection.Unselected;
		if (this._availableTokens > 0 && this._box.Tokens.Cost > 0)
		{
			UIUtils.SetLabelContents(this._buyBtnHolder, "Amount", "X" + this._availableTokens.ToString());
			NGUITools.SetActive(this._tokenTexture.gameObject, true);
			NGUITools.SetActive(objectExactMatch3, true);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch, false);
			NGUITools.SetActive(objectExactMatch2, false);
			string freeSpinTokenIconPath = this.GetFreeSpinTokenIconPath(this._box);
			this._loadedTextures.Add(freeSpinTokenIconPath);
			TexturePoolManager.Instance.LoadTexture(freeSpinTokenIconPath, this, new global::EB.Action<Texture2D>(this.OnTokenTextureLoaded));
			targetSelection = GachaBoxObject.Selection.SelectedTokens;
		}
		else if (this._box.HardCurrency.Cost > 0)
		{
			this._isHardSale = this._box.HardCurrency.IsOnSale;
			this._freeSpinLabel.text = string.Empty;
			UIUtils.SetLabelContents(this._buyBtnHolder, "Amount", (!this._isHardSale) ? this._box.HardCurrency.Cost : this._box.HardCurrency.Sale);
			UIUtils.SetLabelContents(this._buyBtnHolder, "LabelCostSale", this._box.HardCurrency.Cost);
			NGUITools.SetActive(this._saleBannerHolder, this._isHardSale);
			NGUITools.SetActive(objectExactMatch, false);
			NGUITools.SetActive(this._tokenTexture.gameObject, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, true);
			NGUITools.SetActive(objectExactMatch2, true);
			targetSelection = GachaBoxObject.Selection.SelectedHard;
		}
		else if (this._box.SoftCurrency.Cost > 0)
		{
			this._freeSpinLabel.text = string.Empty;
			UIUtils.SetLabelContents(this._buyBtnHolder, "Amount", this._box.SoftCurrency.Cost);
			NGUITools.SetActive(objectExactMatch, true);
			NGUITools.SetActive(this._tokenTexture.gameObject, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch2, false);
			targetSelection = GachaBoxObject.Selection.SelectedSoft;
		}
		else
		{
			NGUITools.SetActive(this._buyBtnHolder, false);
		}
		this.SetupXp();
		UIEventListener.Get(this._buyBtnHolder).onClick = delegate(GameObject ignored)
		{
			global::EB.Sequence.Component.Activate(this.gameObject, "OnTutorialBoxClicked", typeof(SequenceEvent_GameEvent));
			this.Selected = targetSelection;
		};
	}

	// Token: 0x060011DD RID: 4573 RVA: 0x0006BE64 File Offset: 0x0006A064
	private void SetupXp()
	{
		string @string = Localizer.GetString("ID_UI_HUD_BONUS");
		bool flag = PremiumAccountManager.Instance.IsMember();
		int num = 0;
		UILabel uilabel = Util.FindComponent<UILabel>(this._expBonusHolder);
		if (this._availableTokens > 0)
		{
			num = this._box.Tokens.Xp;
		}
		else if (this._box.HardCurrency.Cost > 0)
		{
			num = this._box.HardCurrency.Xp;
		}
		else if (this._box.SoftCurrency.Cost > 0)
		{
			num = this._box.SoftCurrency.Xp;
		}
		uilabel.text = @string + " +" + num;
		if (flag)
		{
			float num2 = 1f + Tuning.Instance.PremiumAccountXpBonus;
			int premiumXp = Mathf.RoundToInt(num2 * (float)num);
			global::EB.Action<UILabel> action = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
			{
				this.GlowText(l, premiumXp.ToString(), true);
			});
			AnimateText.Do(uilabel, (float)num, (float)premiumXp, @string + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action, null);
		}
	}

	// Token: 0x060011DE RID: 4574 RVA: 0x0006BF9C File Offset: 0x0006A19C
	private void Update()
	{
		if (this.Type == GachaBoxObject.BOX_TYPE.EVENT && this._box != null)
		{
			this.UpdateTimerLabel();
		}
	}

	// Token: 0x060011DF RID: 4575 RVA: 0x0006BFBC File Offset: 0x0006A1BC
	private void UpdateTimerLabel()
	{
		if (this._expired || this._timerLbl == null || this._clockIcon == null)
		{
			return;
		}
		if (this._box.EndTime == -1)
		{
			NGUITools.SetActive(this._timerLbl.gameObject, false);
			NGUITools.SetActive(this._clockIcon.gameObject, false);
			this._expired = true;
			return;
		}
		this._timeLeft = (float)(this._box.EndTime - global::EB.Time.Now);
		int num = 86400;
		int num2 = Mathf.RoundToInt(this._timeLeft) / num;
		string text = Localizer.FormatTime(Mathf.RoundToInt(this._timeLeft) % num, true);
		this._timerLbl.text = Localizer.Format("ID_UI_PREMIUM_ACCOUNT_SUBTITLE_EXPIRE", new object[] { num2, text });
		if (this._timeLeft < 0f)
		{
			this._timerLbl.text = "ID_UI_BEGINNERSALE_EXPIRED";
			NGUITools.SetActive(this._buyBtnHolder, false);
			this._expired = true;
			this._gachaUI.RefreshInfo(false);
		}
		if (this._timeLeft < this._timerRedWarning)
		{
			this._timerLbl.color = Color.red;
			this._clockIcon.color = Color.red;
		}
		else if (this._timeLeft < this._timerYellowWarning)
		{
			this._timerLbl.color = Color.yellow;
			this._clockIcon.color = Color.yellow;
		}
		else
		{
			this._timerLbl.color = Color.green;
			this._clockIcon.color = Color.green;
		}
	}

	// Token: 0x060011E0 RID: 4576 RVA: 0x0006C168 File Offset: 0x0006A368
	private void SetHeroCarMultiplierInfo(int multiplierValue)
	{
		if (string.IsNullOrEmpty(this._box.BannerText))
		{
			this._bannerLbl.text = "ID_UI_GACHA_CHANCE_HINT";
			this._mutliplierLbl.text = "x" + multiplierValue.ToString();
			NGUITools.SetActive(this._heroCarInfoHolder, multiplierValue > 0);
		}
		else
		{
			this._bannerLbl.text = this._box.BannerText;
			this._mutliplierLbl.text = string.Empty;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._heroCarInfoHolder, "Holder_Stamp");
		NGUITools.SetActive(objectExactMatch, this.Type == GachaBoxObject.BOX_TYPE.BONUS && string.IsNullOrEmpty(this._box.BannerText));
	}

	// Token: 0x060011E1 RID: 4577 RVA: 0x0006C228 File Offset: 0x0006A428
	private void SetFeaturedPrizes(GachaBox box)
	{
		if (this._prizeDisplayHolder == null)
		{
			return;
		}
		for (int i = 0; i < this._prizeTextures.Length; i++)
		{
			if (i < box.FeaturedPrizes.Count && box.FeaturedPrizes[i] != null)
			{
				string textureName = Hub.Instance.RedeemerManager.GetTextureName(box.FeaturedPrizes[i], false);
				this._loadedTextures.Add(textureName);
				TexturePoolManager.Instance.LoadTexture(textureName, this, new global::EB.Action<Texture2D>(this.OnPrizeTextureLoaded));
			}
			else
			{
				NGUITools.SetActive(this._prizeTextures[i].gameObject, false);
			}
		}
	}

	// Token: 0x060011E2 RID: 4578 RVA: 0x0006C2E4 File Offset: 0x0006A4E4
	private void GlowText(UILabel label, string labelText = null, bool scaleGlow = false)
	{
		if (label == null)
		{
			return;
		}
		GameObject gameObject = label.gameObject;
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		gameObject2.name = gameObject.name + "GlowClone";
		gameObject2.transform.parent = gameObject.transform.parent;
		gameObject2.transform.localPosition = gameObject.transform.localPosition;
		gameObject2.transform.localScale = gameObject.transform.localScale;
		gameObject2.transform.localRotation = gameObject.transform.localRotation;
		if (labelText != null)
		{
			gameObject2.GetComponent<UILabel>().text = labelText;
		}
		UITweener[] components = gameObject2.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		if (scaleGlow)
		{
			TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
			tweenScale.from = gameObject2.transform.localScale * 1f;
			tweenScale.to = gameObject2.transform.localScale * 2.5f;
			tweenScale.duration = 0.4f;
			tweenScale.enabled = true;
		}
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.duration = 0.4f;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = SafeAction.Wrap<UITweener>(tweenAlpha, delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		});
	}

	// Token: 0x060011E3 RID: 4579 RVA: 0x0006C47C File Offset: 0x0006A67C
	private void OnDestroy()
	{
		this.UnloadTextures(this._loadedTextures);
	}

	// Token: 0x060011E4 RID: 4580 RVA: 0x0006C48C File Offset: 0x0006A68C
	private void OnPrizeTextureLoaded(Texture2D texture)
	{
		if (this._prizeTextures == null || texture == null)
		{
			return;
		}
		foreach (UITexture uitexture in this._prizeTextures)
		{
			if (uitexture.mainTexture == null)
			{
				uitexture.mainTexture = texture;
			}
		}
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x0006C4E8 File Offset: 0x0006A6E8
	private void OnTokenTextureLoaded(Texture2D texture)
	{
		if (texture == null || this._tokenTexture == null)
		{
			return;
		}
		this._tokenTexture.mainTexture = texture;
	}

	// Token: 0x060011E6 RID: 4582 RVA: 0x0006C520 File Offset: 0x0006A720
	private void OnBackgroundTextureLoaded(Texture2D texture)
	{
		if (texture == null || this._bgTexture == null)
		{
			return;
		}
		this._bgTexture.mainTexture = texture;
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x0006C558 File Offset: 0x0006A758
	private void OnBoxTextureLoaded(Texture2D texture)
	{
		if (texture == null || this._boxTexture == null)
		{
			return;
		}
		this._boxTexture.mainTexture = texture;
	}

	// Token: 0x060011E8 RID: 4584 RVA: 0x0006C590 File Offset: 0x0006A790
	private void UnloadTextures(List<string> textures)
	{
		foreach (string text in textures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x060011E9 RID: 4585 RVA: 0x0006C5F8 File Offset: 0x0006A7F8
	private string GetFreeSpinTokenIconPath(GachaBox box)
	{
		if (!string.IsNullOrEmpty(box.TokenImage))
		{
			return box.TokenImage;
		}
		return "ui_gacha/free_gagha_spin_black";
	}

	// Token: 0x060011EA RID: 4586 RVA: 0x0006C618 File Offset: 0x0006A818
	private string GetBoxIconPath(GachaBox box)
	{
		if (!string.IsNullOrEmpty(box.ClosedImage))
		{
			return box.ClosedImage;
		}
		if (this.Type == GachaBoxObject.BOX_TYPE.BONUS)
		{
			return "ui_gacha/Gacha_Box_" + box.Index;
		}
		return "ui_gacha/Gacha_Box_0";
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x0006C664 File Offset: 0x0006A864
	private string GetBackgroundPath(GachaBox box)
	{
		if (!string.IsNullOrEmpty(box.BackgroundImage))
		{
			return box.BackgroundImage;
		}
		if (this.Type != GachaBoxObject.BOX_TYPE.BONUS)
		{
			return "ui_gacha/gacha_img_event_default";
		}
		switch (box.Index)
		{
		case 0:
			return "ui_gacha/gacha_img_black";
		case 1:
			return "ui_gacha/gacha_img_bronze";
		case 2:
			return "ui_gacha/gacha_img_silver";
		case 3:
			return "ui_gacha/gacha_img_gold";
		default:
			return "ui_gacha/gacha_img_gold";
		}
	}

	// Token: 0x0400119D RID: 4509
	public GachaBoxObject.BOX_TYPE Type;

	// Token: 0x0400119E RID: 4510
	public NewGachaUI _gachaUI;

	// Token: 0x0400119F RID: 4511
	public float _timerRedWarning = 7200f;

	// Token: 0x040011A0 RID: 4512
	public float _timerYellowWarning = 86400f;

	// Token: 0x040011A1 RID: 4513
	private float _timeLeft;

	// Token: 0x040011A2 RID: 4514
	public GameObject _globalHolder;

	// Token: 0x040011A3 RID: 4515
	private GameObject _buyBtnHolder;

	// Token: 0x040011A4 RID: 4516
	private GameObject _expBonusHolder;

	// Token: 0x040011A5 RID: 4517
	private GameObject _heroCarInfoHolder;

	// Token: 0x040011A6 RID: 4518
	private GameObject _prizeDisplayHolder;

	// Token: 0x040011A7 RID: 4519
	private GameObject _saleBannerHolder;

	// Token: 0x040011A8 RID: 4520
	private UISprite _clockIcon;

	// Token: 0x040011A9 RID: 4521
	private UILabel _timerLbl;

	// Token: 0x040011AA RID: 4522
	private UILabel _boxNameLbl;

	// Token: 0x040011AB RID: 4523
	private UILabel _bannerLbl;

	// Token: 0x040011AC RID: 4524
	private UILabel _mutliplierLbl;

	// Token: 0x040011AD RID: 4525
	private UILabel _freeSpinLabel;

	// Token: 0x040011AE RID: 4526
	private UIButton _buyUIButton;

	// Token: 0x040011AF RID: 4527
	private UITexture _boxTexture;

	// Token: 0x040011B0 RID: 4528
	private UITexture _bgTexture;

	// Token: 0x040011B1 RID: 4529
	private UITexture _tokenTexture;

	// Token: 0x040011B2 RID: 4530
	private UITexture[] _prizeTextures;

	// Token: 0x040011B3 RID: 4531
	private List<string> _loadedTextures = new List<string>();

	// Token: 0x040011B4 RID: 4532
	public int _availableTokens;

	// Token: 0x040011B5 RID: 4533
	private bool _isHardSale;

	// Token: 0x040011B6 RID: 4534
	private bool _expired;

	// Token: 0x040011B7 RID: 4535
	private GachaBoxObject.Selection _selected;

	// Token: 0x02000289 RID: 649
	public enum BOX_TYPE
	{
		// Token: 0x040011BB RID: 4539
		BONUS,
		// Token: 0x040011BC RID: 4540
		EVENT
	}

	// Token: 0x0200028A RID: 650
	public enum Selection
	{
		// Token: 0x040011BE RID: 4542
		SelectedHard,
		// Token: 0x040011BF RID: 4543
		SelectedSoft,
		// Token: 0x040011C0 RID: 4544
		SelectedTokens,
		// Token: 0x040011C1 RID: 4545
		Unselected
	}
}
