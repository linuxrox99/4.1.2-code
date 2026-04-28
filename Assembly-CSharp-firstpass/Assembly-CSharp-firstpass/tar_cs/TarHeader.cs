using System;
using System.Net;
using System.Text;

namespace tar_cs
{
	// Token: 0x0200030C RID: 780
	internal class TarHeader : ITarHeader
	{
		// Token: 0x06001681 RID: 5761 RVA: 0x0006A264 File Offset: 0x00068464
		public TarHeader()
		{
			this.Mode = 511;
			this.UserId = 61;
			this.GroupId = 61;
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06001682 RID: 5762 RVA: 0x0006A2B8 File Offset: 0x000684B8
		// (set) Token: 0x06001683 RID: 5763 RVA: 0x0006A2D0 File Offset: 0x000684D0
		public virtual string FileName
		{
			get
			{
				return this.fileName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 100)
				{
					throw new TarException("A file name can not be more than 100 chars long");
				}
				this.fileName = value;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06001684 RID: 5764 RVA: 0x0006A2F4 File Offset: 0x000684F4
		// (set) Token: 0x06001685 RID: 5765 RVA: 0x0006A2FC File Offset: 0x000684FC
		public int Mode { get; set; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06001686 RID: 5766 RVA: 0x0006A308 File Offset: 0x00068508
		public string ModeString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.Mode, 8), 7, '0', true);
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06001687 RID: 5767 RVA: 0x0006A320 File Offset: 0x00068520
		// (set) Token: 0x06001688 RID: 5768 RVA: 0x0006A328 File Offset: 0x00068528
		public int UserId { get; set; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06001689 RID: 5769 RVA: 0x0006A334 File Offset: 0x00068534
		// (set) Token: 0x0600168A RID: 5770 RVA: 0x0006A350 File Offset: 0x00068550
		public virtual string UserName
		{
			get
			{
				return this.UserId.ToString();
			}
			set
			{
				this.UserId = int.Parse(value);
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x0600168B RID: 5771 RVA: 0x0006A360 File Offset: 0x00068560
		public string UserIdString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.UserId, 8), 7, '0', true);
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x0600168C RID: 5772 RVA: 0x0006A378 File Offset: 0x00068578
		// (set) Token: 0x0600168D RID: 5773 RVA: 0x0006A380 File Offset: 0x00068580
		public int GroupId { get; set; }

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x0600168E RID: 5774 RVA: 0x0006A38C File Offset: 0x0006858C
		// (set) Token: 0x0600168F RID: 5775 RVA: 0x0006A3A8 File Offset: 0x000685A8
		public virtual string GroupName
		{
			get
			{
				return this.GroupId.ToString();
			}
			set
			{
				this.GroupId = int.Parse(value);
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06001690 RID: 5776 RVA: 0x0006A3B8 File Offset: 0x000685B8
		public string GroupIdString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.GroupId, 8), 7, '0', true);
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001691 RID: 5777 RVA: 0x0006A3D0 File Offset: 0x000685D0
		// (set) Token: 0x06001692 RID: 5778 RVA: 0x0006A3D8 File Offset: 0x000685D8
		public long SizeInBytes { get; set; }

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06001693 RID: 5779 RVA: 0x0006A3E4 File Offset: 0x000685E4
		public string SizeString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.SizeInBytes, 8), 11, '0', true);
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06001694 RID: 5780 RVA: 0x0006A3FC File Offset: 0x000685FC
		// (set) Token: 0x06001695 RID: 5781 RVA: 0x0006A404 File Offset: 0x00068604
		public DateTime LastModification { get; set; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06001696 RID: 5782 RVA: 0x0006A410 File Offset: 0x00068610
		public string LastModificationString
		{
			get
			{
				long num = (long)(this.LastModification - this.TheEpoch).TotalSeconds;
				return TarHeader.AddChars(Convert.ToString(num, 8), 11, '0', true);
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06001697 RID: 5783 RVA: 0x0006A44C File Offset: 0x0006864C
		public string HeaderChecksumString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.headerChecksum, 8), 6, '0', true);
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06001698 RID: 5784 RVA: 0x0006A464 File Offset: 0x00068664
		public virtual int HeaderSize
		{
			get
			{
				return 512;
			}
		}

		// Token: 0x06001699 RID: 5785 RVA: 0x0006A46C File Offset: 0x0006866C
		private static string AddChars(string str, int num, char ch, bool isLeading)
		{
			for (int i = num - str.Length; i > 0; i--)
			{
				if (isLeading)
				{
					str = ch + str;
				}
				else
				{
					str += ch;
				}
			}
			return str;
		}

		// Token: 0x0600169A RID: 5786 RVA: 0x0006A4BC File Offset: 0x000686BC
		public byte[] GetBytes()
		{
			return this.buffer;
		}

		// Token: 0x0600169B RID: 5787 RVA: 0x0006A4C4 File Offset: 0x000686C4
		public virtual bool UpdateHeaderFromBytes()
		{
			this.FileName = Encoding.ASCII.GetString(this.buffer, 0, 100);
			this.Mode = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 100, 7), 8);
			this.UserId = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 108, 7), 8);
			this.GroupId = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 116, 7), 8);
			if ((this.buffer[124] & 128) == 128)
			{
				long num = BitConverter.ToInt64(this.buffer, 128);
				this.SizeInBytes = IPAddress.NetworkToHostOrder(num);
			}
			else
			{
				this.SizeInBytes = Convert.ToInt64(Encoding.ASCII.GetString(this.buffer, 124, 11), 8);
			}
			long num2 = Convert.ToInt64(Encoding.ASCII.GetString(this.buffer, 136, 11));
			this.LastModification = this.TheEpoch.AddSeconds((double)num2);
			int num3 = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 148, 6));
			this.RecalculateChecksum(this.buffer);
			if ((long)num3 == this.headerChecksum)
			{
				return true;
			}
			this.RecalculateAltChecksum(this.buffer);
			return (long)num3 == this.headerChecksum;
		}

		// Token: 0x0600169C RID: 5788 RVA: 0x0006A624 File Offset: 0x00068824
		private void RecalculateAltChecksum(byte[] buf)
		{
			Encoding.ASCII.GetBytes("        ").CopyTo(buf, 148);
			this.headerChecksum = 0L;
			foreach (byte b in buf)
			{
				if ((b & 128) == 128)
				{
					this.headerChecksum -= (long)(b ^ 128);
				}
				else
				{
					this.headerChecksum += (long)b;
				}
			}
		}

		// Token: 0x0600169D RID: 5789 RVA: 0x0006A6A8 File Offset: 0x000688A8
		public virtual byte[] GetHeaderValue()
		{
			for (int i = 0; i < 512; i++)
			{
				this.buffer[i] = 0;
			}
			if (string.IsNullOrEmpty(this.FileName))
			{
				throw new TarException("FileName can not be empty.");
			}
			if (this.FileName.Length >= 100)
			{
				throw new TarException("FileName is too long. It must be less than 100 bytes. filename: " + this.FileName);
			}
			Encoding.ASCII.GetBytes(TarHeader.AddChars(this.FileName, 100, '\0', false)).CopyTo(this.buffer, 0);
			Encoding.ASCII.GetBytes(this.ModeString).CopyTo(this.buffer, 100);
			Encoding.ASCII.GetBytes(this.UserIdString).CopyTo(this.buffer, 108);
			Encoding.ASCII.GetBytes(this.GroupIdString).CopyTo(this.buffer, 116);
			Encoding.ASCII.GetBytes(this.SizeString).CopyTo(this.buffer, 124);
			Encoding.ASCII.GetBytes(this.LastModificationString).CopyTo(this.buffer, 136);
			this.RecalculateChecksum(this.buffer);
			Encoding.ASCII.GetBytes(this.HeaderChecksumString).CopyTo(this.buffer, 148);
			return this.buffer;
		}

		// Token: 0x0600169E RID: 5790 RVA: 0x0006A804 File Offset: 0x00068A04
		protected virtual void RecalculateChecksum(byte[] buf)
		{
			Encoding.ASCII.GetBytes("        ").CopyTo(buf, 148);
			this.headerChecksum = 0L;
			foreach (byte b in buf)
			{
				this.headerChecksum += (long)b;
			}
		}

		// Token: 0x04000ED7 RID: 3799
		private readonly byte[] buffer = new byte[512];

		// Token: 0x04000ED8 RID: 3800
		private long headerChecksum;

		// Token: 0x04000ED9 RID: 3801
		private string fileName;

		// Token: 0x04000EDA RID: 3802
		protected readonly DateTime TheEpoch = new DateTime(1970, 1, 1, 0, 0, 0);
	}
}
