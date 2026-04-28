using System;
using System.Collections.Generic;
using System.IO;

namespace tar_cs
{
	// Token: 0x0200030D RID: 781
	public class TarReader
	{
		// Token: 0x0600169F RID: 5791 RVA: 0x0006A85C File Offset: 0x00068A5C
		public TarReader(Stream tarredData)
		{
			this.inStream = tarredData;
			this.header = new UsTarHeader();
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060016A0 RID: 5792 RVA: 0x0006A894 File Offset: 0x00068A94
		public ITarHeader FileInfo
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x0006A89C File Offset: 0x00068A9C
		public void ReadToEnd(string destDirectory)
		{
			while (this.MoveNext(false))
			{
				string text = destDirectory + Path.DirectorySeparatorChar + this.FileInfo.FileName;
				string fileName = Path.GetFileName(text);
				string text2 = text.Remove(text.Length - fileName.Length);
				Directory.CreateDirectory(text2);
				using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write))
				{
					this.Read(fileStream);
				}
			}
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x0006A938 File Offset: 0x00068B38
		public void Read(Stream dataDestanation)
		{
			byte[] array;
			int num;
			while ((num = this.Read(out array)) != -1)
			{
				dataDestanation.Write(array, 0, num);
			}
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x0006A964 File Offset: 0x00068B64
		protected int Read(out byte[] buffer)
		{
			if (this.remainingBytesInFile == 0L)
			{
				buffer = null;
				return -1;
			}
			int i = -1;
			long num = this.remainingBytesInFile - 512L;
			if (num > 0L)
			{
				num = 512L;
			}
			else
			{
				i = 512 - (int)this.remainingBytesInFile;
				num = this.remainingBytesInFile;
			}
			int num2 = this.inStream.Read(this.dataBuffer, 0, (int)num);
			this.remainingBytesInFile -= (long)num2;
			if (this.inStream.CanSeek && i > 0)
			{
				this.inStream.Seek((long)i, SeekOrigin.Current);
			}
			else
			{
				while (i > 0)
				{
					this.inStream.ReadByte();
					i--;
				}
			}
			buffer = this.dataBuffer;
			return num2;
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x0006AA30 File Offset: 0x00068C30
		private static bool IsEmpty(IEnumerable<byte> buffer)
		{
			foreach (byte b in buffer)
			{
				if (b != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x0006AA98 File Offset: 0x00068C98
		public bool MoveNext(bool skipData)
		{
			if (this.remainingBytesInFile > 0L)
			{
				if (!skipData)
				{
					throw new TarException("You are trying to change file while not all the data from the previous one was read. If you do want to skip files use skipData parameter set to true.");
				}
				if (this.inStream.CanSeek)
				{
					long num = this.remainingBytesInFile % 512L;
					this.inStream.Seek(this.remainingBytesInFile + (512L - ((num != 0L) ? num : 512L)), SeekOrigin.Current);
				}
				else
				{
					byte[] array;
					while (this.Read(out array) != -1)
					{
					}
				}
			}
			byte[] bytes = this.header.GetBytes();
			int num2 = this.inStream.Read(bytes, 0, this.header.HeaderSize);
			if (num2 < 512)
			{
				throw new TarException("Can not read header");
			}
			if (TarReader.IsEmpty(bytes))
			{
				num2 = this.inStream.Read(bytes, 0, this.header.HeaderSize);
				if (num2 == 512 && TarReader.IsEmpty(bytes))
				{
					return false;
				}
				throw new TarException("Broken archive");
			}
			else
			{
				if (this.header.UpdateHeaderFromBytes())
				{
					throw new TarException("Checksum check failed");
				}
				this.remainingBytesInFile = this.header.SizeInBytes;
				return true;
			}
		}

		// Token: 0x04000EE0 RID: 3808
		private readonly byte[] dataBuffer = new byte[512];

		// Token: 0x04000EE1 RID: 3809
		private readonly UsTarHeader header;

		// Token: 0x04000EE2 RID: 3810
		private readonly Stream inStream;

		// Token: 0x04000EE3 RID: 3811
		private long remainingBytesInFile;
	}
}
