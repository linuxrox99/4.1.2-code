using System;
using System.IO;

namespace tar_cs
{
	// Token: 0x0200030E RID: 782
	public class TarWriter : LegacyTarWriter
	{
		// Token: 0x060016A6 RID: 5798 RVA: 0x0006ABD8 File Offset: 0x00068DD8
		public TarWriter(Stream writeStream)
			: base(writeStream)
		{
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x0006ABE4 File Offset: 0x00068DE4
		protected override void WriteHeader(string name, DateTime lastModificationTime, long count, int userId, int groupId, int mode)
		{
			UsTarHeader usTarHeader = new UsTarHeader
			{
				FileName = name,
				LastModification = lastModificationTime,
				SizeInBytes = count,
				UserId = userId,
				UserName = Convert.ToString(userId, 8),
				GroupId = groupId,
				GroupName = Convert.ToString(groupId, 8),
				Mode = mode
			};
			this.OutStream.Write(usTarHeader.GetHeaderValue(), 0, usTarHeader.HeaderSize);
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x0006AC5C File Offset: 0x00068E5C
		protected virtual void WriteHeader(string name, DateTime lastModificationTime, long count, string userName, string groupName, int mode)
		{
			UsTarHeader usTarHeader = new UsTarHeader
			{
				FileName = name,
				LastModification = lastModificationTime,
				SizeInBytes = count,
				UserId = userName.GetHashCode(),
				UserName = userName,
				GroupId = groupName.GetHashCode(),
				GroupName = groupName,
				Mode = mode
			};
			this.OutStream.Write(usTarHeader.GetHeaderValue(), 0, usTarHeader.HeaderSize);
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x0006ACD0 File Offset: 0x00068ED0
		public virtual void Write(string name, long dataSizeInBytes, string userName, string groupName, int mode, DateTime lastModificationTime, WriteDataDelegate writeDelegate)
		{
			DataWriter dataWriter = new DataWriter(this.OutStream, dataSizeInBytes);
			this.WriteHeader(name, lastModificationTime, dataSizeInBytes, userName, groupName, mode);
			while (dataWriter.CanWrite)
			{
				writeDelegate(dataWriter);
			}
			base.AlignTo512(dataSizeInBytes, false);
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x0006AD1C File Offset: 0x00068F1C
		public void Write(Stream data, long dataSizeInBytes, string fileName, string userId, string groupId, int mode, DateTime lastModificationTime)
		{
			this.WriteHeader(fileName, lastModificationTime, dataSizeInBytes, userId, groupId, mode);
			base.WriteContent(dataSizeInBytes, data);
			base.AlignTo512(dataSizeInBytes, false);
		}
	}
}
