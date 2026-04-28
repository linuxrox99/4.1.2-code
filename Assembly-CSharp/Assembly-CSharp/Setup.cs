using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using EB;
using EB.Net;
using EB.Sequence;
using EB.Sparx;
using GooglePlayGames;
using UnityEngine;

// Token: 0x02000234 RID: 564
public class Setup : MonoBehaviour
{
	// Token: 0x17000267 RID: 615
	// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x00057238 File Offset: 0x00055438
	// (set) Token: 0x06000EA3 RID: 3747 RVA: 0x00057240 File Offset: 0x00055440
	public static Setup Instance { get; set; }

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x00057248 File Offset: 0x00055448
	public global::InventoryListener InventoryListener
	{
		get
		{
			return this._inventoryListener;
		}
	}

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x00057250 File Offset: 0x00055450
	// (set) Token: 0x06000EA6 RID: 3750 RVA: 0x00057258 File Offset: 0x00055458
	public global::WalletListener WalletListener { get; private set; }

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x00057264 File Offset: 0x00055464
	public bool RestartRace
	{
		get
		{
			return this._restartRace;
		}
	}

	// Token: 0x1700026B RID: 619
	// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x0005726C File Offset: 0x0005546C
	// (set) Token: 0x06000EA9 RID: 3753 RVA: 0x00057274 File Offset: 0x00055474
	public IntroVideoUI.INTRO_VIDEO_STATUS IntroVideoStatus
	{
		get
		{
			return this._introVideoStatus;
		}
		set
		{
			this._introVideoStatus = value;
		}
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x06000EAA RID: 3754 RVA: 0x00057280 File Offset: 0x00055480
	// (set) Token: 0x06000EAB RID: 3755 RVA: 0x00057288 File Offset: 0x00055488
	public bool FirstLoadingScreenDisplayed
	{
		get
		{
			return this._firstLoadingScreenDisplayed;
		}
		set
		{
			this._firstLoadingScreenDisplayed = value;
		}
	}

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x06000EAC RID: 3756 RVA: 0x00057294 File Offset: 0x00055494
	// (set) Token: 0x06000EAD RID: 3757 RVA: 0x0005729C File Offset: 0x0005549C
	public bool LoadMainSceneOnLogin { get; set; }

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x06000EAE RID: 3758 RVA: 0x000572A8 File Offset: 0x000554A8
	// (set) Token: 0x06000EAF RID: 3759 RVA: 0x000572B0 File Offset: 0x000554B0
	public Resolution ScreenSize { get; set; }

	// Token: 0x06000EB0 RID: 3760 RVA: 0x000572BC File Offset: 0x000554BC
	private void Awake()
	{
		Setup.Instance = this;
		base.gameObject.AddComponent<EBGamepad>();
		global::EB.Debug.Log("**********************************", new object[0]);
		global::EB.Debug.Log("Model " + SystemInfo.deviceModel, new object[0]);
		global::EB.Debug.Log("CPU " + SystemInfo.processorType, new object[0]);
		global::EB.Debug.Log("GPU " + SystemInfo.graphicsDeviceName, new object[0]);
		global::EB.Debug.Log("**********************************", new object[0]);
		this.didShowCrash = false;
		string text = global::EB.Version.GetCountryCode().ToLower();
		Options.defaultUnit = ((!text.Equals("us") && !text.Equals("uk")) ? 0 : 1);
		this._nextScreenStack = new List<string>();
		this._nextScreenStack.Add("HomeUI");
		this._nextScreenStack.Add("GarageUI");
		this._loading = false;
		this.LoadMainSceneOnLogin = true;
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x000573C0 File Offset: 0x000555C0
	private void LoadTracking()
	{
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x000573C4 File Offset: 0x000555C4
	public void OnLoggedIn()
	{
		Profile.Instance.Language = Setup.Locale;
		if (this._inventoryListener != null)
		{
			this._inventoryListener.CheckInventory();
		}
		if (this.fastGachaManager != null)
		{
			this.fastGachaManager.Initialize();
		}
		RaceWarsManager.Instance.Initialize();
		CarTokenManager.Instance.Initialize();
		global::ObjectivesManager.Instance.Initialize();
		global::MOTDManager.Initialize();
		RaceReportingManager.Instance.AddReportingClient(FlashSaleManager.Instance);
		RaceReportingManager.Instance.AddReportingClient(TournamentManager.Instance);
		RaceReportingManager.Instance.AddReportingClient(Profile.Instance);
		Hub.Instance.RedeemerManager.AddRedeemerTranslator(new GachaRedeemerTranslator());
		Hub.Instance.RedeemerManager.AddRedeemerTranslator(new InventoryRedeemerTranslator());
		Hub.Instance.RedeemerManager.AddRedeemerTranslator(new CurrencyRedeemerTranslator());
		Hub.Instance.RedeemerManager.AddRedeemerTranslator(new CarRedeemerTranslator());
		if (this.LoadMainSceneOnLogin)
		{
			this.LoadMainScene();
		}
		RenderQualitySettings.Instance.ReloadEnvironmentSettings();
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x000574D4 File Offset: 0x000556D4
	public void LoadTuningData()
	{
		Tuning instance = Tuning.Instance;
		instance.LoadTuningData();
		CarDB.LoadTuningData();
		RaceDB.LoadTuningData();
		Profile.Instance.UpdateTuningData();
		CarManager.Instance.UpdateTuningData();
		OtherLevelsPlugin.Instance.InitSettings("126", Tuning.Instance.OtherLevelsChannel, Tuning.Instance.OtherLevelsAuth);
		if (Tuning.Instance.OtherLevelsEnabled)
		{
			OtherLevelsPlugin.enabledInTuning = true;
		}
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x00057544 File Offset: 0x00055744
	public static void LoadCertificates()
	{
		foreach (TextAsset textAsset in Assets.LoadAll("Crypto/Certs", typeof(TextAsset)))
		{
			string[] array2 = textAsset.text.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
			List<byte> list = new List<byte>();
			foreach (string text in array2)
			{
				if (!text.StartsWith("-----"))
				{
					foreach (byte b in Encoding.FromBase64String(text.Trim()))
					{
						list.Add(b);
					}
				}
			}
			TcpClientBouncy.AddCertificate(list.ToArray());
			Assets.Unload(textAsset);
		}
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x00057628 File Offset: 0x00055828
	private void ShowGameCenterError(string error)
	{
		ScreenManager.Instance.ShowError(error, delegate(PopupScript.CALLBACK_BUTTON obj)
		{
			Application.Quit();
		});
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x00057660 File Offset: 0x00055860
	private void SetupSparx()
	{
		Setup.LoadCertificates();
		Config config = new Config();
		config.ApiEndpoint = Setup.ApiEndPoint;
		config.ApiKey = new Key("/N(6%;$@J#9+p}w/sopYzV*cD+3R_jk0f/]^0`KKw`^q;Dwe-EvUOOIV%?A3xuQm");
		config.Locale = ((Setup.Locale != Language.Unknown) ? Setup.Locale : global::EB.Version.GetDefaultLanguageFromLanguageCode());
		config.LoadLocalizer = false;
		this.loginListener = base.gameObject.AddComponent<global::LoginListener>();
		config.SaveLoadConfig.SaveDelay = 1f;
		config.LoginConfig.Listener = this.loginListener;
		this.WalletListener = base.gameObject.AddComponent<global::WalletListener>();
		config.WalletConfig.Listener = this.WalletListener;
		config.LoginConfig.LoginManagerType = typeof(LoginManagerKabam);
		config.LoginConfig.RequireName = false;
		config.GameManagerConfig.Enabled = false;
		this._inventoryListener = base.gameObject.AddComponent<global::InventoryListener>();
		config.InventoryConfig.Listener = this._inventoryListener;
		config.GameCenterConfig.LeaderboardPrefix = "FF_LEADERBOARD_";
		config.GameCenterConfig.AchievementPrefix = "ACH_";
		config.GameCenterConfig.PlayGamesSilentAuthenticate = new global::EB.Action<global::System.Action<bool>>(this.PlayGamesSilentAuthenticate);
		config.FacebookConfig.Scope = new string[] { "email" };
		config.GameComponents.Add(typeof(CarManager));
		config.GameComponents.Add(typeof(RaceReportingManager));
		config.GameComponents.Add(typeof(FlashSaleManager));
		config.WalletConfig.IAPPublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAtNxlanMbtucmtn1tkDPDbiZjMv8T0hzaoKMQ31mUFUi4FVKybl3ha6n/kycyi7dUQkZPaRzZ9PT65YB9PiscLU28pqCtY0HO95EUXWlNEkZNWH54L/38k3G8kr/C7A7VaALhzEgUn3YsjhEXBB3z2gtOauQKXs6+A7n52r1+xegkIFpfkvTN4lk4Yk1ISask9pycnTf8T62EjTyUUuYvr6pcQWH+sjJzfXCAAgOd/mOsavvm3pOVmxmaXWvQ11kG8G6YVnRZLv1KPtbmGBVEjZCB4Nm4B7atdfwfI0eljprxCiwL1bhTon5qgCVmwtnOM7Y56Xb9ogahHQxEYocRowIDAQAB";
		config.WalletConfig.ReceiptPersistance = Profile.Instance;
		config.AppiraterConfig.AppId = "619375712";
		config.AppiraterConfig.UsesUntilPrompt = 10;
		config.AppiraterConfig.DaysUntilPrompt = 3.0;
		config.AppiraterConfig.SignificantEventsUntilPrompt = -1;
		config.AppiraterConfig.TimeBeforeReminding = 3.0;
		config.AppiraterConfig.Listener = new global::AppiraterListener();
		config.AppiraterConfig.CanPromptOnUse = true;
		config.AppiraterConfig.CanPromptOnLaunched = false;
		config.AppiraterConfig.CanPromptOnEvent = false;
		config.AppiraterConfig.Title = "ID_UI_APPIRATER_TITLE";
		config.AppiraterConfig.Message = "ID_UI_APPIRATER_MESSAGE";
		config.AppiraterConfig.RateButton = "ID_UI_APPIRATER_RATE";
		config.AppiraterConfig.CancelButton = "ID_UI_APPIRATER_CANCEL";
		config.AppiraterConfig.RemindButton = "ID_UI_APPIRATER_REMIND";
		config.GameComponents.Add(typeof(TournamentManager));
		config.GameComponents.Add(typeof(MessengerManager));
		config.GachaConfig.Groups = FastGachaManager.Groups;
		config.AppPauseListener = ScreenManager.Instance;
		Hub.Create(config);
		this.fastGachaManager = base.gameObject.AddComponent<FastGachaManager>();
		if (Setup.NoStats)
		{
			global::EB.Debug.Log("excluding stats", new object[0]);
			Hub.Instance.ApiEndPoint.AddData("nostats", "1");
		}
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x00057970 File Offset: 0x00055B70
	private IEnumerator Start()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		base.gameObject.AddComponent<OtherLevelsPlugin>();
		base.gameObject.AddComponent<CurrencyManager>();
		base.gameObject.AddComponent<Profile>();
		base.gameObject.AddComponent<OpenXManager>();
		Language lang = global::EB.Version.GetDefaultLanguageFromLanguageCode();
		AndroidJavaClass unityPlayerClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		if (unityPlayerClass != null)
		{
			AndroidJavaObject currentActivity = unityPlayerClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (currentActivity != null && !currentActivity.Call<bool>("IsDalvik", new object[0]))
			{
				Localizer.Clear();
				Localizer.LoadAllFromResources(lang, true);
				this.ShowGameCenterError("ID_UI_ERROR_DALVIK");
				yield break;
			}
		}
		this.SetupSparx();
		lang = global::EB.Version.GetDefaultLanguageFromLanguageCode();
		PlayGamesPlatform.Activate();
		bool required = false;
		required = global::EB.Version.GetChangeList() > 0;
		Localizer.Clear();
		Localizer.LoadAllFromResources(lang, true);
		yield return new WaitForFixedUpdate();
		int prev = Screen.sleepTimeout;
		Screen.sleepTimeout = -1;
		GameObject loading = ScreenManager.Instance.OpenPopup("DownloadingUI", false);
		for (;;)
		{
			ObbManager contentManager = new ObbManager(500000000m);
			contentManager.ProgessCallback = delegate(string s)
			{
				UIUtils.SetLabelContents(loading, "Label", s);
			};
			yield return contentManager.Check();
			if (contentManager.IsMounted || !required)
			{
				break;
			}
			string error = "ID_SPARX_CONTENT_FAILED";
			if (!string.IsNullOrEmpty(contentManager.Error))
			{
				error = contentManager.Error;
			}
			bool retry = false;
			ScreenManager.Instance.ShowConfirmation("ID_UI_ERROR_TITLE", error, true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				retry = true;
			});
			while (!retry)
			{
				yield return 1;
			}
		}
		UIUtils.SetLabelContents(loading, "Label", "ID_UI_LOADING");
		global::EB.Debug.LogWarning("Load Times *** 1: " + global::UnityEngine.Time.timeSinceLevelLoad, new object[0]);
		bool success = false;
		yield return Assets.LoadPacks(true, delegate(bool s)
		{
			success = s;
		});
		if (!success)
		{
			UIUtils.SetLabelContents(loading, "Label", "ID_SPARX_CONTENT_FAILED_EXTRACT");
			while (!success)
			{
				yield return 1;
			}
		}
		global::EB.Debug.LogWarning("Load Times *** 2: " + global::UnityEngine.Time.timeSinceLevelLoad, new object[0]);
		this.LoadTracking();
		Utils.Initialize(new Assembly[]
		{
			typeof(global::EB.Sequence.Component).Assembly,
			typeof(Sequence).Assembly
		});
		object obj = "Scenes {0}";
		object[] array = new object[2];
		array[0] = this._levels;
		global::EB.Debug.Log(obj, array);
		this._isReady = true;
		CarDB.Initialize();
		EngineUpgradeDB.Initialize();
		TrackDB.Initialize();
		RaceDB.Initialize(this._raceDB);
		yield return Assets.LoadAsync("Tuning", typeof(GameObject), delegate(global::UnityEngine.Object asset)
		{
			global::UnityEngine.Object @object = global::UnityEngine.Object.Instantiate(asset);
			global::UnityEngine.Object.DontDestroyOnLoad(@object);
		});
		base.gameObject.AddComponent<StatManager>();
		base.gameObject.AddComponent<UnlocksManager>();
		base.gameObject.AddComponent<CarStatsDisplayHelper>();
		base.gameObject.AddComponent<SequenceVariableManager>();
		base.gameObject.AddComponent<PhotoManager>();
		base.gameObject.AddComponent<TexturePoolManager>();
		base.gameObject.AddComponent<MoviePlayer>().enabled = false;
		base.gameObject.AddComponent<TutorialManager>();
		base.gameObject.AddComponent<RaceManager>();
		base.gameObject.AddComponent<DailyRaceManager>();
		base.gameObject.AddComponent<AchievementManager>();
		base.gameObject.AddComponent<LocalNotificationManager>();
		base.gameObject.AddComponent<UserGuideManager>();
		base.gameObject.AddComponent<OnlineRaceManager>();
		base.gameObject.AddComponent<GameCenterChallengeManager>();
		base.gameObject.AddComponent<TournamentCarUseTracker>();
		base.gameObject.AddComponent<PremiumAccountManager>();
		base.gameObject.AddComponent<RaceWarsManager>();
		base.gameObject.AddComponent<TournamentCarUseTracker>();
		base.gameObject.AddComponent<CarTokenManager>();
		base.gameObject.AddComponent<global::ObjectivesManager>();
		base.gameObject.AddComponent<UndergroundSeriesManager>();
		base.gameObject.AddComponent<global::LeaderboardManager>();
		base.gameObject.AddComponent<DailyRewardManager>();
		base.gameObject.AddComponent<SaleManager>();
		base.gameObject.AddComponent<PopupSequenceManager>();
		base.gameObject.AddComponent<CarSwapper>();
		new GameObject("WebViewCallbacks", new Type[] { typeof(WebViewCallbacks) });
		RenderQualitySettings rqs = RenderQualitySettings.Instance;
		while (!rqs.IsInitialized())
		{
			yield return null;
		}
		TextureCompositeManager.Create();
		SnowManager.Instance.Init();
		List<string> startingUnlocks = CarDB.GetStartingCars();
		TextAsset textAsset = Assets.Load<TextAsset>("DefaultUnlocks");
		if (textAsset != null)
		{
			string unlocksText = textAsset.text;
			object jsonObj = JSON.Parse(unlocksText);
			ArrayList unlocks = Dot.Array("default_unlocks", jsonObj, null);
			foreach (object unlock in unlocks)
			{
				startingUnlocks.Add(unlock.ToString());
			}
		}
		foreach (string item in startingUnlocks)
		{
			UnlocksManager.Instance.UnlockDefault(item);
		}
		if (Setup.ForceSelectLanguage)
		{
			lang = ((Setup.Locale == Language.Unknown) ? global::EB.Version.GetDefaultLanguageFromLanguageCode() : Setup.Locale);
			Localizer.Clear();
		}
		Setup.Locale = lang;
		Localizer.LoadAllFromResources(lang, true);
		NameDB.Initialize();
		LoadingTipDB.Initialize();
		ScreenManager.Instance.ClosePopup("DownloadingUI");
		global::EB.Debug.LogWarning("Load Times *** 3: " + global::UnityEngine.Time.timeSinceLevelLoad, new object[0]);
		this.Login(false);
		if (EBGamepad.TheGamepadType() == EBGamepad.GAMEPAD_TYPE.NONE)
		{
			Screen.sleepTimeout = prev;
		}
		yield break;
	}

	// Token: 0x06000EB8 RID: 3768 RVA: 0x0005798C File Offset: 0x00055B8C
	private void OnFacebookAuthorize(string err)
	{
		if (!string.IsNullOrEmpty(err))
		{
			global::EB.Debug.LogWarning("OnFacebookAuthorize: " + err, new object[0]);
			return;
		}
		Hub.Instance.FacebookManager.State = SubSystemState.Connecting;
		Hub.Instance.FacebookManager.Connect();
	}

	// Token: 0x06000EB9 RID: 3769 RVA: 0x000579DC File Offset: 0x00055BDC
	public void LoadMainScene()
	{
		if (!this._loading)
		{
			base.StartCoroutine("LoadAsync");
		}
	}

	// Token: 0x06000EBA RID: 3770 RVA: 0x000579F8 File Offset: 0x00055BF8
	private IEnumerator LoadAsync()
	{
		this._loading = true;
		global::UnityEngine.Time.timeScale = 1f;
		this.DestroyAllSequences();
		if (this.introDone || TutorialManager.Instance.IsTutorialInGarage())
		{
			ScreenManager.Instance.DisplayLoadingScreen(true, "LoadingMainScene");
		}
		ScreenManager.Instance.CloseAllScreens();
		yield return new WaitForEndOfFrame();
		Assets.FlushAllAndUnload();
		AudioControl.IsSlowDevice = RenderQualitySettings.IsSlowDevice();
		yield return new WaitForEndOfFrame();
		yield return Assets.ForceLoadLevel(this.bootToThisScene);
		yield return new WaitForEndOfFrame();
		yield return this.InstantiateMasterSequence();
		yield break;
	}

	// Token: 0x06000EBB RID: 3771 RVA: 0x00057A14 File Offset: 0x00055C14
	public void CarLoadComplete()
	{
		ScreenManager.Instance.DisplayLoadingScreen(false, "LoadingMainScene");
		this._loading = false;
	}

	// Token: 0x06000EBC RID: 3772 RVA: 0x00057A30 File Offset: 0x00055C30
	public void DestroyAllSequences()
	{
		GameObject gameObject = GameObject.Find("Sequences");
		if (gameObject != null)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
	}

	// Token: 0x06000EBD RID: 3773 RVA: 0x00057A5C File Offset: 0x00055C5C
	private Coroutine InstantiateMasterSequence()
	{
		GameObject gameObject = new GameObject("Sequences");
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		string text = "Prefab_Sequences/sequence_master";
		GameObject gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(Assets.Load(text));
		gameObject2.transform.parent = gameObject.transform;
		return null;
	}

	// Token: 0x06000EBE RID: 3774 RVA: 0x00057AA4 File Offset: 0x00055CA4
	public void ReturnToFrontendScreen()
	{
		ScreenManager instance = ScreenManager.Instance;
		instance.CloseAllScreens();
		foreach (string text in this._nextScreenStack)
		{
			global::EB.Debug.Log("Opening Screen " + text, new object[0]);
			instance.OpenScreen(text, false);
		}
	}

	// Token: 0x06000EBF RID: 3775 RVA: 0x00057B30 File Offset: 0x00055D30
	public void Login(bool silent)
	{
		this.loginListener.Login(silent);
	}

	// Token: 0x06000EC0 RID: 3776 RVA: 0x00057B40 File Offset: 0x00055D40
	public void Logout()
	{
		this.loginListener.Logout();
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x00057B50 File Offset: 0x00055D50
	public void Restart()
	{
		this._restartRace = true;
		this.LoadMainScene();
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x00057B60 File Offset: 0x00055D60
	public void Restarted()
	{
		this._restartRace = false;
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x00057B6C File Offset: 0x00055D6C
	public void CancelRestartAndLoadMainScene()
	{
		if (this._restartRace)
		{
			this._restartRace = false;
			this._loading = false;
			this.LoadMainScene();
		}
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x00057B90 File Offset: 0x00055D90
	private void Update()
	{
		if (BugReport.DidCrash && !this.didShowCrash)
		{
			this.didShowCrash = true;
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				Application.Quit();
			});
		}
		if (Device.MobilePlatform == "amazonapp" && !this.IsRecognizedAmazonDevice())
		{
			if (Input.deviceOrientation == DeviceOrientation.LandscapeLeft)
			{
				Screen.orientation = ScreenOrientation.LandscapeRight;
			}
			else if (Input.deviceOrientation == DeviceOrientation.LandscapeRight)
			{
				Screen.orientation = ScreenOrientation.LandscapeLeft;
			}
		}
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x00057C2C File Offset: 0x00055E2C
	private bool IsRecognizedAmazonDevice()
	{
		string deviceModel = SystemInfo.deviceModel;
		if (deviceModel != null)
		{
			if (Setup.<>f__switch$mapA == null)
			{
				Setup.<>f__switch$mapA = new Dictionary<string, int>(9)
				{
					{ "Amazon KFAPWA", 0 },
					{ "Amazon KFAPWI", 0 },
					{ "Amazon KFTHWA", 0 },
					{ "Amazon KFTHWI", 0 },
					{ "Amazon KFSOWI", 0 },
					{ "Amazon KFJWA", 0 },
					{ "Amazon KFJWI", 0 },
					{ "Amazon KFTT", 0 },
					{ "Amazon KFOT", 0 }
				};
			}
			int num;
			if (Setup.<>f__switch$mapA.TryGetValue(deviceModel, out num))
			{
				if (num == 0)
				{
					return true;
				}
			}
		}
		return SystemInfo.deviceModel.Contains("Kindle Fire");
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x00057D00 File Offset: 0x00055F00
	public void OnSupport()
	{
		Hub.Instance.GetManager<LoginManagerKabam>().GetSupportUrl(delegate(string err, string url)
		{
			UICamera.ForceFullScreen(false);
			Application.ExternalEval("window.open('" + url + "');");
		});
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x00057D3C File Offset: 0x00055F3C
	private void PlayGamesSilentAuthenticate(global::System.Action<bool> cb)
	{
		if (!PlayGamesPlatform.Instance.IsAuthenticated())
		{
			PlayGamesPlatform.Instance.Authenticate(cb, true);
		}
	}

	// Token: 0x04000DC5 RID: 3525
	private const string ProdEndPoint = "https://ff6.sparxcdn.net";

	// Token: 0x04000DC6 RID: 3526
	private const string MASTER_SEQUENCE = "sequence_master";

	// Token: 0x04000DC7 RID: 3527
	public string[] _levels = new string[0];

	// Token: 0x04000DC8 RID: 3528
	public bool _isReady;

	// Token: 0x04000DC9 RID: 3529
	public List<string> _nextScreenStack;

	// Token: 0x04000DCA RID: 3530
	public string _raceDB;

	// Token: 0x04000DCB RID: 3531
	public static string ApiEndPoint = "https://ff6.sparxcdn.net";

	// Token: 0x04000DCC RID: 3532
	public static Language Locale;

	// Token: 0x04000DCD RID: 3533
	public static bool ForceSelectLanguage;

	// Token: 0x04000DCE RID: 3534
	public string bootToThisScene = "garage_clean";

	// Token: 0x04000DCF RID: 3535
	public global::LoginListener loginListener;

	// Token: 0x04000DD0 RID: 3536
	public FastGachaManager fastGachaManager;

	// Token: 0x04000DD1 RID: 3537
	public bool introDone;

	// Token: 0x04000DD2 RID: 3538
	public static bool NoStats;

	// Token: 0x04000DD3 RID: 3539
	private bool _firstLoadingScreenDisplayed;

	// Token: 0x04000DD4 RID: 3540
	private IntroVideoUI.INTRO_VIDEO_STATUS _introVideoStatus;

	// Token: 0x04000DD5 RID: 3541
	private bool _restartRace;

	// Token: 0x04000DD6 RID: 3542
	private bool didShowCrash;

	// Token: 0x04000DD7 RID: 3543
	private bool _loading;

	// Token: 0x04000DD8 RID: 3544
	private global::InventoryListener _inventoryListener;

	// Token: 0x04000DD9 RID: 3545
	private int waitCount;
}
