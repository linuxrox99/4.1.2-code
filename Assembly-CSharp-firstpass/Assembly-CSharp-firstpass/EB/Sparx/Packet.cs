using System;

namespace EB.Sparx
{
	// Token: 0x020001AA RID: 426
	public class Packet
	{
		// Token: 0x06000CF5 RID: 3317 RVA: 0x000389A4 File Offset: 0x00036BA4
		public Packet(Channel channel, Buffer buffer)
		{
			this.Channel = channel;
			this.Data = buffer;
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x000389BC File Offset: 0x00036BBC
		public Packet(Channel channel, byte[] data)
			: this(channel, new Buffer(data, true))
		{
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x000389CC File Offset: 0x00036BCC
		public Packet(Channel channel, string message)
			: this(channel, Encoding.GetBytes(message))
		{
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x000389DC File Offset: 0x00036BDC
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x000389E4 File Offset: 0x00036BE4
		public Channel Channel { get; set; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x000389F0 File Offset: 0x00036BF0
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x000389F8 File Offset: 0x00036BF8
		public Buffer Data { get; set; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x00038A04 File Offset: 0x00036C04
		public string Utf8Data
		{
			get
			{
				return Encoding.GetString(this.Data);
			}
		}
	}
}
