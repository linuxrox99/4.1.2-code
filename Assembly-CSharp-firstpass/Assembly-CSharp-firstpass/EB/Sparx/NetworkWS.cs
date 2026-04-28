using System;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x020001AE RID: 430
	public class NetworkWS : Network
	{
		// Token: 0x06000D21 RID: 3361 RVA: 0x00038E70 File Offset: 0x00037070
		public NetworkWS()
		{
			this._deferred = new Deferred(4);
			this._sendBuffer = new Buffer(65536);
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00038EA0 File Offset: 0x000370A0
		public override void Dispose()
		{
			this._deferred.Dispose();
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
			base.Dispose();
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x00038EDC File Offset: 0x000370DC
		public override void Update()
		{
			this._deferred.Dispatch();
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00038EEC File Offset: 0x000370EC
		public override void Connect(string url, uint connId)
		{
			Debug.Log("Connecting to " + url, new object[0]);
			byte[] bytes = BitConverter.GetBytes(connId);
			this._socket = new WebSocket();
			this._socket.OnData += this.OnSocketReceive;
			this._socket.OnConnect += this.OnSocketConnect;
			this._socket.OnError += this.OnSocketError;
			this._socket.PingTimeout = 5000;
			this._socket.ConnectAsync(new Uri(url), "io.sparx.game", bytes);
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x00038F90 File Offset: 0x00037190
		public override void Disconnect(bool now)
		{
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
			base.DispatchDisconnect(string.Empty);
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x00038FC8 File Offset: 0x000371C8
		public override void SendTo(uint playerId, Packet packet)
		{
			this._sendBuffer.Reset();
			byte b = (byte)((Channel)15 & packet.Channel);
			if (playerId != 0U)
			{
				b |= 64;
				this._sendBuffer.WriteByte(b);
				this._sendBuffer.WriteUInt32LE(playerId);
			}
			else
			{
				this._sendBuffer.WriteByte(b);
			}
			this._sendBuffer.WriteBuffer(packet.Data);
			if (this._socket != null)
			{
				this._socket.SendBinary(this._sendBuffer);
			}
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x00039050 File Offset: 0x00037250
		public override void Broadcast(Packet packet)
		{
			this._sendBuffer.Reset();
			byte b = (byte)((Channel)15 & packet.Channel);
			b |= 128;
			this._sendBuffer.WriteByte(b);
			this._sendBuffer.WriteBuffer(packet.Data);
			if (this._socket != null)
			{
				this._socket.SendBinary(this._sendBuffer);
			}
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x000390B8 File Offset: 0x000372B8
		private void OnSocketError(string error)
		{
			Debug.LogError("Socket error!: " + error, new object[0]);
			this._deferred.Defer(new Action<string>(base.DispatchError), new object[] { "ID_SPARX_ERROR_LOST_CONNECT" });
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x000390F8 File Offset: 0x000372F8
		private void OnSocketConnect()
		{
			Debug.Log("NetworkWS: Connected", new object[0]);
			this._deferred.Defer(new Action(base.DispatchConnect), new object[0]);
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00039128 File Offset: 0x00037328
		private void OnSocketReceive(byte[] data)
		{
			try
			{
				Buffer buffer = new Buffer(data, false);
				byte b = buffer.ReadByte();
				byte b2 = b & 15;
				uint num = 0U;
				if ((b & 64) != 0)
				{
					num = buffer.ReadUInt32LE();
				}
				Buffer buffer2 = buffer.Remaining();
				Packet packet = new Packet((Channel)b2, buffer2);
				this._deferred.Defer(new Action<uint, Packet>(base.DispatchReceive), new object[] { num, packet });
			}
			catch (Exception ex)
			{
				this._deferred.Defer(new Action<string>(base.DispatchError), new object[] { "error occured decoding packet : " + ex.ToString() });
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x000391F4 File Offset: 0x000373F4
		public override NetworkStats Stats
		{
			get
			{
				return default(NetworkStats);
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x0003920C File Offset: 0x0003740C
		public override bool IsLocal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000763 RID: 1891
		private WebSocket _socket;

		// Token: 0x04000764 RID: 1892
		private Deferred _deferred;

		// Token: 0x04000765 RID: 1893
		private Buffer _sendBuffer;

		// Token: 0x020001AF RID: 431
		private enum PacketMask
		{
			// Token: 0x04000767 RID: 1895
			None,
			// Token: 0x04000768 RID: 1896
			Broadcast = 128,
			// Token: 0x04000769 RID: 1897
			Player = 64,
			// Token: 0x0400076A RID: 1898
			Channel = 15
		}
	}
}
