using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002BA RID: 698
public class MapIcon : MonoBehaviour
{
	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x060013E8 RID: 5096 RVA: 0x0007B56C File Offset: 0x0007976C
	// (set) Token: 0x060013E9 RID: 5097 RVA: 0x0007B574 File Offset: 0x00079774
	public bool IsSelected
	{
		get
		{
			return this._selected;
		}
		set
		{
			this._selected = value;
		}
	}

	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x060013EA RID: 5098 RVA: 0x0007B580 File Offset: 0x00079780
	public MapElement Parent
	{
		get
		{
			return this._parent;
		}
	}

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x060013EB RID: 5099 RVA: 0x0007B588 File Offset: 0x00079788
	public MapSubIcon[] SubIcons
	{
		get
		{
			return this._subIcons;
		}
	}

	// Token: 0x060013EC RID: 5100 RVA: 0x0007B590 File Offset: 0x00079790
	private void Start()
	{
		this._mainCamera = Camera.mainCamera;
		this._mm = base.transform.root.GetComponentInChildren<MapManager>();
		this._parent = base.transform.parent.GetComponent<MapElement>();
		this._pinBG = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "PinBG"));
		this._glow = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "selectedGlow"));
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TimerHolder");
		if (objectExactMatch != null)
		{
			this._timerBG = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(objectExactMatch, "TimerBG"));
		}
	}

	// Token: 0x060013ED RID: 5101 RVA: 0x0007B640 File Offset: 0x00079840
	public void Initialize()
	{
		string mapId = this._parent._mapId;
		MapDBObject.MapInfo mapInfo = MapManager.Instance.MapDB.GetMapInfo(mapId);
		this._thisRaceType = MapManager.Instance.MapDB.GetMapInfo(this._parent._mapId).raceType;
		this._radarCircles[2].transform.localScale = new Vector3(0f, 0f, 1f);
		this.SetClass();
		this._classColor = this._mm.GetColorFromClass(this._thisClass);
		this._pinBG.alpha = 0.75f;
		if (this._glow != null)
		{
			this._glow.color = this._classColor;
		}
		if (this._timerBG != null)
		{
			this._timerBG.color = this._classColor;
		}
		foreach (UISprite uisprite in this._radarCircles)
		{
			uisprite.alpha = 0.5f;
		}
		this._thisRace = MapUI.Instance.GetCurrentRace(mapInfo, null);
		if (this._thisRaceType != MapDBObject.RaceType.NonRaceExternalLink)
		{
			this._thisRaceMode = RaceDB.GetRaceMode(this._parent._mapId);
			if (this._thisRaceMode != RaceDB.RACE_MODE.ONLINE && this._thisRaceMode != RaceDB.RACE_MODE.RACE_WARS && this._thisRaceMode != RaceDB.RACE_MODE.TEST_TRACK && this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP && !this._isCollapsible)
			{
				NGUITools.SetActive(this._raceProgressLbl.gameObject, false);
			}
			this.SetTitle();
			this.SetProgress();
		}
		else
		{
			this.SetRaceProgressLabel(string.Empty);
			this.SetTitleNonRace();
			this._background.color = this._defaultColor;
			NGUITools.SetActive(this._raceProgressLbl.gameObject, false);
		}
		this._initialized = true;
		this._initialTypeColor = this._raceTypeLbl.color;
		if (this._thisRaceType == MapDBObject.RaceType.LimitedTime && this._thisRaceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP && global::EB.Time.Now < Profile.Instance.GetBossPinkSlipExpiryTime(this._thisClass))
		{
			this._timeExpired = false;
		}
		if (this._isCollapsible)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "line");
			if (objectExactMatch != null)
			{
				this._lineSprite = Util.FindComponent<UISprite>(objectExactMatch);
			}
			this._lineSprite.color = this._classColor;
			foreach (MapSubIcon mapSubIcon in this._subIcons)
			{
				mapSubIcon.SetClassColor(this._classColor);
			}
		}
		this.Select(false);
	}

	// Token: 0x060013EE RID: 5102 RVA: 0x0007B8F0 File Offset: 0x00079AF0
	public void SetClass()
	{
		string text = this._parent._mapId.Substring(0, 1);
		if (text == "z")
		{
			this._thisClass = MapManager.Class.SIX;
		}
		else if (text == "a")
		{
			this._thisClass = MapManager.Class.FIVE;
		}
		else if (text == "b")
		{
			this._thisClass = MapManager.Class.FOUR;
		}
		else if (text == "c")
		{
			this._thisClass = MapManager.Class.THREE;
		}
		else if (text == "d")
		{
			this._thisClass = MapManager.Class.TWO;
		}
		else if (text == "e")
		{
			this._thisClass = MapManager.Class.ONE;
		}
		else
		{
			this._thisClass = MapManager.Class.SPECIAL;
		}
	}

	// Token: 0x060013EF RID: 5103 RVA: 0x0007B9C0 File Offset: 0x00079BC0
	private void SetTitleNonRace()
	{
		this._raceTypeLbl.text = "ID_UI_MAP_" + this._thisRace.raceID.ToUpper() + "_ICON_TITLE";
	}

	// Token: 0x060013F0 RID: 5104 RVA: 0x0007B9F8 File Offset: 0x00079BF8
	private void SetTitle()
	{
		switch (this._thisRaceType)
		{
		case MapDBObject.RaceType.Ladder:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_LADDER_RACES";
			break;
		case MapDBObject.RaceType.Story:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_RACE_STORY";
			break;
		case MapDBObject.RaceType.Challenge:
			if (this._thisRace.RaceType == RaceDB.RACE_TYPE.DRAG)
			{
				if (this._thisRace.raceID.Contains("xp"))
				{
					this._raceTypeLbl.text = "ID_UI_MAP_TITLE_CHALLENGE_DRAG_XP";
				}
				else
				{
					this._raceTypeLbl.text = "ID_UI_MAP_TITLE_CHALLENGE_RACES";
				}
			}
			else
			{
				this._raceTypeLbl.text = "ID_UI_MAP_TITLE_CHALLENGE_RACES";
			}
			break;
		case MapDBObject.RaceType.LimitedTime:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_RACE_LIMITED_TIME";
			break;
		case MapDBObject.RaceType.DailyRace:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_RACE_DAILY";
			break;
		case MapDBObject.RaceType.Manufacturer:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_RACE_MANUFACTURER";
			break;
		case MapDBObject.RaceType.OnlineRace:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_RACE_ONLINE";
			break;
		case MapDBObject.RaceType.TestTrack:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_AIRFIELD";
			break;
		case MapDBObject.RaceType.RaceWars:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_RACEWARS";
			break;
		}
	}

	// Token: 0x060013F1 RID: 5105 RVA: 0x0007BB54 File Offset: 0x00079D54
	private void SetProgress()
	{
		this._progressBar.color = this._classColor;
		if (this._thisRaceMode == RaceDB.RACE_MODE.ONLINE)
		{
			this._progressBar.fillAmount = 1f;
			this.UpdateOnlineTimer();
		}
		else if (this._parent._mapId.Contains("challenge"))
		{
			this.SetRaceProgressLabel(string.Empty);
			this._progressBar.fillAmount = 0f;
		}
		else if (this._thisRaceMode == RaceDB.RACE_MODE.RACE_WARS)
		{
			this._progressBar.fillAmount = 1f;
			this.SetRaceProgressLabel("ID_UI_MAP_CHALLENGE");
		}
		else
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			if (this._thisRaceMode == RaceDB.RACE_MODE.TEST_TRACK)
			{
				if (TournamentManager.Instance.Latest == null || (TournamentManager.Instance.Latest != null && !TournamentManager.Instance.Latest.isTestTrackEvent))
				{
					NGUITools.SetActive(this._raceProgressLbl.gameObject, false);
				}
				else
				{
					int num4 = (int)(Profile.Instance.Recipe.CarClass + 1);
					int @class = (int)MapManager.GetClass(this._parent._mapId);
					if (num4 == @class)
					{
						num = 6f;
						num2 = (float)TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
						num3 = num2 / num;
						this._progressBar.fillAmount = num3;
					}
					else
					{
						this._progressBar.fillAmount = 0f;
					}
					this.UpdateTrialTrackTimer();
				}
			}
			else if (this._parent._mapId.Contains("daily_race"))
			{
				num3 = (float)DailyRaceManager.Instance.GetNextDailyRaceIndex() / (float)MapManager.Instance.MapDB.GetMapInfo(this._parent._mapId).raceIDList.Count;
				this._progressBar.fillAmount = num3;
			}
			else
			{
				foreach (string text in MapManager.Instance.MapDB.GetMapInfo(this._parent._mapId).raceIDList)
				{
					if (Profile.Instance.IsRaceWon(text))
					{
						num2 += 1f;
					}
					num += 1f;
				}
				num3 = num2 / num;
				this._progressBar.fillAmount = num3;
			}
			this.SetRaceProgressLabel(Localizer.Format("ID_UI_MAP_REGION_PROGRESS", new object[] { Mathf.RoundToInt(num3 * 100f) }));
		}
	}

	// Token: 0x060013F2 RID: 5106 RVA: 0x0007BE04 File Offset: 0x0007A004
	private void RefreshMap()
	{
		if (UICameraController.Instance != null)
		{
			UICameraController.Instance.RefreshMap();
		}
	}

	// Token: 0x060013F3 RID: 5107 RVA: 0x0007BE20 File Offset: 0x0007A020
	private void UpdateRaceWarsTimer()
	{
		if (!this._parent.Visible)
		{
			return;
		}
		if (RaceWarsManager.Instance.RWChallengeInfo == null)
		{
			return;
		}
		if (RaceWarsManager.Instance.RWChallengeInfo.GetChallengeTimeRemaining() <= 0)
		{
			this.SetRaceProgressLabel("ID_UI_MAP_CHALLENGE");
			return;
		}
		string text = Localizer.FormatTime(RaceWarsManager.Instance.RWChallengeInfo.GetChallengeTimeRemaining(), true);
		if (this._raceProgressLbl != null && !string.IsNullOrEmpty(text))
		{
			this.SetRaceProgressLabel(text);
		}
	}

	// Token: 0x060013F4 RID: 5108 RVA: 0x0007BEA8 File Offset: 0x0007A0A8
	private void UpdateOnlineTimer()
	{
		if (!this._parent.Visible)
		{
			return;
		}
		this.SetRaceProgressLabel(Localizer.FormatTime(0, true));
		if (OnlineRaceManager.Instance.RaceState == OnlineRaceManager.RACE_STATE.LOST)
		{
			this.SetRaceProgressLabel(Localizer.FormatTime(0, true));
		}
		else
		{
			int num = OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now;
			if (num > 0)
			{
				this.SetRaceProgressLabel(Localizer.FormatTime(num, true));
				this._raceProgressLbl.MarkAsChanged();
				if (num < 10)
				{
					this._raceProgressLbl.color = this.ONLINE_RACE_WARNING_COLOR;
					this._progressBar.color = this.ONLINE_RACE_WARNING_COLOR;
				}
				else
				{
					this._progressBar.color = this._classColor;
				}
			}
			else
			{
				this.SetRaceProgressLabel(Localizer.FormatTime(0, true));
			}
		}
	}

	// Token: 0x060013F5 RID: 5109 RVA: 0x0007BF78 File Offset: 0x0007A178
	private void UpdateTrialTrackTimer()
	{
		if (!this._parent.Visible || UICameraController.Instance.CurrentScreen != UICameraController.ScreenType.Map || UICameraController.Instance.IsRaceHit)
		{
			return;
		}
		int num = ((TournamentManager.Instance.Latest == null) ? 0 : (TournamentManager.Instance.Latest.ends - global::EB.Time.Now));
		if (num > 0)
		{
			this.SetRaceProgressLabel(Localizer.FormatTime(num, true));
			this._raceProgressLbl.MarkAsChanged();
			if (num < 10)
			{
				this._raceProgressLbl.color = this.ONLINE_RACE_WARNING_COLOR;
				this._progressBar.color = this.ONLINE_RACE_WARNING_COLOR;
			}
			else
			{
				this._raceProgressLbl.color = Color.black;
			}
		}
		else
		{
			this.SetRaceProgressLabel(Localizer.FormatTime(0, true));
			if (MapManager.Instance.SelectedMapInfo != null)
			{
				MapUI.Instance.UpdateInfoPanel(MapManager.Instance.SelectedMapInfo, null);
			}
		}
	}

	// Token: 0x060013F6 RID: 5110 RVA: 0x0007C074 File Offset: 0x0007A274
	private void Update()
	{
		if (this._initialized)
		{
			base.transform.eulerAngles = new Vector3(this._mainCamera.transform.eulerAngles.x, this._mainCamera.transform.eulerAngles.y, this._mainCamera.transform.eulerAngles.z);
			foreach (UISprite uisprite in this._radarCircles)
			{
				uisprite.transform.eulerAngles = new Vector3(90f, 0f, 0f);
			}
			if (this._selected)
			{
				this._timer += global::UnityEngine.Time.deltaTime * this._pulseTime;
				this._timer %= this._pulseTime;
				this._radarCircles[2].alpha = 1f - this._timer;
				this._radarCircles[2].transform.localScale = new Vector3(this._timer, this._timer, 1f);
			}
			else if (this._thisRaceMode != RaceDB.RACE_MODE.ONLINE && this._thisRaceMode != RaceDB.RACE_MODE.RACE_WARS && this._thisRaceMode != RaceDB.RACE_MODE.TEST_TRACK && this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP)
			{
				NGUITools.SetActive(this._raceProgressLbl.gameObject, false);
			}
			if (this._thisRaceType == MapDBObject.RaceType.LimitedTime && !this._timeExpired && this._thisRaceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
			{
				int num = Profile.Instance.GetBossPinkSlipExpiryTime(this._thisClass) - global::EB.Time.Now;
				if ((float)num > 0f)
				{
					this.SetRaceProgressLabel(Localizer.FormatTime(Profile.Instance.GetBossPinkSlipExpiryTime(this._thisClass) - global::EB.Time.Now, true));
				}
				else
				{
					this._parent.gameObject.SendMessage("DisableMapElement", this._parent._mapId);
					this._timeExpired = true;
					this.RefreshMap();
				}
			}
			if (this._thisRaceMode == RaceDB.RACE_MODE.ONLINE)
			{
				this.UpdateOnlineTimer();
			}
			else if (this._thisRaceMode == RaceDB.RACE_MODE.TEST_TRACK)
			{
				this.UpdateTrialTrackTimer();
			}
			else if (this._thisRaceMode == RaceDB.RACE_MODE.RACE_WARS && RaceWarsManager.Instance.RWChallengeInfo.challengeActive)
			{
				this.UpdateRaceWarsTimer();
			}
		}
	}

	// Token: 0x060013F7 RID: 5111 RVA: 0x0007C2D4 File Offset: 0x0007A4D4
	public IEnumerator AnimateSearchingOpponents()
	{
		this.searching = true;
		float fill = 0f;
		NGUITools.SetActive(this._raceProgressLbl.gameObject, true);
		this.SetRaceProgressLabel("ID_UI_MAP_SEARCH_RACEWARS");
		while (this.searching)
		{
			if (fill >= 1f || fill <= 0f)
			{
				this._progressBar.invert = !this._progressBar.invert;
			}
			if (!this._progressBar.invert)
			{
				fill += global::UnityEngine.Time.deltaTime;
			}
			else
			{
				fill -= global::UnityEngine.Time.deltaTime;
			}
			this._progressBar.fillAmount = fill;
			yield return null;
		}
		yield break;
	}

	// Token: 0x060013F8 RID: 5112 RVA: 0x0007C2F0 File Offset: 0x0007A4F0
	public void StopSearchingAnimation()
	{
		this.searching = false;
		this._progressBar.fillAmount = 1f;
		this.SetRaceProgressLabel(string.Empty);
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapUI mapUI = Util.FindComponent<MapUI>(screen);
			if (mapUI != null)
			{
				mapUI.SetRaceBtnLabel("ID_UI_MAP_CHALLENGE");
			}
		}
	}

	// Token: 0x060013F9 RID: 5113 RVA: 0x0007C35C File Offset: 0x0007A55C
	public void Select(bool isSelected)
	{
		this._selected = isSelected;
		Color color = ((this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP) ? this._mm.GetColorFromClass(this._thisClass) : Color.white);
		if (this._selected)
		{
			this._background.color = ((this._thisRaceMode != RaceDB.RACE_MODE.STORY) ? this._defaultColor : color);
			this._icon.color = ((this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP) ? ((this._thisRaceMode != RaceDB.RACE_MODE.STORY) ? color : Color.white) : Tuning.Instance.BossPinkSlipMapIconAlternateColor);
			this._raceTypeLbl.color = color;
			this._raceTypeLbl.alpha = 1f;
			if (this._glow != null)
			{
				this._glow.alpha = 1f;
			}
			if (this._thisRaceMode != RaceDB.RACE_MODE.ONLINE && this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP && !this._isCollapsible)
			{
				NGUITools.SetActive(this._raceProgressLbl.gameObject, true);
				this._raceProgressLbl.MarkAsChanged();
			}
			this.ToggleNewMissionMessage(false);
		}
		else
		{
			this._icon.color = ((this._thisRaceMode != RaceDB.RACE_MODE.STORY) ? color : Color.white);
			this._background.color = ((this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP) ? ((this._thisRaceMode != RaceDB.RACE_MODE.STORY) ? this._defaultColor : color) : Tuning.Instance.BossPinkSlipMapIconAlternateColor);
			this._raceTypeLbl.color = color;
			this._raceTypeLbl.alpha = ((!(this._newMissionHolder != null) || !this._newMissionHolder.activeInHierarchy) ? 0.75f : 0f);
			if (this._thisRaceMode != RaceDB.RACE_MODE.ONLINE && this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP && this._thisRaceMode != RaceDB.RACE_MODE.TEST_TRACK && this._thisRaceMode != RaceDB.RACE_MODE.RACE_WARS && !this._isCollapsible)
			{
				NGUITools.SetActive(this._raceProgressLbl.gameObject, false);
			}
			this._radarCircles[2].alpha = 0f;
			this._radarCircles[2].transform.localScale = Vector3.one;
			this._timer = 0f;
			if (this._glow != null)
			{
				this._glow.alpha = 0f;
			}
		}
		if (this._isCollapsible && (this._selected || this._subIconsOpen))
		{
			Coroutines.Run(this.DoSubIconsAnimations());
		}
	}

	// Token: 0x060013FA RID: 5114 RVA: 0x0007C600 File Offset: 0x0007A800
	private void SetRaceProgressLabel(string text)
	{
		if (this._raceTypeLbl == null)
		{
			return;
		}
		this._raceProgressLbl.text = text;
		Coroutines.Run(this.AdjustTimerBGScale());
	}

	// Token: 0x060013FB RID: 5115 RVA: 0x0007C638 File Offset: 0x0007A838
	private IEnumerator AdjustTimerBGScale()
	{
		yield return new WaitForEndOfFrame();
		if (this._timerBG == null || this._thisRaceMode != RaceDB.RACE_MODE.RACE_WARS || this._raceTypeLbl == null)
		{
			yield break;
		}
		Bounds labelBounds = NGUIMath.CalculateAbsoluteWidgetBounds(this._raceProgressLbl.transform);
		Vector3 newScale = new Vector3(128f, this._timerBG.transform.localScale.y, 1f);
		if (labelBounds.size.x > 104f)
		{
			newScale.x = labelBounds.size.x + 16f;
		}
		this._timerBG.transform.localScale = newScale;
		yield break;
	}

	// Token: 0x060013FC RID: 5116 RVA: 0x0007C654 File Offset: 0x0007A854
	public void ToggleNewMissionMessage(bool toggle)
	{
		if (this._newMissionHolder != null)
		{
			NGUITools.SetActive(this._newMissionHolder, toggle);
			this._raceProgressLbl.alpha = ((!toggle) ? 1f : 0f);
			this._raceTypeLbl.alpha = ((!toggle) ? 1f : 0f);
		}
	}

	// Token: 0x060013FD RID: 5117 RVA: 0x0007C6C0 File Offset: 0x0007A8C0
	public void CheckNewMissionConditions()
	{
		if (this.ShouldDisplayNewMissionMessage())
		{
			Coroutines.Run(this.AnimateNewMissionMessage());
		}
	}

	// Token: 0x060013FE RID: 5118 RVA: 0x0007C6DC File Offset: 0x0007A8DC
	public RaceDB.RaceData GetNextRaceData(RaceDB.RACE_TYPE raceType)
	{
		string text = string.Empty;
		List<string> raceIDList = MapManager.Instance.MapDB.GetMapInfo(this.Parent._mapId).raceIDList;
		foreach (string text2 in raceIDList)
		{
			if (text2.Contains(raceType.ToString().ToLower()) && !Profile.Instance.IsRaceWon(text2))
			{
				text = text2;
				break;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			return RaceDB.GetRaceDB(text);
		}
		return null;
	}

	// Token: 0x060013FF RID: 5119 RVA: 0x0007C7A4 File Offset: 0x0007A9A4
	public bool ShouldDisplayNewMissionMessage()
	{
		if (this._thisRace == null || MapManager.Instance.IsSeriesCompleted(this._thisRace))
		{
			return false;
		}
		if (this._thisRace.raceMode == RaceDB.RACE_MODE.STORY)
		{
			return true;
		}
		if (this._thisRaceMode == RaceDB.RACE_MODE.LADDER && this._isCollapsible)
		{
			if (this._subIcons == null || this._subIcons.Length < 1)
			{
				return false;
			}
			foreach (MapSubIcon mapSubIcon in this._subIcons)
			{
				RaceDB.RaceData nextRaceData = this.GetNextRaceData(mapSubIcon._raceType);
				if (nextRaceData != null && (nextRaceData.title.Contains("LADDER_RIVAL") || nextRaceData.title.Contains("_FINAL")))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001400 RID: 5120 RVA: 0x0007C878 File Offset: 0x0007AA78
	private IEnumerator AnimateNewMissionMessage()
	{
		yield return new WaitForSeconds(0.75f);
		this.ToggleNewMissionMessage(true);
		UILabel title = Util.GetObjectExactMatch(this._newMissionHolder, "Label").GetComponentInChildren<UILabel>();
		if (title != null)
		{
			title.text = ((this._thisRaceMode != RaceDB.RACE_MODE.STORY) ? "ID_UI_MAP_LADDER_RIVAL" : "ID_UI_MAP_NEW_UNLOCKED");
		}
		TweenScale scaleAnim = this._newMissionHolder.GetComponent<TweenScale>();
		scaleAnim.Reset();
		scaleAnim.Play(true);
		yield return null;
		yield break;
	}

	// Token: 0x06001401 RID: 5121 RVA: 0x0007C894 File Offset: 0x0007AA94
	public void ToggleSubIcons(bool toggle)
	{
		if (this._isCollapsible && this._subIcons != null)
		{
			foreach (MapSubIcon mapSubIcon in this._subIcons)
			{
				if (mapSubIcon != null)
				{
					NGUITools.SetActive(mapSubIcon.gameObject, toggle);
				}
			}
		}
	}

	// Token: 0x06001402 RID: 5122 RVA: 0x0007C8F0 File Offset: 0x0007AAF0
	public void SetSubIconEnabled(RaceDB.RACE_TYPE raceType, bool disableOthers = true)
	{
		if (this._isCollapsible && this._subIcons != null)
		{
			foreach (MapSubIcon mapSubIcon in this._subIcons)
			{
				if (mapSubIcon._raceType == raceType)
				{
					mapSubIcon.OnSubIconClicked(mapSubIcon.gameObject, true);
				}
				else if (disableOthers)
				{
					mapSubIcon.ToggleEnabled = false;
				}
				else
				{
					mapSubIcon.ToggleColors(false);
				}
			}
		}
	}

	// Token: 0x06001403 RID: 5123 RVA: 0x0007C96C File Offset: 0x0007AB6C
	private MapSubIcon SetSelectedSubIcon(MapSubIcon[] subIcons)
	{
		MapSubIcon mapSubIcon = null;
		GameObject screen = ScreenManager.Instance.GetScreen("MapUI");
		if (screen != null)
		{
			MapUI component = screen.GetComponent<MapUI>();
			int num = 0;
			foreach (MapSubIcon mapSubIcon2 in subIcons)
			{
				RaceDB.RaceData currentRace = component.GetCurrentRace(mapSubIcon2._raceInfo, mapSubIcon2);
				string justFinishedRaceId = Profile.Instance.JustFinishedRaceId;
				RaceDB.RaceData raceDB = RaceDB.GetRaceDB(justFinishedRaceId);
				if (mapSubIcon2.IsUnlocked())
				{
					if (currentRace.title.Contains("LADDER_RIVAL"))
					{
						mapSubIcon = mapSubIcon2;
						break;
					}
					if (raceDB != null && raceDB.RaceType == mapSubIcon2._raceType)
					{
						mapSubIcon = mapSubIcon2;
						break;
					}
					int difficulty = component.GetDifficulty(currentRace, true);
					if (difficulty > num)
					{
						mapSubIcon = mapSubIcon2;
						num = difficulty;
					}
				}
			}
		}
		return mapSubIcon;
	}

	// Token: 0x06001404 RID: 5124 RVA: 0x0007CA54 File Offset: 0x0007AC54
	private IEnumerator DoSubIconsAnimations()
	{
		this._animatingSubIcons = true;
		this._subIconsOpen = !this._subIconsOpen;
		this.ToggleSubIcons(true);
		this.ToggleNewMissionMessage(false);
		foreach (MapIcon mi in MapManager.Instance.GetComponentsInChildren<MapIcon>())
		{
			if (!(mi == this))
			{
				mi.GetComponent<UIPanel>().alpha = ((!this._subIconsOpen) ? 1f : 0.5f);
				mi.GetComponent<SphereCollider>().enabled = !this._subIconsOpen;
				mi.ToggleNewMissionMessage(mi.ShouldDisplayNewMissionMessage() && !this._subIconsOpen);
			}
		}
		TweenPosition titleAnim = Util.FindComponent<TweenPosition>(this._raceTypeLbl.gameObject);
		titleAnim.Play(this._subIconsOpen);
		TweenPosition progressAnim = Util.FindComponent<TweenPosition>(this._raceProgressLbl.gameObject);
		progressAnim.Play(this._subIconsOpen);
		TweenScale lineScaleAnim = Util.FindComponent<TweenScale>(this._lineSprite.gameObject);
		lineScaleAnim.Play(this._subIconsOpen);
		foreach (MapSubIcon subIcon in this._subIcons)
		{
			subIcon.DoAnimations(this._subIconsOpen);
		}
		if (TutorialManager.Instance.IsTutorialCompleted() && this._subIconsOpen)
		{
			MapSubIcon selected = this.SetSelectedSubIcon(this._subIcons);
			if (selected != null)
			{
				selected.OnSubIconClicked(selected.gameObject, true);
			}
		}
		yield return new WaitForSeconds(lineScaleAnim.duration);
		this.ToggleSubIcons(this._subIconsOpen);
		this._animatingSubIcons = false;
		yield break;
	}

	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x06001405 RID: 5125 RVA: 0x0007CA70 File Offset: 0x0007AC70
	public bool Initialized
	{
		get
		{
			return this._initialized;
		}
	}

	// Token: 0x04001414 RID: 5140
	private const int ONLINE_RACE_WARNING_TIME = 10;

	// Token: 0x04001415 RID: 5141
	private readonly Color ONLINE_RACE_WARNING_COLOR = Color.red;

	// Token: 0x04001416 RID: 5142
	public UISprite _background;

	// Token: 0x04001417 RID: 5143
	public UISprite _icon;

	// Token: 0x04001418 RID: 5144
	public UISprite[] _radarCircles;

	// Token: 0x04001419 RID: 5145
	public MapManager.Class _thisClass;

	// Token: 0x0400141A RID: 5146
	public RaceDB.RACE_MODE _thisRaceMode;

	// Token: 0x0400141B RID: 5147
	public UILabel _raceTypeLbl;

	// Token: 0x0400141C RID: 5148
	public UILabel _raceProgressLbl;

	// Token: 0x0400141D RID: 5149
	public UISprite _underline;

	// Token: 0x0400141E RID: 5150
	public UIFilledSprite _progressBar;

	// Token: 0x0400141F RID: 5151
	private UISprite _pinBG;

	// Token: 0x04001420 RID: 5152
	private UISprite _glow;

	// Token: 0x04001421 RID: 5153
	private UISlicedSprite _timerBG;

	// Token: 0x04001422 RID: 5154
	public GameObject _newMissionHolder;

	// Token: 0x04001423 RID: 5155
	private float _pulseTime = 1f;

	// Token: 0x04001424 RID: 5156
	private float _timer;

	// Token: 0x04001425 RID: 5157
	private bool _timeExpired = true;

	// Token: 0x04001426 RID: 5158
	private MapDBObject.RaceType _thisRaceType;

	// Token: 0x04001427 RID: 5159
	private Camera _mainCamera;

	// Token: 0x04001428 RID: 5160
	private bool _selected;

	// Token: 0x04001429 RID: 5161
	private MapManager _mm;

	// Token: 0x0400142A RID: 5162
	private MapElement _parent;

	// Token: 0x0400142B RID: 5163
	private RaceDB.RaceData _thisRace;

	// Token: 0x0400142C RID: 5164
	private bool _initialized;

	// Token: 0x0400142D RID: 5165
	private Color _initialTypeColor;

	// Token: 0x0400142E RID: 5166
	public Color _classColor;

	// Token: 0x0400142F RID: 5167
	private Color _defaultColor = new Color(0.1f, 0.1f, 0.1f);

	// Token: 0x04001430 RID: 5168
	public bool _isCollapsible;

	// Token: 0x04001431 RID: 5169
	public MapSubIcon[] _subIcons;

	// Token: 0x04001432 RID: 5170
	private bool _animatingSubIcons;

	// Token: 0x04001433 RID: 5171
	private bool _subIconsOpen;

	// Token: 0x04001434 RID: 5172
	private UISprite _lineSprite;

	// Token: 0x04001435 RID: 5173
	private bool searching;
}
