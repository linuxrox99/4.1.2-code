using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000164 RID: 356
	public class GameManager : SubSystem, Updatable
	{
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x00030C00 File Offset: 0x0002EE00
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x00030C08 File Offset: 0x0002EE08
		public MasterServer[] MasterServers { get; private set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x00030C14 File Offset: 0x0002EE14
		public MasterServer BestMasterServer
		{
			get
			{
				if (this.MasterServers.Length > 0)
				{
					return this.MasterServers[0];
				}
				return null;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x00030C30 File Offset: 0x0002EE30
		// (set) Token: 0x06000A84 RID: 2692 RVA: 0x00030C38 File Offset: 0x0002EE38
		public Game Game { get; private set; }

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x00030C44 File Offset: 0x0002EE44
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00030C48 File Offset: 0x0002EE48
		public override void Initialize(Config config)
		{
			this._config = config.GameManagerConfig;
			this._api = new GameManagerAPI(base.Hub.ApiEndPoint);
			this.MasterServers = new MasterServer[0];
			NetworkFactory.Register("null", typeof(NetworkNull));
			NetworkFactory.Register("ws", typeof(NetworkWS));
			NetworkFactory.Register("wss", typeof(NetworkWS));
			BugReport.OnBugReport += this.OnCrash;
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00030CD0 File Offset: 0x0002EED0
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			ArrayList arrayList = Dot.Array("master", base.Hub.LoginManager.LoginData, null);
			if (arrayList != null)
			{
				this.OnGetMasterServers(null, this._api.ParseMasterServers(arrayList));
			}
			else
			{
				this.RefreshMasterServerList();
			}
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00030D24 File Offset: 0x0002EF24
		public void Update()
		{
			if (this.Game != null)
			{
				this.Game.Update();
				if (this._config.Listener != null)
				{
					this._config.Listener.OnUpdate(this.Game);
				}
			}
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00030D70 File Offset: 0x0002EF70
		public override void Disconnect(bool isLogout)
		{
			if (!isLogout && this.Game != null && this.Game.Network.IsLocal)
			{
				return;
			}
			this.DestroyGameInternal(string.Empty);
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00030DB0 File Offset: 0x0002EFB0
		private void OnCrash()
		{
			if (this.Game != null)
			{
				this.Game.Disconnect(true);
			}
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00030DCC File Offset: 0x0002EFCC
		public override void Dispose()
		{
			this._api.Dispose();
			if (this.Game != null)
			{
				this.Game.Dispose();
			}
			base.Dispose();
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00030E00 File Offset: 0x0002F000
		public MasterServer GetMasterServer(string name)
		{
			foreach (MasterServer masterServer in this.MasterServers)
			{
				if (masterServer.Name == name)
				{
					return masterServer;
				}
			}
			return null;
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00030E40 File Offset: 0x0002F040
		public void ListGames(MasterServer server, Hashtable attributes, Action complete)
		{
			this._api.ListGames(server, attributes, delegate(string err, MasterServerGame[] games)
			{
				if (string.IsNullOrEmpty(err))
				{
					server.Games = games;
				}
				if (complete != null)
				{
					complete();
				}
			});
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00030E80 File Offset: 0x0002F080
		public void FindGame(GameManager.FindGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
			{
				pars.PlayerAttributes["ping"] = walk.Server.Ping;
				this._api.FindGame(walk.Server, pars.SearchAttributes, pars.PlayerAttributes, new Action<string, object>(walk.OnResult));
			});
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00030EC8 File Offset: 0x0002F0C8
		public void FindOrCreateGame(GameManager.FindOrCreateGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
			{
				pars.PlayerAttributes["ping"] = walk.Server.Ping;
				this._api.FindOrCreateGame(walk.Server, pars.SearchAttributes, pars.MaxPlayers, pars.ResetAttributes, pars.PlayerAttributes, new Action<string, object>(walk.OnResult));
			});
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00030F10 File Offset: 0x0002F110
		public void DestroyGameSoon(string err)
		{
			Coroutines.NextFrame(delegate
			{
				this.DestroyGameInternal(err);
			});
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00030F44 File Offset: 0x0002F144
		private void DestroyGameInternal(string error)
		{
			if (this.Game != null)
			{
				this._config.Listener.OnLeaveGame(this.Game, error);
				this.Game.Dispose();
				this.Game = null;
			}
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00030F88 File Offset: 0x0002F188
		public void LeaveGame()
		{
			if (this.Game != null)
			{
				this.Game.Disconnect(false);
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00030FA4 File Offset: 0x0002F1A4
		public void RefreshMasterServerList()
		{
			this._api.GetMasterServers(new Action<string, MasterServer[]>(this.OnGetMasterServers));
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00030FC0 File Offset: 0x0002F1C0
		public Game CreateLocalGame(GameManager.LocalCreateGameParams pars)
		{
			this.OnJoinGameResult(string.Empty, new Hashtable
			{
				{ "connId", 1 },
				{ "gameId", 1 },
				{ "url", "null://locahost" }
			});
			this.Game.SetAttributes(pars.Attributes);
			this.Game.SetAttributes(pars.CampaignAttributes);
			this.Game.HostPlayer.Update(new Hashtable { { "attributes", pars.PlayerAttributes } });
			if (pars.AIPlayers != null)
			{
				this.Game.SendGameCommand(0U, "ai", pars.AIPlayers);
			}
			return this.Game;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00031088 File Offset: 0x0002F288
		public void CreateOrJoinPrivateGame(string key, GameManager.CreateGameParams pars)
		{
			this._api.FindPrivateGame(key, delegate(string error, Hashtable game)
			{
				if (!string.IsNullOrEmpty(error))
				{
					this._config.Listener.OnJoinGameFailed(error);
					return;
				}
				long num = Dot.Long("gameId", game, 0L);
				string text = Dot.String("master", game, string.Empty);
				if (num <= 0L)
				{
					new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers walk)
					{
						pars.PlayerAttributes["ping"] = walk.Server.Ping;
						this._api.ResetServer(walk.Server, pars.MaxPlayers, pars.Attributes, pars.PlayerAttributes, key, new Action<string, object>(walk.OnResult));
					});
					return;
				}
				MasterServer masterServer = this.GetMasterServer(text);
				if (masterServer == null)
				{
					this._config.Listener.OnJoinGameFailed(Localizer.GetString("ID_SPARX_ERROR_MASTER_SERVER_UNKNOWN"));
					return;
				}
				this._api.JoinGame(masterServer, num, pars.PlayerAttributes, new Action<string, object>(this.OnJoinGameResult));
			});
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x000310D0 File Offset: 0x0002F2D0
		public void CreateGame(MasterServer server, GameManager.CreateGameParams pars)
		{
			new GameManager.WalkServers(this.MasterServers, new Action<string, object>(this.OnJoinGameResult), delegate(GameManager.WalkServers obj)
			{
				this._api.ResetServer(obj.Server, pars.MaxPlayers, pars.Attributes, pars.PlayerAttributes, null, new Action<string, object>(obj.OnResult));
			});
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00031118 File Offset: 0x0002F318
		public void JoinGame(MasterServer server, GameManager.JoinGameParams pars)
		{
			this._api.JoinGame(server, pars.GameId, pars.PlayerAttributes, new Action<string, object>(this.OnJoinGameResult));
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0003114C File Offset: 0x0002F34C
		private void OnJoinGameResult(string err, object result)
		{
			long num = Dot.Long("gameId", result, 0L);
			if (!string.IsNullOrEmpty(err) || num == 0L)
			{
				Debug.LogError("Join game (" + num.ToString() + ") failed: " + err, new object[0]);
				if (!Localizer.GetString(err, out err))
				{
					err = Localizer.GetString("ID_SPARX_ERROR_JOIN_GAME");
				}
				this._config.Listener.OnJoinGameFailed(err);
				return;
			}
			Debug.Log("Connecting to game", new object[0]);
			this.Game = new Game(new GameParams(result)
			{
				Listener = this._config.Listener
			});
			this.Game.Connect();
			this._api.DisconnectEndPoints();
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00031210 File Offset: 0x0002F410
		private void OnGetMasterServers(string error, MasterServer[] list)
		{
			if (!string.IsNullOrEmpty(error) || list.Length == 0)
			{
				Debug.LogError("Failed to get master server list!", new object[0]);
				base.FatalError(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"));
				return;
			}
			base.State = SubSystemState.Connected;
			if (this._config.PingEnabled)
			{
				this.MasterServers = list;
				this._pingsRemaining = this.MasterServers.Length;
				foreach (MasterServer masterServer in this.MasterServers)
				{
					this._api.PingMasterServer(masterServer, new Action<string, MasterServer>(this.OnPingResult));
				}
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x000312C0 File Offset: 0x0002F4C0
		private void OnPingResult(string error, MasterServer server)
		{
			Debug.Log("Ping Result: " + server, new object[0]);
			this._pingsRemaining--;
			if (this._pingsRemaining == 0)
			{
				Debug.Log("Ping complete", new object[0]);
				Array.Sort<MasterServer>(this.MasterServers, (MasterServer m1, MasterServer m2) => m1.CompareTo(m2));
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0003133C File Offset: 0x0002F53C
		private void OnListGames(string error, MasterServerGame[] result)
		{
			Debug.Log("OnListGames {0}, {1}", new object[] { error, result });
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00031358 File Offset: 0x0002F558
		public override void OnEnteredBackground()
		{
			if (this.Game != null && !this.Game.Network.IsLocal)
			{
				Debug.LogError("Entered Background, disconnecting game", new object[0]);
				this.Game.Disconnect(true);
			}
		}

		// Token: 0x04000631 RID: 1585
		private GameManagerAPI _api;

		// Token: 0x04000632 RID: 1586
		private GameManagerConfig _config;

		// Token: 0x04000633 RID: 1587
		private int _pingsRemaining;

		// Token: 0x02000165 RID: 357
		public struct CreateGameParams
		{
			// Token: 0x04000637 RID: 1591
			public int MaxPlayers;

			// Token: 0x04000638 RID: 1592
			public Hashtable Attributes;

			// Token: 0x04000639 RID: 1593
			public Hashtable PlayerAttributes;
		}

		// Token: 0x02000166 RID: 358
		public struct LocalCreateGameParams
		{
			// Token: 0x06000A9E RID: 2718 RVA: 0x000313B0 File Offset: 0x0002F5B0
			public void AddAIPlayer(Hashtable attributes)
			{
				if (this.AIPlayers == null)
				{
					this.AIPlayers = new ArrayList();
				}
				Hashtable hashtable = new Hashtable();
				hashtable["uid"] = Hub.Instance.LoginManager.LocalUserId;
				hashtable["id"] = (long)this.AIPlayers.Count + 10L;
				hashtable["attributes"] = attributes;
				this.AIPlayers.Add(hashtable);
			}

			// Token: 0x0400063A RID: 1594
			public Hashtable Attributes;

			// Token: 0x0400063B RID: 1595
			public Hashtable PlayerAttributes;

			// Token: 0x0400063C RID: 1596
			public ArrayList AIPlayers;

			// Token: 0x0400063D RID: 1597
			public Hashtable CampaignAttributes;
		}

		// Token: 0x02000167 RID: 359
		public struct JoinGameParams
		{
			// Token: 0x0400063E RID: 1598
			public long GameId;

			// Token: 0x0400063F RID: 1599
			public Hashtable PlayerAttributes;
		}

		// Token: 0x02000168 RID: 360
		public struct FindGameParams
		{
			// Token: 0x04000640 RID: 1600
			public Hashtable SearchAttributes;

			// Token: 0x04000641 RID: 1601
			public Hashtable PlayerAttributes;
		}

		// Token: 0x02000169 RID: 361
		public struct FindOrCreateGameParams
		{
			// Token: 0x04000642 RID: 1602
			public int MaxPlayers;

			// Token: 0x04000643 RID: 1603
			public Hashtable SearchAttributes;

			// Token: 0x04000644 RID: 1604
			public Hashtable ResetAttributes;

			// Token: 0x04000645 RID: 1605
			public Hashtable PlayerAttributes;
		}

		// Token: 0x0200016A RID: 362
		private class WalkServers
		{
			// Token: 0x06000A9F RID: 2719 RVA: 0x0003142C File Offset: 0x0002F62C
			public WalkServers(MasterServer[] servers, Action<string, object> onDone, Action<GameManager.WalkServers> onNext)
			{
				this._onDone = onDone;
				this._onNext = onNext;
				this._servers = servers;
				this._index = 0;
				this.Next(string.Empty);
			}

			// Token: 0x17000152 RID: 338
			// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x0003145C File Offset: 0x0002F65C
			public MasterServer Server
			{
				get
				{
					return this._servers[this._index];
				}
			}

			// Token: 0x06000AA1 RID: 2721 RVA: 0x0003146C File Offset: 0x0002F66C
			public void OnResult(string err, object result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					this._index++;
					this.Next(err);
				}
				else
				{
					this._onDone(err, result);
				}
			}

			// Token: 0x06000AA2 RID: 2722 RVA: 0x000314AC File Offset: 0x0002F6AC
			private void Next(string err)
			{
				if (this._index < this._servers.Length)
				{
					this._onNext(this);
				}
				else
				{
					if (string.IsNullOrEmpty(err))
					{
						err = "ID_SPARX_ERROR_NOFREEGAMES";
					}
					this._onDone(err, null);
				}
			}

			// Token: 0x04000646 RID: 1606
			private Action<string, object> _onDone;

			// Token: 0x04000647 RID: 1607
			private Action<GameManager.WalkServers> _onNext;

			// Token: 0x04000648 RID: 1608
			private MasterServer[] _servers;

			// Token: 0x04000649 RID: 1609
			private int _index;
		}
	}
}
