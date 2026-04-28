using System;
using System.IO;

namespace Ionic.Crc
{
	// Token: 0x02000311 RID: 785
	public class CrcCalculatorStream : Stream, IDisposable
	{
		// Token: 0x060016CA RID: 5834 RVA: 0x0006B5B8 File Offset: 0x000697B8
		public CrcCalculatorStream(Stream stream)
			: this(true, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x0006B5C8 File Offset: 0x000697C8
		public CrcCalculatorStream(Stream stream, bool leaveOpen)
			: this(leaveOpen, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x0006B5D8 File Offset: 0x000697D8
		public CrcCalculatorStream(Stream stream, long length)
			: this(true, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x0006B5F8 File Offset: 0x000697F8
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen)
			: this(leaveOpen, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x0006B618 File Offset: 0x00069818
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen, CRC32 crc32)
			: this(leaveOpen, length, stream, crc32)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x0006B638 File Offset: 0x00069838
		private CrcCalculatorStream(bool leaveOpen, long length, Stream stream, CRC32 crc32)
		{
			this._innerStream = stream;
			this._Crc32 = crc32 ?? new CRC32();
			this._lengthLimit = length;
			this._leaveOpen = leaveOpen;
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x0006B68C File Offset: 0x0006988C
		void IDisposable.Dispose()
		{
			this.Close();
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060016D2 RID: 5842 RVA: 0x0006B694 File Offset: 0x00069894
		public long TotalBytesSlurped
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x0006B6A4 File Offset: 0x000698A4
		public int Crc
		{
			get
			{
				return this._Crc32.Crc32Result;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060016D4 RID: 5844 RVA: 0x0006B6B4 File Offset: 0x000698B4
		// (set) Token: 0x060016D5 RID: 5845 RVA: 0x0006B6BC File Offset: 0x000698BC
		public bool LeaveOpen
		{
			get
			{
				return this._leaveOpen;
			}
			set
			{
				this._leaveOpen = value;
			}
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x0006B6C8 File Offset: 0x000698C8
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = count;
			if (this._lengthLimit != CrcCalculatorStream.UnsetLengthLimit)
			{
				if (this._Crc32.TotalBytesRead >= this._lengthLimit)
				{
					return 0;
				}
				long num2 = this._lengthLimit - this._Crc32.TotalBytesRead;
				if (num2 < (long)count)
				{
					num = (int)num2;
				}
			}
			int num3 = this._innerStream.Read(buffer, offset, num);
			if (num3 > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, num3);
			}
			return num3;
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x0006B744 File Offset: 0x00069944
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, count);
			}
			this._innerStream.Write(buffer, offset, count);
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060016D8 RID: 5848 RVA: 0x0006B76C File Offset: 0x0006996C
		public override bool CanRead
		{
			get
			{
				return this._innerStream.CanRead;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060016D9 RID: 5849 RVA: 0x0006B77C File Offset: 0x0006997C
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060016DA RID: 5850 RVA: 0x0006B780 File Offset: 0x00069980
		public override bool CanWrite
		{
			get
			{
				return this._innerStream.CanWrite;
			}
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0006B790 File Offset: 0x00069990
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060016DC RID: 5852 RVA: 0x0006B7A0 File Offset: 0x000699A0
		public override long Length
		{
			get
			{
				if (this._lengthLimit == CrcCalculatorStream.UnsetLengthLimit)
				{
					return this._innerStream.Length;
				}
				return this._lengthLimit;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x0006B7D0 File Offset: 0x000699D0
		// (set) Token: 0x060016DE RID: 5854 RVA: 0x0006B7E0 File Offset: 0x000699E0
		public override long Position
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x0006B7E8 File Offset: 0x000699E8
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x0006B7F0 File Offset: 0x000699F0
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x0006B7F8 File Offset: 0x000699F8
		public override void Close()
		{
			base.Close();
			if (!this._leaveOpen)
			{
				this._innerStream.Close();
			}
		}

		// Token: 0x04000EEF RID: 3823
		private static readonly long UnsetLengthLimit = -99L;

		// Token: 0x04000EF0 RID: 3824
		internal Stream _innerStream;

		// Token: 0x04000EF1 RID: 3825
		private CRC32 _Crc32;

		// Token: 0x04000EF2 RID: 3826
		private long _lengthLimit = -99L;

		// Token: 0x04000EF3 RID: 3827
		private bool _leaveOpen;
	}
}
