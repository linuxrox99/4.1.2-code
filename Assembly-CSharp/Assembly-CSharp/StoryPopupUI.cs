using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200030D RID: 781
public class StoryPopupUI : MonoBehaviour
{
	// Token: 0x060017D5 RID: 6101 RVA: 0x000A2A30 File Offset: 0x000A0C30
	private void Awake()
	{
		this._popupList = new List<StoryPopupItem>();
		this._activePopups = new List<StoryPopupItem>();
	}

	// Token: 0x060017D6 RID: 6102 RVA: 0x000A2A48 File Offset: 0x000A0C48
	private void Start()
	{
		global::EB.Debug.Log("Parsing car strings", new object[0]);
		AudioControl.Pause(true);
		this.ParseCarStrings();
		this.InitGrid();
	}

	// Token: 0x060017D7 RID: 6103 RVA: 0x000A2A78 File Offset: 0x000A0C78
	private void ParseCarStrings()
	{
		foreach (string text in this.delimitedCarStrings)
		{
			string[] array2 = text.Split(new char[] { ';' });
			if (array2.Length == 2)
			{
				StoryPopupUI.CharacterCar characterCar = new StoryPopupUI.CharacterCar();
				characterCar.characterName = array2[0];
				characterCar.carAssetName = array2[1];
				this._carAssets.Add(characterCar);
			}
		}
	}

	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x060017D8 RID: 6104 RVA: 0x000A2AE8 File Offset: 0x000A0CE8
	public List<StoryPopupItem> ActivePopups
	{
		get
		{
			return this._activePopups;
		}
	}

	// Token: 0x060017D9 RID: 6105 RVA: 0x000A2AF0 File Offset: 0x000A0CF0
	private void InitGrid()
	{
		this.SetupStoryPopupInfo();
		if (this._storyPopupInfoList.Count == 0)
		{
			this.CloseStoryPopup();
			return;
		}
		this.CreateStoryPopupItems();
		this.DisplayNextItem();
	}

	// Token: 0x060017DA RID: 6106 RVA: 0x000A2B28 File Offset: 0x000A0D28
	private void CreateStoryPopupItems()
	{
		bool flag = false;
		string text = string.Empty;
		for (int i = 0; i < this._storyPopupInfoList.Count; i++)
		{
			if (this._storyPopupInfoList[i]._size.ToLower().Equals("large"))
			{
				GameObject gameObject = NGUITools.AddChild(base.gameObject, this._storyPopupBigItem);
				StoryPopupItem component = gameObject.GetComponent<StoryPopupItem>();
				component.Init(this._storyPopupInfoList[i]);
				this._popupList.Add(component);
				component.ToggleVisible(false);
			}
			else
			{
				GameObject gameObject2 = NGUITools.AddChild(base.gameObject, this._storyPopupSmallItem);
				StoryPopupItem component2 = gameObject2.GetComponent<StoryPopupItem>();
				component2.Init(this._storyPopupInfoList[i]);
				this._popupList.Add(component2);
				if (component2.ScreenInfo._spriteName != text)
				{
					flag = !flag;
				}
				text = component2.ScreenInfo._spriteName;
				if (flag)
				{
					component2.SetAnchorType(StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT, -1.14f);
				}
				else
				{
					component2.SetAnchorType(StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.RIGHT, -1.14f);
				}
				component2.ToggleVisible(false);
			}
		}
		global::EB.Debug.LogWarning("Init story popup items! popup list size = " + this._popupList.Count, new object[0]);
		foreach (StoryPopupItem storyPopupItem in this._popupList)
		{
			global::EB.Debug.LogWarning(storyPopupItem.ScreenInfo._text, new object[0]);
		}
	}

	// Token: 0x060017DB RID: 6107 RVA: 0x000A2CF8 File Offset: 0x000A0EF8
	private void Update()
	{
		if (FastGamepad.ActivateButtonPressed())
		{
			base.StartCoroutine("DoDisplayNextItem");
		}
	}

	// Token: 0x060017DC RID: 6108 RVA: 0x000A2D10 File Offset: 0x000A0F10
	private void OnClick()
	{
		base.StartCoroutine("DoDisplayNextItem");
	}

	// Token: 0x060017DD RID: 6109 RVA: 0x000A2D20 File Offset: 0x000A0F20
	private void DoOnClick()
	{
		base.StopCoroutine("WaitForTypeWriter");
		base.StopCoroutine("WaitToGoNext");
		if (this._popupList.Count >= this._currentItemIndex && this._popupList.Count != 0)
		{
			if (this._popupList[this._currentItemIndex - 1]._isAnimating)
			{
				return;
			}
			GameObject gameObject = this._popupList[this._currentItemIndex - 1].gameObject;
			TypewriterEffect[] componentsInChildren = gameObject.GetComponentsInChildren<TypewriterEffect>();
			if (componentsInChildren != null && componentsInChildren.Length > 0)
			{
				foreach (TypewriterEffect typewriterEffect in componentsInChildren)
				{
					if (typewriterEffect != null)
					{
						typewriterEffect.Complete();
					}
				}
				return;
			}
		}
		this.DisplayNextItem();
	}

	// Token: 0x060017DE RID: 6110 RVA: 0x000A2DF0 File Offset: 0x000A0FF0
	private IEnumerator DoDisplayNextItem()
	{
		this.DoOnClick();
		yield break;
	}

	// Token: 0x060017DF RID: 6111 RVA: 0x000A2E0C File Offset: 0x000A100C
	private IEnumerator WaitForTypeWriter()
	{
		yield return new WaitForSeconds(1f);
		this._waitingForTypeWriter = true;
		GameObject item = this._popupList[this._currentItemIndex - 1].gameObject;
		TypewriterEffect[] typewriters = null;
		while (this._waitingForTypeWriter)
		{
			if (item != null)
			{
				typewriters = item.GetComponentsInChildren<TypewriterEffect>();
				if (typewriters.Length > 0)
				{
					yield return new WaitForEndOfFrame();
				}
				else
				{
					this._waitingForTypeWriter = false;
					base.StartCoroutine("WaitToGoNext");
				}
			}
		}
		yield break;
	}

	// Token: 0x060017E0 RID: 6112 RVA: 0x000A2E28 File Offset: 0x000A1028
	private IEnumerator WaitToGoNext()
	{
		yield return new WaitForSeconds(Tuning.Instance.TimeToDisplayStoryPopups);
		this.DisplayNextItem();
		yield break;
	}

	// Token: 0x060017E1 RID: 6113 RVA: 0x000A2E44 File Offset: 0x000A1044
	private void DisplayNextItem()
	{
		global::EB.Debug.LogWarning("DisplayNextItem: smallPopupsAreHidden? " + this._smallPopupsAreHidden, new object[0]);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "fader");
		if (this._currentItemIndex == this._popupList.Count && this._popupList.Count != 0)
		{
			for (int i = 0; i < this._popupList.Count; i++)
			{
				if (this._popupList[i] != null)
				{
					StoryPopupItem component = this._popupList[i].GetComponent<StoryPopupItem>();
					component.ToggleVisible(false);
				}
			}
			this.CloseStoryPopup();
			return;
		}
		if (this._popupList.Count == 0)
		{
			global::EB.Debug.LogWarning("Trying to display next story popup item, but popup count is 0?!?", new object[0]);
			return;
		}
		if (this._currentItemIndex > 0 && this._popupList[this._currentItemIndex - 1] != null && this._popupList[this._currentItemIndex - 1].GetComponent<StoryPopupItem>().ScreenInfo._size.ToLower().Equals("large"))
		{
			this._popupList[this._currentItemIndex - 1].AnimateOutBig();
		}
		float num = 0f;
		if (!this._storyPopupInfoList[this._currentItemIndex]._size.ToLower().Equals("large"))
		{
			if (this._popupList[this._currentItemIndex] != null)
			{
				this._popupList[this._currentItemIndex].ToggleVisible(true, num);
			}
			if (this._smallPopupsAreHidden)
			{
				num = 0.5f;
				foreach (StoryPopupItem storyPopupItem in this._activePopups)
				{
					if (storyPopupItem != null && storyPopupItem.gameObject.name.Contains("BigItem"))
					{
						global::EB.Debug.Log("Hiding big item", new object[0]);
						AnimatePosition.Do(storyPopupItem.gameObject, EZAnimation.ANIM_MODE.By, new Vector3(0f, -1500f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.25f, 0f, null, null);
					}
				}
			}
			this.MoveToPosition(num);
			float num2 = -1.15f;
			if (this._popupList[this._currentItemIndex] != null)
			{
				this._popupList[this._currentItemIndex].SetYOffset(num2);
				this._popupList[this._currentItemIndex].CurrentPosition = this._popupList[this._currentItemIndex].transform.localPosition;
			}
			this._smallItemIndex++;
			this._smallPopupsAreHidden = false;
		}
		else
		{
			global::EB.Debug.LogWarning("new popup is large, hiding small ones. Delay = " + num, new object[0]);
			this._smallPopupsAreHidden = true;
			foreach (StoryPopupItem storyPopupItem2 in this._activePopups)
			{
				if (storyPopupItem2 != null)
				{
					AnimatePosition.Do(storyPopupItem2.gameObject, EZAnimation.ANIM_MODE.By, new Vector3(0f, 1500f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, num, null, null);
					storyPopupItem2.AfterBigItem = true;
				}
			}
			if (this._popupList[this._currentItemIndex] != null)
			{
				this._popupList[this._currentItemIndex].ToggleVisible(true, num);
			}
		}
		this._currentItemIndex++;
		base.StartCoroutine("WaitForTypeWriter");
	}

	// Token: 0x060017E2 RID: 6114 RVA: 0x000A327C File Offset: 0x000A147C
	private void MoveToPosition(float delay)
	{
		foreach (StoryPopupItem storyPopupItem in this._activePopups)
		{
			if (storyPopupItem != null)
			{
				if (storyPopupItem.GetComponent<UIAnchor>() != null)
				{
					storyPopupItem.GetComponent<UIAnchor>().enabled = false;
				}
				if (storyPopupItem.CurrentAnchorType == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT && !storyPopupItem.HasMovedToPosition && !storyPopupItem.AfterBigItem)
				{
					storyPopupItem.transform.localPosition = new Vector3(0f, storyPopupItem.transform.localPosition.y, storyPopupItem.transform.localPosition.z);
					AnimatePosition.Do(storyPopupItem.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, 0f, -1f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
				}
				else if (!storyPopupItem.HasMovedToPosition)
				{
					storyPopupItem.transform.localPosition = new Vector3(0f, storyPopupItem.transform.localPosition.y, storyPopupItem.transform.localPosition.z);
					AnimatePosition.Do(storyPopupItem.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, 0f, -1f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
				}
				else
				{
					AnimatePosition.Do(storyPopupItem.gameObject, EZAnimation.ANIM_MODE.By, new Vector3(0f, 268.8f, 10f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
				}
				storyPopupItem.HasMovedToPosition = true;
			}
		}
	}

	// Token: 0x060017E3 RID: 6115 RVA: 0x000A3458 File Offset: 0x000A1658
	private void CloseStoryPopup()
	{
		base.StopAllCoroutines();
		if (RaceManager.Instance.RaceStarted)
		{
			global::EB.Sequence.Runtime.Event.Activate(null, "OnEndRacePopupDisplayed", typeof(SequenceEvent_GameEvent));
		}
		else
		{
			global::EB.Sequence.Runtime.Event.Activate(null, "OnStartRacePopupDisplayed", typeof(SequenceEvent_GameEvent));
			ScreenManager.Instance.ClosePopup("StoryPopupUI");
		}
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x000A34B8 File Offset: 0x000A16B8
	private void SetupStoryPopupInfo()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		string[] array = ((!RaceManager.Instance.RaceStarted) ? raceDB.popupStartRace.Split(new char[] { '&' }) : raceDB.popupEndRace.Split(new char[] { '&' }));
		for (int i = 0; i < array.Length; i++)
		{
			global::EB.Debug.Log("ITEM: " + array[i], new object[0]);
			string[] array2 = array[i].Split(new char[] { '|' });
			if (array2.Length >= 4)
			{
				RaceDB.STORY_POPUP_TYPES story_POPUP_TYPES = (RaceDB.STORY_POPUP_TYPES)((int)Enum.Parse(typeof(RaceDB.STORY_POPUP_TYPES), array2[0]));
				if (this.ShouldShowPopup(story_POPUP_TYPES))
				{
					string text = string.Empty;
					string text2 = string.Empty;
					string text3 = string.Empty;
					string text4 = string.Empty;
					if (story_POPUP_TYPES == RaceDB.STORY_POPUP_TYPES.LSG)
					{
						text = "Small";
						text2 = "Tej";
						text3 = "ID_UI_RESULTS_UPGRADE_REMINDER";
					}
					else
					{
						text = array2[1];
						text2 = array2[2];
						text3 = array2[3];
					}
					if (text.ToLower().Equals("large") && !string.IsNullOrEmpty(text2))
					{
						foreach (StoryPopupUI.CharacterCar characterCar in this._carAssets)
						{
							if (characterCar.characterName.ToLower().Equals(text2.ToLower()))
							{
								text4 = characterCar.carAssetName;
								break;
							}
						}
					}
					StoryPopupItem.StoryPopupInfo storyPopupInfo = default(StoryPopupItem.StoryPopupInfo);
					string text5 = string.Empty;
					CarDB.CarMetaData storyCar = Profile.Instance.GetStoryCar(raceDB.raceID);
					if (storyCar != null)
					{
						text5 = storyCar.friendlyName;
					}
					storyPopupInfo._text = Localizer.Format(text3, new object[]
					{
						Hub.Instance.LoginManager.LocalUser.Name,
						text5
					});
					storyPopupInfo._spriteName = "story_actorpopup_" + text.ToLower() + "_" + text2;
					storyPopupInfo._size = text;
					storyPopupInfo._name = text2;
					storyPopupInfo._thumbnailName = text4;
					storyPopupInfo._callBackGameObj = base.gameObject;
					global::EB.Debug.Log(string.Concat(new string[] { "popupInfo: ", storyPopupInfo._text, ", StoryPopup", text, text2, ", ", storyPopupInfo._spriteName }), new object[0]);
					this._storyPopupInfoList.Add(storyPopupInfo);
				}
			}
		}
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x000A3780 File Offset: 0x000A1980
	private bool ShouldShowPopup(RaceDB.STORY_POPUP_TYPES popupType)
	{
		if (!RaceManager.Instance.RaceStarted)
		{
			if (popupType == RaceDB.STORY_POPUP_TYPES.SA)
			{
				return true;
			}
			if (popupType != RaceDB.STORY_POPUP_TYPES.SUF)
			{
				global::EB.Debug.LogError("You are using a tag that should not be used for pre-race popups. Tag used: " + popupType, new object[0]);
				return false;
			}
			return Profile.Instance.TotalWon(Profile.Instance.CurrentRaceId) <= 1;
		}
		else
		{
			switch (popupType)
			{
			case RaceDB.STORY_POPUP_TYPES.WSA:
				global::EB.Debug.Log("IN WSA - CHECKING IF PLAYER HAS WON: " + RaceManager.Instance.HasPlayerWon(), new object[0]);
				return RaceManager.Instance.HasPlayerWon();
			case RaceDB.STORY_POPUP_TYPES.WSO:
				return Profile.Instance.TotalWon(Profile.Instance.CurrentRaceId) == 1 && RaceManager.Instance.HasPlayerWon();
			case RaceDB.STORY_POPUP_TYPES.LSA:
				return !RaceManager.Instance.HasPlayerWon();
			case RaceDB.STORY_POPUP_TYPES.LSO:
				return Profile.Instance.TotalLost(Profile.Instance.CurrentRaceId) == 1 && !RaceManager.Instance.HasPlayerWon();
			case RaceDB.STORY_POPUP_TYPES.LSG:
				return Profile.Instance.TotalLost(Profile.Instance.CurrentRaceId) > 1 && !RaceManager.Instance.HasPlayerWon();
			default:
				global::EB.Debug.LogError("You are using a tag that should not be used for post-race popups. Tag used: " + popupType, new object[0]);
				return false;
			}
		}
	}

	// Token: 0x060017E6 RID: 6118 RVA: 0x000A3918 File Offset: 0x000A1B18
	private void OnBackClicked()
	{
		base.StopAllCoroutines();
		ScreenManager.Instance.CloseScreen();
		UICameraController.Instance.SendMessage("BackSelected");
	}

	// Token: 0x060017E7 RID: 6119 RVA: 0x000A3944 File Offset: 0x000A1B44
	private void OnDestroy()
	{
		AudioControl.Pause(false);
	}

	// Token: 0x04001842 RID: 6210
	public GameObject _storyPopupBigItem;

	// Token: 0x04001843 RID: 6211
	public GameObject _storyPopupSmallItem;

	// Token: 0x04001844 RID: 6212
	public List<StoryPopupUI.CharacterCar> _carAssets = new List<StoryPopupUI.CharacterCar>();

	// Token: 0x04001845 RID: 6213
	public string[] delimitedCarStrings;

	// Token: 0x04001846 RID: 6214
	private List<StoryPopupItem.StoryPopupInfo> _storyPopupInfoList = new List<StoryPopupItem.StoryPopupInfo>();

	// Token: 0x04001847 RID: 6215
	private List<StoryPopupItem> _popupList;

	// Token: 0x04001848 RID: 6216
	private int _currentItemIndex;

	// Token: 0x04001849 RID: 6217
	private int _smallItemIndex;

	// Token: 0x0400184A RID: 6218
	private List<StoryPopupItem> _activePopups;

	// Token: 0x0400184B RID: 6219
	private bool _smallPopupsAreHidden;

	// Token: 0x0400184C RID: 6220
	private float timer;

	// Token: 0x0400184D RID: 6221
	private bool _waitingForTypeWriter;

	// Token: 0x0200030E RID: 782
	public class CharacterCar
	{
		// Token: 0x0400184E RID: 6222
		public string characterName;

		// Token: 0x0400184F RID: 6223
		public string carAssetName;
	}
}
