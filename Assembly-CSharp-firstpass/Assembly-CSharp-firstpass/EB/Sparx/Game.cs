using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001A6 RID: 422
	public class Game : IDisposable
	{
		// Token: 0x06000CD2 RID: 3282 RVA: 0x00037F60 File Offset: 0x00036160
		public Game(GameParams pars)
		{
			this._pars = pars;
			this._network = NetworkFactory.Create(pars.Url);
			this._network.OnConnect += this.OnNetworkConnect;
			this._network.OnError += this.OnNetworkError;
			this._network.OnReceive += this.OnNetworkReceive;
			this._network.OnDisconnect += this.OnNetworkDisconnect;
			Screen.sleepTimeout = -1;
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x00038010 File Offset: 0x00036210
		public Player LocalPlayer
		{
			get
			{
				return this._local;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x00038018 File Offset: 0x00036218
		public Player HostPlayer
		{
			get
			{
				return (this._players.Count <= 0) ? null : this._players[0];
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x00038040 File Offset: 0x00036240
		public List<Player> Players
		{
			get
			{
				return this._players;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x00038048 File Offset: 0x00036248
		public Hashtable Attributes
		{
			get
			{
				return this._attributes;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x00038050 File Offset: 0x00036250
		public bool Connected
		{
			get
			{
				return this._sentJoin;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x00038058 File Offset: 0x00036258
		public long Id
		{
			get
			{
				return this._pars.GameId;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00038068 File Offset: 0x00036268
		public bool IsHost
		{
			get
			{
				return this._local != null && this._local.IsHost;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x00038088 File Offset: 0x00036288
		public bool Started
		{
			get
			{
				return this._started;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x00038090 File Offset: 0x00036290
		public string PrivateKey
		{
			get
			{
				return this._privateKey;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x00038098 File Offset: 0x00036298
		public bool IsPrivate
		{
			get
			{
				return !string.IsNullOrEmpty(this._privateKey);
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x000380A8 File Offset: 0x000362A8
		public NetworkStats Stats
		{
			get
			{
				return this._network.Stats;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x000380B8 File Offset: 0x000362B8
		public Network Network
		{
			get
			{
				return this._network;
			}
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x000380C0 File Offset: 0x000362C0
		public void Connect()
		{
			this._network.Connect(this._pars.Url, this._pars.ConnId);
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x000380E4 File Offset: 0x000362E4
		public void Update()
		{
			this._network.Update();
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x000380F4 File Offset: 0x000362F4
		public void Disconnect(bool now)
		{
			this._wantDisconnect = true;
			this._network.Disconnect(now);
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0003810C File Offset: 0x0003630C
		public void LeaveGame(string message)
		{
			this._disconnectMessage = message;
			this.Disconnect(false);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0003811C File Offset: 0x0003631C
		public void Dispose()
		{
			this._network.Dispose();
			Screen.sleepTimeout = -2;
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00038130 File Offset: 0x00036330
		public virtual void Start()
		{
			if (this.IsHost && !this._started && !this._sentStart)
			{
				this._sentStart = true;
				this.SendGameCommand(0U, "start", null);
			}
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00038168 File Offset: 0x00036368
		public virtual void End()
		{
			if (this.IsHost && this._started && !this._sentEnd)
			{
				this._sentEnd = true;
				this.SendGameCommand(0U, "end", null);
			}
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x000381A0 File Offset: 0x000363A0
		public Player GetPlayer(uint playerId)
		{
			foreach (Player player in this._players)
			{
				if (player.PlayerId == playerId)
				{
					return player;
				}
			}
			return null;
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00038218 File Offset: 0x00036418
		public Player GetPlayer(Id userId)
		{
			foreach (Player player in this._players)
			{
				if (player.UserId == userId)
				{
					return player;
				}
			}
			return null;
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00038294 File Offset: 0x00036494
		public void SetAttributes(Hashtable values)
		{
			if (this.IsHost)
			{
				this.SendGameCommand(0U, "attributes", values);
				foreach (object obj in values)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					this._attributes[dictionaryEntry.Key] = dictionaryEntry.Value;
				}
			}
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00038328 File Offset: 0x00036528
		public void UpdatePlayerAttributes(Hashtable values)
		{
			if (this.LocalPlayer != null)
			{
				Dot.DeepCopy(values, this.LocalPlayer.Attributes);
			}
			this.SendGameCommand(0U, "playerattributes", values);
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x00038360 File Offset: 0x00036560
		public void SendTo(uint playerId, Channel channel, Buffer data)
		{
			Packet packet = new Packet(channel, data);
			this._network.SendTo(playerId, packet);
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x00038384 File Offset: 0x00036584
		public void Broadcast(Channel channel, Buffer data)
		{
			Packet packet = new Packet(channel, data);
			this._network.Broadcast(packet);
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x000383A8 File Offset: 0x000365A8
		public void SendGameCommand(uint playerId, string command, object data)
		{
			string text = command;
			if (data != null)
			{
				text = text + ":" + JSON.Stringify(data);
			}
			this._network.SendTo(playerId, new Packet(Channel.Manager_Reliable, text));
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x000383E4 File Offset: 0x000365E4
		public void KickPlayer(uint playerId)
		{
			if (this.IsHost)
			{
				this.SendGameCommand(0U, "kick", playerId);
			}
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00038404 File Offset: 0x00036604
		private void OnReceiveGameCommand(uint playerId, string command, object data)
		{
			Debug.Log("Got game command {0} {1}", new object[] { command, data });
			switch (command)
			{
			case "private":
				this._privateKey = data.ToString();
				break;
			case "attributes":
				if (data is Hashtable)
				{
					Debug.Log("Updating attributes", new object[0]);
					this._attributes = new Hashtable((Hashtable)data);
					if (this._sentJoin)
					{
						this._pars.Listener.OnAttributesUpdated(this);
					}
				}
				break;
			case "roster":
			{
				ArrayList arrayList = (ArrayList)data;
				List<Player> list = new List<Player>();
				List<Player> list2 = new List<Player>();
				List<Player> list3 = new List<Player>();
				foreach (object obj in arrayList)
				{
					Player player = new Player(obj);
					Player player2 = this.GetPlayer(player.PlayerId);
					if (player2 == null)
					{
						list2.Add(player);
					}
					else
					{
						player2.Update(obj);
						player = player2;
					}
					list.Add(player);
				}
				List<Player> players = this._players;
				this._players = list;
				foreach (Player player3 in players)
				{
					if (this.GetPlayer(player3.PlayerId) == null)
					{
						list3.Add(player3);
					}
				}
				for (int i = 0; i < this._players.Count; i++)
				{
					this._players[i].Index = i;
				}
				if (this._sentJoin)
				{
					foreach (Player player4 in list3)
					{
						this._pars.Listener.OnPlayerLeft(this, player4);
					}
					foreach (Player player5 in list2)
					{
						this._pars.Listener.OnPlayerJoined(this, player5);
					}
				}
				else
				{
					this._sentJoin = true;
					this._local = this.GetPlayer(this._pars.ConnId);
					this._pars.Listener.OnJoinedGame(this);
				}
				break;
			}
			case "start":
				this._sentEnd = false;
				this._started = true;
				this._pars.Listener.OnGameStarted(this);
				break;
			case "end":
				this._sentStart = false;
				this._started = false;
				this._pars.Listener.OnGameEnded(this);
				break;
			case "kick":
				this._disconnectMessage = "ID_SPARX_ERROR_GAME_KICKED";
				this.Disconnect(false);
				break;
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x000387F0 File Offset: 0x000369F0
		private void OnNetworkConnect()
		{
			Debug.Log("Network connected, sending hello", new object[0]);
			this.SendGameCommand(0U, "hello", null);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00038810 File Offset: 0x00036A10
		private void OnNetworkReceive(uint playerId, Packet packet)
		{
			switch (packet.Channel)
			{
			case Channel.Manager_Reliable:
			case Channel.Manager_Unreliable:
			{
				string text = packet.Utf8Data;
				object obj = null;
				int num = text.IndexOf(':');
				if (num > 0)
				{
					obj = JSON.Parse(text.Substring(num + 1));
					text = text.Substring(0, num);
				}
				this.OnReceiveGameCommand(playerId, text, obj);
				break;
			}
			case Channel.Game_Reliable:
			case Channel.Game_UnReliable:
			{
				Player player = this.GetPlayer(playerId);
				this._pars.Listener.OnReceive(this, player, packet);
				break;
			}
			}
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x000388A0 File Offset: 0x00036AA0
		private void OnNetworkDisconnect(string message)
		{
			Debug.Log("OnNetworkDisconnect: " + message, new object[0]);
			if (!string.IsNullOrEmpty(this._disconnectMessage))
			{
				message = Localizer.GetString(this._disconnectMessage);
			}
			else if (!this._wantDisconnect)
			{
				message = Localizer.GetString("ID_SPARX_ERROR_GAME_LOST_CONNECTION");
			}
			Hub.Instance.GameManager.DestroyGameSoon(message);
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0003890C File Offset: 0x00036B0C
		private void OnNetworkError(string error)
		{
			Debug.LogError("OnNetworkError: " + error, new object[0]);
			Hub.Instance.GameManager.DestroyGameSoon(error);
		}

		// Token: 0x0400073C RID: 1852
		private readonly GameParams _pars;

		// Token: 0x0400073D RID: 1853
		private Network _network;

		// Token: 0x0400073E RID: 1854
		private List<Player> _players = new List<Player>();

		// Token: 0x0400073F RID: 1855
		private Player _local;

		// Token: 0x04000740 RID: 1856
		private Hashtable _attributes = new Hashtable();

		// Token: 0x04000741 RID: 1857
		private bool _sentJoin;

		// Token: 0x04000742 RID: 1858
		private bool _sentStart;

		// Token: 0x04000743 RID: 1859
		private bool _sentEnd;

		// Token: 0x04000744 RID: 1860
		private bool _started;

		// Token: 0x04000745 RID: 1861
		private string _disconnectMessage = string.Empty;

		// Token: 0x04000746 RID: 1862
		private bool _wantDisconnect;

		// Token: 0x04000747 RID: 1863
		private string _privateKey;
	}
}
