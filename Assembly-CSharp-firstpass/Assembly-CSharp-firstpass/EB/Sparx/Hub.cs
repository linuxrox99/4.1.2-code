using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000141 RID: 321
	public class Hub : MonoBehaviour
	{
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x0600090D RID: 2317 RVA: 0x0002BFE4 File Offset: 0x0002A1E4
		// (remove) Token: 0x0600090E RID: 2318 RVA: 0x0002C000 File Offset: 0x0002A200
		public event Action OnUpdate;

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0002C01C File Offset: 0x0002A21C
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x0002C024 File Offset: 0x0002A224
		public static Hub Instance { get; private set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x0002C02C File Offset: 0x0002A22C
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x0002C034 File Offset: 0x0002A234
		public Config Config { get; private set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x0002C040 File Offset: 0x0002A240
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x0002C048 File Offset: 0x0002A248
		public HubState State { get; private set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x0002C054 File Offset: 0x0002A254
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x0002C05C File Offset: 0x0002A25C
		public EndPoint ApiEndPoint { get; private set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x0002C068 File Offset: 0x0002A268
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x0002C070 File Offset: 0x0002A270
		public LoginManager LoginManager { get; private set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0002C07C File Offset: 0x0002A27C
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x0002C084 File Offset: 0x0002A284
		public TosManager TosManager { get; private set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0002C090 File Offset: 0x0002A290
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x0002C098 File Offset: 0x0002A298
		public UserManager UserManager { get; private set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x0002C0A4 File Offset: 0x0002A2A4
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x0002C0AC File Offset: 0x0002A2AC
		public GameManager GameManager { get; private set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0002C0B8 File Offset: 0x0002A2B8
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x0002C0C0 File Offset: 0x0002A2C0
		public DataManager DataManager { get; private set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x0002C0CC File Offset: 0x0002A2CC
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x0002C0D4 File Offset: 0x0002A2D4
		public SaveLoadManager SaveLoadManager { get; private set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x0002C0E0 File Offset: 0x0002A2E0
		// (set) Token: 0x06000924 RID: 2340 RVA: 0x0002C0E8 File Offset: 0x0002A2E8
		public PushManager PushManager { get; private set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x0002C0F4 File Offset: 0x0002A2F4
		// (set) Token: 0x06000926 RID: 2342 RVA: 0x0002C0FC File Offset: 0x0002A2FC
		public InventoryManager InventoryManager { get; private set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0002C108 File Offset: 0x0002A308
		// (set) Token: 0x06000928 RID: 2344 RVA: 0x0002C110 File Offset: 0x0002A310
		public WalletManager WalletManager { get; private set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0002C11C File Offset: 0x0002A31C
		// (set) Token: 0x0600092A RID: 2346 RVA: 0x0002C124 File Offset: 0x0002A324
		public GameCenterManager GameCenterManager { get; private set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0002C130 File Offset: 0x0002A330
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0002C138 File Offset: 0x0002A338
		public TelemetryManager TelemetryManager { get; private set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0002C144 File Offset: 0x0002A344
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x0002C14C File Offset: 0x0002A34C
		public LeaderboardManager LeaderboardManager { get; private set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0002C158 File Offset: 0x0002A358
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x0002C160 File Offset: 0x0002A360
		public TuningManager TuningManager { get; private set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x0002C16C File Offset: 0x0002A36C
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x0002C174 File Offset: 0x0002A374
		public FacebookManager FacebookManager { get; private set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x0002C180 File Offset: 0x0002A380
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x0002C188 File Offset: 0x0002A388
		public AppiraterManager AppiraterManager { get; private set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x0002C194 File Offset: 0x0002A394
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x0002C19C File Offset: 0x0002A39C
		public GachaManager GachaManager { get; private set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x0002C1A8 File Offset: 0x0002A3A8
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x0002C1B0 File Offset: 0x0002A3B0
		public ObjectivesManager ObjectivesManager { get; private set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x0002C1BC File Offset: 0x0002A3BC
		// (set) Token: 0x0600093A RID: 2362 RVA: 0x0002C1C4 File Offset: 0x0002A3C4
		public MOTDManager MOTDManager { get; private set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x0002C1D0 File Offset: 0x0002A3D0
		// (set) Token: 0x0600093C RID: 2364 RVA: 0x0002C1D8 File Offset: 0x0002A3D8
		public SodaManager SodaManager { get; private set; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x0002C1E4 File Offset: 0x0002A3E4
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x0002C1EC File Offset: 0x0002A3EC
		public LoginRewardsManager LoginRewardsManager { get; private set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x0002C1F8 File Offset: 0x0002A3F8
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x0002C200 File Offset: 0x0002A400
		public RedeemerManager RedeemerManager { get; private set; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x0002C20C File Offset: 0x0002A40C
		// (set) Token: 0x06000942 RID: 2370 RVA: 0x0002C214 File Offset: 0x0002A414
		public EventsManager EventsManager { get; private set; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x0002C220 File Offset: 0x0002A420
		// (set) Token: 0x06000944 RID: 2372 RVA: 0x0002C228 File Offset: 0x0002A428
		public PrizesManager PrizesManager { get; private set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x0002C234 File Offset: 0x0002A434
		// (set) Token: 0x06000946 RID: 2374 RVA: 0x0002C23C File Offset: 0x0002A43C
		public Hashtable ApplicationSrc { get; private set; }

		// Token: 0x06000947 RID: 2375 RVA: 0x0002C248 File Offset: 0x0002A448
		public static Hub Create(Config config)
		{
			if (Hub.Instance != null)
			{
				throw new ApplicationException("Sparx is already initialized");
			}
			new GameObject("sparxhub", new Type[] { config.HubType });
			Hub.Instance.Initialize(config);
			return Hub.Instance;
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0002C29C File Offset: 0x0002A49C
		private void Initialize(Config config)
		{
			this.Config = config;
			this.ApplicationSrc = QueryString.Parse(Application.srcValue);
			BugReport.Init(config.ApiEndpoint + "/bugs");
			if (config.LoadLocalizer)
			{
				Localizer.LoadStrings(this.Config.Locale, "sparx");
			}
			TextAsset textAsset = Assets.Load<TextAsset>("profanity");
			if (textAsset != null)
			{
				ProfanityFilter.Init(textAsset.text);
			}
			EndPointOptions endPointOptions = new EndPointOptions
			{
				Key = config.ApiKey.Value
			};
			if (config.ApiKeepAlive > 0)
			{
				endPointOptions.KeepAlive = true;
				endPointOptions.KeepAliveUrl = "/util/ping";
				endPointOptions.KeepAliveInterval = config.ApiKeepAlive;
			}
			this.ApiEndPoint = EndPointFactory.Create(config.ApiEndpoint, endPointOptions);
			Memory.OnBreach += delegate
			{
				this.FatalError("ID_SPARX_ERROR_UNKNOWN");
			};
			this.InitializeComponents();
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0002C38C File Offset: 0x0002A58C
		protected virtual void InitializeComponents()
		{
			this.TuningManager = this.AddManager<TuningManager>();
			this.TelemetryManager = this.AddManager<TelemetryManager>();
			this.UserManager = this.AddManager<UserManager>();
			this.LoginManager = this.AddManager<LoginManager>(this.Config.LoginConfig.LoginManagerType);
			this.TosManager = this.AddManager<TosManager>();
			this.DataManager = this.AddManager<DataManager>();
			this.SaveLoadManager = this.AddManager<SaveLoadManager>();
			this.WalletManager = this.AddManager<WalletManager>();
			this.LeaderboardManager = this.AddManager<LeaderboardManager>();
			this.FacebookManager = this.AddManager<FacebookManager>();
			this.AppiraterManager = this.AddManager<AppiraterManager>();
			this.GachaManager = this.AddManager<GachaManager>();
			this.ObjectivesManager = this.AddManager<ObjectivesManager>();
			this.MOTDManager = this.AddManager<MOTDManager>();
			this.SodaManager = this.AddManager<SodaManager>();
			this.LoginRewardsManager = this.AddManager<LoginRewardsManager>();
			this.RedeemerManager = this.AddManager<RedeemerManager>();
			this.EventsManager = this.AddManager<EventsManager>();
			this.PrizesManager = this.AddManager<PrizesManager>();
			if (this.Config.GameCenterConfig.Enabled)
			{
				this.GameCenterManager = this.AddManager<GameCenterManager>();
			}
			if (this.Config.GameManagerConfig.Enabled)
			{
				this.GameManager = this.AddManager<GameManager>();
			}
			if (this.Config.UsePush)
			{
				this.PushManager = this.AddManager<PushManager>();
			}
			if (this.Config.InventoryConfig.Enabled)
			{
				this.InventoryManager = this.AddManager<InventoryManager>();
			}
			foreach (Type type in this.Config.GameComponents)
			{
				this.AddManager<Manager>(type);
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0002C56C File Offset: 0x0002A76C
		protected T AddManager<T>() where T : Manager, new()
		{
			return this.AddManager<T>(typeof(T));
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0002C580 File Offset: 0x0002A780
		protected T AddManager<T>(Type type) where T : Manager
		{
			T t = (T)((object)Activator.CreateInstance(type));
			t.Initialize(this.Config);
			this.AddManager(t);
			return t;
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0002C5BC File Offset: 0x0002A7BC
		public Manager GetManager(string name)
		{
			string text = "EB.Sparx." + name;
			foreach (Manager manager in this._managers)
			{
				string name2 = manager.GetType().Name;
				if (name2 == name || name2 == text)
				{
					return manager;
				}
			}
			return null;
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0002C658 File Offset: 0x0002A858
		public Manager GetManager(Type type)
		{
			foreach (Manager manager in this._managers)
			{
				if (manager.GetType() == type || manager.GetType().IsSubclassOf(type))
				{
					return manager;
				}
			}
			return null;
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0002C6E0 File Offset: 0x0002A8E0
		public T GetManager<T>() where T : Manager
		{
			return (T)((object)this.GetManager(typeof(T)));
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0002C6F8 File Offset: 0x0002A8F8
		private void AddManager(Manager manager)
		{
			this._managers.Add(manager);
			if (manager is SubSystem)
			{
				this._subsystems.Add((SubSystem)manager);
			}
			if (manager is Updatable)
			{
				this._update.Add((Updatable)manager);
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0002C74C File Offset: 0x0002A94C
		private void OnDestroy()
		{
			this.ApiEndPoint.Dispose();
			foreach (Manager manager in this._managers)
			{
				manager.Dispose();
			}
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0002C7BC File Offset: 0x0002A9BC
		private void OnLoginStateChanged(LoginState state)
		{
			if (state == LoginState.LoggedIn)
			{
				this.SubSystemConnect();
			}
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0002C7E4 File Offset: 0x0002A9E4
		public void FatalError(string error)
		{
			Debug.LogError("Sparx Fatal Error: " + error, new object[0]);
			bool flag = this.State == HubState.Connected;
			this.State = HubState.Idle;
			if (this.Config.LoginConfig.Listener != null)
			{
				if (flag)
				{
					this.Config.LoginConfig.Listener.OnDisconnected(error);
				}
				else
				{
					bool isSilentLoginFlow = this.LoginManager.IsSilentLoginFlow;
					this.Config.LoginConfig.Listener.OnLoginFailed(error, isSilentLoginFlow, true);
				}
				this.Config.LoginConfig.Listener.EnableInput(true);
			}
			this.SubSystemDisconnect(false);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0002C890 File Offset: 0x0002AA90
		public void Disconnect(bool isLogout)
		{
			this.State = HubState.Idle;
			if (this.Config.LoginConfig.Listener != null)
			{
				this.Config.LoginConfig.Listener.OnDisconnected(string.Empty);
			}
			this.SubSystemDisconnect(isLogout);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0002C8DC File Offset: 0x0002AADC
		private void SubSystemConnect()
		{
			Debug.Log("SparxHub: SubSystemConnect", new object[0]);
			this.Config.LoginConfig.Listener.EnableInput(false);
			this.State = HubState.Connecting;
			foreach (SubSystem subSystem in this._subsystems)
			{
				subSystem.State = SubSystemState.Connecting;
				subSystem.Connect();
			}
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0002C978 File Offset: 0x0002AB78
		private void SubSystemConnecting()
		{
			bool flag = true;
			foreach (SubSystem subSystem in this._subsystems)
			{
				switch (subSystem.State)
				{
				case SubSystemState.Disconnected:
				case SubSystemState.Connecting:
					flag = false;
					break;
				case SubSystemState.Error:
					this.FatalError(Localizer.GetString("ID_SPARX_ERROR_NOT_CONNECTED"));
					return;
				}
			}
			if (flag)
			{
				Debug.Log("SparxHub: SubSystemConnected", new object[0]);
				this.State = HubState.Connected;
				this.ApiEndPoint.StartKeepAlive();
				if (this.Config.LoginConfig.Listener != null)
				{
					this.Config.LoginConfig.Listener.OnLoggedIn();
				}
				foreach (Manager manager in this._managers)
				{
					manager.OnLoggedIn();
				}
			}
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0002CAC8 File Offset: 0x0002ACC8
		private void SubSystemUpdate()
		{
			bool flag = this.State != HubState.Idle;
			foreach (Updatable updatable in this._update)
			{
				if (updatable.UpdateOffline || flag)
				{
					updatable.Update();
				}
			}
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0002CB4C File Offset: 0x0002AD4C
		private void SubSystemDisconnect(bool isLogout)
		{
			Debug.Log("SparxHub: SubSystemDisconnect", new object[0]);
			foreach (SubSystem subSystem in this._subsystems)
			{
				subSystem.Disconnect(isLogout);
				subSystem.State = SubSystemState.Disconnected;
			}
			this.ApiEndPoint.StopKeepAlive();
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0002CBD4 File Offset: 0x0002ADD4
		private void Update()
		{
			this.SubSystemUpdate();
			HubState state = this.State;
			if (state == HubState.Connecting)
			{
				this.SubSystemConnecting();
			}
			if (this.OnUpdate != null)
			{
				this.OnUpdate();
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0002CC1C File Offset: 0x0002AE1C
		private void Awake()
		{
			Hub.Instance = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0002CC30 File Offset: 0x0002AE30
		private void OnApplicationPause(bool pause)
		{
			if (this.Config.BackgroundOnPause && pause)
			{
				foreach (Manager manager in this._managers)
				{
					manager.OnEnteredBackground();
				}
				this._wasLoggedIn = this.State == HubState.Connected;
				this._enteredBackground = Time.Now;
				this.ApiEndPoint.StopKeepAlive();
			}
			else if (this.Config.BackgroundOnPause && !pause)
			{
				foreach (Manager manager2 in this._managers)
				{
					manager2.OnEnteredForeground();
				}
				if (this._enteredBackground == 0)
				{
					return;
				}
				int num = Time.Since(this._enteredBackground);
				Debug.Log("since: " + num, new object[0]);
				Debug.Log("reachability: " + Application.internetReachability, new object[0]);
				Debug.Log("_wasLoggedIn:" + this._wasLoggedIn, new object[0]);
				if (this._wasLoggedIn)
				{
					Request request = this.ApiEndPoint.Post("/util/ping");
					if (this.Config.AppPauseListener != null)
					{
						this.Config.AppPauseListener.OnWaitingForPing();
					}
					this.ApiEndPoint.Service(request, delegate(Response r)
					{
						if (r.sucessful)
						{
							Debug.Log("ping is ok!", new object[0]);
							this.ApiEndPoint.StartKeepAlive();
						}
						else
						{
							Debug.Log("Relogin", new object[0]);
							this.Disconnect(false);
							this.LoginManager.Login(false);
						}
						if (this.Config.AppPauseListener != null)
						{
							this.Config.AppPauseListener.OnPingReceived();
						}
					});
				}
				this._enteredBackground = 0;
			}
		}

		// Token: 0x040005A9 RID: 1449
		private List<Manager> _managers = new List<Manager>();

		// Token: 0x040005AA RID: 1450
		private List<SubSystem> _subsystems = new List<SubSystem>();

		// Token: 0x040005AB RID: 1451
		private List<Updatable> _update = new List<Updatable>();

		// Token: 0x040005AC RID: 1452
		private bool _wasLoggedIn;

		// Token: 0x040005AD RID: 1453
		private int _enteredBackground;
	}
}
