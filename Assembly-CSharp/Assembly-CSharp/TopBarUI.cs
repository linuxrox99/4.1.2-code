using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000314 RID: 788
public class TopBarUI : MonoBehaviour
{
	// Token: 0x0600181E RID: 6174 RVA: 0x000A5154 File Offset: 0x000A3354
	private void Awake()
	{
		this.OrangeSprite = Util.FindComponent<UISprite>(this.OrangeLabelGlow);
		this.OrigColor = this.OrangeSprite.color;
		this.whiteGlowOrigPos = this.WhiteGlow.transform.localPosition;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Currency");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "LabelHard");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch, "LabelSoft");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(objectExactMatch, "LabelToken");
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "ProgressData");
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(objectExactMatch5, "LabelLevel");
		if (objectExactMatch6 != null)
		{
			this.labelLevel = objectExactMatch6.GetComponent<UILabel>();
		}
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(objectExactMatch5, "Respect");
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(objectExactMatch5, "LabelXpCurrent");
		if (objectExactMatch8 != null)
		{
			this.labelXpCurrent = objectExactMatch8.GetComponent<UILabel>();
			this.LabelColor = this.labelXpCurrent.color;
		}
		GameObject objectExactMatch9 = Util.GetObjectExactMatch(objectExactMatch5, "XPBar");
		if (objectExactMatch9 != null)
		{
			this._firstBarGameObj = Util.GetObjectExactMatch(objectExactMatch9, "FirstBar");
			this._initialProgressBarLength = this._firstBarGameObj.transform.localScale.x;
			this._progressBar = objectExactMatch9.GetComponent<ProgressBar>();
			this._progressBar.ResetAll();
			this._progressBar.SetSecondBarValue(0f, 0f, 0f, true);
		}
		this._gachaBarGameObj = Util.GetObjectExactMatch(base.gameObject, "GachaBar");
		this._upperBarGameObj = Util.GetObjectExactMatch(base.gameObject, "UpperBar");
		this._lowerbarOnlineFuelGameObj = Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel");
		this._tokenAmountLbl = Util.GetObjectExactMatch(this._gachaBarGameObj, "Token_Amount_lbl").GetComponent<UILabel>();
		this.backButton = Util.GetObjectExactMatch(base.gameObject, "BackButton");
		this.backButtonBlocker = Util.GetObjectExactMatch(this.backButton, "blocker");
		this.backButtonImg = this.backButton.GetComponentInChildren<UISprite>();
		UIButtonTextureOnClick uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(this.backButton);
		uibuttonTextureOnClick.onButtonClick += this.OnBack;
		GameObject objectExactMatch10 = Util.GetObjectExactMatch(base.gameObject, "AddButton");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(objectExactMatch10);
		uibuttonTextureOnClick.onButtonClick += this.OnGetMore;
		this._saleButton = Util.GetObjectExactMatch(base.gameObject, "Sale_btn");
		this._bonusButton = Util.GetObjectExactMatch(base.gameObject, "Bonus_btn");
		this.EnableBanners();
		if (Tuning.Instance.UseOnlineFuel)
		{
			GameObject objectExactMatch11 = Util.GetObjectExactMatch(base.gameObject, "LowerBar");
			NGUITools.SetActive(objectExactMatch11, false);
			GameObject objectExactMatch12 = Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel");
			NGUITools.SetActive(objectExactMatch12, true);
			GameObject objectExactMatch13 = Util.GetObjectExactMatch(objectExactMatch12, "NosData");
			this.nosBottles = Util.GetObjectExactMatch(objectExactMatch13, "BottleIndicators");
			GameObject objectExactMatch14 = Util.GetObjectExactMatch(objectExactMatch12, "OnlineFuelData");
			this.onlineFuelBottles = Util.GetObjectExactMatch(objectExactMatch14, "BottleIndicators");
			this._nosIcon = Util.GetObjectExactMatch(objectExactMatch12, "NosIcon").GetComponent<UISprite>();
			this._nosIconOrigAlpha = this._nosIcon.alpha;
			this._onlineFuelIcon = Util.GetObjectExactMatch(objectExactMatch12, "OnlineFuelIcon").GetComponent<UISprite>();
			this._onlineFuelIconOrigAlpha = this._onlineFuelIcon.alpha;
		}
		else
		{
			GameObject objectExactMatch15 = Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel");
			NGUITools.SetActive(objectExactMatch15, false);
			this.onlineFuelBottles = null;
			GameObject objectExactMatch16 = Util.GetObjectExactMatch(base.gameObject, "LowerBar");
			NGUITools.SetActive(objectExactMatch16, true);
			GameObject objectExactMatch17 = Util.GetObjectExactMatch(objectExactMatch16, "NosData");
			this.nosBottles = Util.GetObjectExactMatch(objectExactMatch17, "BottleIndicators");
			this._nosIcon = Util.GetObjectExactMatch(objectExactMatch16, "NosIcon").GetComponent<UISprite>();
			this._nosIconOrigAlpha = this._nosIcon.alpha;
		}
		if (objectExactMatch2 != null)
		{
			this.labelHardCurrency = objectExactMatch2.GetComponent<UILabel>();
			this._displayObjsLocs.Add(objectExactMatch2.transform.parent.gameObject, 2);
		}
		if (objectExactMatch3 != null)
		{
			this.labelSoftCurrency = objectExactMatch3.GetComponent<UILabel>();
			this._displayObjsLocs.Add(objectExactMatch3.transform.parent.gameObject, 1);
		}
		if (objectExactMatch4 != null)
		{
			this.labelTokenCurrency = objectExactMatch4.GetComponent<UILabel>();
			this._displayObjsLocs.Add(objectExactMatch4.transform.parent.gameObject, 0);
		}
		if (objectExactMatch7 != null)
		{
			this._labelRespect = objectExactMatch7.GetComponentInChildren<UILabel>();
		}
		this._energy = -1;
		this._onlineFuel = -1;
		this._xp = -1;
		this._hard = -1;
		this._soft = -1;
		this._carTokens = -1;
		this._respect = 0;
		this._level = Profile.Instance.Level;
		this.softCurrencyGlow = Util.GetObjectExactMatch(base.gameObject, "SoftCoinIcon_Glow");
		this.hardCurrencyGlow = Util.GetObjectExactMatch(base.gameObject, "HardCoinIcon_Glow");
		this.tokenCurrencyGlow = Util.GetObjectExactMatch(base.gameObject, "TokenIcon_Glow");
		this._respectGlow = Util.GetObjectExactMatch(base.gameObject, "Respecticon_glow");
		this._topGlow = Util.GetObjectExactMatch(base.gameObject, "Glow").GetComponent<UISprite>();
		this._sodaBtn = Util.GetObjectExactMatch(base.gameObject, "Soda_btn");
		this._sodaIcon = Util.GetObjectExactMatch(this._sodaBtn, "Soda_icon");
		UIEventListener uieventListener = UIEventListener.Get(this._sodaIcon);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSodaClicked));
		this._soda = Hub.Instance.GetManager<SodaManager>();
		TexturePoolManager.Instance.LoadTexture(this._sodaTexture, this, new global::EB.Action<Texture2D>(this.OnSodaTextureLoaded));
	}

	// Token: 0x0600181F RID: 6175 RVA: 0x000A5734 File Offset: 0x000A3934
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Lowerbar");
		if (objectExactMatch != null)
		{
			if (Tuning.Instance.EnergyMax < 8)
			{
				objectExactMatch.transform.localPosition = new Vector3(20f, 0f, 0f);
			}
			else if (Tuning.Instance.EnergyMax > 8)
			{
				objectExactMatch.transform.localPosition = new Vector3(-30f, 0f, 0f);
			}
			else
			{
				objectExactMatch.transform.localPosition = Vector3.zero;
			}
		}
		this.Update();
		this.UpdateCarData();
		this.FinishAnimations();
		this.ToggleGachaBar(false);
		Coroutines.Run(this.AnimateCurrencyDisplay());
	}

	// Token: 0x06001820 RID: 6176 RVA: 0x000A57FC File Offset: 0x000A39FC
	private void FinishAnimations()
	{
		foreach (object obj in this.textAnimations)
		{
			AnimateText.TextAnimation textAnimation = (AnimateText.TextAnimation)obj;
			textAnimation.End();
		}
	}

	// Token: 0x06001821 RID: 6177 RVA: 0x000A586C File Offset: 0x000A3A6C
	private void ShowBackButton(bool show)
	{
		if (this.backButtonBlocker != null)
		{
			NGUITools.SetActive(this.backButtonBlocker, !show);
		}
		if (this.backButtonImg != null)
		{
			this.backButtonImg.alpha = ((!show) ? Tuning.Instance.ButtonDisableAlpha : 1f);
		}
	}

	// Token: 0x06001822 RID: 6178 RVA: 0x000A58D0 File Offset: 0x000A3AD0
	private bool IsBackButtonShown()
	{
		if (this.backButtonBlocker != null)
		{
			return !this.backButtonBlocker.activeSelf;
		}
		return !(this.backButtonImg != null) || this.backButtonImg.alpha == 1f;
	}

	// Token: 0x06001823 RID: 6179 RVA: 0x000A5924 File Offset: 0x000A3B24
	private void Update()
	{
		if (this._sodaBtn != null)
		{
			bool flag = this._soda != null && this._soda.ShouldShowBomb && TutorialManager.Instance.IsTutorialCompleted();
			if (this._sodaBtn.activeSelf != flag)
			{
				this._sodaBtn.SetActive(flag);
			}
		}
		this._showNoCar = Profile.Instance.LastCompletedTutorialId == 6;
		Profile instance = Profile.Instance;
		if (this.labelHardCurrency != null)
		{
			int num = (int)instance.GetCurrency(Profile.CURRENCY_TYPE.HARD);
			if (num != this._hard)
			{
				int hard = this._hard;
				this._hard = num;
				if (hard >= 0 && this._hard - hard > 0)
				{
					base.StartCoroutine(this.AnimateNumberRaise(this.labelHardCurrency, this.hardCurrencyGlow, hard, this._hard));
				}
				else
				{
					this.FinishAnimations();
					this.textAnimations.Add(AnimateText.Do(this.labelHardCurrency, (float)hard, (float)this._hard, null, null, AnimateText.Formatting.Int, this.CalculateNumberAnimationDuration(hard, this._hard), 0f, null, null));
				}
			}
		}
		if (this.labelSoftCurrency != null && this.checkSoftCurrency)
		{
			int num2 = (int)instance.GetCurrency(Profile.CURRENCY_TYPE.SOFT);
			if (num2 != this._soft)
			{
				int soft = this._soft;
				this._soft = num2;
				if (soft >= 0 && this._soft - soft > 0)
				{
					base.StartCoroutine(this.AnimateNumberRaise(this.labelSoftCurrency, this.softCurrencyGlow, soft, this._soft));
				}
				else
				{
					this.FinishAnimations();
					this.textAnimations.Add(AnimateText.Do(this.labelSoftCurrency, (float)soft, (float)this._soft, null, null, AnimateText.Formatting.Int, this.CalculateNumberAnimationDuration(soft, this._soft), 0f, null, null));
				}
			}
		}
		if (this.labelTokenCurrency != null && this.checkCarTokenCurrency)
		{
			int numCarTokens = Setup.Instance.InventoryListener.NumCarTokens;
			if (numCarTokens != this._carTokens)
			{
				int carTokens = this._carTokens;
				this._carTokens = numCarTokens;
				if (carTokens >= 0 && this._carTokens - carTokens > 0)
				{
					base.StartCoroutine(this.AnimateNumberRaise(this.labelTokenCurrency, this.tokenCurrencyGlow, carTokens, this._carTokens));
				}
				else
				{
					this.FinishAnimations();
					this.textAnimations.Add(AnimateText.Do(this.labelTokenCurrency, (float)carTokens, (float)this._carTokens, null, null, AnimateText.Formatting.Int, this.CalculateNumberAnimationDuration(carTokens, this._carTokens), 0f, null, null));
				}
			}
		}
		if (this._labelRespect != null)
		{
			int respectPoints = instance.RespectPoints;
			if (respectPoints != this._respect)
			{
				int respect = this._respect;
				this._respect = respectPoints;
				if (respect >= 0 && this._respect - respect > 0)
				{
					base.StartCoroutine(this.AnimateNumberRaise(this._labelRespect, this._respectGlow, respect, this._respect));
				}
				else
				{
					this.FinishAnimations();
					this.textAnimations.Add(AnimateText.Do(this._labelRespect, (float)respect, (float)this._respect, null, null, AnimateText.Formatting.Int, this.CalculateNumberAnimationDuration(respect, this._respect), 0f, null, null));
				}
			}
		}
		if (this.nosBottles != null)
		{
			int energy = instance.Energy;
			if (energy != this._energy)
			{
				this.UpdateEnergy();
			}
		}
		if (this.onlineFuelBottles != null)
		{
			int onlineFuel = instance.OnlineFuel;
			if (onlineFuel != this._onlineFuel)
			{
				this.UpdateOnlineFuel();
			}
		}
		if (this._xp != instance.XP)
		{
			this.UpdateXp();
			this._xp = instance.XP;
			this._level = instance.Level;
		}
		if (this.HasToScale && this.labelXpCurrent.text == this._xp.ToString() && !ScreenManager.Instance.BlockingOperationUIIsOpen)
		{
			this.OnAnimationFinished();
		}
		if (this.checkCarTokenCurrency && this._carTokens != Setup.Instance.InventoryListener.NumCarTokens)
		{
			this._carTokens = Setup.Instance.InventoryListener.NumCarTokens;
			this._tokenAmountLbl.text = Localizer.FormatNumber((float)this._carTokens, true);
		}
		if (this._firstBarGameObj.transform.localScale.x <= 1f)
		{
			this._firstBarGameObj.transform.localScale = new Vector3(1f, 6f, 1f);
		}
	}

	// Token: 0x06001824 RID: 6180 RVA: 0x000A5DE4 File Offset: 0x000A3FE4
	public void ToggleGachaBar(bool enable)
	{
		NGUITools.SetActive(this._lowerbarOnlineFuelGameObj, !enable);
		NGUITools.SetActive(this._upperBarGameObj, !enable);
		NGUITools.SetActive(this._gachaBarGameObj, enable);
		if (enable)
		{
			this._carTokens = Setup.Instance.InventoryListener.NumCarTokens;
			this._tokenAmountLbl.text = string.Format("{0:0}", this._carTokens);
		}
	}

	// Token: 0x06001825 RID: 6181 RVA: 0x000A5E58 File Offset: 0x000A4058
	public void EnableBanners()
	{
		NGUITools.SetActive(this._saleButton, CheckForSale.SaleOn());
		NGUITools.SetActive(this._bonusButton, !CheckForSale.SaleOn() && Tuning.Instance.TopBarShowBonusFlag);
	}

	// Token: 0x06001826 RID: 6182 RVA: 0x000A5E98 File Offset: 0x000A4098
	public void DisableBanners()
	{
		NGUITools.SetActive(this._saleButton, false);
		NGUITools.SetActive(this._bonusButton, false);
	}

	// Token: 0x06001827 RID: 6183 RVA: 0x000A5EB4 File Offset: 0x000A40B4
	private int GetMagnitude(int value)
	{
		return (int)Mathf.Pow(10f, (float)Mathf.FloorToInt(Mathf.Log10((float)value)));
	}

	// Token: 0x06001828 RID: 6184 RVA: 0x000A5ED0 File Offset: 0x000A40D0
	private int GetGlowIncrement(int diff)
	{
		if (diff < 100)
		{
			return 100;
		}
		float num = Mathf.Log10((float)diff);
		float num2 = (float)Mathf.FloorToInt(num);
		float num3 = Mathf.Log10(5f);
		int num4 = (int)Mathf.Pow(10f, num2);
		int num5 = diff / num4;
		if (num5 > 5)
		{
			num4 *= 2;
		}
		else if (num5 < 2)
		{
			num4 /= 2;
		}
		return num4;
	}

	// Token: 0x06001829 RID: 6185 RVA: 0x000A5F34 File Offset: 0x000A4134
	private float CalculateNumberAnimationDuration(int oldValue, int newValue)
	{
		float num = 1.5f;
		int num2 = Mathf.Abs(newValue - oldValue);
		int magnitude = this.GetMagnitude(num2);
		int num3 = ((magnitude >= 100) ? (5 * magnitude) : 100);
		return num * (float)num2 / (float)num3;
	}

	// Token: 0x0600182A RID: 6186 RVA: 0x000A5F78 File Offset: 0x000A4178
	private int GetNextGlowValue(int prevValue, int glowIncrement)
	{
		return glowIncrement * Mathf.FloorToInt((float)(prevValue + glowIncrement) / (float)glowIncrement);
	}

	// Token: 0x0600182B RID: 6187 RVA: 0x000A5F88 File Offset: 0x000A4188
	private IEnumerator AnimateNumberRaise(UILabel label, GameObject glow, int oldValue, int newValue)
	{
		glow.SetActive(true);
		int diff = newValue - oldValue;
		int glowIncrement = this.GetGlowIncrement(diff);
		float totalTime = this.CalculateNumberAnimationDuration(oldValue, newValue);
		this.textAnimations.Add(AnimateText.Do(label, (float)oldValue, (float)newValue, null, null, AnimateText.Formatting.Int, totalTime, 0f, null, null));
		int prevGlowValue = oldValue;
		int curGlowValue = Mathf.Min(this.GetNextGlowValue(prevGlowValue, glowIncrement), newValue);
		do
		{
			float waitDuration = totalTime * (float)(curGlowValue - prevGlowValue) / (float)diff;
			yield return new WaitForSeconds(waitDuration);
			this.GlowText(label, curGlowValue.ToString());
			prevGlowValue = curGlowValue;
			curGlowValue = Mathf.Min(this.GetNextGlowValue(prevGlowValue, glowIncrement), newValue);
		}
		while (curGlowValue > prevGlowValue);
		glow.SetActive(false);
		this.GlowIcon(glow);
		yield return null;
		yield break;
	}

	// Token: 0x0600182C RID: 6188 RVA: 0x000A5FE0 File Offset: 0x000A41E0
	private void GlowIcon(GameObject glowObj)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate(glowObj) as GameObject;
		gameObject.transform.parent = glowObj.transform.parent;
		gameObject.transform.localScale = glowObj.transform.localScale;
		gameObject.transform.localRotation = glowObj.transform.localRotation;
		gameObject.transform.localPosition = glowObj.transform.localPosition;
		gameObject.SetActive(true);
		TweenAlpha tweenAlpha = gameObject.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.duration = 0.5f;
		tweenAlpha.style = UITweener.Style.Once;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
		TweenScale tweenScale = gameObject.AddComponent<TweenScale>();
		tweenScale.from = gameObject.transform.localScale;
		tweenScale.to = gameObject.transform.localScale * 2.5f;
		tweenScale.duration = 0.5f;
		tweenScale.style = UITweener.Style.Once;
		tweenScale.enabled = true;
	}

	// Token: 0x0600182D RID: 6189 RVA: 0x000A6100 File Offset: 0x000A4300
	public void OnRecipeChange(CarDB.Recipe recipe)
	{
		if (recipe != null)
		{
			this.UpdateCarData(recipe);
		}
		else
		{
			this.UpdateCarData();
		}
	}

	// Token: 0x0600182E RID: 6190 RVA: 0x000A611C File Offset: 0x000A431C
	public void ToggleEnableBackButton(bool enable)
	{
		global::EB.Debug.Log("BACK BUTTON ENABLED: " + enable, new object[0]);
		this._backBtnEnabled = enable;
		this.ShowBackButton(enable);
	}

	// Token: 0x170002F9 RID: 761
	// (get) Token: 0x0600182F RID: 6191 RVA: 0x000A6148 File Offset: 0x000A4348
	public bool BackButtonEnabled
	{
		get
		{
			return this._backBtnEnabled;
		}
	}

	// Token: 0x06001830 RID: 6192 RVA: 0x000A6150 File Offset: 0x000A4350
	public void ToggleTopBar(bool enable)
	{
		NGUITools.SetActive(base.gameObject, enable);
	}

	// Token: 0x06001831 RID: 6193 RVA: 0x000A6160 File Offset: 0x000A4360
	private void UpdateCarData()
	{
		this.UpdateCarData(Profile.Instance.Recipe);
	}

	// Token: 0x06001832 RID: 6194 RVA: 0x000A6174 File Offset: 0x000A4374
	private void UpdateCarData(CarDB.Recipe recipe)
	{
		GameObject gameObject = ((!Tuning.Instance.UseOnlineFuel) ? Util.GetObjectExactMatch(base.gameObject, "LowerBar") : Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel"));
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelCarName");
		if (objectExactMatch != null)
		{
			UILabel component = objectExactMatch.GetComponent<UILabel>();
			if (component != null)
			{
				if (!this._showNoCar)
				{
					CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(recipe.hash);
					component.text = carMetaData.friendlyName;
				}
				else
				{
					component.text = "ID_UI_TOPBAR_NO_CAR";
				}
			}
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "LabelClass");
		if (objectExactMatch2 != null)
		{
			UILabel component2 = objectExactMatch2.GetComponent<UILabel>();
			if (component2 != null)
			{
				if (!this._showNoCar)
				{
					component2.text = ((int)(recipe.CarClass + 1)).ToString();
				}
				else
				{
					component2.text = "ID_UI_TOPBAR_DEFAULT_RECIPE";
				}
			}
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject, "LabelPerf");
		if (objectExactMatch3 != null)
		{
			UILabel component3 = objectExactMatch3.GetComponent<UILabel>();
			if (!this._showNoCar)
			{
				component3.text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(recipe).ToString();
			}
			else
			{
				component3.text = "ID_UI_TOPBAR_DEFAULT_RECIPE";
			}
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(gameObject, "Class_Icon");
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(gameObject, "PI_Icon");
		Color color = (this._showNoCar ? Tuning.Instance.DefaultCarColor : Tuning.Instance.TierColors[(int)recipe.CarClass]);
		UIUtils.SetWidgetColor(objectExactMatch4, color);
		UIUtils.SetWidgetColor(objectExactMatch5, color);
		this._topGlow.color = new Color(color.r, color.g, color.b, this._topGlow.color.a);
	}

	// Token: 0x06001833 RID: 6195 RVA: 0x000A6374 File Offset: 0x000A4574
	private void UpdateEnergy()
	{
		bool flag = this._energy == -1;
		this._energy = Profile.Instance.Energy;
		for (int i = 0; i < this.maxNosBottles; i++)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.nosBottles, "NosItem" + i);
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, true);
				UISprite component = objectExactMatch.GetComponent<UISprite>();
				if (component != null)
				{
					if (i < this._energy)
					{
						component.spriteName = "TopBar_Nos_Bar_Fill";
						component.MakePixelPerfect();
					}
					else if (i < Profile.Instance.EnergyMax)
					{
						if (!flag && component.spriteName.Equals("TopBar_Nos_Bar_Fill"))
						{
							base.StartCoroutine(this.AnimateEnergyDrain(component, this._nosIcon, this._nosIconOrigAlpha));
						}
						component.spriteName = "TopBar_Nos_Bar_Back";
						component.MakePixelPerfect();
					}
					else if (i == Profile.Instance.EnergyMax + 1)
					{
						component.spriteName = "friends_plus";
						component.transform.localScale = new Vector3(25f, 25f, 1f);
					}
					else
					{
						NGUITools.SetActive(objectExactMatch, false);
					}
				}
			}
		}
	}

	// Token: 0x06001834 RID: 6196 RVA: 0x000A64BC File Offset: 0x000A46BC
	private void UpdateOnlineFuel()
	{
		bool flag = this._onlineFuel == -1;
		this._onlineFuel = Profile.Instance.OnlineFuel;
		for (int i = 0; i < this.maxNosBottles; i++)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.onlineFuelBottles, "NosItem" + i);
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, true);
				UISprite component = objectExactMatch.GetComponent<UISprite>();
				if (component != null)
				{
					if (i < this._onlineFuel)
					{
						component.spriteName = "TopBar_Nos_Bar_Fill";
						component.MakePixelPerfect();
					}
					else if (i < Profile.Instance.OnlineFuelMax)
					{
						if (!flag && component.spriteName.Equals("TopBar_Nos_Bar_Fill"))
						{
							base.StartCoroutine(this.AnimateEnergyDrain(component, this._onlineFuelIcon, this._onlineFuelIconOrigAlpha));
						}
						component.spriteName = "TopBar_Nos_Bar_Back";
						component.MakePixelPerfect();
					}
					else if (i == Profile.Instance.OnlineFuelMax + 1)
					{
						component.spriteName = "friends_plus";
						component.transform.localScale = new Vector3(25f, 25f, 1f);
					}
					else
					{
						NGUITools.SetActive(objectExactMatch, false);
					}
				}
			}
		}
	}

	// Token: 0x06001835 RID: 6197 RVA: 0x000A6604 File Offset: 0x000A4804
	private IEnumerator AnimateEnergyDrain(UISprite originalSprite, UISprite iconSprite, float iconOrigAlpha)
	{
		GameObject spriteContainer = new GameObject("NosAnim");
		spriteContainer.layer = originalSprite.gameObject.layer;
		spriteContainer.transform.parent = originalSprite.transform.parent;
		spriteContainer.transform.localPosition = originalSprite.transform.localPosition + new Vector3(0f, 0f, -2f);
		spriteContainer.transform.localRotation = Quaternion.identity;
		spriteContainer.transform.localScale = Vector3.one;
		GameObject sprite = global::UnityEngine.Object.Instantiate(originalSprite.gameObject) as GameObject;
		sprite.name = "NosAnimSprite";
		sprite.transform.parent = spriteContainer.transform;
		sprite.transform.localPosition = Vector3.zero;
		sprite.transform.localRotation = originalSprite.transform.localRotation;
		sprite.transform.localScale = originalSprite.transform.localScale;
		UIPanel panel = spriteContainer.AddComponent<UIPanel>();
		panel.clipping = UIDrawCall.Clipping.HardClip;
		panel.clipRange = new Vector4(-sprite.transform.localScale.x / 2f, -1f, sprite.transform.localScale.x * 2f, sprite.transform.localScale.y);
		originalSprite.spriteName = "TopBar_Nos_Bar_Back";
		yield return new WaitForFixedUpdate();
		float timer = 0f;
		float fullXClip = panel.clipRange.z;
		float newXClip = fullXClip;
		float maxDuration = Mathf.Max(this.EnergyBottleAnimDuration, this.EnergyIconAnimDuration);
		while (timer <= maxDuration)
		{
			timer += global::UnityEngine.Time.deltaTime;
			if (timer <= this.EnergyBottleAnimDuration)
			{
				newXClip = Mathf.Max(1f, fullXClip - timer / this.EnergyBottleAnimDuration * fullXClip);
				panel.clipRange = new Vector4(panel.clipRange.x, panel.clipRange.y, newXClip, panel.clipRange.w);
			}
			if (timer <= this.EnergyIconAnimDuration)
			{
				iconSprite.alpha = Mathf.Abs(0.5f * iconOrigAlpha - timer / this.EnergyIconAnimDuration) * 2f;
			}
			yield return new WaitForFixedUpdate();
		}
		global::UnityEngine.Object.Destroy(spriteContainer);
		iconSprite.alpha = iconOrigAlpha;
		yield break;
	}

	// Token: 0x06001836 RID: 6198 RVA: 0x000A664C File Offset: 0x000A484C
	private void UpdateXp()
	{
		int num = this._level;
		int xp = Profile.Instance.XP;
		Tuning.LevelInfo levelInfo = Tuning.Instance.GetLevelInfo(num);
		if (this.labelLevel != null)
		{
			this.labelLevel.text = levelInfo.Name;
		}
		int num2 = num + 1;
		int num3 = Tuning.Instance.GetLevelInfo(num2).XP;
		if (this.labelXpCurrent != null)
		{
			this.textAnimations.Add(AnimateText.Do(this.labelXpCurrent, (float)this._xp, (float)xp, null, null, AnimateText.Formatting.Int, Tuning.Instance.TopBarTextAnimDuration, 0f, null, null));
			this.HasToScale = true;
		}
		if (this._progressBar != null)
		{
			int num4 = levelInfo.XP;
			int num5 = xp - num4;
			float num6 = 0f;
			float num7 = Tuning.Instance.TopBarTextAnimDuration;
			bool flag = false;
			do
			{
				if (xp >= num3 || xp == num3)
				{
					global::EB.Debug.LogWarning("new xp > next level!", new object[0]);
					int num8 = num3 - this._xp;
					float num9 = (float)num8 / (float)(xp - this._xp) * Tuning.Instance.TopBarTextAnimDuration;
					num7 = Mathf.Max(0f, num7 - num9);
					global::EB.Debug.LogWarning("time1 =  " + num9, new object[0]);
					if (!flag)
					{
						this._progressBar.SetFirstBarValue(this._initialProgressBarLength, num9, 0f, true);
					}
					num6 = num9;
					num = num2;
					num4 = num3;
					num5 = xp - num4;
					num2 = num + 1;
					num3 = Tuning.Instance.GetLevelInfo(num2).XP;
					flag = true;
				}
			}
			while (xp >= num3 && num3 != num4);
			if (num3 != num4)
			{
				if ((float)num5 != 0f)
				{
					NGUITools.SetActive(this._progressBar.gameObject, true);
				}
				float num10 = (float)num5 / (float)(num3 - num4);
				base.StartCoroutine(this.AnimateXpBarNextLevel(flag, num6, num10, num7));
			}
			else
			{
				float num10 = 0f;
				base.StartCoroutine(this.AnimateXpBarNextLevel(flag, num6, num10, num7));
			}
		}
	}

	// Token: 0x06001837 RID: 6199 RVA: 0x000A6874 File Offset: 0x000A4A74
	public void OnAnimationFinished()
	{
		this.GlowText(this.labelXpCurrent, null);
		this.HasToScale = false;
	}

	// Token: 0x06001838 RID: 6200 RVA: 0x000A688C File Offset: 0x000A4A8C
	private void GlowText(UILabel label, string labelText = null)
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
		TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
		tweenScale.from = gameObject2.transform.localScale * this.textGlowScaleStart;
		tweenScale.to = gameObject2.transform.localScale * this.textGlowScaleEnd;
		tweenScale.duration = this.textGlowDurationSecs;
		tweenScale.enabled = true;
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = this.textGlowAlphaStart;
		tweenAlpha.to = this.textGlowAlphaEnd;
		tweenAlpha.duration = this.textGlowDurationSecs;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
	}

	// Token: 0x06001839 RID: 6201 RVA: 0x000A6A1C File Offset: 0x000A4C1C
	private IEnumerator AnimateXpBarNextLevel(bool reset, float delay, float fillAmt, float duration)
	{
		yield return new WaitForEndOfFrame();
		GameObject BlockingOperations = Util.GetObjectExactMatch(base.transform.root.gameObject, "BlockingOperationUI");
		while (BlockingOperations != null)
		{
			BlockingOperations = Util.GetObjectExactMatch(base.transform.root.gameObject, "BlockingOperationUI");
			yield return null;
		}
		if (ScreenManager.Instance.GetActiveScreen() != null && !ScreenManager.Instance.GetActiveScreen().ToString().StartsWith("GarageUI"))
		{
			this.GlowText(this.labelXpCurrent, null);
			this.WhiteGlow.transform.localPosition = this.whiteGlowOrigPos;
			this.OrangeGlow.SetActive(true);
			this.OrangeLabelGlow.SetActive(true);
			base.StartCoroutine(this.AnimateOrangeGLow());
			this.labelXpCurrent.color = new Color(1f, 1f, 1f, 1f);
			Vector3 GlowLocalScale = new Vector3(this._initialProgressBarLength * fillAmt + (base.transform.localPosition.x - this._XPbar.transform.localPosition.x), this.OrangeGlow.transform.localScale.y, this.OrangeGlow.transform.localScale.z);
			AnimateScale.Do(this.OrangeGlow, EZAnimation.ANIM_MODE.FromTo, GlowLocalScale, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		}
		yield return new WaitForSeconds(delay);
		if (reset)
		{
			this._progressBar.ResetFirstBar();
		}
		this._progressBar.SetFirstBarValue(this._initialProgressBarLength * fillAmt, duration, 0f, true);
		Tuning.LevelInfo currentLevelInfo = Tuning.Instance.GetLevelInfo(this._level);
		if (this.labelLevel != null)
		{
			this.labelLevel.text = currentLevelInfo.Name;
		}
		if (ScreenManager.Instance.GetActiveScreen() != null && !ScreenManager.Instance.GetActiveScreen().ToString().StartsWith("GarageUI"))
		{
			int nextLevel = this._level + 1;
			int nextLevelXp = Tuning.Instance.GetLevelInfo(nextLevel).XP;
			string xpString = "/" + nextLevelXp.ToString();
			yield return new WaitForSeconds(1f);
			base.StartCoroutine(this.AnimateTextColor());
			yield return new WaitForSeconds(1f);
			this.OrangeGlow.SetActive(false);
			this.OrangeLabelGlow.SetActive(false);
			this.OrangeSprite.color = this.OrigColor;
			Util.FindComponent<UISprite>(this.OrangeGlow).color = this.OrigColor;
			if (this.whiteGlowOrigPos.x + this._XPbar.transform.localScale.x - 40f > this.whiteGlowOrigPos.x)
			{
				this.WhiteGlow.SetActive(true);
				base.StartCoroutine(this.AnimateWhiteGlow());
			}
			else
			{
				this.WhiteGlow.SetActive(false);
				this.OrangeLabelGlow.SetActive(false);
			}
		}
		if (fillAmt == 0f)
		{
			NGUITools.SetActive(this._progressBar.gameObject, false);
		}
		yield break;
	}

	// Token: 0x0600183A RID: 6202 RVA: 0x000A6A74 File Offset: 0x000A4C74
	private IEnumerator AnimateWhiteGlow()
	{
		AnimatePosition.Do(this.WhiteGlow, EZAnimation.ANIM_MODE.FromTo, new Vector3(this.WhiteGlow.transform.localPosition.x + this._XPbar.transform.localScale.x - 40f, this.WhiteGlow.transform.localPosition.y, this.WhiteGlow.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.2f, 0f, null, null);
		TweenColor tween = Util.FindComponent<TweenColor>(this.WhiteGlow);
		UISprite sprite = Util.FindComponent<UISprite>(this.WhiteGlow);
		tween.enabled = true;
		yield return new WaitForSeconds(0.2f);
		this.WhiteGlow.SetActive(false);
		sprite.color = new Color(1f, 1f, 1f, 1f);
		yield break;
	}

	// Token: 0x0600183B RID: 6203 RVA: 0x000A6A90 File Offset: 0x000A4C90
	private IEnumerator AnimateOrangeGLow()
	{
		TweenColor OrangeGlowTween = Util.FindComponent<TweenColor>(this.OrangeGlow);
		OrangeGlowTween.enabled = true;
		OrangeGlowTween.Play(true);
		TweenColor OrangeGlowLabelTween = Util.FindComponent<TweenColor>(this.OrangeLabelGlow);
		OrangeGlowLabelTween.enabled = true;
		OrangeGlowLabelTween.Play(true);
		yield return new WaitForSeconds(1f);
		OrangeGlowTween.Play(false);
		OrangeGlowLabelTween.Play(false);
		yield return new WaitForSeconds(1f);
		OrangeGlowTween.enabled = false;
		OrangeGlowLabelTween.enabled = false;
		yield break;
	}

	// Token: 0x0600183C RID: 6204 RVA: 0x000A6AAC File Offset: 0x000A4CAC
	private IEnumerator AnimateTextColor()
	{
		TweenColor LabelColorTween = this.labelXpCurrent.gameObject.AddComponent<TweenColor>();
		LabelColorTween.from = new Color(1f, 1f, 1f, 1f);
		LabelColorTween.to = this.LabelColor;
		LabelColorTween.duration = 0.7f;
		LabelColorTween.Play(true);
		yield return new WaitForSeconds(LabelColorTween.duration);
		global::UnityEngine.Object.Destroy(LabelColorTween);
		yield break;
	}

	// Token: 0x0600183D RID: 6205 RVA: 0x000A6AC8 File Offset: 0x000A4CC8
	private IEnumerator AnimateCurrencyDisplay()
	{
		List<GameObject> keys = new List<GameObject>(this._displayObjsLocs.Keys);
		for (;;)
		{
			foreach (GameObject obj in keys)
			{
				if (!(obj == null))
				{
					LerpAnimation anim = obj.GetComponent<LerpAnimation>();
					if (anim == null)
					{
						obj.AddComponent<LerpAnimation>();
					}
					if (ScreenManager.Instance.GetScreen("PerformanceUpgradeUI") != null || ScreenManager.Instance.GetScreen("VisualUpgradeUI") != null || ScreenManager.Instance.GetScreen("FuelInventoryUI"))
					{
						if (obj.name == "Soft" && this._displayObjsLocs[obj] == 1)
						{
							continue;
						}
						if (obj.name == "Token" && this._displayObjsLocs[obj] == 3)
						{
							continue;
						}
						if (obj.name == "Hard" && this._displayObjsLocs[obj] == 2)
						{
							continue;
						}
					}
					if (ScreenManager.Instance.GetScreen("MyCarsUI") != null || ScreenManager.Instance.GetScreen("CarDetailsUI") != null)
					{
						if (obj.name == "Soft" && this._displayObjsLocs[obj] == 3)
						{
							continue;
						}
						if (obj.name == "Token" && this._displayObjsLocs[obj] == 2)
						{
							continue;
						}
						if (obj.name == "Hard" && this._displayObjsLocs[obj] == 1)
						{
							continue;
						}
					}
					if (ScreenManager.Instance.GetScreen("ResultsUI") != null)
					{
						if (obj.name == "Soft" && this._displayObjsLocs[obj] == 1)
						{
							continue;
						}
						if (obj.name == "Token" && this._displayObjsLocs[obj] != 3)
						{
							this._displayObjsLocs[obj] = 3;
							obj.transform.localPosition = new Vector3(anim.transform.localPosition.x, (float)this._Ypositions[this._displayObjsLocs[obj]], anim.transform.localPosition.z);
							continue;
						}
						if (obj.name == "Token" && this._displayObjsLocs[obj] == 3)
						{
							continue;
						}
						if (obj.name == "Hard" && this._displayObjsLocs[obj] == 2)
						{
							continue;
						}
					}
					this._displayObjsLocs[obj] = ((this._displayObjsLocs[obj] <= 2) ? this._displayObjsLocs[obj] : 0);
					anim.transform.localPosition = new Vector3(anim.transform.localPosition.x, (float)this._Ypositions[this._displayObjsLocs[obj]], anim.transform.localPosition.z);
					anim.startPoint = anim.transform.localPosition;
					anim.endPoint = new Vector3(anim.transform.localPosition.x, (float)this._Ypositions[this._displayObjsLocs[obj] + 1], anim.transform.localPosition.z);
					anim.animationDuration = 1f;
					anim.BeginAnimation();
					Dictionary<GameObject, int> displayObjsLocs;
					Dictionary<GameObject, int> dictionary = (displayObjsLocs = this._displayObjsLocs);
					GameObject gameObject2;
					GameObject gameObject = (gameObject2 = obj);
					int num = displayObjsLocs[gameObject2];
					dictionary[gameObject] = num + 1;
				}
			}
			yield return new WaitForSeconds(2.5f);
		}
		yield break;
	}

	// Token: 0x0600183E RID: 6206 RVA: 0x000A6AE4 File Offset: 0x000A4CE4
	private void OnBack(GameObject caller)
	{
		if (!this._backBtnEnabled)
		{
			return;
		}
		GameObject activeScreen = ScreenManager.Instance.GetActiveScreen();
		if (activeScreen != null)
		{
			global::UnityEngine.Debug.LogWarning("Sending OnBackClicked");
			activeScreen.SendMessage("OnBackClicked", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x0600183F RID: 6207 RVA: 0x000A6B2C File Offset: 0x000A4D2C
	private void OnGetMore(GameObject caller)
	{
		ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
	}

	// Token: 0x06001840 RID: 6208 RVA: 0x000A6B40 File Offset: 0x000A4D40
	private void OnSodaClicked(GameObject caller)
	{
		if (this._soda != null)
		{
			this._soda.ShowUI();
		}
	}

	// Token: 0x06001841 RID: 6209 RVA: 0x000A6B58 File Offset: 0x000A4D58
	private void OnSodaTextureLoaded(Texture2D texture)
	{
		if (texture != null && this._sodaIcon != null)
		{
			UITexture component = this._sodaIcon.GetComponent<UITexture>();
			if (component != null)
			{
				component.mainTexture = texture;
				component.MakePixelPerfect();
			}
		}
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x000A6BA8 File Offset: 0x000A4DA8
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._sodaTexture);
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x000A6BBC File Offset: 0x000A4DBC
	private void OnDisconnect()
	{
		ScreenManager.Instance.RmvPersistentScreen("TopBarUI");
	}

	// Token: 0x06001844 RID: 6212 RVA: 0x000A6BD0 File Offset: 0x000A4DD0
	private void OnCloseLevelUpUI()
	{
		this.UpdateXp();
	}

	// Token: 0x06001845 RID: 6213 RVA: 0x000A6BD8 File Offset: 0x000A4DD8
	private void OnFuelPressed()
	{
		this.OpenFuelScreen(FuelInventoryTab.FuelType.PVE);
	}

	// Token: 0x06001846 RID: 6214 RVA: 0x000A6BE4 File Offset: 0x000A4DE4
	private void OnOnlineFuelPressed()
	{
		this.OpenFuelScreen(FuelInventoryTab.FuelType.PVP);
	}

	// Token: 0x06001847 RID: 6215 RVA: 0x000A6BF0 File Offset: 0x000A4DF0
	private void OpenFuelScreen(FuelInventoryTab.FuelType fuelType)
	{
		GameObject gameObject = ScreenManager.Instance.GetScreen("FuelInventoryUI");
		if (gameObject == null)
		{
			gameObject = ScreenManager.Instance.OpenScreen("FuelInventoryUI", false);
		}
		if (gameObject != null)
		{
			FuelInventoryUI component = gameObject.GetComponent<FuelInventoryUI>();
			if (component != null)
			{
				component.SetDisableBackButtonOnClose(!this.IsBackButtonShown());
				component.SetTab(fuelType);
				component.SetSource("topbar");
				this.ToggleEnableBackButton(true);
			}
		}
	}

	// Token: 0x0400188E RID: 6286
	[NonSerialized]
	public bool checkSoftCurrency = true;

	// Token: 0x0400188F RID: 6287
	[NonSerialized]
	public bool checkCarTokenCurrency = true;

	// Token: 0x04001890 RID: 6288
	private int _soft;

	// Token: 0x04001891 RID: 6289
	private int _carTokens;

	// Token: 0x04001892 RID: 6290
	private int _hard;

	// Token: 0x04001893 RID: 6291
	private int _energy;

	// Token: 0x04001894 RID: 6292
	private int _onlineFuel;

	// Token: 0x04001895 RID: 6293
	private int _xp;

	// Token: 0x04001896 RID: 6294
	private int _level;

	// Token: 0x04001897 RID: 6295
	private int _respect;

	// Token: 0x04001898 RID: 6296
	private UILabel labelHardCurrency;

	// Token: 0x04001899 RID: 6297
	private UILabel labelSoftCurrency;

	// Token: 0x0400189A RID: 6298
	private UILabel labelTokenCurrency;

	// Token: 0x0400189B RID: 6299
	private UILabel _labelRespect;

	// Token: 0x0400189C RID: 6300
	private UILabel labelLevel;

	// Token: 0x0400189D RID: 6301
	private UILabel labelXpCurrent;

	// Token: 0x0400189E RID: 6302
	private UIFilledSprite levelBar;

	// Token: 0x0400189F RID: 6303
	private UILabel carClass;

	// Token: 0x040018A0 RID: 6304
	private UILabel performanceIndex;

	// Token: 0x040018A1 RID: 6305
	private GameObject softCurrencyGlow;

	// Token: 0x040018A2 RID: 6306
	private GameObject hardCurrencyGlow;

	// Token: 0x040018A3 RID: 6307
	private GameObject tokenCurrencyGlow;

	// Token: 0x040018A4 RID: 6308
	private GameObject _respectGlow;

	// Token: 0x040018A5 RID: 6309
	private ProgressBar _progressBar;

	// Token: 0x040018A6 RID: 6310
	private float _initialProgressBarLength;

	// Token: 0x040018A7 RID: 6311
	private GameObject nosBottles;

	// Token: 0x040018A8 RID: 6312
	private GameObject onlineFuelBottles;

	// Token: 0x040018A9 RID: 6313
	public int maxNosBottles = 10;

	// Token: 0x040018AA RID: 6314
	private GameObject backButtonBlocker;

	// Token: 0x040018AB RID: 6315
	private UISprite backButtonImg;

	// Token: 0x040018AC RID: 6316
	private GameObject backButton;

	// Token: 0x040018AD RID: 6317
	private bool HasToScale;

	// Token: 0x040018AE RID: 6318
	private UISprite _topGlow;

	// Token: 0x040018AF RID: 6319
	private UISprite _nosIcon;

	// Token: 0x040018B0 RID: 6320
	private float _nosIconOrigAlpha;

	// Token: 0x040018B1 RID: 6321
	private UISprite _onlineFuelIcon;

	// Token: 0x040018B2 RID: 6322
	private float _onlineFuelIconOrigAlpha;

	// Token: 0x040018B3 RID: 6323
	private bool _backBtnEnabled = true;

	// Token: 0x040018B4 RID: 6324
	public GameObject WhiteGlow;

	// Token: 0x040018B5 RID: 6325
	public GameObject OrangeGlow;

	// Token: 0x040018B6 RID: 6326
	public GameObject OrangeLabelGlow;

	// Token: 0x040018B7 RID: 6327
	private UISprite OrangeSprite;

	// Token: 0x040018B8 RID: 6328
	public GameObject _XPbar;

	// Token: 0x040018B9 RID: 6329
	private ArrayList textAnimations = new ArrayList();

	// Token: 0x040018BA RID: 6330
	private Color OrigColor;

	// Token: 0x040018BB RID: 6331
	private Vector3 whiteGlowOrigPos;

	// Token: 0x040018BC RID: 6332
	private GameObject _gachaBarGameObj;

	// Token: 0x040018BD RID: 6333
	private GameObject _upperBarGameObj;

	// Token: 0x040018BE RID: 6334
	private GameObject _lowerbarOnlineFuelGameObj;

	// Token: 0x040018BF RID: 6335
	private GameObject _firstBarGameObj;

	// Token: 0x040018C0 RID: 6336
	private UILabel _tokenAmountLbl;

	// Token: 0x040018C1 RID: 6337
	private GameObject _saleButton;

	// Token: 0x040018C2 RID: 6338
	private GameObject _bonusButton;

	// Token: 0x040018C3 RID: 6339
	private bool _showNoCar;

	// Token: 0x040018C4 RID: 6340
	public float textGlowDurationSecs = 0.3f;

	// Token: 0x040018C5 RID: 6341
	public float textGlowScaleStart = 1f;

	// Token: 0x040018C6 RID: 6342
	public float textGlowScaleEnd = 2f;

	// Token: 0x040018C7 RID: 6343
	public float textGlowAlphaStart = 1f;

	// Token: 0x040018C8 RID: 6344
	public float textGlowAlphaEnd;

	// Token: 0x040018C9 RID: 6345
	private Color LabelColor;

	// Token: 0x040018CA RID: 6346
	private bool AnimateAgain;

	// Token: 0x040018CB RID: 6347
	public float EnergyBottleAnimDuration = 0.5f;

	// Token: 0x040018CC RID: 6348
	public float EnergyIconAnimDuration = 1f;

	// Token: 0x040018CD RID: 6349
	private int[] _Ypositions = new int[] { -51, -18, 15, 48 };

	// Token: 0x040018CE RID: 6350
	private Dictionary<GameObject, int> _displayObjsLocs = new Dictionary<GameObject, int>();

	// Token: 0x040018CF RID: 6351
	private SodaManager _soda;

	// Token: 0x040018D0 RID: 6352
	private GameObject _sodaBtn;

	// Token: 0x040018D1 RID: 6353
	private GameObject _sodaIcon;

	// Token: 0x040018D2 RID: 6354
	private string _sodaTexture = "ui_misc/kabam_rewards_icon";
}
