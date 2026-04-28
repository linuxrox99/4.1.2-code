using System;
using System.IO;
using System.Threading;

namespace tar_cs
{
	// Token: 0x0200030A RID: 778
	public class LegacyTarWriter : IDisposable
	{
		// Token: 0x06001674 RID: 5748 RVA: 0x00069EDC File Offset: 0x000680DC
		public LegacyTarWriter(Stream writeStream)
		{
			this.outStream = writeStream;
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06001675 RID: 5749 RVA: 0x00069F10 File Offset: 0x00068110
		protected virtual Stream OutStream
		{
			get
			{
				return this.outStream;
			}
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x00069F18 File Offset: 0x00068118
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x00069F20 File Offset: 0x00068120
		public void Write(string fileName)
		{
			using (FileStream fileStream = File.OpenRead(fileName))
			{
				this.Write(fileStream, fileStream.Length, fileName, 61, 61, 511, File.GetLastWriteTime(fileStream.Name));
			}
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x00069F84 File Offset: 0x00068184
		public void Write(FileStream file)
		{
			string text = Path.GetFullPath(file.Name).Replace(Path.GetPathRoot(file.Name), string.Empty);
			text = text.Replace(Path.DirectorySeparatorChar, '/');
			this.Write(file, file.Length, text, 61, 61, 511, File.GetLastWriteTime(file.Name));
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x00069FE4 File Offset: 0x000681E4
		public void Write(Stream data, long dataSizeInBytes, string name)
		{
			this.Write(data, dataSizeInBytes, name, 61, 61, 511, DateTime.Now);
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x0006A008 File Offset: 0x00068208
		public virtual void Write(string name, long dataSizeInBytes, int userId, int groupId, int mode, DateTime lastModificationTime, WriteDataDelegate writeDelegate)
		{
			IArchiveDataWriter archiveDataWriter = new DataWriter(this.OutStream, dataSizeInBytes);
			this.WriteHeader(name, lastModificationTime, dataSizeInBytes, userId, groupId, mode);
			while (archiveDataWriter.CanWrite)
			{
				writeDelegate(archiveDataWriter);
			}
			this.AlignTo512(dataSizeInBytes, false);
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x0006A054 File Offset: 0x00068254
		public virtual void Write(Stream data, long dataSizeInBytes, string name, int userId, int groupId, int mode, DateTime lastModificationTime)
		{
			if (this.isClosed)
			{
				throw new TarException("Can not write to the closed writer");
			}
			this.WriteHeader(name, lastModificationTime, dataSizeInBytes, userId, groupId, mode);
			this.WriteContent(dataSizeInBytes, data);
			this.AlignTo512(dataSizeInBytes, false);
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x0006A098 File Offset: 0x00068298
		protected void WriteContent(long count, Stream data)
		{
			while (count > 0L && count > (long)this.buffer.Length)
			{
				int num = data.Read(this.buffer, 0, this.buffer.Length);
				if (num < 0)
				{
					throw new IOException("LegacyTarWriter unable to read from provided stream");
				}
				if (num == 0)
				{
					if (!this.ReadOnZero)
					{
						break;
					}
					Thread.Sleep(100);
				}
				this.OutStream.Write(this.buffer, 0, num);
				count -= (long)num;
			}
			if (count > 0L)
			{
				int num2 = data.Read(this.buffer, 0, (int)count);
				if (num2 < 0)
				{
					throw new IOException("LegacyTarWriter unable to read from provided stream");
				}
				if (num2 == 0)
				{
					while (count > 0L)
					{
						this.OutStream.WriteByte(0);
						count -= 1L;
					}
				}
				else
				{
					this.OutStream.Write(this.buffer, 0, num2);
				}
			}
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x0006A18C File Offset: 0x0006838C
		protected virtual void WriteHeader(string name, DateTime lastModificationTime, long count, int userId, int groupId, int mode)
		{
			TarHeader tarHeader = new TarHeader
			{
				FileName = name,
				LastModification = lastModificationTime,
				SizeInBytes = count,
				UserId = userId,
				GroupId = groupId,
				Mode = mode
			};
			this.OutStream.Write(tarHeader.GetHeaderValue(), 0, tarHeader.HeaderSize);
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x0006A1E8 File Offset: 0x000683E8
		public void AlignTo512(long size, bool acceptZero)
		{
			size %= 512L;
			if (size == 0L && !acceptZero)
			{
				return;
			}
			while (size < 512L)
			{
				this.OutStream.WriteByte(0);
				size += 1L;
			}
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x0006A230 File Offset: 0x00068430
		public virtual void Close()
		{
			if (this.isClosed)
			{
				return;
			}
			this.AlignTo512(0L, true);
			this.AlignTo512(0L, true);
			this.isClosed = true;
		}

		// Token: 0x04000ED3 RID: 3795
		private readonly Stream outStream;

		// Token: 0x04000ED4 RID: 3796
		protected byte[] buffer = new byte[1024];

		// Token: 0x04000ED5 RID: 3797
		private bool isClosed;

		// Token: 0x04000ED6 RID: 3798
		public bool ReadOnZero = true;
	}
}
