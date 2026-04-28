using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000292 RID: 658
public class GachaSpinner : MonoBehaviour
{
	// Token: 0x170002C6 RID: 710
	// (get) Token: 0x06001230 RID: 4656 RVA: 0x0006E4F8 File Offset: 0x0006C6F8
	// (set) Token: 0x06001231 RID: 4657 RVA: 0x0006E500 File Offset: 0x0006C700
	public GachaSpinner.State state
	{
		get
		{
			return this._state;
		}
		private set
		{
			this._state = value;
		}
	}

	// Token: 0x170002C7 RID: 711
	// (get) Token: 0x06001232 RID: 4658 RVA: 0x0006E50C File Offset: 0x0006C70C
	// (set) Token: 0x06001233 RID: 4659 RVA: 0x0006E51C File Offset: 0x0006C71C
	public bool paused
	{
		get
		{
			return this.gachaIcon.paused;
		}
		set
		{
			this.gachaIcon.paused = value;
		}
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x0006E52C File Offset: 0x0006C72C
	public static List<string> GenerateAllIconPaths(string group)
	{
		List<string> list = new List<string>();
		bool raceWarsOn = RaceWarsManager.Instance.RaceWarsOn;
		List<string> rewardCars = FastGachaManager.Instance.GetRewardCars(group);
		for (int i = 0; i < rewardCars.Count / 4 + 1; i++)
		{
			list.Add("ui_gacha/Gacha_Icons_Silver");
			list.Add("ui_gacha/Gacha_Icons_Perf");
			list.Add("ui_gacha/Gacha_Icons_Visual");
			list.Add("ui_gacha/Gacha_Icons_Token");
			if (raceWarsOn)
			{
				list.Add("ui_gacha/Gacha_Icons_Promote_license");
			}
		}
		for (int j = 0; j < rewardCars.Count; j++)
		{
			list.Add("ui_thumbnails/car_attribute_" + rewardCars[j]);
		}
		return list;
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x0006E5E4 File Offset: 0x0006C7E4
	public static List<string> RandomizeIcons(List<string> allIconPaths, int num)
	{
		List<string> list = new List<string>();
		string text = string.Empty;
		for (int i = 0; i < num; i++)
		{
			int num2;
			do
			{
				num2 = global::UnityEngine.Random.Range(0, allIconPaths.Count);
			}
			while (text == allIconPaths[num2]);
			list.Add(allIconPaths[num2]);
			text = allIconPaths[num2];
		}
		return list;
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x0006E644 File Offset: 0x0006C844
	public static string GetCarName(string path, bool elite = false)
	{
		string text = (elite ? "ui_elite_thumbnails/" : "ui_thumbnails/");
		if (!path.StartsWith(text))
		{
			return string.Empty;
		}
		string text2 = path.Substring(text.Length);
		string text3 = "_large";
		if (text2.EndsWith(text3))
		{
			text2 = text2.Substring(0, text2.Length - text3.Length);
		}
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(text2);
		if (carMetaData != null)
		{
			return carMetaData.friendlyName;
		}
		return string.Empty;
	}

	// Token: 0x06001237 RID: 4663 RVA: 0x0006E6C8 File Offset: 0x0006C8C8
	public void StartCenterSpinning(string group, int tableId, global::EB.Action animationCompleteCallback, global::EB.Action animationToCenterBeginsCallback)
	{
		this.state = GachaSpinner.State.Spinning;
		ScreenManager.Instance.ShowBlockingOperationUI(string.Empty, string.Empty, false, false);
		this._group = group;
		this._selectedTableId = tableId;
		this.UpdateSpinnerImages(group);
		this.animationCompleteCb = new global::EB.Action(this.OnAnimateToCenterComplete);
		this.animationToCenterBeginsCb = animationToCenterBeginsCallback;
		this.centerSpinCompleteCb = animationCompleteCallback;
		Coroutines.Run(this.AnimateGachaIconToCenter());
		this.SetBoxTextures(this._selectedTableId);
	}

	// Token: 0x06001238 RID: 4664 RVA: 0x0006E740 File Offset: 0x0006C940
	private void OnAnimateToCenterComplete()
	{
		base.StartCoroutine(this.PrepareToSpin());
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x0006E750 File Offset: 0x0006C950
	private void SetBoxTextures(int tableId)
	{
		string text = "ui_gacha/";
		NGUITools.SetActive(this._boxHolder, true);
		float num;
		float num2;
		switch (tableId)
		{
		case 0:
			num = 22f;
			num2 = 26f;
			this._boxTopTexturePath = text + "Gacha_Box_0_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_0_Bottom";
			goto IL_0107;
		case 1:
			num = 0f;
			num2 = 32f;
			this._boxTopTexturePath = text + "Gacha_Box_1_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_1_Bottom";
			goto IL_0107;
		case 2:
			num = 20f;
			num2 = 15f;
			this._boxTopTexturePath = text + "Gacha_Box_2_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_2_Bottom";
			goto IL_0107;
		}
		num = 0f;
		num2 = 70f;
		this._boxTopTexturePath = text + "Gacha_Box_3_Top";
		this._boxBottomTexturePath = text + "Gacha_Box_3_Bottom";
		IL_0107:
		this._boxTopTexture.alpha = 1f;
		this._boxBottomTexture.alpha = 1f;
		this._boxTopTexture.transform.localPosition = new Vector3(num, num2, 0f);
		if (this._questionTexture != null)
		{
			TexturePoolManager.Instance.LoadTexture(this._questionTexturePath, this, new global::EB.Action<Texture2D>(this.OnQuestionTextureLoaded));
		}
		TexturePoolManager.Instance.LoadTexture(this._boxTopTexturePath, this, new global::EB.Action<Texture2D>(this.OnBoxTopTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(this._boxBottomTexturePath, this, new global::EB.Action<Texture2D>(this.OnBottomTextureLoaded));
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x0006E908 File Offset: 0x0006CB08
	private void OnBoxTopTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._boxTopTexture.mainTexture = texture;
		}
	}

	// Token: 0x0600123B RID: 4667 RVA: 0x0006E924 File Offset: 0x0006CB24
	private void OnBottomTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._boxBottomTexture.mainTexture = texture;
		}
	}

	// Token: 0x0600123C RID: 4668 RVA: 0x0006E940 File Offset: 0x0006CB40
	private IEnumerator PrepareToSpin()
	{
		GameObject iconTextureHolder = Util.GetObjectExactMatch(base.gameObject, "TextureAnim");
		this._boxHolder.transform.localPosition = Vector3.zero;
		NGUITools.SetActive(iconTextureHolder, false);
		NGUITools.SetActive(this._questionTexture.gameObject, true);
		this._questionTexture.transform.localPosition = this._questionTextureOriginalPosition;
		if (base.transform.parent != null)
		{
			base.transform.parent.localPosition = new Vector3(base.transform.parent.localPosition.x, base.transform.parent.localPosition.y, -20f);
		}
		else
		{
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -20f);
		}
		LerpAnimation questionAnim = Util.FindComponent<LerpAnimation>(this._questionTexture.gameObject);
		LerpScaleAnimation questionScaleAnim = Util.FindComponent<LerpScaleAnimation>(this._questionTexture.gameObject);
		questionAnim.BeginAnimation();
		questionScaleAnim.BeginAnimation();
		while (questionAnim.IsAnimating())
		{
			yield return null;
		}
		Coroutines.Run(this.AnimateFlare("Gacha_FlareAnimation_Big"));
		this._boxHolder.transform.localPosition = new Vector3(0f, 0f, 2f);
		this._questionTexture.transform.localScale = new Vector3(64f, 64f, 1f);
		NGUITools.SetActive(this._questionTexture.gameObject, false);
		yield return new WaitForSeconds(0.5f);
		this.gachaIcon.SetIconTint(Color.white);
		this.state = GachaSpinner.State.Spinning;
		float delay = 0.025f;
		float delayAnimRatio = 0.5f;
		if (Tuning.Instance.GachaSkipSpinAnimations)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			this.SpinToResult(0, new global::EB.Action(this.OnCenterSpinComplete));
		}
		else
		{
			List<GachaIcon.Icon> icons = new List<GachaIcon.Icon>();
			icons.Add(this.GetRandomGachaIcon(delay, delay * delayAnimRatio));
			this.gachaIcon.DisplayIcons(this._group, icons, this.type);
			this.gachaIcon.fadeOutLast = true;
			this.gachaIcon.playTickSounds = true;
			this.gachaIcon.animationCompleteCb = SafeAction.Wrap(this, delegate
			{
				NGUITools.SetActive(iconTextureHolder, true);
				int spinCount;
				spinCount++;
				ScreenManager.Instance.HideBlockingOperationUI();
				if (this.spinResult == null)
				{
					icons.Add(this.GetRandomGachaIcon(delay, delay * delayAnimRatio));
					this.gachaIcon.DisplayIcons(this._group, icons, this.type);
				}
				else
				{
					this.SpinToResult(0, new global::EB.Action(this.OnCenterSpinComplete));
				}
			});
		}
		yield break;
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x0006E95C File Offset: 0x0006CB5C
	private void OnCenterSpinComplete()
	{
		this.centerSpinCompleteCb();
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x0006E96C File Offset: 0x0006CB6C
	public void Exit()
	{
		this.gachaIcon.forceExit = true;
		this.gachaIcon.animationCompleteCb = null;
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x0006E988 File Offset: 0x0006CB88
	public void SkipAnimation()
	{
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x0006E98C File Offset: 0x0006CB8C
	public void ShowIdleIcon()
	{
		this.SetAttractImages(new List<string> { "ui_thumbnails/car_locked" });
		this.gachaIcon.SetIconTint(this.idleTint);
		if (this.state != GachaSpinner.State.AttractMode)
		{
			this.EnterAttractMode();
		}
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x0006E9D4 File Offset: 0x0006CBD4
	public void SetSpinResult(FastGachaManager.GachaResult spinResult)
	{
		this.spinResult = spinResult;
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x0006E9E0 File Offset: 0x0006CBE0
	public FastGachaManager.GachaResult GetSpinResult()
	{
		return this.spinResult;
	}

	// Token: 0x06001243 RID: 4675 RVA: 0x0006E9E8 File Offset: 0x0006CBE8
	public void DisplayLockboxIcon(string path)
	{
		if (this.state == GachaSpinner.State.DisplayingLockbox && this.lockboxPath == path)
		{
			return;
		}
		this.lockboxPath = path;
		List<GachaIcon.Icon> list = new List<GachaIcon.Icon>();
		list.Add(new GachaIcon.Icon(path, 3f, 0.4f, string.Empty, false, false));
		this.gachaIcon.DisplayIcons(this._group, list, this.type);
		this.gachaIcon.fadeOutLast = false;
		this.gachaIcon.playTickSounds = false;
		this.gachaIcon.animationCompleteCb = null;
		this.state = GachaSpinner.State.DisplayingLockbox;
	}

	// Token: 0x06001244 RID: 4676 RVA: 0x0006EA80 File Offset: 0x0006CC80
	public void UpdateAttractImages(string group)
	{
		this.state = GachaSpinner.State.AttractMode;
		this.gachaIcon.SetIconTint(Color.white);
		List<string> setPossiblePrizes = FastGachaManager.Instance.GetSetPossiblePrizes(group);
		this.attractIcons = this.GenerateIconsFromTable(setPossiblePrizes, false);
		this.EnterAttractMode();
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x0006EAC4 File Offset: 0x0006CCC4
	public void UpdateSpinnerImages(string group)
	{
		GachaBox box = FastGachaManager.Instance.GetBox(group, this._selectedTableId);
		List<string> boxPossiblePrizes = FastGachaManager.Instance.GetBoxPossiblePrizes(group, box.Name);
		List<GachaIcon.Icon> list = this.GenerateIconsFromTable(boxPossiblePrizes, true);
		this.allIconPaths.Clear();
		foreach (GachaIcon.Icon icon in list)
		{
			this.allIconPaths.Add(icon.iconPath);
		}
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x0006EB6C File Offset: 0x0006CD6C
	private List<GachaIcon.Icon> GenerateIconsFromTable(List<string> prizes, bool allowAttract)
	{
		float gachaAttractImageDisplayTime = Tuning.Instance.GachaAttractImageDisplayTime;
		float gachaIconFadeTime = Tuning.Instance.GachaIconFadeTime;
		List<GachaIcon.Icon> list = new List<GachaIcon.Icon>();
		foreach (string text in prizes)
		{
			global::EB.Debug.LogWarning("prize: " + text, new object[0]);
			string text2 = text;
			switch (text2)
			{
			case "ct":
				list.Add(new GachaIcon.Icon("ui_gacha/Gacha_Icons_Token", gachaAttractImageDisplayTime, gachaIconFadeTime, "ID_UI_GACHAINFO_CARTOKENS", false, false));
				continue;
			case "vu":
				list.Add(new GachaIcon.Icon("ui_gacha/Gacha_Icons_Visual", gachaAttractImageDisplayTime, gachaIconFadeTime, "ID_UI_GACHAINFO_VISUALUPGRADE", false, false));
				continue;
			case "sc":
				list.Add(new GachaIcon.Icon("ui_gacha/Gacha_Icons_Silver", gachaAttractImageDisplayTime, gachaIconFadeTime, "ID_UI_GACHAINFO_COINS", false, false));
				continue;
			}
			if (text.StartsWith("car_attribute_") || text.StartsWith("elite_"))
			{
				bool flag = false;
				string text3 = string.Empty;
				if (text.StartsWith("elite_"))
				{
					text3 = text.Substring(6);
					flag = true;
				}
				string text4 = ((!flag) ? ("ui_thumbnails/" + text) : ("ui_elite_thumbnails/" + text3));
				List<string> attractImages = FastGachaManager.Instance.GetAttractImages("base");
				if (allowAttract || !attractImages.Contains(text4))
				{
					list.Add(new GachaIcon.Icon(text4, gachaAttractImageDisplayTime, gachaIconFadeTime, GachaSpinner.GetCarName(text4, flag), true, flag));
				}
			}
			else if (text.StartsWith("all_"))
			{
				string text5 = text.Substring(4);
				int num2 = 0;
				int.TryParse(text5, out num2);
				CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(num2);
				if (visualUpgradeMetaData != null)
				{
					global::EB.Debug.LogWarning("Found metadata", new object[0]);
					string text6 = ((!string.IsNullOrEmpty(visualUpgradeMetaData.visualUpgradeUIIconNameLarge)) ? visualUpgradeMetaData.visualUpgradeUIIconNameLarge : visualUpgradeMetaData.visualUpgradeUIIconName);
					string text7 = "ui_visualupgrade/" + text6;
					string text8 = "ID_VISUAL_UPGRADE_" + visualUpgradeMetaData.VisualUpgradeCategory.ToString();
					global::EB.Debug.LogWarning("visual upgrade - path: " + text7 + ", desc = " + text8, new object[0]);
					list.Add(new GachaIcon.Icon(text7, gachaAttractImageDisplayTime, gachaIconFadeTime, text8, false, false));
				}
				else
				{
					global::EB.Debug.LogWarning("no visual uprade matches this hash", new object[0]);
				}
			}
			else if (text.Contains("ecl_"))
			{
				string text9 = "Gacha_Icons_Promote_license";
				string text10 = "ui_gacha/" + text9;
				string text11 = "ID_UI_RACEWARS_PROMO_LICENSE";
				list.Add(new GachaIcon.Icon(text10, gachaAttractImageDisplayTime, gachaIconFadeTime, text11, false, false));
			}
		}
		return list;
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x0006EEA0 File Offset: 0x0006D0A0
	public void SetAttractImages(List<string> attractImages)
	{
		List<GachaIcon.Icon> list = new List<GachaIcon.Icon>();
		float num = float.MaxValue;
		float gachaIconFadeTime = Tuning.Instance.GachaIconFadeTime;
		if (attractImages.Count > 1)
		{
			num = Tuning.Instance.GachaAttractImageDisplayTime;
		}
		foreach (string text in attractImages)
		{
			string carName = GachaSpinner.GetCarName(text, false);
			list.Add(new GachaIcon.Icon(text, num, gachaIconFadeTime, carName, !string.IsNullOrEmpty(carName), false));
		}
		this.attractIcons = list;
		if (this.state == GachaSpinner.State.AttractMode)
		{
			this.EnterAttractMode();
		}
	}

	// Token: 0x06001248 RID: 4680 RVA: 0x0006EF68 File Offset: 0x0006D168
	public void EnterAttractMode()
	{
		this.state = GachaSpinner.State.AttractMode;
		this.gachaIcon.fadeOutLast = true;
		this.gachaIcon.playTickSounds = false;
		this.gachaIcon.DisplayIcons(this._group, this.attractIcons, this.type);
		this.gachaIcon.animationCompleteCb = SafeAction.Wrap(this, delegate
		{
			this.gachaIcon.DisplayIcons(this._group, this.attractIcons, this.type);
		});
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x0006EFD0 File Offset: 0x0006D1D0
	private void Awake()
	{
		this.state = GachaSpinner.State.AttractMode;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "GachaIcon");
		this.gachaIcon = Util.FindComponent<GachaIcon>(objectExactMatch);
		this.gachaIcon.SetNameColors(this.carNameColor, this.otherNameColor);
		this.allIconPaths = GachaSpinner.GenerateAllIconPaths("base");
		this.gachaIconPanels = Util.FindAllComponents<UIPanel>(this.gachaIcon.gameObject);
		if (this.type == GachaIcon.Type.Spinner)
		{
			this._questionTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "QuestionTexture"));
			this._questionTexturePath = "ui_misc/question_mark_glow";
			this._boxHolder = Util.GetObjectExactMatch(base.gameObject, "BoxHolder");
			this._boxTopTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "BoxTopTexture"));
			this._boxBottomTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "BoxBottomTexture"));
		}
	}

	// Token: 0x0600124A RID: 4682 RVA: 0x0006F0BC File Offset: 0x0006D2BC
	private GachaIcon.Icon GetRandomGachaIcon(float duration, float fadeTime)
	{
		string text;
		do
		{
			text = this.allIconPaths[global::UnityEngine.Random.Range(0, this.allIconPaths.Count)];
		}
		while (this.lastRandomGachaIcons.Contains(text));
		this.lastRandomGachaIcons.Add(text);
		while (this.lastRandomGachaIcons.Count > 3)
		{
			this.lastRandomGachaIcons.RemoveAt(0);
		}
		string text2 = string.Empty;
		string text3 = "ui_thumbnails/";
		if (text.StartsWith(text3))
		{
			string text4 = text.Substring(text3.Length);
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(text4);
			text2 = carMetaData.friendlyName;
		}
		return new GachaIcon.Icon(text, duration, fadeTime, text2, !string.IsNullOrEmpty(text2), false);
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x0006F170 File Offset: 0x0006D370
	private void SpinToResult(int spinCount, global::EB.Action animationCompleteCb)
	{
		List<GachaIcon.Icon> list = new List<GachaIcon.Icon>();
		int gachaSpinAnimFastTickIcons = Tuning.Instance.GachaSpinAnimFastTickIcons;
		int gachaSpinAnimSlowingTickIcons = Tuning.Instance.GachaSpinAnimSlowingTickIcons;
		float num = Tuning.Instance.GachaSpinFastTickTime;
		float gachaSpinFadeTimeRatio = Tuning.Instance.GachaSpinFadeTimeRatio;
		float gachaSpinAnimSlowdownRatio = Tuning.Instance.GachaSpinAnimSlowdownRatio;
		List<string> list2 = GachaSpinner.RandomizeIcons(this.allIconPaths, gachaSpinAnimFastTickIcons + gachaSpinAnimSlowingTickIcons);
		string gachaIconPath = this.spinResult.GetGachaIconPath();
		bool flag = gachaIconPath.StartsWith("ui_elite");
		if (!Tuning.Instance.GachaSkipSpinAnimations)
		{
			for (int i = spinCount; i < gachaSpinAnimFastTickIcons; i++)
			{
				string text = list2[0];
				bool flag2 = text.StartsWith("ui_elite");
				list2.RemoveAt(0);
				string carName = GachaSpinner.GetCarName(text, flag2);
				list.Add(new GachaIcon.Icon(text, num, num * gachaSpinFadeTimeRatio, carName, !string.IsNullOrEmpty(carName), false));
			}
			for (int j = 0; j < gachaSpinAnimSlowingTickIcons; j++)
			{
				bool flag2;
				string text2;
				do
				{
					text2 = list2[0];
					flag2 = text2.StartsWith("ui_elite");
					list2.RemoveAt(0);
				}
				while (j == gachaSpinAnimSlowingTickIcons - 1 && text2 == gachaIconPath);
				string carName2 = GachaSpinner.GetCarName(text2, flag2);
				list.Add(new GachaIcon.Icon(text2, num, num * gachaSpinFadeTimeRatio, carName2, !string.IsNullOrEmpty(carName2), false));
				num *= gachaSpinAnimSlowdownRatio;
			}
		}
		string carName3 = GachaSpinner.GetCarName(gachaIconPath, flag);
		list.Add(new GachaIcon.Icon(gachaIconPath, num, num * gachaSpinFadeTimeRatio, carName3, !string.IsNullOrEmpty(carName3), flag));
		this.gachaIcon.DisplayIcons(this._group, list, this.type);
		this.gachaIcon.fadeOutLast = false;
		this.gachaIcon.playTickSounds = true;
		this.gachaIcon.animationCompleteCb = SafeAction.Wrap(this, animationCompleteCb);
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x0006F344 File Offset: 0x0006D544
	private void SetupBoxAnimations()
	{
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x0006F348 File Offset: 0x0006D548
	private IEnumerator AnimateGachaIconToCenter()
	{
		GameObject selectedTableHolder = Util.GetObjectExactMatch(base.transform.parent.parent.gameObject, "GachaUI").GetComponent<GachaUI>().selectedTable;
		GameObject textureBoxHolder = Util.GetObjectExactMatch(selectedTableHolder, "TextureHolder");
		GameObject textureBox = Util.GetObjectExactMatch(selectedTableHolder, "Texture");
		Vector3 originalPosition = textureBoxHolder.transform.position;
		Vector3 originalScale = textureBoxHolder.transform.localScale;
		Animation anim = Util.FindComponent<Animation>(textureBoxHolder);
		string moveToCenterAnim = "GachaBox0" + this._selectedTableId.ToString() + "AnimCenter";
		Animation shakeAnim = Util.FindComponent<Animation>(textureBox);
		string shakeClipName = "GachaBoxShakeAnim_";
		if (this.spinResult != null && !string.IsNullOrEmpty(this.spinResult.carName))
		{
			CarDB.CarMetaData carMD = CarDB.GetCarMetaData(this.spinResult.carName);
			if (carMD != null)
			{
				if (carMD.isHero)
				{
					this._isHeroReward = true;
					shakeClipName += "Big";
				}
				else
				{
					this._isHeroReward = false;
					shakeClipName += "Medium";
				}
			}
			else
			{
				this._isHeroReward = false;
				shakeClipName += "Small";
			}
		}
		else
		{
			this._isHeroReward = false;
			shakeClipName += "Small";
		}
		FastGachaManager.GachaResult lastResult = null;
		if (this.animationToCenterBeginsCb != null)
		{
			this.animationToCenterBeginsCb();
		}
		Coroutines.Run(this.AnimateBG());
		if (anim == null)
		{
			global::EB.Debug.LogError("GachaSpinner > AnimateGachaIconToCenter > Missing animation component!", new object[0]);
		}
		else
		{
			anim.Play(moveToCenterAnim);
			yield return new WaitForSeconds(anim.GetClip(moveToCenterAnim).length);
			shakeAnim.Play(shakeClipName);
			yield return new WaitForSeconds(1.4f);
			base.StartCoroutine(this.AnimateFlare("Gacha_FlareAnimation_Big"));
			while (anim.isPlaying)
			{
				yield return null;
			}
		}
		anim.gameObject.transform.position = originalPosition;
		anim.gameObject.transform.localScale = originalScale;
		if (this.animationCompleteCb != null)
		{
			this.animationCompleteCb();
		}
		if (this.spinResult != null)
		{
			lastResult = this.spinResult;
		}
		float resultsPopUpDelay = ((!Tuning.Instance.GachaSkipSpinAnimations) ? 6f : 2.25f);
		yield return new WaitForSeconds(resultsPopUpDelay);
		GameObject screen = ScreenManager.Instance.OpenPopup("GachaResultsUI", true);
		NGUITools.SetActive(this._boxHolder, false);
		Vector3 pos = this.gachaIcon.transform.localPosition;
		pos.z = screen.transform.localPosition.z + 30f;
		this.gachaIcon.transform.localPosition = pos;
		if (lastResult != null)
		{
			GachaResultsUI resultsUi = Util.FindComponent<GachaResultsUI>(screen);
			resultsUi.SetResult(lastResult);
			resultsUi.closeCallback = SafeAction.Wrap(this, new global::EB.Action(this.OnResultsPopupClosed));
		}
		yield break;
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x0006F364 File Offset: 0x0006D564
	private void OnResultsPopupClosed()
	{
		this.state = GachaSpinner.State.ReadyToSpin;
		if (base.transform.parent != null)
		{
			base.transform.parent.localPosition = new Vector3(base.transform.parent.localPosition.x, base.transform.parent.localPosition.y, 500f);
		}
		else
		{
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, 500f);
		}
		this.gachaIcon.transform.localPosition = Vector3.zero;
		base.transform.parent.localScale = Vector3.one;
		TexturePoolManager.Instance.ReleaseTexture(this._boxTopTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._boxBottomTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._questionTexturePath);
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x0006F474 File Offset: 0x0006D674
	private void OnQuestionTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._questionTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x0006F490 File Offset: 0x0006D690
	private IEnumerator AnimateBG()
	{
		GameObject fader = Util.GetObjectExactMatch(base.transform.parent.parent.gameObject, "Fader");
		LerpAlphaAnimation faderAnim = Util.FindComponent<LerpAlphaAnimation>(fader);
		faderAnim.startPoint = 0f;
		faderAnim.endPoint = 1f;
		faderAnim.BeginAnimation();
		while (this.state == GachaSpinner.State.Spinning)
		{
			yield return null;
		}
		UISlicedSprite faderSprite = Util.FindComponent<UISlicedSprite>(fader);
		faderSprite.alpha = 0f;
		yield break;
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x0006F4AC File Offset: 0x0006D6AC
	private IEnumerator AnimateFlare(string animation)
	{
		GameObject flare = Util.GetObjectExactMatch(base.transform.parent.parent.gameObject, "Flare");
		Vector3 flareOriginalScale = new Vector3(0.1f, 0.1f, 1f);
		UITexture[] flareTextures = flare.GetComponentsInChildren<UITexture>();
		Color flareColor = ((!this._isHeroReward) ? Color.white : this._heroCarFlashColor);
		foreach (UITexture texture in flareTextures)
		{
			texture.color = flareColor;
			if (this._isHeroReward)
			{
				texture.transform.localScale = texture.transform.localScale * 2f;
			}
		}
		Animation flareAnim = Util.FindComponent<Animation>(flare);
		flareAnim.Play(animation);
		while (flareAnim.isPlaying)
		{
			yield return null;
		}
		flare.transform.localScale = flareOriginalScale;
		yield break;
	}

	// Token: 0x04001229 RID: 4649
	private GachaSpinner.State _state;

	// Token: 0x0400122A RID: 4650
	public Color idleTint = new Color(0.372549027f, 0.372549027f, 0.372549027f);

	// Token: 0x0400122B RID: 4651
	public Color carNameColor;

	// Token: 0x0400122C RID: 4652
	public Color otherNameColor;

	// Token: 0x0400122D RID: 4653
	public Color _heroCarFlashColor;

	// Token: 0x0400122E RID: 4654
	public GachaIcon.Type type;

	// Token: 0x0400122F RID: 4655
	private FastGachaManager.GachaResult spinResult;

	// Token: 0x04001230 RID: 4656
	private GachaIcon gachaIcon;

	// Token: 0x04001231 RID: 4657
	private string lockboxPath;

	// Token: 0x04001232 RID: 4658
	private List<string> allIconPaths;

	// Token: 0x04001233 RID: 4659
	private List<string> lastRandomGachaIcons = new List<string>();

	// Token: 0x04001234 RID: 4660
	private List<GachaIcon.Icon> attractIcons;

	// Token: 0x04001235 RID: 4661
	private global::EB.Action animationCompleteCb;

	// Token: 0x04001236 RID: 4662
	private global::EB.Action animationToCenterBeginsCb;

	// Token: 0x04001237 RID: 4663
	private global::EB.Action centerSpinCompleteCb;

	// Token: 0x04001238 RID: 4664
	private UIPanel[] gachaIconPanels;

	// Token: 0x04001239 RID: 4665
	private GachaTableItem selectedTable;

	// Token: 0x0400123A RID: 4666
	private Vector3 _questionTextureOriginalPosition = new Vector3(0f, -128f, 0f);

	// Token: 0x0400123B RID: 4667
	private UITexture _questionTexture;

	// Token: 0x0400123C RID: 4668
	private string _questionTexturePath = string.Empty;

	// Token: 0x0400123D RID: 4669
	private GameObject _boxHolder;

	// Token: 0x0400123E RID: 4670
	private UITexture _boxTopTexture;

	// Token: 0x0400123F RID: 4671
	private UITexture _boxBottomTexture;

	// Token: 0x04001240 RID: 4672
	private bool _isHeroReward;

	// Token: 0x04001241 RID: 4673
	private string _boxTopTexturePath = string.Empty;

	// Token: 0x04001242 RID: 4674
	private string _boxBottomTexturePath = string.Empty;

	// Token: 0x04001243 RID: 4675
	private string _group;

	// Token: 0x04001244 RID: 4676
	private int _selectedTableId;

	// Token: 0x02000293 RID: 659
	public enum State
	{
		// Token: 0x04001247 RID: 4679
		AttractMode,
		// Token: 0x04001248 RID: 4680
		DisplayingLockbox,
		// Token: 0x04001249 RID: 4681
		ReadyToSpin,
		// Token: 0x0400124A RID: 4682
		Spinning
	}
}
