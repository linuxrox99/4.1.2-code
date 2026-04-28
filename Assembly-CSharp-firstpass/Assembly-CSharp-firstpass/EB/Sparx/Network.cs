using System;

namespace EB.Sparx
{
	// Token: 0x020001AB RID: 427
	public abstract class Network : IDisposable
	{
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000CFE RID: 3326 RVA: 0x00038A1C File Offset: 0x00036C1C
		// (remove) Token: 0x06000CFF RID: 3327 RVA: 0x00038A38 File Offset: 0x00036C38
		public event Action OnConnect;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000D00 RID: 3328 RVA: 0x00038A54 File Offset: 0x00036C54
		// (remove) Token: 0x06000D01 RID: 3329 RVA: 0x00038A70 File Offset: 0x00036C70
		public event Action<string> OnDisconnect;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000D02 RID: 3330 RVA: 0x00038A8C File Offset: 0x00036C8C
		// (remove) Token: 0x06000D03 RID: 3331 RVA: 0x00038AA8 File Offset: 0x00036CA8
		public event Action<string> OnError;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000D04 RID: 3332 RVA: 0x00038AC4 File Offset: 0x00036CC4
		// (remove) Token: 0x06000D05 RID: 3333 RVA: 0x00038AE0 File Offset: 0x00036CE0
		public event Action<uint, Packet> OnReceive;

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000D06 RID: 3334
		public abstract NetworkStats Stats { get; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000D07 RID: 3335
		public abstract bool IsLocal { get; }

		// Token: 0x06000D08 RID: 3336
		public abstract void Connect(string url, uint connId);

		// Token: 0x06000D09 RID: 3337
		public abstract void Disconnect(bool now);

		// Token: 0x06000D0A RID: 3338
		public abstract void SendTo(uint playerId, Packet packet);

		// Token: 0x06000D0B RID: 3339
		public abstract void Broadcast(Packet packet);

		// Token: 0x06000D0C RID: 3340
		public abstract void Update();

		// Token: 0x06000D0D RID: 3341 RVA: 0x00038AFC File Offset: 0x00036CFC
		public virtual void Dispose()
		{
			this.OnConnect = null;
			this.OnDisconnect = null;
			this.OnError = null;
			this.OnReceive = null;
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x00038B1C File Offset: 0x00036D1C
		protected void DispatchConnect()
		{
			if (this.OnConnect != null)
			{
				this.OnConnect();
			}
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x00038B34 File Offset: 0x00036D34
		protected void DispatchDisconnect(string reason)
		{
			if (this.OnDisconnect != null)
			{
				this.OnDisconnect(reason);
			}
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x00038B50 File Offset: 0x00036D50
		protected void DispatchError(string error)
		{
			if (this.OnError != null)
			{
				this.OnError(error);
			}
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00038B6C File Offset: 0x00036D6C
		protected void DispatchReceive(uint playerId, Packet packet)
		{
			if (this.OnReceive != null)
			{
				this.OnReceive(playerId, packet);
			}
		}

		// Token: 0x04000758 RID: 1880
		public const uint HostId = 0U;

		// Token: 0x04000759 RID: 1881
		public const uint BroadcastId = 4294967295U;

		// Token: 0x0400075A RID: 1882
		public const uint NpcId = 10U;

		// Token: 0x0400075B RID: 1883
		public const uint NpcIdLast = 20U;
	}
}
