using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002E6 RID: 742
public class PrestigeUI : ConfirmationWithTexutreAndPriceUI
{
	// Token: 0x170002EB RID: 747
	// (get) Token: 0x0600162C RID: 5676 RVA: 0x00091188 File Offset: 0x0008F388
	// (set) Token: 0x0600162D RID: 5677 RVA: 0x00091190 File Offset: 0x0008F390
	public int FromClass
	{
		get
		{
			return this._fromClass;
		}
		set
		{
			this._fromClass = Mathf.Max(1, value);
			this._toClass = Mathf.Min(Tuning.Instance.TierColors.Length, value + 1);
			this._fromColor = Tuning.Instance.TierColors[this._fromClass - 1];
			this._toColor = Tuning.Instance.TierColors[this._toClass - 1];
		}
	}

	// Token: 0x0600162E RID: 5678 RVA: 0x00091208 File Offset: 0x0008F408
	protected override void OnAwake()
	{
		this._fromClassLabel = Util.GetObjectExactMatch(base.gameObject, "FromLevelLabel").GetComponent<UILabel>();
		this._toClassLabel = Util.GetObjectExactMatch(base.gameObject, "ToLevelLabel").GetComponent<UILabel>();
		this._eliteLicense = Util.GetObjectExactMatch(base.gameObject, "EliteLicense");
		this._eliteLicenseLabel = Util.GetObjectExactMatch(this._eliteLicense, "LicenseLabel").GetComponent<UILabel>();
		this._eliteLicenseTextureHolder = Util.GetObjectExactMatch(base.gameObject, "EliteTextureHolder");
		this._description = Util.GetObjectExactMatch(base.gameObject, "LabelDesc").GetComponent<UILabel>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Gacha_btn");
		this._gachaIconTexture = Util.GetObjectExactMatch(objectExactMatch, "Background").GetComponent<UITexture>();
		NGUITools.SetActive(this._eliteLicenseTextureHolder, false);
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			this._checkboxes.Add(engine_UPGRADE_CATEGORY, Util.GetObjectExactMatch(base.gameObject, "CheckBox_" + engine_UPGRADE_CATEGORY.ToString()).GetComponent<CheckboxWidget>());
		}
		this.InitEliteLicense();
	}

	// Token: 0x0600162F RID: 5679 RVA: 0x0009137C File Offset: 0x0008F57C
	public void SetDescriptionLockedColor()
	{
		this._description.color = this.LockedTextColor;
	}

	// Token: 0x06001630 RID: 5680 RVA: 0x00091390 File Offset: 0x0008F590
	public void SetupCategoryCheckboxes(bool enable, CarDB.Recipe recipe, CarEngineUpgrade carEngineUpgrade)
	{
		NGUITools.SetActive(this._checkboxes[CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE].transform.parent.gameObject, enable);
		if (!enable)
		{
			return;
		}
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			if (recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] < carEngineUpgrade.TotalUpgrades(engine_UPGRADE_CATEGORY) - 1)
			{
				this._checkboxes[engine_UPGRADE_CATEGORY].UnCheck();
			}
			else
			{
				this._checkboxes[engine_UPGRADE_CATEGORY].Check();
			}
		}
	}

	// Token: 0x06001631 RID: 5681 RVA: 0x00091468 File Offset: 0x0008F668
	public void SetupLevelLabels()
	{
		Util.GetObjectExactMatch(this._fromClassLabel.transform.parent.gameObject, "bg").GetComponent<UISlicedSprite>().color = new Color(this._fromColor.r, this._fromColor.g, this._fromColor.b, 0.32f);
		Util.GetObjectExactMatch(this._toClassLabel.transform.parent.gameObject, "bg").GetComponent<UISlicedSprite>().color = new Color(this._toColor.r, this._toColor.g, this._toColor.b, 1f);
		this._fromClassLabel.text = this._fromClass.ToString();
		this._toClassLabel.text = this._toClass.ToString();
	}

	// Token: 0x06001632 RID: 5682 RVA: 0x0009154C File Offset: 0x0008F74C
	public void SetupDescriptions(bool enable, string carName, string descA, string descB, string descC, string descD, string descE)
	{
		UIUtils.SetLabelContents(base.gameObject, "LabelCarName", carName);
		UIUtils.SetLabelContents(base.gameObject, "LabelDescA", descA);
		UIUtils.SetLabelContents(base.gameObject, "LabelDescB", descB);
		UIUtils.SetLabelContents(base.gameObject, "LabelDescC", descC);
		UIUtils.SetLabelContents(base.gameObject, "LabelDescD", descD);
		UIUtils.SetLabelContents(base.gameObject, "LabelDescE", descE);
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Descriptions"), enable);
	}

	// Token: 0x06001633 RID: 5683 RVA: 0x000915E0 File Offset: 0x0008F7E0
	public void SetupEliteLicense(int curLicense, int promotionTier)
	{
		NGUITools.SetActive(this._eliteLicense, true);
		this._licenseTexture = Util.GetObjectExactMatch(base.gameObject, "LicenseTexture").GetComponent<UITexture>();
		TexturePoolManager.Instance.LoadTexture("ui_misc/Promote_license", this, new global::EB.Action<Texture2D>(this.OnLicenseTextureLoaded));
		for (int i = 1; i <= Profile.Instance.Recipe.RequiredEliteLicenses; i++)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._eliteLicense, "Progress" + i);
			NGUITools.SetActive(objectExactMatch, true);
		}
		for (int i = 0; i < curLicense; i++)
		{
			this.ToggleLicenseComplete(i + 1, true);
		}
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			this._checkboxes[engine_UPGRADE_CATEGORY].OverrideCheckedLabelColor = Color.white;
		}
		if (curLicense >= Profile.Instance.Recipe.RequiredEliteLicenses)
		{
			base.StartCoroutine("AnimateGlows");
		}
		this._eliteLicenseLabel.text = "ID_UI_RACEWARS_PROMO_LICENSE";
	}

	// Token: 0x06001634 RID: 5684 RVA: 0x00091740 File Offset: 0x0008F940
	public void OverrideMainTexture()
	{
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "TextureHolder"), false);
		NGUITools.SetActive(this._eliteLicenseTextureHolder, true);
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(Profile.Instance.Recipe.hash);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Gacha_btn");
		string text = "ui_gacha/gacha_garage_icon";
		NGUITools.SetActive(objectExactMatch, true);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnGachaTextureLoaded));
		UIButtonTextureOnClick uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(objectExactMatch);
		uibuttonTextureOnClick.onButtonClick += this.OnGachaClicked;
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._eliteLicenseTextureHolder, "MidBar");
		UISprite component = Util.GetObjectExactMatch(objectExactMatch2, "PI_Icon").GetComponent<UISprite>();
		UILabel component2 = Util.GetObjectExactMatch(objectExactMatch2, "PI_Label").GetComponent<UILabel>();
		UISprite component3 = Util.GetObjectExactMatch(objectExactMatch2, "bg").GetComponent<UISprite>();
		UILabel component4 = Util.GetObjectExactMatch(objectExactMatch2, "FromLevelLabel").GetComponent<UILabel>();
		this._eliteIconTexture = Util.GetObjectExactMatch(objectExactMatch2, "EliteIcon").GetComponent<UITexture>();
		component3.color = this._fromColor;
		component4.text = this._fromClass.ToString();
		this.recipe = Profile.Instance.Recipe;
		component.color = this._fromColor;
		component2.text = CarStatsDisplayHelper.Instance.GetPI(Profile.Instance.QuarterMileTime, (float)this.recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION), (float)this.recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES)).ToString();
		TexturePoolManager.Instance.LoadTexture("ui_misc/Elite_badge", this, new global::EB.Action<Texture2D>(this.OnEliteIconLoaded));
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(this._eliteLicenseTextureHolder, "BottomLabel");
		Util.GetObjectExactMatch(objectExactMatch3, "CarNameLabel").GetComponent<UILabel>().text = carMetaData.friendlyName;
		TexturePoolManager.Instance.LoadTexture(this.EliteThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
	}

	// Token: 0x06001635 RID: 5685 RVA: 0x0009192C File Offset: 0x0008FB2C
	private void OnCarTextureLoaded(Texture2D t)
	{
		if (t != null)
		{
			Util.GetObjectExactMatch(this._eliteLicenseTextureHolder, "CarTexture").GetComponent<UITexture>().mainTexture = t;
			this._textures.Add(t.name);
		}
	}

	// Token: 0x06001636 RID: 5686 RVA: 0x00091974 File Offset: 0x0008FB74
	private void OnGachaTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaIconTexture.mainTexture = texture;
			this._textures.Add(texture.name);
		}
	}

	// Token: 0x06001637 RID: 5687 RVA: 0x000919A0 File Offset: 0x0008FBA0
	private void OnEliteIconLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._eliteIconTexture.mainTexture = texture;
			this._textures.Add(texture.name);
		}
		else
		{
			global::EB.Debug.LogWarning("Could not load elite icon texture", new object[0]);
		}
	}

	// Token: 0x06001638 RID: 5688 RVA: 0x000919EC File Offset: 0x0008FBEC
	private void OnLicenseTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._licenseTexture.mainTexture = texture;
			this._textures.Add(texture.name);
		}
		else
		{
			global::EB.Debug.LogWarning("Could not load elite license texutre", new object[0]);
		}
	}

	// Token: 0x06001639 RID: 5689 RVA: 0x00091A38 File Offset: 0x0008FC38
	private void OnGachaClicked(GameObject caller)
	{
		ScreenManager.Instance.ClosePopup("ConfirmationWithTexutreUI");
		ScreenManager.Instance.OpenScreen("NewGachaUI", false);
	}

	// Token: 0x0600163A RID: 5690 RVA: 0x00091A68 File Offset: 0x0008FC68
	private void InitEliteLicense()
	{
		int num = 5;
		for (int i = 0; i < num; i++)
		{
			this.ToggleLicenseComplete(i + 1, false);
		}
		NGUITools.SetActive(this._eliteLicense, false);
	}

	// Token: 0x0600163B RID: 5691 RVA: 0x00091AA0 File Offset: 0x0008FCA0
	private void ToggleLicenseComplete(int licenseIndex, bool complete)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LicenseProgress");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "Progress" + licenseIndex);
		if (objectExactMatch2 != null)
		{
			if (complete)
			{
				NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch2, "BG"), false);
				NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch2, "BlueBar"), true);
			}
			else
			{
				NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch2, "BG"), true);
				NGUITools.SetActive(Util.GetObjectExactMatch(objectExactMatch2, "BlueBar"), false);
			}
		}
	}

	// Token: 0x0600163C RID: 5692 RVA: 0x00091B30 File Offset: 0x0008FD30
	private IEnumerator AnimateGlows()
	{
		float showRate = 0.1f;
		float hideRate = 0.1f;
		float duration = 0.6f;
		float timer = 0f;
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Glows"), true);
		GameObject topGlow = Util.GetObjectExactMatch(base.gameObject, "TopGlow");
		GameObject bottomGlow = Util.GetObjectExactMatch(base.gameObject, "BottomGlow");
		Color finalColor = topGlow.GetComponent<UISprite>().color;
		NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Glows"), true);
		topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, 0f);
		bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, 0f);
		if (topGlow != null)
		{
			AnimatePosition.Do(topGlow, EZAnimation.ANIM_MODE.By, new Vector3(-350f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), duration, 0.1f, null, null);
		}
		if (bottomGlow != null)
		{
			AnimatePosition.Do(bottomGlow, EZAnimation.ANIM_MODE.By, new Vector3(350f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), duration, 0.1f, null, null);
		}
		while (topGlow.GetComponent<UISprite>().color.a < 1f)
		{
			timer += global::UnityEngine.Time.fixedDeltaTime;
			float newAlpha = topGlow.GetComponent<UISprite>().color.a + showRate;
			topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha);
			bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha);
			yield return new WaitForFixedUpdate();
		}
		yield return new WaitForSeconds(duration - (timer + 0.1f));
		while (topGlow.GetComponent<UISprite>().color.a > 0f)
		{
			float newAlpha2 = topGlow.GetComponent<UISprite>().color.a - hideRate;
			topGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha2);
			bottomGlow.GetComponent<UISprite>().color = new Color(finalColor.r, finalColor.g, finalColor.b, newAlpha2);
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	// Token: 0x170002EC RID: 748
	// (get) Token: 0x0600163D RID: 5693 RVA: 0x00091B4C File Offset: 0x0008FD4C
	private string StockThumbnailTexturePath
	{
		get
		{
			return "ui_thumbnails/" + this.recipe.Name;
		}
	}

	// Token: 0x170002ED RID: 749
	// (get) Token: 0x0600163E RID: 5694 RVA: 0x00091B64 File Offset: 0x0008FD64
	private string EliteThumbnailTexturePath
	{
		get
		{
			return "ui_elite_thumbnails/" + this.recipe.Name;
		}
	}

	// Token: 0x0600163F RID: 5695 RVA: 0x00091B7C File Offset: 0x0008FD7C
	private new void OnDestroy()
	{
		this.UnloadTextures();
		CarStatsDisplayHelper.Instance.Init();
	}

	// Token: 0x06001640 RID: 5696 RVA: 0x00091B90 File Offset: 0x0008FD90
	private void UnloadTextures()
	{
		foreach (string text in this._textures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
		this._textures.Clear();
	}

	// Token: 0x0400161B RID: 5659
	public Color LockedTextColor;

	// Token: 0x0400161C RID: 5660
	private UILabel _fromClassLabel;

	// Token: 0x0400161D RID: 5661
	private UILabel _toClassLabel;

	// Token: 0x0400161E RID: 5662
	private UILabel _eliteLicenseLabel;

	// Token: 0x0400161F RID: 5663
	private UILabel _description;

	// Token: 0x04001620 RID: 5664
	private UITexture _gachaIconTexture;

	// Token: 0x04001621 RID: 5665
	private UITexture _eliteIconTexture;

	// Token: 0x04001622 RID: 5666
	private UITexture _licenseTexture;

	// Token: 0x04001623 RID: 5667
	private GameObject _eliteLicense;

	// Token: 0x04001624 RID: 5668
	private GameObject _eliteLicenseTextureHolder;

	// Token: 0x04001625 RID: 5669
	private Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, CheckboxWidget> _checkboxes = new Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, CheckboxWidget>();

	// Token: 0x04001626 RID: 5670
	private List<string> _textures = new List<string>();

	// Token: 0x04001627 RID: 5671
	private int _fromClass;

	// Token: 0x04001628 RID: 5672
	private Color _fromColor;

	// Token: 0x04001629 RID: 5673
	private int _toClass;

	// Token: 0x0400162A RID: 5674
	private Color _toColor;

	// Token: 0x0400162B RID: 5675
	private CarDB.Recipe recipe;
}
