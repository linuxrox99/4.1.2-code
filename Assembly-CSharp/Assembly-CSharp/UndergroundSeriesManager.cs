using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200018C RID: 396
public class UndergroundSeriesManager : MonoBehaviour
{
	// Token: 0x1700012C RID: 300
	// (get) Token: 0x06000852 RID: 2130 RVA: 0x000308FC File Offset: 0x0002EAFC
	// (set) Token: 0x06000853 RID: 2131 RVA: 0x00030904 File Offset: 0x0002EB04
	public static UndergroundSeriesManager Instance { get; private set; }

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x06000854 RID: 2132 RVA: 0x0003090C File Offset: 0x0002EB0C
	public CarDB.Recipe DraftedRecipe
	{
		get
		{
			return this._recipe;
		}
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x06000855 RID: 2133 RVA: 0x00030914 File Offset: 0x0002EB14
	public int NumberOfUpgrades
	{
		get
		{
			return this._numUpgrades;
		}
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x06000856 RID: 2134 RVA: 0x0003091C File Offset: 0x0002EB1C
	public UserSettings.DIFFICULTY LaunchDifficulty
	{
		get
		{
			return this._launchDiff;
		}
	}

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x06000857 RID: 2135 RVA: 0x00030924 File Offset: 0x0002EB24
	public UserSettings.DIFFICULTY DragDifficulty
	{
		get
		{
			return this._dragDiff;
		}
	}

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x06000858 RID: 2136 RVA: 0x0003092C File Offset: 0x0002EB2C
	public UserSettings.DIFFICULTY DriftDifficulty
	{
		get
		{
			return this._driftDiff;
		}
	}

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x06000859 RID: 2137 RVA: 0x00030934 File Offset: 0x0002EB34
	// (set) Token: 0x0600085A RID: 2138 RVA: 0x0003093C File Offset: 0x0002EB3C
	public bool Show { get; set; }

	// Token: 0x0600085B RID: 2139 RVA: 0x00030948 File Offset: 0x0002EB48
	public void Awake()
	{
		UndergroundSeriesManager.Instance = this;
		this._carClass = -1;
		this._upgradeChoices = new List<CarDB.ENGINE_UPGRADE_CATEGORY>();
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x00030964 File Offset: 0x0002EB64
	private void Start()
	{
	}

	// Token: 0x0600085D RID: 2141 RVA: 0x00030968 File Offset: 0x0002EB68
	private void Update()
	{
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x0003096C File Offset: 0x0002EB6C
	private List<CarDB.CarMetaData> GetCarsToChoose(int numCars, CarClass.CAR_CLASS carClass)
	{
		List<CarDB.CarMetaData> list = new List<CarDB.CarMetaData>(CarDB.GetCarDataForClass(carClass));
		while (list.Count > numCars && list.Count > 1)
		{
			int num = global::UnityEngine.Random.Range(0, list.Count);
			list.RemoveAt(num);
		}
		return list;
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x000309B8 File Offset: 0x0002EBB8
	private void SelectCar(CarDB.CarMetaData md)
	{
		if (md != null)
		{
			this._recipe = CarDB.GetRecipe(md);
		}
		else
		{
			global::EB.Debug.LogError("metadata is null", new object[0]);
		}
	}

	// Token: 0x06000860 RID: 2144 RVA: 0x000309E4 File Offset: 0x0002EBE4
	private List<CarDB.ENGINE_UPGRADE_CATEGORY> GetPartUpgradeChoicesFullRandom(int numChoices)
	{
		if (this.DraftedRecipe != null)
		{
			List<CarDB.ENGINE_UPGRADE_CATEGORY> list = new List<CarDB.ENGINE_UPGRADE_CATEGORY>();
			foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
			{
				CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
				list.Add(engine_UPGRADE_CATEGORY);
			}
			foreach (object obj2 in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
			{
				CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY2 = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj2);
				if (this._recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY2] >= CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL)
				{
					list.Remove(engine_UPGRADE_CATEGORY2);
				}
			}
			while (list.Count > numChoices && list.Count > 1)
			{
				int num = global::UnityEngine.Random.Range(0, list.Count);
				list.RemoveAt(num);
			}
			return list;
		}
		global::EB.Debug.LogError("No recipe yet!", new object[0]);
		return null;
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x00030B3C File Offset: 0x0002ED3C
	private List<CarDB.ENGINE_UPGRADE_CATEGORY> GetPartUpgradeChoicesGroupsOfThree()
	{
		int num = this.groupIndex;
		while (this._groupCount[this.groupIndex] >= this._groupCountMax[this.groupIndex])
		{
			this.groupIndex++;
			if (this.groupIndex == 3)
			{
				this.groupIndex = 0;
			}
			if (this.groupIndex == num)
			{
				return new List<CarDB.ENGINE_UPGRADE_CATEGORY>();
			}
		}
		List<CarDB.ENGINE_UPGRADE_CATEGORY> list = new List<CarDB.ENGINE_UPGRADE_CATEGORY>();
		switch (this.groupIndex)
		{
		case 0:
			list.AddRange(this.group1);
			break;
		case 1:
			list.AddRange(this.group2);
			break;
		case 2:
			list.AddRange(this.group3);
			break;
		}
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			if (this._recipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] >= CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL)
			{
				list.Remove(engine_UPGRADE_CATEGORY);
			}
		}
		this._groupCount[this.groupIndex]++;
		this.groupIndex++;
		if (this.groupIndex == 3)
		{
			this.groupIndex = 0;
		}
		return list;
	}

	// Token: 0x06000862 RID: 2146 RVA: 0x00030CC4 File Offset: 0x0002EEC4
	private void ApplyUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY cat)
	{
		if (this.DraftedRecipe != null)
		{
			if (this.DraftedRecipe._engineUpgradeList[(int)cat] <= CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL)
			{
				this.DraftedRecipe._engineUpgradeList[(int)cat]++;
				this._numUpgrades++;
			}
			else
			{
				global::EB.Debug.LogError("trying to upgrade a part that's already fully upgraded, this shouldn't be possible", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogError("no recipe yet", new object[0]);
		}
	}

	// Token: 0x06000863 RID: 2147 RVA: 0x00030D44 File Offset: 0x0002EF44
	public void OnGUI()
	{
		this._buttonSize = 35f;
		if (Misc.IsRetina())
		{
			this._buttonSize = 70f;
		}
		this._yOffset = 20f;
		if (Application.isEditor)
		{
			this._yOffset = 75f;
		}
		else if (Misc.IsRetina())
		{
			this._yOffset = 40f;
		}
		if (this.Show)
		{
			GUI.Window(9999, new Rect((float)Screen.width * 0.25f, this._yOffset, (float)Screen.width * 0.5f, (float)Screen.height * 0.8f), new GUI.WindowFunction(this.Window), "Console");
		}
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x00030E04 File Offset: 0x0002F004
	private void ToggleBlockingUI(bool show)
	{
		if (ScreenManager.Instance == null)
		{
			return;
		}
		GameObject gameObject = ScreenManager.Instance.FindScreen("BlockingUI", true);
		if (show)
		{
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.z = -300f;
			gameObject.transform.localPosition = localPosition;
		}
		NGUITools.SetActive(gameObject, this.Show);
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x00030E6C File Offset: 0x0002F06C
	private int IntField(int value, params GUILayoutOption[] options)
	{
		string text = GUILayout.TextField(value.ToString(), options);
		int num;
		if (int.TryParse(text, out num))
		{
			return num;
		}
		return value;
	}

	// Token: 0x06000866 RID: 2150 RVA: 0x00030E98 File Offset: 0x0002F098
	private void Draw_UpgradePickSelect()
	{
		GUILayout.Label("Choose part upgrade method:", new GUILayoutOption[0]);
		if (GUILayout.Button("Full Random", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this._carUpgradeMethod = UndergroundSeriesManager.UpgradePickMethods.FullRandom;
			this._state = UndergroundSeriesManager.State.CONFIGURE_PICK;
		}
		if (GUILayout.Button("Groups of 3", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this._carUpgradeMethod = UndergroundSeriesManager.UpgradePickMethods.GroupsOfThree;
			this._state = UndergroundSeriesManager.State.CONFIGURE_PICK;
		}
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x00030F18 File Offset: 0x0002F118
	private void Draw_ConfigurePick()
	{
		GUILayout.Label("Configure pick options:", new GUILayoutOption[0]);
		UndergroundSeriesManager.UpgradePickMethods carUpgradeMethod = this._carUpgradeMethod;
		if (carUpgradeMethod != UndergroundSeriesManager.UpgradePickMethods.FullRandom)
		{
			if (carUpgradeMethod == UndergroundSeriesManager.UpgradePickMethods.GroupsOfThree)
			{
				GUILayout.Label("Number of times to choose from group 1", new GUILayoutOption[0]);
				this._groupCountMax[0] = this.IntField(this._groupCountMax[0], new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
				GUILayout.Label("Number of times to choose from group 2", new GUILayoutOption[0]);
				this._groupCountMax[1] = this.IntField(this._groupCountMax[1], new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
				GUILayout.Label("Number of times to choose from group 3", new GUILayoutOption[0]);
				this._groupCountMax[2] = this.IntField(this._groupCountMax[2], new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
			}
		}
		else
		{
			GUILayout.Label("Number of Choices to Display", new GUILayoutOption[0]);
			this._numChoicesDisplayed = this.IntField(this._numChoicesDisplayed, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
			GUILayout.Label("Number of times to pick", new GUILayoutOption[0]);
			this._numPicks = this.IntField(this._numPicks, new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) });
		}
		if (GUILayout.Button("Continue", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this._state = UndergroundSeriesManager.State.CLASS_SELECT;
		}
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x000310A4 File Offset: 0x0002F2A4
	private void Draw_ClassSelect()
	{
		GUILayout.Label("Choose a Class", new GUILayoutOption[0]);
		foreach (object obj in Enum.GetValues(typeof(CarClass.CAR_CLASS)))
		{
			CarClass.CAR_CLASS car_CLASS = (CarClass.CAR_CLASS)((int)obj);
			if (GUILayout.Button(car_CLASS.ToString(), new GUILayoutOption[]
			{
				GUILayout.MinHeight(this._buttonSize),
				GUILayout.MinWidth(this._buttonSize)
			}))
			{
				this._carClass = (int)car_CLASS;
				this._state = UndergroundSeriesManager.State.CAR_SELECT;
			}
		}
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x0003116C File Offset: 0x0002F36C
	private void Draw_CarSelect()
	{
		if (this._carChoices == null)
		{
			this._carChoices = this.GetCarsToChoose(3, (CarClass.CAR_CLASS)this._carClass);
		}
		foreach (CarDB.CarMetaData carMetaData in this._carChoices)
		{
			if (GUILayout.Button(carMetaData.friendlyName.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				this.SelectCar(carMetaData);
				this._state = UndergroundSeriesManager.State.UPGRADE_SELECT;
			}
		}
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x00031220 File Offset: 0x0002F420
	private void Draw_UpgradeSelect()
	{
		foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
		{
			CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
			string text = engine_UPGRADE_CATEGORY.ToString() + ": " + (this.DraftedRecipe._engineUpgradeList[(int)engine_UPGRADE_CATEGORY] + 1);
			GUILayout.Label(text, new GUILayoutOption[0]);
		}
		GUILayout.Space(10f);
		if (this._upgradeChoices.Count == 0)
		{
			UndergroundSeriesManager.UpgradePickMethods upgradePickMethods = this._carUpgradeMethod;
			if (upgradePickMethods != UndergroundSeriesManager.UpgradePickMethods.FullRandom)
			{
				if (upgradePickMethods == UndergroundSeriesManager.UpgradePickMethods.GroupsOfThree)
				{
					this._upgradeChoices = this.GetPartUpgradeChoicesGroupsOfThree();
				}
			}
			else if (this.NumberOfUpgrades < this._numPicks)
			{
				this._upgradeChoices = this.GetPartUpgradeChoicesFullRandom(this._numChoicesDisplayed);
			}
		}
		if (this._upgradeChoices.Count > 0)
		{
			int num = 0;
			UndergroundSeriesManager.UpgradePickMethods upgradePickMethods = this._carUpgradeMethod;
			if (upgradePickMethods != UndergroundSeriesManager.UpgradePickMethods.FullRandom)
			{
				if (upgradePickMethods != UndergroundSeriesManager.UpgradePickMethods.GroupsOfThree)
				{
					num = 0;
				}
				else
				{
					num = this._groupCountMax[0] + this._groupCountMax[1] + this._groupCountMax[2];
				}
			}
			else
			{
				num = this._numPicks;
			}
			string text2 = string.Concat(new object[] { "Select Upgrade: (", this.NumberOfUpgrades, "/", num, ")" });
			GUILayout.Label(text2, new GUILayoutOption[0]);
			foreach (CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY2 in this._upgradeChoices)
			{
				if (GUILayout.Button(engine_UPGRADE_CATEGORY2.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
				{
					this.ApplyUpgrade(engine_UPGRADE_CATEGORY2);
					this._upgradeChoices.Clear();
					break;
				}
			}
			if (num == this.NumberOfUpgrades)
			{
				this._state = UndergroundSeriesManager.State.CONFIGURE_DIFFICULTY;
			}
		}
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x00031494 File Offset: 0x0002F694
	private void Draw_ConfigureDifficulty()
	{
		GUILayout.Label("Launch AI: " + this.LaunchDifficulty.ToString(), new GUILayoutOption[0]);
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		foreach (object obj in Enum.GetValues(typeof(UserSettings.DIFFICULTY)))
		{
			UserSettings.DIFFICULTY difficulty = (UserSettings.DIFFICULTY)((int)obj);
			if (GUILayout.Button(difficulty.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				this._launchDiff = difficulty;
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.Label("Drag AI: " + this.DragDifficulty.ToString(), new GUILayoutOption[0]);
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		foreach (object obj2 in Enum.GetValues(typeof(UserSettings.DIFFICULTY)))
		{
			UserSettings.DIFFICULTY difficulty2 = (UserSettings.DIFFICULTY)((int)obj2);
			if (GUILayout.Button(difficulty2.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				this._dragDiff = difficulty2;
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.Label("Drift AI: " + this.DriftDifficulty.ToString(), new GUILayoutOption[0]);
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		foreach (object obj3 in Enum.GetValues(typeof(UserSettings.DIFFICULTY)))
		{
			UserSettings.DIFFICULTY difficulty3 = (UserSettings.DIFFICULTY)((int)obj3);
			if (GUILayout.Button(difficulty3.ToString(), new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
			{
				this._driftDiff = difficulty3;
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(10f);
		List<string> raceIds = RaceDB.GetRaceIds(MapManager.GetRaceClassFromCarClass((CarClass.CAR_CLASS)this._carClass), RaceDB.RACE_MODE.UNDERGROUND);
		if (raceIds != null && raceIds.Count > 0 && GUILayout.Button("Race!", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			RaceManager.Instance.PlayerCarRecipe = this._recipe;
			Profile.Instance.CurrentMapId = MapManager.GetMapId(MapManager.GetRaceClassFromCarClass((CarClass.CAR_CLASS)this._carClass), RaceDB.RACE_MODE.UNDERGROUND, RaceDB.RACE_TYPE.DRAG);
			Profile.Instance.CurrentRaceId = raceIds[0];
			global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceTrackLoading", typeof(SequenceEvent_GameEvent));
			ScreenManager.Instance.ClearPersistentScreens();
			ScreenManager.Instance.CloseAllScreens();
			this.Show = false;
			this.ToggleBlockingUI(false);
		}
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x000317D4 File Offset: 0x0002F9D4
	private void Window(int id)
	{
		GUIStyle guistyle = new GUIStyle(GUI.skin.verticalScrollbar);
		if (!Application.isEditor)
		{
			guistyle.padding = new RectOffset((int)this._buttonSize / 3, 0, 0, 0);
			guistyle.fixedWidth = this._buttonSize;
			guistyle.stretchWidth = true;
		}
		this.scrollPos = GUILayout.BeginScrollView(this.scrollPos, GUI.skin.horizontalScrollbar, guistyle, null);
		if (GUILayout.Button("Close", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this.Show = false;
			this.ToggleBlockingUI(false);
		}
		if (GUILayout.Button("Reset", new GUILayoutOption[] { GUILayout.MinHeight(this._buttonSize) }))
		{
			this._carClass = -1;
			this._recipe = null;
			this._carChoices = null;
			this._upgradeChoices = null;
			this._numUpgrades = 0;
			this._countsSet = false;
			for (int i = 0; i < this._groupCount.Length; i++)
			{
				this._groupCount[i] = 0;
			}
			this._carUpgradeMethod = UndergroundSeriesManager.UpgradePickMethods.None;
			this._state = UndergroundSeriesManager.State.UPGRADE_PICK_SELECT;
		}
		GUILayout.Space(10f);
		switch (this._state)
		{
		case UndergroundSeriesManager.State.UPGRADE_PICK_SELECT:
			this.Draw_UpgradePickSelect();
			break;
		case UndergroundSeriesManager.State.CONFIGURE_PICK:
			this.Draw_ConfigurePick();
			break;
		case UndergroundSeriesManager.State.CLASS_SELECT:
			this.Draw_ClassSelect();
			break;
		case UndergroundSeriesManager.State.CAR_SELECT:
			this.Draw_CarSelect();
			break;
		case UndergroundSeriesManager.State.UPGRADE_SELECT:
			this.Draw_UpgradeSelect();
			break;
		case UndergroundSeriesManager.State.CONFIGURE_DIFFICULTY:
			this.Draw_ConfigureDifficulty();
			break;
		}
		GUILayout.Space(10f);
		GUILayout.EndScrollView();
	}

	// Token: 0x040007E6 RID: 2022
	private const int GROUP_INDEX_COUNT = 3;

	// Token: 0x040007E7 RID: 2023
	private const float hiResButtonSize = 70f;

	// Token: 0x040007E8 RID: 2024
	private const float loResButtonSize = 35f;

	// Token: 0x040007E9 RID: 2025
	private const float editorOffset = 75f;

	// Token: 0x040007EA RID: 2026
	private const float deviceRetinaOffset = 40f;

	// Token: 0x040007EB RID: 2027
	private const float deviceOffset = 20f;

	// Token: 0x040007EC RID: 2028
	private CarDB.Recipe _recipe;

	// Token: 0x040007ED RID: 2029
	private int _carClass;

	// Token: 0x040007EE RID: 2030
	private int _numUpgrades;

	// Token: 0x040007EF RID: 2031
	private UserSettings.DIFFICULTY _launchDiff;

	// Token: 0x040007F0 RID: 2032
	private UserSettings.DIFFICULTY _dragDiff;

	// Token: 0x040007F1 RID: 2033
	private UserSettings.DIFFICULTY _driftDiff;

	// Token: 0x040007F2 RID: 2034
	private int _numChoicesDisplayed = 3;

	// Token: 0x040007F3 RID: 2035
	private int _numPicks = 30;

	// Token: 0x040007F4 RID: 2036
	private int groupIndex;

	// Token: 0x040007F5 RID: 2037
	private CarDB.ENGINE_UPGRADE_CATEGORY[] group1 = new CarDB.ENGINE_UPGRADE_CATEGORY[]
	{
		CarDB.ENGINE_UPGRADE_CATEGORY.NITROUS,
		CarDB.ENGINE_UPGRADE_CATEGORY.ENGINE,
		CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION
	};

	// Token: 0x040007F6 RID: 2038
	private CarDB.ENGINE_UPGRADE_CATEGORY[] group2 = new CarDB.ENGINE_UPGRADE_CATEGORY[]
	{
		CarDB.ENGINE_UPGRADE_CATEGORY.EXHAUST,
		CarDB.ENGINE_UPGRADE_CATEGORY.BODY,
		CarDB.ENGINE_UPGRADE_CATEGORY.TIRES
	};

	// Token: 0x040007F7 RID: 2039
	private CarDB.ENGINE_UPGRADE_CATEGORY[] group3 = new CarDB.ENGINE_UPGRADE_CATEGORY[]
	{
		CarDB.ENGINE_UPGRADE_CATEGORY.INTAKE,
		CarDB.ENGINE_UPGRADE_CATEGORY.GEARBOX,
		CarDB.ENGINE_UPGRADE_CATEGORY.FLYWHEEL
	};

	// Token: 0x040007F8 RID: 2040
	private int[] _groupCount = new int[3];

	// Token: 0x040007F9 RID: 2041
	private int[] _groupCountMax = new int[] { 6, 6, 6 };

	// Token: 0x040007FA RID: 2042
	private bool _countsSet;

	// Token: 0x040007FB RID: 2043
	private Vector2 scrollPos = default(Vector2);

	// Token: 0x040007FC RID: 2044
	private float _buttonSize;

	// Token: 0x040007FD RID: 2045
	private float _yOffset;

	// Token: 0x040007FE RID: 2046
	private List<CarDB.CarMetaData> _carChoices;

	// Token: 0x040007FF RID: 2047
	private List<CarDB.ENGINE_UPGRADE_CATEGORY> _upgradeChoices;

	// Token: 0x04000800 RID: 2048
	private UndergroundSeriesManager.State _state;

	// Token: 0x04000801 RID: 2049
	private UndergroundSeriesManager.UpgradePickMethods _carUpgradeMethod;

	// Token: 0x0200018D RID: 397
	private enum State
	{
		// Token: 0x04000805 RID: 2053
		UPGRADE_PICK_SELECT,
		// Token: 0x04000806 RID: 2054
		CONFIGURE_PICK,
		// Token: 0x04000807 RID: 2055
		CLASS_SELECT,
		// Token: 0x04000808 RID: 2056
		CAR_SELECT,
		// Token: 0x04000809 RID: 2057
		UPGRADE_SELECT,
		// Token: 0x0400080A RID: 2058
		CONFIGURE_DIFFICULTY
	}

	// Token: 0x0200018E RID: 398
	private enum UpgradePickMethods
	{
		// Token: 0x0400080C RID: 2060
		None,
		// Token: 0x0400080D RID: 2061
		FullRandom,
		// Token: 0x0400080E RID: 2062
		GroupsOfThree
	}
}
