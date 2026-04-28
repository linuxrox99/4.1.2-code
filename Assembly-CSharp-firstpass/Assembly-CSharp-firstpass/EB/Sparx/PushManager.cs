using System;
using System.Collections;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x02000185 RID: 389
	public class PushManager : SubSystem, Updatable
	{
		// Token: 0x06000BBC RID: 3004 RVA: 0x0003446C File Offset: 0x0003266C
		public override void Initialize(Config config)
		{
			this._api = new PushAPI(base.Hub.ApiEndPoint);
			this._deffered = new Deferred(4);
			this._url = null;
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00034498 File Offset: 0x00032698
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0003449C File Offset: 0x0003269C
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			Hashtable hashtable = Dot.Object("push", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnGetPushToken(null, hashtable);
			}
			else
			{
				this._api.GetPushToken(new Action<string, Hashtable>(this.OnGetPushToken));
			}
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x000344F8 File Offset: 0x000326F8
		public void Update()
		{
			this._deffered.Dispatch();
			if (!this._gotToken)
			{
				string androidToken = OtherLevelsSDK.androidToken;
				if (!string.IsNullOrEmpty(androidToken))
				{
					if (OtherLevelsPlugin.Instance != null)
					{
						OtherLevelsPlugin.Instance.deviceToken = androidToken;
					}
					this._gotToken = true;
				}
			}
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x00034550 File Offset: 0x00032750
		private void OnSentApplePushToken(string error)
		{
			if (!string.IsNullOrEmpty(error))
			{
				Debug.Log("failed to send push token  " + error, new object[0]);
			}
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00034574 File Offset: 0x00032774
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x000345A8 File Offset: 0x000327A8
		public override void Dispose()
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
			}
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x000345C0 File Offset: 0x000327C0
		private void SetupSocket()
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
			}
			this._socket = new WebSocket();
			this._socket.OnConnect += this.OnConnect;
			this._socket.OnError += this.OnError;
			this._socket.OnMessage += this.OnMessage;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00034634 File Offset: 0x00032834
		private void OnConnect()
		{
			this._deffered.Defer(new Action(delegate
			{
				if (this.OnConnected != null)
				{
					this.OnConnected();
				}
			}), new object[0]);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00034654 File Offset: 0x00032854
		public void SimpleRPC(string type, Hashtable args)
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(type);
			if (args != null)
			{
				arrayList.Add(args);
			}
			string text = JSON.Stringify(arrayList);
			if (this._socket != null)
			{
				this._socket.SendUTF8(text);
			}
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0003469C File Offset: 0x0003289C
		private void HandleMessage(string data)
		{
			try
			{
				object obj = JSON.Parse(data);
				string text = Dot.String("component", obj, string.Empty);
				string text2 = Dot.String("message", obj, string.Empty);
				object obj2 = Dot.Find("payload", obj);
				Manager manager = base.Hub.GetManager(text);
				if (manager != null)
				{
					manager.Async(text2, obj2);
				}
				else
				{
					Debug.LogError("Failed to find manager: " + text, new object[0]);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to parse async notification " + ex, new object[0]);
			}
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00034758 File Offset: 0x00032958
		private void OnMessage(string data)
		{
			this._deffered.Defer(new Action(delegate
			{
				this.HandleMessage(data);
			}), new object[0]);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00034798 File Offset: 0x00032998
		private void OnError(string error)
		{
			this._deffered.Defer(new Action(delegate
			{
				Debug.Log("Lost connect to push server: " + error, new object[0]);
				if (this.OnDisconnected != null)
				{
					this.OnDisconnected();
				}
				Coroutines.SetTimeout(delegate
				{
					this.ConnectWebsocket();
				}, 1000);
			}), new object[0]);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x000347D8 File Offset: 0x000329D8
		private void ConnectWebsocket()
		{
			if (base.State != SubSystemState.Connected)
			{
				return;
			}
			if (this._socket == null)
			{
				this.SetupSocket();
			}
			if (this._socket.State < WebSocketState.Connecting)
			{
				this._socket.ConnectAsync(this._url, Hub.Instance.Config.PushManagerConfig.Protocol, null);
			}
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0003483C File Offset: 0x00032A3C
		private void OnGetPushToken(string error, Hashtable result)
		{
			string text = Dot.String("websocket", result, string.Empty);
			if (!string.IsNullOrEmpty(text))
			{
				this._url = new Uri(text);
				base.State = SubSystemState.Connected;
				this.ConnectWebsocket();
			}
			else
			{
				base.State = SubSystemState.Error;
			}
		}

		// Token: 0x040006C3 RID: 1731
		public Action OnDisconnected;

		// Token: 0x040006C4 RID: 1732
		public Action OnConnected;

		// Token: 0x040006C5 RID: 1733
		private PushAPI _api;

		// Token: 0x040006C6 RID: 1734
		private WebSocket _socket;

		// Token: 0x040006C7 RID: 1735
		private Deferred _deffered;

		// Token: 0x040006C8 RID: 1736
		private Uri _url;

		// Token: 0x040006C9 RID: 1737
		private bool _gotToken;
	}
}
