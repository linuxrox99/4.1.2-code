using System;
using System.Net;
using System.Text;

namespace tar_cs
{
	// Token: 0x0200030F RID: 783
	internal class UsTarHeader : TarHeader
	{
		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060016AC RID: 5804 RVA: 0x0006AD60 File Offset: 0x00068F60
		// (set) Token: 0x060016AD RID: 5805 RVA: 0x0006AD78 File Offset: 0x00068F78
		public override string UserName
		{
			get
			{
				return this.userName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 32)
				{
					throw new TarException("user name can not be longer than 32 chars");
				}
				this.userName = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060016AE RID: 5806 RVA: 0x0006AD9C File Offset: 0x00068F9C
		// (set) Token: 0x060016AF RID: 5807 RVA: 0x0006ADB4 File Offset: 0x00068FB4
		public override string GroupName
		{
			get
			{
				return this.groupName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 32)
				{
					throw new TarException("group name can not be longer than 32 chars");
				}
				this.groupName = value;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060016B0 RID: 5808 RVA: 0x0006ADD8 File Offset: 0x00068FD8
		// (set) Token: 0x060016B1 RID: 5809 RVA: 0x0006AE14 File Offset: 0x00069014
		public override string FileName
		{
			get
			{
				return this.namePrefix.Replace("\0", string.Empty) + base.FileName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 100)
				{
					if (value.Length > 255)
					{
						throw new TarException("UsTar fileName can not be longer thatn 255 chars");
					}
					int num = value.Length - 100;
					while (!UsTarHeader.IsPathSeparator(value[num]))
					{
						num++;
						if (num == value.Length)
						{
							break;
						}
					}
					if (num == value.Length)
					{
						num = value.Length - 100;
					}
					this.namePrefix = value.Substring(0, num);
					base.FileName = value.Substring(num, value.Length - num);
				}
				else
				{
					base.FileName = value;
				}
			}
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x0006AEC4 File Offset: 0x000690C4
		public override bool UpdateHeaderFromBytes()
		{
			byte[] bytes = base.GetBytes();
			this.UserName = Encoding.ASCII.GetString(bytes, 265, 32);
			this.GroupName = Encoding.ASCII.GetString(bytes, 297, 32);
			this.namePrefix = Encoding.ASCII.GetString(bytes, 347, 157);
			return base.UpdateHeaderFromBytes();
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x0006AF2C File Offset: 0x0006912C
		private static bool IsPathSeparator(char ch)
		{
			return ch == '\\' || ch == '/' || ch == '|';
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x0006AF48 File Offset: 0x00069148
		public override byte[] GetHeaderValue()
		{
			byte[] headerValue = base.GetHeaderValue();
			Encoding.ASCII.GetBytes("ustar").CopyTo(headerValue, 257);
			Encoding.ASCII.GetBytes("  ").CopyTo(headerValue, 262);
			Encoding.ASCII.GetBytes(this.UserName).CopyTo(headerValue, 265);
			Encoding.ASCII.GetBytes(this.GroupName).CopyTo(headerValue, 297);
			Encoding.ASCII.GetBytes(this.namePrefix).CopyTo(headerValue, 347);
			if (this.SizeInBytes >= 8589934591L)
			{
				byte[] bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(this.SizeInBytes));
				UsTarHeader.SetMarker(UsTarHeader.AlignTo12(bytes)).CopyTo(headerValue, 124);
			}
			this.RecalculateChecksum(headerValue);
			Encoding.ASCII.GetBytes(base.HeaderChecksumString).CopyTo(headerValue, 148);
			return headerValue;
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x0006B03C File Offset: 0x0006923C
		private static byte[] SetMarker(byte[] bytes)
		{
			int num = 0;
			bytes[num] |= 128;
			return bytes;
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x0006B050 File Offset: 0x00069250
		private static byte[] AlignTo12(byte[] bytes)
		{
			byte[] array = new byte[12];
			bytes.CopyTo(array, 12 - bytes.Length);
			return array;
		}

		// Token: 0x04000EE4 RID: 3812
		private const string magic = "ustar";

		// Token: 0x04000EE5 RID: 3813
		private const string version = "  ";

		// Token: 0x04000EE6 RID: 3814
		private string groupName;

		// Token: 0x04000EE7 RID: 3815
		private string namePrefix = string.Empty;

		// Token: 0x04000EE8 RID: 3816
		private string userName;
	}
}
