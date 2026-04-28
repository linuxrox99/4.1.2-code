using System;
using System.IO;

namespace tar_cs
{
	// Token: 0x02000307 RID: 775
	internal class DataWriter : IArchiveDataWriter
	{
		// Token: 0x0600165E RID: 5726 RVA: 0x00069E48 File Offset: 0x00068048
		public DataWriter(Stream data, long dataSizeInBytes)
		{
			this.size = dataSizeInBytes;
			this.remainingBytes = this.size;
			this.stream = data;
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x00069E74 File Offset: 0x00068074
		public int Write(byte[] buffer, int count)
		{
			if (this.remainingBytes == 0L)
			{
				this.canWrite = false;
				return -1;
			}
			int num;
			if (this.remainingBytes - (long)count < 0L)
			{
				num = (int)this.remainingBytes;
			}
			else
			{
				num = count;
			}
			this.stream.Write(buffer, 0, num);
			this.remainingBytes -= (long)num;
			return num;
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001660 RID: 5728 RVA: 0x00069ED4 File Offset: 0x000680D4
		public bool CanWrite
		{
			get
			{
				return this.canWrite;
			}
		}

		// Token: 0x04000ECF RID: 3791
		private readonly long size;

		// Token: 0x04000ED0 RID: 3792
		private long remainingBytes;

		// Token: 0x04000ED1 RID: 3793
		private bool canWrite = true;

		// Token: 0x04000ED2 RID: 3794
		private readonly Stream stream;
	}
}
