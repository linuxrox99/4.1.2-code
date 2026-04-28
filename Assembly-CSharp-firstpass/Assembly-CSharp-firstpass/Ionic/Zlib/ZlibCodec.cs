using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x0200032C RID: 812
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000D")]
	[ComVisible(true)]
	public sealed class ZlibCodec
	{
		// Token: 0x06001798 RID: 6040 RVA: 0x00073E54 File Offset: 0x00072054
		public ZlibCodec()
		{
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x00073E6C File Offset: 0x0007206C
		public ZlibCodec(CompressionMode mode)
		{
			if (mode == CompressionMode.Compress)
			{
				int num = this.InitializeDeflate();
				if (num != 0)
				{
					throw new ZlibException("Cannot initialize for deflate.");
				}
			}
			else
			{
				if (mode != CompressionMode.Decompress)
				{
					throw new ZlibException("Invalid ZlibStreamFlavor.");
				}
				int num2 = this.InitializeInflate();
				if (num2 != 0)
				{
					throw new ZlibException("Cannot initialize for inflate.");
				}
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x0600179A RID: 6042 RVA: 0x00073EE0 File Offset: 0x000720E0
		public int Adler32
		{
			get
			{
				return (int)this._Adler32;
			}
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x00073EE8 File Offset: 0x000720E8
		public int InitializeInflate()
		{
			return this.InitializeInflate(this.WindowBits);
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x00073EF8 File Offset: 0x000720F8
		public int InitializeInflate(bool expectRfc1950Header)
		{
			return this.InitializeInflate(this.WindowBits, expectRfc1950Header);
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x00073F08 File Offset: 0x00072108
		public int InitializeInflate(int windowBits)
		{
			this.WindowBits = windowBits;
			return this.InitializeInflate(windowBits, true);
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x00073F1C File Offset: 0x0007211C
		public int InitializeInflate(int windowBits, bool expectRfc1950Header)
		{
			this.WindowBits = windowBits;
			if (this.dstate != null)
			{
				throw new ZlibException("You may not call InitializeInflate() after calling InitializeDeflate().");
			}
			this.istate = new InflateManager(expectRfc1950Header);
			return this.istate.Initialize(this, windowBits);
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x00073F60 File Offset: 0x00072160
		public int Inflate(FlushType flush)
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Inflate(flush);
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x00073F90 File Offset: 0x00072190
		public int EndInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			int num = this.istate.End();
			this.istate = null;
			return num;
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x00073FC8 File Offset: 0x000721C8
		public int SyncInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Sync();
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x00073FEC File Offset: 0x000721EC
		public int InitializeDeflate()
		{
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x00073FF8 File Offset: 0x000721F8
		public int InitializeDeflate(CompressionLevel level)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x00074008 File Offset: 0x00072208
		public int InitializeDeflate(CompressionLevel level, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x00074018 File Offset: 0x00072218
		public int InitializeDeflate(CompressionLevel level, int bits)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x00074030 File Offset: 0x00072230
		public int InitializeDeflate(CompressionLevel level, int bits, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x00074048 File Offset: 0x00072248
		private int _InternalInitializeDeflate(bool wantRfc1950Header)
		{
			if (this.istate != null)
			{
				throw new ZlibException("You may not call InitializeDeflate() after calling InitializeInflate().");
			}
			this.dstate = new DeflateManager();
			this.dstate.WantRfc1950HeaderBytes = wantRfc1950Header;
			return this.dstate.Initialize(this, this.CompressLevel, this.WindowBits, this.Strategy);
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x000740A0 File Offset: 0x000722A0
		public int Deflate(FlushType flush)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.Deflate(flush);
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x000740D0 File Offset: 0x000722D0
		public int EndDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate = null;
			return 0;
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x000740F0 File Offset: 0x000722F0
		public void ResetDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate.Reset();
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x00074114 File Offset: 0x00072314
		public int SetDeflateParams(CompressionLevel level, CompressionStrategy strategy)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.SetParams(level, strategy);
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x0007413C File Offset: 0x0007233C
		public int SetDictionary(byte[] dictionary)
		{
			if (this.istate != null)
			{
				return this.istate.SetDictionary(dictionary);
			}
			if (this.dstate != null)
			{
				return this.dstate.SetDictionary(dictionary);
			}
			throw new ZlibException("No Inflate or Deflate state!");
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x00074184 File Offset: 0x00072384
		internal void flush_pending()
		{
			int num = this.dstate.pendingCount;
			if (num > this.AvailableBytesOut)
			{
				num = this.AvailableBytesOut;
			}
			if (num == 0)
			{
				return;
			}
			if (this.dstate.pending.Length <= this.dstate.nextPending || this.OutputBuffer.Length <= this.NextOut || this.dstate.pending.Length < this.dstate.nextPending + num || this.OutputBuffer.Length < this.NextOut + num)
			{
				throw new ZlibException(string.Format("Invalid State. (pending.Length={0}, pendingCount={1})", this.dstate.pending.Length, this.dstate.pendingCount));
			}
			Array.Copy(this.dstate.pending, this.dstate.nextPending, this.OutputBuffer, this.NextOut, num);
			this.NextOut += num;
			this.dstate.nextPending += num;
			this.TotalBytesOut += (long)num;
			this.AvailableBytesOut -= num;
			this.dstate.pendingCount -= num;
			if (this.dstate.pendingCount == 0)
			{
				this.dstate.nextPending = 0;
			}
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x000742E4 File Offset: 0x000724E4
		internal int read_buf(byte[] buf, int start, int size)
		{
			int num = this.AvailableBytesIn;
			if (num > size)
			{
				num = size;
			}
			if (num == 0)
			{
				return 0;
			}
			this.AvailableBytesIn -= num;
			if (this.dstate.WantRfc1950HeaderBytes)
			{
				this._Adler32 = Adler.Adler32(this._Adler32, this.InputBuffer, this.NextIn, num);
			}
			Array.Copy(this.InputBuffer, this.NextIn, buf, start, num);
			this.NextIn += num;
			this.TotalBytesIn += (long)num;
			return num;
		}

		// Token: 0x04001021 RID: 4129
		public byte[] InputBuffer;

		// Token: 0x04001022 RID: 4130
		public int NextIn;

		// Token: 0x04001023 RID: 4131
		public int AvailableBytesIn;

		// Token: 0x04001024 RID: 4132
		public long TotalBytesIn;

		// Token: 0x04001025 RID: 4133
		public byte[] OutputBuffer;

		// Token: 0x04001026 RID: 4134
		public int NextOut;

		// Token: 0x04001027 RID: 4135
		public int AvailableBytesOut;

		// Token: 0x04001028 RID: 4136
		public long TotalBytesOut;

		// Token: 0x04001029 RID: 4137
		public string Message;

		// Token: 0x0400102A RID: 4138
		internal DeflateManager dstate;

		// Token: 0x0400102B RID: 4139
		internal InflateManager istate;

		// Token: 0x0400102C RID: 4140
		internal uint _Adler32;

		// Token: 0x0400102D RID: 4141
		public CompressionLevel CompressLevel = CompressionLevel.Default;

		// Token: 0x0400102E RID: 4142
		public int WindowBits = 15;

		// Token: 0x0400102F RID: 4143
		public CompressionStrategy Strategy;
	}
}
