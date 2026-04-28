using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001AD RID: 429
	public class NetworkNull : Network
	{
		// Token: 0x06000D17 RID: 3351 RVA: 0x00038C0C File Offset: 0x00036E0C
		public override void Connect(string url, uint connId)
		{
			this._connId = connId;
			base.DispatchConnect();
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x00038C1C File Offset: 0x00036E1C
		public override void Disconnect(bool now)
		{
			base.DispatchDisconnect(string.Empty);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00038C2C File Offset: 0x00036E2C
		public override void SendTo(uint playerId, Packet packet)
		{
			if (playerId == 0U)
			{
				if (packet.Channel == Channel.Manager_Reliable)
				{
					string utf8Data = packet.Utf8Data;
					string text = utf8Data;
					int num = utf8Data.IndexOf(':');
					object obj = null;
					if (num >= 0)
					{
						text = utf8Data.Substring(0, num);
						try
						{
							obj = JSON.Parse(utf8Data.Substring(num + 1));
						}
						catch
						{
						}
					}
					this.HandleGameCommand(text, obj);
				}
			}
			else if (playerId == this._connId)
			{
				base.DispatchReceive(playerId, packet);
			}
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00038CC8 File Offset: 0x00036EC8
		public override void Broadcast(Packet packet)
		{
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00038CCC File Offset: 0x00036ECC
		public override void Update()
		{
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x00038CD0 File Offset: 0x00036ED0
		private Hashtable CreateLocalPlayer()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = Hub.Instance.LoginManager.LocalUserId.ToString();
			hashtable["id"] = this._connId;
			return hashtable;
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x00038D1C File Offset: 0x00036F1C
		private void HandleGameCommand(string message, object payload)
		{
			switch (message)
			{
			case "hello":
				this.ReturnGameCommand("roster", new ArrayList { this.CreateLocalPlayer() });
				break;
			case "start":
				this.ReturnGameCommand(message, payload);
				break;
			case "ai":
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(this.CreateLocalPlayer());
				IEnumerator enumerator = AOT.GetEnumerator(payload);
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					arrayList.Add(obj);
				}
				this.ReturnGameCommand("roster", arrayList);
				break;
			}
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00038E1C File Offset: 0x0003701C
		private void ReturnGameCommand(string message, object payload)
		{
			string text = message;
			if (payload != null)
			{
				text = text + ":" + JSON.Stringify(payload);
			}
			base.DispatchReceive(0U, new Packet(Channel.Manager_Reliable, text));
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x00038E54 File Offset: 0x00037054
		public override NetworkStats Stats
		{
			get
			{
				return default(NetworkStats);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x00038E6C File Offset: 0x0003706C
		public override bool IsLocal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000761 RID: 1889
		private uint _connId;
	}
}
