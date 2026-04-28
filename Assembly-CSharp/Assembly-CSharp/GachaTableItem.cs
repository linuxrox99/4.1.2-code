using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000297 RID: 663
public class GachaTableItem : MonoBehaviour
{
	// Token: 0x170002CD RID: 717
	// (get) Token: 0x0600126B RID: 4715 RVA: 0x0006FCA8 File Offset: 0x0006DEA8
	// (set) Token: 0x0600126C RID: 4716 RVA: 0x0006FCB0 File Offset: 0x0006DEB0
	public GachaBox _box { get; private set; }

	// Token: 0x170002CE RID: 718
	// (get) Token: 0x0600126D RID: 4717 RVA: 0x0006FCBC File Offset: 0x0006DEBC
	// (set) Token: 0x0600126E RID: 4718 RVA: 0x0006FCC4 File Offset: 0x0006DEC4
	public GachaTableItem.Selection Selected
	{
		get
		{
			return this._selected;
		}
		set
		{
			this._selected = value;
			if (this._selected != GachaTableItem.Selection.Unselected)
			{
				this.gachaUI.SetSelectedTable(this);
			}
		}
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x0006FCE8 File Offset: 0x0006DEE8
	private string getIconPath(GachaBox box)
	{
		if (!string.IsNullOrEmpty(box.ClosedImage))
		{
			return box.ClosedImage;
		}
		return "ui_gacha/Gacha_Box_" + box.Index;
	}

	// Token: 0x06001270 RID: 4720 RVA: 0x0006FD24 File Offset: 0x0006DF24
	private string getFreeSpinTokenIconPath(GachaBox box)
	{
		string text = "ui_gacha/";
		switch (box.Index)
		{
		case 0:
			return text + "free_gagha_spin_black";
		case 1:
			return text + "free_gagha_spin_bronze";
		case 2:
			return text + "free_gagha_spin_silver";
		case 3:
			return text + "free_gagha_spin_gold";
		default:
			return text + "free_gagha_spin_black";
		}
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x0006FD94 File Offset: 0x0006DF94
	public void SetData(GachaBox box)
	{
		this._box = box;
		string iconPath = this.getIconPath(box);
		TexturePoolManager.Instance.LoadTexture(iconPath, this, delegate(Texture2D t)
		{
			this.lockBoxTexture.mainTexture = t;
		});
		if (this._box.Multiplier > 1)
		{
			UIUtils.SetLabelContents(this.multiplier, Localizer.Format("ID_UI_GACHA_MULTIPLIER", new object[] { this._box.Multiplier }));
		}
		else
		{
			NGUITools.SetActive(this.multiplier, false);
			NGUITools.SetActive(this.multiplierBg, false);
			NGUITools.SetActive(this.multiplierHint.gameObject, false);
		}
		this.RefreshCost();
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

	// Token: 0x06001272 RID: 4722 RVA: 0x0006FE84 File Offset: 0x0006E084
	public void RefreshCost()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.buyCurrencyBtn, "SoftIcon");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this.buyCurrencyBtn, "HardIcon");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(this.buyCurrencyBtn, "FreeSpinBG");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(this.buyCurrencyBtn, "Bonus");
		this.availableTokens = FastGachaManager.Instance.GetTokenCount(this._box.Token);
		GachaTableItem.Selection targetSelection = GachaTableItem.Selection.Unselected;
		if (this.availableTokens > 0)
		{
			string @string = Localizer.GetString("ID_UI_GACHA_FREE_SPIN");
			UIUtils.AssignTextAndResize(this.freeSpinLabel, @string, this.freeSpinLabelSize);
			UIUtils.SetLabelContents(this.buyCurrencyBtn, "Amount", "X" + this.availableTokens.ToString());
			NGUITools.SetActive(this.tokenTexture.gameObject, true);
			NGUITools.SetActive(objectExactMatch3, true);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch, false);
			NGUITools.SetActive(objectExactMatch2, false);
			string freeSpinTokenIconPath = this.getFreeSpinTokenIconPath(this._box);
			TexturePoolManager.Instance.LoadTexture(freeSpinTokenIconPath, this, new global::EB.Action<Texture2D>(this.OnTokenTextureLoaded));
			targetSelection = GachaTableItem.Selection.SelectedTokens;
		}
		else if (this._box.HardCurrency.Cost > 0)
		{
			this.freeSpinLabel.text = string.Empty;
			UIUtils.SetLabelContents(this.buyCurrencyBtn, "Amount", this._box.HardCurrency.Cost);
			NGUITools.SetActive(objectExactMatch, false);
			NGUITools.SetActive(this.tokenTexture.gameObject, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, true);
			NGUITools.SetActive(objectExactMatch2, true);
			this.alignmentControl.alignedObjects[0].widget = Util.FindComponent<UIWidget>(objectExactMatch2);
			targetSelection = GachaTableItem.Selection.SelectedHard;
		}
		else
		{
			this.freeSpinLabel.text = string.Empty;
			UIUtils.SetLabelContents(this.buyCurrencyBtn, "Amount", this._box.SoftCurrency.Cost);
			NGUITools.SetActive(objectExactMatch, true);
			NGUITools.SetActive(this.tokenTexture.gameObject, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch2, false);
			this.alignmentControl.alignedObjects[0].widget = Util.FindComponent<UIWidget>(objectExactMatch);
			targetSelection = GachaTableItem.Selection.SelectedSoft;
		}
		this.alignmentControl.Reposition();
		this.SetupXp();
		UIEventListener.Get(this.buyCurrencyBtn).onClick = delegate(GameObject ignored)
		{
			global::EB.Sequence.Component.Activate(this.gameObject, "OnTutorialBoxClicked", typeof(SequenceEvent_GameEvent));
			this.Selected = targetSelection;
		};
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x00070110 File Offset: 0x0006E310
	private void OnTokenTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this.tokenTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x0007012C File Offset: 0x0006E32C
	public void SetInteractive(bool isInteractive)
	{
		this.isInteractive = isInteractive;
		string text = ((!isInteractive) ? "Button_Grey" : "Button_Green");
		this.buyCurrencyBg.spriteName = text;
		this.buyCollider.enabled = isInteractive;
	}

	// Token: 0x06001275 RID: 4725 RVA: 0x00070170 File Offset: 0x0006E370
	private void Awake()
	{
		this.buyCurrencyBtn = Util.GetObjectExactMatch(base.gameObject, "Buy_btn");
		this.buyCurrencyBg = Util.GetObjectExactMatch(this.buyCurrencyBtn, "BtnBG").GetComponent<UISprite>();
		this.buyXp = Util.GetObjectExactMatch(this.buyCurrencyBtn, "XPLabel");
		this.buyCollider = Util.FindComponent<BoxCollider>(this.buyCurrencyBtn);
		this.multiplier = Util.GetObjectExactMatch(base.gameObject, "Multiplier");
		this.multiplierBg = Util.GetObjectExactMatch(base.gameObject, "MultiplierBg");
		this.multiplierHint = Util.GetObjectExactMatch(base.gameObject, "MultiplierHint").GetComponent<UILabel>();
		this.lockBoxTexture = Util.GetObjectExactMatch(base.gameObject, "Texture").GetComponent<UITexture>();
		this.tokenTexture = Util.GetObjectExactMatch(base.gameObject, "Token").GetComponent<UITexture>();
		this.alignmentControl = Util.FindComponent<AlignUIElements>(this.buyCurrencyBtn);
		this.freeSpinLabel = Util.GetObjectExactMatch(base.gameObject, "FreeSpin").GetComponent<UILabel>();
		this.freeSpinLabelSize = this.freeSpinLabel.transform.localScale;
		this.buyCurrencyBg.spriteName = "Button_Grey";
		this.Selected = GachaTableItem.Selection.Unselected;
		this.SetInteractive(true);
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x000702B4 File Offset: 0x0006E4B4
	private void OnDestroy()
	{
		string iconPath = this.getIconPath(this._box);
		TexturePoolManager.Instance.ReleaseTexture(iconPath);
		string freeSpinTokenIconPath = this.getFreeSpinTokenIconPath(this._box);
		TexturePoolManager.Instance.ReleaseTexture(freeSpinTokenIconPath);
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x000702F4 File Offset: 0x0006E4F4
	private void SetupXp()
	{
		string @string = Localizer.GetString("ID_UI_HUD_BONUS");
		bool flag = PremiumAccountManager.Instance.IsMember();
		int num = 0;
		UILabel uilabel = Util.FindComponent<UILabel>(this.buyXp);
		if (this.availableTokens > 0)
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

	// Token: 0x06001278 RID: 4728 RVA: 0x0007042C File Offset: 0x0006E62C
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

	// Token: 0x04001265 RID: 4709
	public const string ButtonBgSpriteUnhighlighted = "Button_Grey";

	// Token: 0x04001266 RID: 4710
	public const string ButtonBgSpriteHighlighted = "Button_Green";

	// Token: 0x04001267 RID: 4711
	public GachaUI gachaUI;

	// Token: 0x04001268 RID: 4712
	private GachaTableItem.Selection _selected;

	// Token: 0x04001269 RID: 4713
	private GameObject buyCurrencyBtn;

	// Token: 0x0400126A RID: 4714
	private GameObject buyXp;

	// Token: 0x0400126B RID: 4715
	private BoxCollider buyCollider;

	// Token: 0x0400126C RID: 4716
	private UISprite buyCurrencyBg;

	// Token: 0x0400126D RID: 4717
	private GameObject unlocked;

	// Token: 0x0400126E RID: 4718
	private GameObject requirements;

	// Token: 0x0400126F RID: 4719
	private GameObject multiplier;

	// Token: 0x04001270 RID: 4720
	private UILabel multiplierHint;

	// Token: 0x04001271 RID: 4721
	private UILabel freeSpinLabel;

	// Token: 0x04001272 RID: 4722
	private GameObject multiplierBg;

	// Token: 0x04001273 RID: 4723
	private AlignUIElements alignmentControl;

	// Token: 0x04001274 RID: 4724
	private UITexture lockBoxTexture;

	// Token: 0x04001275 RID: 4725
	private UITexture tokenTexture;

	// Token: 0x04001276 RID: 4726
	private Color hintDefaultColor;

	// Token: 0x04001277 RID: 4727
	private float disabledBgDefaultAlpha;

	// Token: 0x04001278 RID: 4728
	private bool isInteractive = true;

	// Token: 0x04001279 RID: 4729
	private Vector3 freeSpinLabelSize;

	// Token: 0x0400127A RID: 4730
	public int availableTokens;

	// Token: 0x02000298 RID: 664
	public enum Selection
	{
		// Token: 0x0400127E RID: 4734
		SelectedHard,
		// Token: 0x0400127F RID: 4735
		SelectedSoft,
		// Token: 0x04001280 RID: 4736
		SelectedTokens,
		// Token: 0x04001281 RID: 4737
		Unselected
	}
}
