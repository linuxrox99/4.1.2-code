using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002BC RID: 700
public class MapTopBarUI : MonoBehaviour
{
	// Token: 0x06001414 RID: 5140 RVA: 0x0007CFAC File Offset: 0x0007B1AC
	private void Awake()
	{
		this._mapUI = base.transform.parent.gameObject.GetComponent<MapUI>();
		this._infoPanel = ((!(this._infoPanel == null)) ? this._infoPanel : Util.GetObjectExactMatch(base.gameObject, "InfoPanel"));
		this._infoAnimation = Util.FindComponent<TweenPosition>(this._infoPanel);
		this._tabPanel = ((!(this._tabPanel == null)) ? this._tabPanel : Util.GetObjectExactMatch(base.gameObject, "TabPanel"));
		this._tabAnimation = Util.FindComponent<TweenPosition>(this._tabPanel);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton1");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton2");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton3");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton4");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton5");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton6");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		this._leftArrow = Util.GetObjectExactMatch(base.gameObject, "PreviousClassButton");
		this._rightArrow = Util.GetObjectExactMatch(base.gameObject, "NextClassButton");
		this._classColorRibbon = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(base.gameObject, "ClassColorRibbon"));
		this._classFlag = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(this._infoPanel, "iconFlag"));
		this._labelCompletion = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._infoPanel, "ProgressLabel"));
		this._labelCurrentClass = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(this._infoPanel, "CurrentClassLabel"));
		this._rwChallengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
	}

	// Token: 0x06001415 RID: 5141 RVA: 0x0007D1D0 File Offset: 0x0007B3D0
	private void Start()
	{
		this.ToggleInput(false);
		if (this._rwChallengeInfo != null && this._rwChallengeInfo.challengeActive && !this._rwChallengeInfo.wasChallengeDisplayed)
		{
			this._currentClass = MapManager.GetRaceClassFromCarClass(this._rwChallengeInfo.carClass);
		}
		else
		{
			this._currentClass = MapManager.GetRaceClassFromCarClass(Profile.Instance.Recipe.CarClass);
		}
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x0007D244 File Offset: 0x0007B444
	public void Initialize()
	{
		this.ToggleInput(TutorialManager.Instance.IsTutorialCompleted());
		this.OnClassSelected(this._currentClass, true, true, true);
		this._infoAnimation.Play(false);
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x0007D27C File Offset: 0x0007B47C
	public void SetClassInfo()
	{
		this._classColor = MapManager.Instance.GetColorFromClass(this._currentClass);
		this._classColorRibbon.color = this._classColor;
		this._classFlag.color = this._classColor;
		UILabel labelCurrentClass = this._labelCurrentClass;
		int currentClass = (int)this._currentClass;
		labelCurrentClass.text = currentClass.ToString();
		this._labelCompletion.text = Mathf.FloorToInt(this.CalculateProgress() * 100f).ToString() + "%";
	}

	// Token: 0x06001418 RID: 5144 RVA: 0x0007D308 File Offset: 0x0007B508
	private float CalculateProgress()
	{
		float num = 0f;
		float num2 = 0f;
		MapElement[] componentsInChildren = MapManager.Instance.transform.GetComponentsInChildren<MapElement>();
		foreach (MapElement mapElement in componentsInChildren)
		{
			if (mapElement.CountsForProgress)
			{
				string mapId = mapElement._mapId;
				if (mapId.StartsWith(MapManager.GetClassPrefix(this._currentClass)))
				{
					List<string> raceIDList = MapManager.Instance.MapDB.GetMapInfo(mapId).raceIDList;
					if (raceIDList == null)
					{
						return 0f;
					}
					foreach (string text in raceIDList)
					{
						if (Profile.Instance.IsRaceWon(text))
						{
							num2 += 1f;
						}
						num += 1f;
					}
				}
			}
		}
		if (num == 0f)
		{
			return 0f;
		}
		return num2 / num;
	}

	// Token: 0x06001419 RID: 5145 RVA: 0x0007D430 File Offset: 0x0007B630
	private void ToggleTabSelect()
	{
		int num = Profile.Instance.GetHighestUnlockedClass() - MapManager.Class.ONE;
		for (int i = 0; i < this._tabButtons.Count; i++)
		{
			if (i > num)
			{
				this._tabButtons[i].Disable();
			}
		}
		this._tabSelectOpen = !this._tabSelectOpen;
		this._infoAnimation.Play(this._tabSelectOpen);
		this._tabAnimation.Play(this._tabSelectOpen);
		this._mapUI.OnInfoTabToggled(this._tabSelectOpen);
		GameObject gameObject = ScreenManager.Instance.FindScreen("TopBarUI", true);
		if (gameObject != null)
		{
			if (this._tabSelectOpen)
			{
				gameObject.GetComponent<TopBarUI>().DisableBanners();
			}
			else
			{
				gameObject.GetComponent<TopBarUI>().EnableBanners();
			}
		}
	}

	// Token: 0x0600141A RID: 5146 RVA: 0x0007D504 File Offset: 0x0007B704
	public void OnClassSelected(MapManager.Class mClass, bool closeTab = true, bool scrollToClass = true, bool fromGarage = false)
	{
		if (!MapManager.Instance.IsUnlocked(mClass))
		{
			return;
		}
		this._currentClass = mClass;
		this.SetClassInfo();
		this.ToggleClassSelectArrows(mClass);
		foreach (MyCarsTabButton myCarsTabButton in this._tabButtons)
		{
			myCarsTabButton.Deselect();
		}
		if (this._currentClass - MapManager.Class.ONE < this._tabButtons.Count)
		{
			this._tabButtons[this._currentClass - MapManager.Class.ONE].Select();
		}
		if (closeTab && this._tabSelectOpen)
		{
			this.ToggleTabSelect();
		}
		if (scrollToClass)
		{
			base.StartCoroutine(UICameraController.Instance.ScrollToClass(mClass, fromGarage));
		}
		base.StartCoroutine(this._mapUI.DisplayMapElements(true));
	}

	// Token: 0x0600141B RID: 5147 RVA: 0x0007D604 File Offset: 0x0007B804
	private void ToggleClassSelectArrows(MapManager.Class mClass)
	{
		int num = this._currentClass - MapManager.Class.ONE;
		bool flag = num < 5 && MapManager.Instance.IsUnlocked(this._currentClass + 1);
		bool flag2 = num > 0;
		NGUITools.SetActive(this._rightArrow, flag);
		NGUITools.SetActive(this._leftArrow, flag2);
	}

	// Token: 0x0600141C RID: 5148 RVA: 0x0007D654 File Offset: 0x0007B854
	private void ToggleClassTabButtons(bool enable)
	{
		if (this._tabButtons == null)
		{
			return;
		}
		for (int i = 0; i < this._tabButtons.Count; i++)
		{
			if (enable)
			{
				this._tabButtons[i].Enable();
			}
			else
			{
				this._tabButtons[i].Disable();
			}
		}
	}

	// Token: 0x0600141D RID: 5149 RVA: 0x0007D6B8 File Offset: 0x0007B8B8
	public void ToggleInput(bool toggle)
	{
		this._allowInput = toggle;
		NGUITools.SetActive(this._rightArrow, toggle);
		NGUITools.SetActive(this._leftArrow, toggle);
		if (toggle)
		{
			this.ToggleClassSelectArrows(this._currentClass);
		}
	}

	// Token: 0x0600141E RID: 5150 RVA: 0x0007D6EC File Offset: 0x0007B8EC
	public void OnClass1Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.ONE, true, true, false);
	}

	// Token: 0x0600141F RID: 5151 RVA: 0x0007D704 File Offset: 0x0007B904
	public void OnClass2Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.TWO, true, true, false);
	}

	// Token: 0x06001420 RID: 5152 RVA: 0x0007D71C File Offset: 0x0007B91C
	public void OnClass3Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.THREE, true, true, false);
	}

	// Token: 0x06001421 RID: 5153 RVA: 0x0007D734 File Offset: 0x0007B934
	public void OnClass4Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.FOUR, true, true, false);
	}

	// Token: 0x06001422 RID: 5154 RVA: 0x0007D74C File Offset: 0x0007B94C
	public void OnClass5Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.FIVE, true, true, false);
	}

	// Token: 0x06001423 RID: 5155 RVA: 0x0007D764 File Offset: 0x0007B964
	public void OnClass6Clicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(MapManager.Class.SIX, true, true, false);
	}

	// Token: 0x06001424 RID: 5156 RVA: 0x0007D77C File Offset: 0x0007B97C
	public void OnNextClassClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(UICameraController.Instance.SelectedClass + 1, true, true, false);
	}

	// Token: 0x06001425 RID: 5157 RVA: 0x0007D7AC File Offset: 0x0007B9AC
	public void OnPreviousClassClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.OnClassSelected(UICameraController.Instance.SelectedClass - 1, true, true, false);
	}

	// Token: 0x06001426 RID: 5158 RVA: 0x0007D7DC File Offset: 0x0007B9DC
	public void OnInfoTabClicked()
	{
		if (!this._allowInput)
		{
			return;
		}
		this.ToggleTabSelect();
	}

	// Token: 0x04001448 RID: 5192
	private MapUI _mapUI;

	// Token: 0x04001449 RID: 5193
	public MapManager.Class _currentClass = MapManager.Class.ONE;

	// Token: 0x0400144A RID: 5194
	private Color _classColor;

	// Token: 0x0400144B RID: 5195
	private UISlicedSprite _classColorRibbon;

	// Token: 0x0400144C RID: 5196
	private UISprite _classFlag;

	// Token: 0x0400144D RID: 5197
	private UILabel _labelCompletion;

	// Token: 0x0400144E RID: 5198
	private UILabel _labelCurrentClass;

	// Token: 0x0400144F RID: 5199
	private GameObject _leftArrow;

	// Token: 0x04001450 RID: 5200
	private GameObject _rightArrow;

	// Token: 0x04001451 RID: 5201
	public GameObject _infoPanel;

	// Token: 0x04001452 RID: 5202
	private TweenPosition _infoAnimation;

	// Token: 0x04001453 RID: 5203
	public GameObject _tabPanel;

	// Token: 0x04001454 RID: 5204
	private List<MyCarsTabButton> _tabButtons = new List<MyCarsTabButton>();

	// Token: 0x04001455 RID: 5205
	private TweenPosition _tabAnimation;

	// Token: 0x04001456 RID: 5206
	private bool _tabSelectOpen;

	// Token: 0x04001457 RID: 5207
	private bool _allowInput = true;

	// Token: 0x04001458 RID: 5208
	private RaceWarsManager.ChallengeInfo _rwChallengeInfo;
}
