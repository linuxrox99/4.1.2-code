using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001C3 RID: 451
public class MapManager : MonoBehaviour, IProfileListenerInterface
{
	// Token: 0x170001B3 RID: 435
	// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00042F84 File Offset: 0x00041184
	public static MapManager Instance
	{
		get
		{
			return MapManager._instance;
		}
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x00042F8C File Offset: 0x0004118C
	private void Awake()
	{
		this._mapDB = base.GetComponent<MapDBObject>();
		MapManager._instance = this;
		this._regions = base.gameObject.GetComponentsInChildren<MapRegion>(true);
		this._panLimits = new Bounds(Vector3.zero, Vector3.one);
		Profile.Instance.RegisterListener(this);
	}

	// Token: 0x06000ACD RID: 2765 RVA: 0x00042FE0 File Offset: 0x000411E0
	private void OnDestroy()
	{
		Profile.Instance.UnregisterListener(this);
	}

	// Token: 0x06000ACE RID: 2766 RVA: 0x00042FF0 File Offset: 0x000411F0
	private void Start()
	{
		if (Application.isPlaying)
		{
			foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
			{
				if (this.IsMapIDEnabled(mapInfo.mapId))
				{
					this.ShowOnMap(mapInfo.mapId);
				}
				else
				{
					this.HideOnMap(mapInfo.mapId);
				}
			}
		}
	}

	// Token: 0x06000ACF RID: 2767 RVA: 0x0004308C File Offset: 0x0004128C
	public static MapManager.Class GetRaceClassFromCarClass(CarClass.CAR_CLASS carClass)
	{
		return (MapManager.Class)(carClass + 1);
	}

	// Token: 0x06000AD0 RID: 2768 RVA: 0x00043094 File Offset: 0x00041294
	public static CarClass.CAR_CLASS GetCarClassFromRaceClass(MapManager.Class raceClass)
	{
		return (CarClass.CAR_CLASS)(raceClass - 1);
	}

	// Token: 0x06000AD1 RID: 2769 RVA: 0x0004309C File Offset: 0x0004129C
	public void Reset()
	{
		this._mapIds.Clear();
	}

	// Token: 0x06000AD2 RID: 2770 RVA: 0x000430AC File Offset: 0x000412AC
	public bool IsUnlocked(MapManager.Class raceClass)
	{
		switch (raceClass)
		{
		case MapManager.Class.ONE:
			return true;
		case MapManager.Class.TWO:
			return Profile.Instance.IsRaceWon("e_story_09");
		case MapManager.Class.THREE:
			return Profile.Instance.IsRaceWon("d_story_09");
		case MapManager.Class.FOUR:
			return Profile.Instance.IsRaceWon("c_story_09");
		case MapManager.Class.FIVE:
			return Profile.Instance.IsRaceWon("b_story_09");
		case MapManager.Class.SIX:
			return Profile.Instance.IsRaceWon("a_story_09");
		default:
			return false;
		}
	}

	// Token: 0x06000AD3 RID: 2771 RVA: 0x00043134 File Offset: 0x00041334
	public bool IsUnlocked(CarClass.CAR_CLASS carClass)
	{
		return this.IsUnlocked(MapManager.GetRaceClassFromCarClass(carClass));
	}

	// Token: 0x06000AD4 RID: 2772 RVA: 0x00043144 File Offset: 0x00041344
	public void ShowMap(bool show)
	{
		global::EB.Debug.Log("SHOWING MAP: " + show, new object[0]);
		if (show)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "Class1Unlocked", typeof(SequenceEvent_GameEvent));
			if (this.IsUnlocked(MapManager.Class.TWO))
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "Class2Unlocked", typeof(SequenceEvent_GameEvent));
			}
			if (this.IsUnlocked(MapManager.Class.THREE))
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "Class3Unlocked", typeof(SequenceEvent_GameEvent));
			}
			if (this.IsUnlocked(MapManager.Class.FOUR))
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "Class4Unlocked", typeof(SequenceEvent_GameEvent));
			}
			if (this.IsUnlocked(MapManager.Class.FIVE))
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "Class5Unlocked", typeof(SequenceEvent_GameEvent));
			}
			if (this.IsUnlocked(MapManager.Class.SIX))
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "Class6Unlocked", typeof(SequenceEvent_GameEvent));
			}
		}
		if (show)
		{
			foreach (Renderer renderer in this.MapModel.GetComponentsInChildren<Renderer>())
			{
				renderer.enabled = true;
			}
			foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
			{
				if (this.IsMapIDEnabled(mapInfo.mapId))
				{
					this.ShowOnMap(mapInfo.mapId);
				}
				else
				{
					this.HideOnMap(mapInfo.mapId);
				}
			}
		}
		else
		{
			foreach (Renderer renderer2 in this.MapModel.GetComponentsInChildren<Renderer>())
			{
				renderer2.enabled = false;
			}
			foreach (MapDBObject.MapInfo mapInfo2 in this._mapDB._mapInfoList)
			{
				this.HideOnMap(mapInfo2.mapId);
			}
		}
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x000433A0 File Offset: 0x000415A0
	public Color GetColorFromClass(MapManager.Class theClass)
	{
		Color color = Color.white;
		switch (theClass)
		{
		case MapManager.Class.ZERO:
			color = this.ComingSoon;
			break;
		case MapManager.Class.ONE:
			color = Tuning.Instance.TierColors[0];
			break;
		case MapManager.Class.TWO:
			color = Tuning.Instance.TierColors[1];
			break;
		case MapManager.Class.THREE:
			color = Tuning.Instance.TierColors[2];
			break;
		case MapManager.Class.FOUR:
			color = Tuning.Instance.TierColors[3];
			break;
		case MapManager.Class.FIVE:
			color = Tuning.Instance.TierColors[4];
			break;
		case MapManager.Class.SIX:
			color = Tuning.Instance.TierColors[5];
			break;
		case MapManager.Class.SPECIAL:
			color = this.Special;
			break;
		}
		return color;
	}

	// Token: 0x170001B4 RID: 436
	// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x0004349C File Offset: 0x0004169C
	// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x000434A4 File Offset: 0x000416A4
	public string SelectedMapId
	{
		get
		{
			return MapManager._selectedMapId;
		}
		set
		{
			MapManager._selectedMapId = value;
		}
	}

	// Token: 0x170001B5 RID: 437
	// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x000434AC File Offset: 0x000416AC
	public MapDBObject MapDB
	{
		get
		{
			return this._mapDB;
		}
	}

	// Token: 0x06000AD9 RID: 2777 RVA: 0x000434B4 File Offset: 0x000416B4
	public MapElement FindChild(string mapid)
	{
		MapDBObject.MapInfo mapInfo = this._mapDB.GetMapInfo(mapid);
		if (mapInfo == null)
		{
			return null;
		}
		return mapInfo.mapElement.GetComponent<MapElement>();
	}

	// Token: 0x06000ADA RID: 2778 RVA: 0x000434E4 File Offset: 0x000416E4
	public void ShowOnMap(string mapId)
	{
		global::EB.Debug.LogIf(MapManager._instance == null, "MapManager called from static before _this is set in Awake", new object[0]);
		if (this.IsMapIDEnabled(mapId))
		{
			MapManager._instance.BroadcastMessage("EnableMapElement", mapId);
		}
	}

	// Token: 0x06000ADB RID: 2779 RVA: 0x00043520 File Offset: 0x00041720
	public void HideOnMap(string mapId)
	{
		global::EB.Debug.LogIf(MapManager._instance == null, "MapManager called from static before _this is set in Awake", new object[0]);
		MapManager._instance.BroadcastMessage("DisableMapElement", mapId, SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x170001B6 RID: 438
	// (get) Token: 0x06000ADC RID: 2780 RVA: 0x0004355C File Offset: 0x0004175C
	public MapDBObject.MapInfo SelectedMapInfo
	{
		get
		{
			if (string.IsNullOrEmpty(MapManager._selectedMapId))
			{
				return null;
			}
			return this._mapDB.GetMapInfo(MapManager._selectedMapId);
		}
	}

	// Token: 0x06000ADD RID: 2781 RVA: 0x00043580 File Offset: 0x00041780
	public void LerpRegionColors(bool zoomingOut, float time)
	{
		foreach (MapRegion mapRegion in this._regions)
		{
			mapRegion.LerpColor(zoomingOut, time);
		}
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x000435B4 File Offset: 0x000417B4
	public bool IsMapIDComplete(string mapID)
	{
		if (RaceDB.GetRaceMode(mapID) == RaceDB.RACE_MODE.LADDER)
		{
			if (string.IsNullOrEmpty(mapID))
			{
				return false;
			}
			MapDBObject.MapInfo mapInfo = this._mapDB.GetMapInfo(mapID);
			if (mapInfo != null && mapInfo.raceIDList.Count > 0)
			{
				string text = mapInfo.raceIDList[mapInfo.raceIDList.Count - 1];
				if (Profile.Instance.IsRaceWon(text))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x0004362C File Offset: 0x0004182C
	public bool IsSeriesCompleted(RaceDB.RaceData selectedRace)
	{
		if (selectedRace == null)
		{
			return false;
		}
		if (selectedRace.raceMode == RaceDB.RACE_MODE.LADDER || selectedRace.raceMode == RaceDB.RACE_MODE.STORY)
		{
			List<string> raceIds = RaceDB.GetRaceIds(selectedRace.raceClass, selectedRace.raceMode);
			foreach (string text in raceIds)
			{
				if (selectedRace.raceMode == RaceDB.RACE_MODE.LADDER)
				{
					if (text.Contains(selectedRace.RaceType.ToString().ToLower()) && !Profile.Instance.IsRaceWon(text))
					{
						return false;
					}
					if (text.Contains("z_ladder_racewars") && !Profile.Instance.IsRaceWon(text))
					{
						return false;
					}
				}
				else if (!Profile.Instance.IsRaceWon(text))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x00043744 File Offset: 0x00041944
	public void ShowIcons()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
		{
			if (this.IsMapIDEnabled(mapInfo.mapId))
			{
				this.ShowOnMap(mapInfo.mapId);
			}
			else
			{
				this.HideOnMap(mapInfo.mapId);
			}
		}
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x000437D8 File Offset: 0x000419D8
	public void HideIcons()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
		{
			this.HideOnMap(mapInfo.mapId);
		}
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x00043848 File Offset: 0x00041A48
	public static string GetClassPrefix(MapManager.Class raceClass)
	{
		switch (raceClass)
		{
		case MapManager.Class.ONE:
			return "e";
		case MapManager.Class.TWO:
			return "d";
		case MapManager.Class.THREE:
			return "c";
		case MapManager.Class.FOUR:
			return "b";
		case MapManager.Class.FIVE:
			return "a";
		case MapManager.Class.SIX:
			return "z";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x000438A8 File Offset: 0x00041AA8
	public static string GetMapId(MapManager.Class raceClass, RaceDB.RACE_MODE raceMode, RaceDB.RACE_TYPE raceType = RaceDB.RACE_TYPE.DRAG)
	{
		switch (raceMode)
		{
		case RaceDB.RACE_MODE.LADDER:
			if (raceClass == MapManager.Class.SIX)
			{
				return "z_ladder_racewars_01";
			}
			return MapManager.GetClassPrefix(raceClass) + "_ladder";
		case RaceDB.RACE_MODE.DAILY:
			return MapManager.GetClassPrefix(raceClass) + "_daily_race_01";
		case RaceDB.RACE_MODE.CHALLENGE:
			if (raceType == RaceDB.RACE_TYPE.DRAG)
			{
				return MapManager.GetClassPrefix(raceClass) + "_challenge";
			}
			if (raceType == RaceDB.RACE_TYPE.DRIFT)
			{
				return MapManager.GetClassPrefix(raceClass) + "_challenge";
			}
			global::EB.Debug.LogError(string.Concat(new object[] { "There is no map id for raceMode: ", raceMode, " -RaceType: ", raceType }), new object[0]);
			return null;
		case RaceDB.RACE_MODE.STORY:
		{
			MapManager.Class @class = raceClass;
			if (raceClass == MapManager.Class.SIX || raceClass == MapManager.Class.SPECIAL)
			{
				@class = MapManager.Class.FIVE;
			}
			else if (raceClass == MapManager.Class.ZERO)
			{
				@class = MapManager.Class.ONE;
			}
			return MapManager.GetClassPrefix(@class) + "_story_01";
		}
		case RaceDB.RACE_MODE.BOSS_PINK_SLIP:
			return MapManager.GetClassPrefix(raceClass) + "_boss_pink_slip_01";
		case RaceDB.RACE_MODE.ONLINE:
			return MapManager.GetClassPrefix(raceClass) + "_online_01";
		case RaceDB.RACE_MODE.RACE_WARS:
			return MapManager.GetClassPrefix(raceClass) + "_racewars_01";
		case RaceDB.RACE_MODE.TEST_TRACK:
			return MapManager.GetClassPrefix(raceClass) + "_trial_" + raceClass;
		case RaceDB.RACE_MODE.UNDERGROUND:
			return MapManager.GetClassPrefix(raceClass) + "_underground";
		}
		global::EB.Debug.LogError("MapId couldn't be found for raceClass: " + raceClass.ToString(), new object[0]);
		return null;
	}

	// Token: 0x06000AE4 RID: 2788 RVA: 0x00043A30 File Offset: 0x00041C30
	public static MapManager.Class GetClass(string mapId)
	{
		if (mapId.StartsWith("z_"))
		{
			return MapManager.Class.SIX;
		}
		if (mapId.StartsWith("a_"))
		{
			return MapManager.Class.FIVE;
		}
		if (mapId.StartsWith("b_"))
		{
			return MapManager.Class.FOUR;
		}
		if (mapId.StartsWith("c_"))
		{
			return MapManager.Class.THREE;
		}
		if (mapId.StartsWith("d_"))
		{
			return MapManager.Class.TWO;
		}
		if (mapId.StartsWith("e_"))
		{
			return MapManager.Class.ONE;
		}
		if (mapId.StartsWith("s_"))
		{
			return MapManager.Class.SPECIAL;
		}
		return MapManager.Class.ZERO;
	}

	// Token: 0x06000AE5 RID: 2789 RVA: 0x00043ABC File Offset: 0x00041CBC
	public int GetRaceIndex(string raceID)
	{
		MapManager.Class @class = RaceDB.GetClass(raceID);
		RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(raceID);
		RaceDB.RACE_TYPE raceType = RaceDB.GetRaceDB(raceID).RaceType;
		string mapId = MapManager.GetMapId(@class, raceMode, raceType);
		MapDBObject.MapInfo mapInfo = this._mapDB.GetMapInfo(mapId);
		if (mapInfo == null)
		{
			return -1;
		}
		return mapInfo.raceIDList.FindIndex((string id) => id.TrimEnd(new char[] { '\r' }) == raceID);
	}

	// Token: 0x06000AE6 RID: 2790 RVA: 0x00043B44 File Offset: 0x00041D44
	public int GetMapRaceCount(string mapID)
	{
		MapDBObject.MapInfo mapInfo = this._mapDB.GetMapInfo(mapID);
		if (mapInfo == null)
		{
			return 0;
		}
		return mapInfo.raceIDList.Count;
	}

	// Token: 0x06000AE7 RID: 2791 RVA: 0x00043B74 File Offset: 0x00041D74
	public void CalculateMapBounds()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
		{
			if (this.IsMapIDEnabled(mapInfo.mapId))
			{
				Bounds bounds = new Bounds(mapInfo.coordinates, Vector3.one * Tuning.Instance.MapExtentBuffer);
				this._panLimits.Encapsulate(bounds);
			}
		}
	}

	// Token: 0x06000AE8 RID: 2792 RVA: 0x00043C18 File Offset: 0x00041E18
	public Bounds GetMapBounds()
	{
		return this._panLimits;
	}

	// Token: 0x06000AE9 RID: 2793 RVA: 0x00043C20 File Offset: 0x00041E20
	public void ToggleOnlineRaceIcons(bool enable)
	{
		foreach (GameObject gameObject in Util.GetObjects(base.gameObject, "online"))
		{
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, enable);
			}
		}
	}

	// Token: 0x06000AEA RID: 2794 RVA: 0x00043C6C File Offset: 0x00041E6C
	public void ToggleTestTrackIcons(bool enable)
	{
		foreach (GameObject gameObject in Util.GetObjects(base.gameObject, "runway"))
		{
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, enable);
			}
		}
	}

	// Token: 0x06000AEB RID: 2795 RVA: 0x00043CB8 File Offset: 0x00041EB8
	public void EnableMapID(string mapID, bool isEnabled)
	{
		this._mapIds[mapID] = isEnabled;
	}

	// Token: 0x06000AEC RID: 2796 RVA: 0x00043CCC File Offset: 0x00041ECC
	public bool IsMapIDEnabled(string mapID)
	{
		if (mapID.Contains("daily_race"))
		{
			return DailyRaceManager.Instance.ShowDailyRaceIcon(mapID) && this._mapIds.Contains(mapID) && this._mapIds.Contains(mapID);
		}
		if (mapID.Contains("_trial_"))
		{
			return TournamentManager.Instance.ShowTestTrack() && this._mapIds.Contains(mapID) && this._mapIds.Contains(mapID);
		}
		if (mapID.ToLower().Contains("online"))
		{
			return this._mapIds.Contains(mapID) && (bool)this._mapIds[mapID];
		}
		if (!mapID.ToLower().Contains("racewars"))
		{
			return this._mapIds.Contains(mapID) && (bool)this._mapIds[mapID];
		}
		if (mapID.ToLower().Contains("ladder"))
		{
			return Profile.Instance.IsRaceWon("a_story_09");
		}
		return !(RaceWarsManager.Instance == null) && RaceWarsManager.Instance.RaceWarsOn && Profile.Instance.IsRaceWon("e_story_06") && this._mapIds.Contains(mapID) && (bool)this._mapIds[mapID];
	}

	// Token: 0x04000AB7 RID: 2743
	private static MapManager _instance;

	// Token: 0x04000AB8 RID: 2744
	public GameObject MapModel;

	// Token: 0x04000AB9 RID: 2745
	public Color ComingSoon;

	// Token: 0x04000ABA RID: 2746
	public Color Neutral;

	// Token: 0x04000ABB RID: 2747
	public Color Special;

	// Token: 0x04000ABC RID: 2748
	public float LockedAlpha = 0.1f;

	// Token: 0x04000ABD RID: 2749
	public float UnlockedAlpha = 0.5f;

	// Token: 0x04000ABE RID: 2750
	private MapDBObject _mapDB;

	// Token: 0x04000ABF RID: 2751
	private bool _inputEnabled = true;

	// Token: 0x04000AC0 RID: 2752
	private static string _selectedMapId = string.Empty;

	// Token: 0x04000AC1 RID: 2753
	private MapRegion[] _regions;

	// Token: 0x04000AC2 RID: 2754
	private Bounds _panLimits;

	// Token: 0x04000AC3 RID: 2755
	private Hashtable _mapIds = new Hashtable();

	// Token: 0x020001C4 RID: 452
	public enum Class
	{
		// Token: 0x04000AC5 RID: 2757
		ZERO,
		// Token: 0x04000AC6 RID: 2758
		ONE,
		// Token: 0x04000AC7 RID: 2759
		TWO,
		// Token: 0x04000AC8 RID: 2760
		THREE,
		// Token: 0x04000AC9 RID: 2761
		FOUR,
		// Token: 0x04000ACA RID: 2762
		FIVE,
		// Token: 0x04000ACB RID: 2763
		SIX,
		// Token: 0x04000ACC RID: 2764
		SPECIAL
	}
}
