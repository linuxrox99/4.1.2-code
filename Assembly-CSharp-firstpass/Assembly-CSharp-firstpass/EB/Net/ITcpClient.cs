using System;

namespace EB.Net
{
	// Token: 0x020000CC RID: 204
	public interface ITcpClient
	{
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000619 RID: 1561
		NetworkFailure Error { get; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600061A RID: 1562
		// (set) Token: 0x0600061B RID: 1563
		int ReadTimeout { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600061C RID: 1564
		// (set) Token: 0x0600061D RID: 1565
		int WriteTimeout { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600061E RID: 1566
		DateTime LastTime { get; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600061F RID: 1567
		bool Connected { get; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000620 RID: 1568
		bool DataAvailable { get; }

		// Token: 0x06000621 RID: 1569
		bool Connect(string host, int port, int connectTimeout);

		// Token: 0x06000622 RID: 1570
		void Close();

		// Token: 0x06000623 RID: 1571
		int Read(byte[] buffer, int index, int count);

		// Token: 0x06000624 RID: 1572
		void Write(byte[] buffer, int index, int count);
	}
}
