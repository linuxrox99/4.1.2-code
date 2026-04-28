using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ionic.Crc;

namespace Ionic.Zlib
{
	// Token: 0x0200032A RID: 810
	internal class ZlibBaseStream : Stream
	{
		// Token: 0x0600177F RID: 6015 RVA: 0x00072FBC File Offset: 0x000711BC
		public ZlibBaseStream(Stream stream, CompressionMode compressionMode, CompressionLevel level, ZlibStreamFlavor flavor, bool leaveOpen)
		{
			this._flushMode = FlushType.None;
			this._stream = stream;
			this._leaveOpen = leaveOpen;
			this._compressionMode = compressionMode;
			this._flavor = flavor;
			this._level = level;
			if (flavor == ZlibStreamFlavor.GZIP)
			{
				this.crc = new CRC32();
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06001780 RID: 6016 RVA: 0x00073030 File Offset: 0x00071230
		internal int Crc32
		{
			get
			{
				if (this.crc == null)
				{
					return 0;
				}
				return this.crc.Crc32Result;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x0007304C File Offset: 0x0007124C
		protected internal bool _wantCompress
		{
			get
			{
				return this._compressionMode == CompressionMode.Compress;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001782 RID: 6018 RVA: 0x00073058 File Offset: 0x00071258
		private ZlibCodec z
		{
			get
			{
				if (this._z == null)
				{
					bool flag = this._flavor == ZlibStreamFlavor.ZLIB;
					this._z = new ZlibCodec();
					if (this._compressionMode == CompressionMode.Decompress)
					{
						this._z.InitializeInflate(flag);
					}
					else
					{
						this._z.Strategy = this.Strategy;
						this._z.InitializeDeflate(this._level, flag);
					}
				}
				return this._z;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001783 RID: 6019 RVA: 0x000730D4 File Offset: 0x000712D4
		private byte[] workingBuffer
		{
			get
			{
				if (this._workingBuffer == null)
				{
					this._workingBuffer = new byte[this._bufferSize];
				}
				return this._workingBuffer;
			}
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x00073104 File Offset: 0x00071304
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.crc != null)
			{
				this.crc.SlurpBlock(buffer, offset, count);
			}
			if (this._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				this._streamMode = ZlibBaseStream.StreamMode.Writer;
			}
			else if (this._streamMode != ZlibBaseStream.StreamMode.Writer)
			{
				throw new ZlibException("Cannot Write after Reading.");
			}
			if (count == 0)
			{
				return;
			}
			this.z.InputBuffer = buffer;
			this._z.NextIn = offset;
			this._z.AvailableBytesIn = count;
			for (;;)
			{
				this._z.OutputBuffer = this.workingBuffer;
				this._z.NextOut = 0;
				this._z.AvailableBytesOut = this._workingBuffer.Length;
				int num = ((!this._wantCompress) ? this._z.Inflate(this._flushMode) : this._z.Deflate(this._flushMode));
				if (num != 0 && num != 1)
				{
					break;
				}
				this._stream.Write(this._workingBuffer, 0, this._workingBuffer.Length - this._z.AvailableBytesOut);
				bool flag = this._z.AvailableBytesIn == 0 && this._z.AvailableBytesOut != 0;
				if (this._flavor == ZlibStreamFlavor.GZIP && !this._wantCompress)
				{
					flag = this._z.AvailableBytesIn == 8 && this._z.AvailableBytesOut != 0;
				}
				if (flag)
				{
					return;
				}
			}
			throw new ZlibException(((!this._wantCompress) ? "in" : "de") + "flating: " + this._z.Message);
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x000732BC File Offset: 0x000714BC
		private void finish()
		{
			if (this._z == null)
			{
				return;
			}
			if (this._streamMode == ZlibBaseStream.StreamMode.Writer)
			{
				int num;
				for (;;)
				{
					this._z.OutputBuffer = this.workingBuffer;
					this._z.NextOut = 0;
					this._z.AvailableBytesOut = this._workingBuffer.Length;
					num = ((!this._wantCompress) ? this._z.Inflate(FlushType.Finish) : this._z.Deflate(FlushType.Finish));
					if (num != 1 && num != 0)
					{
						break;
					}
					if (this._workingBuffer.Length - this._z.AvailableBytesOut > 0)
					{
						this._stream.Write(this._workingBuffer, 0, this._workingBuffer.Length - this._z.AvailableBytesOut);
					}
					bool flag = this._z.AvailableBytesIn == 0 && this._z.AvailableBytesOut != 0;
					if (this._flavor == ZlibStreamFlavor.GZIP && !this._wantCompress)
					{
						flag = this._z.AvailableBytesIn == 8 && this._z.AvailableBytesOut != 0;
					}
					if (flag)
					{
						goto Block_12;
					}
				}
				string text = ((!this._wantCompress) ? "in" : "de") + "flating";
				if (this._z.Message == null)
				{
					throw new ZlibException(string.Format("{0}: (rc = {1})", text, num));
				}
				throw new ZlibException(text + ": " + this._z.Message);
				Block_12:
				this.Flush();
				if (this._flavor == ZlibStreamFlavor.GZIP)
				{
					if (!this._wantCompress)
					{
						throw new ZlibException("Writing with decompression is not supported.");
					}
					int crc32Result = this.crc.Crc32Result;
					this._stream.Write(BitConverter.GetBytes(crc32Result), 0, 4);
					int num2 = (int)(this.crc.TotalBytesRead & (long)((ulong)(-1)));
					this._stream.Write(BitConverter.GetBytes(num2), 0, 4);
				}
			}
			else if (this._streamMode == ZlibBaseStream.StreamMode.Reader && this._flavor == ZlibStreamFlavor.GZIP)
			{
				if (this._wantCompress)
				{
					throw new ZlibException("Reading with compression is not supported.");
				}
				if (this._z.TotalBytesOut == 0L)
				{
					return;
				}
				byte[] array = new byte[8];
				if (this._z.AvailableBytesIn < 8)
				{
					Array.Copy(this._z.InputBuffer, this._z.NextIn, array, 0, this._z.AvailableBytesIn);
					int num3 = 8 - this._z.AvailableBytesIn;
					int num4 = this._stream.Read(array, this._z.AvailableBytesIn, num3);
					if (num3 != num4)
					{
						throw new ZlibException(string.Format("Missing or incomplete GZIP trailer. Expected 8 bytes, got {0}.", this._z.AvailableBytesIn + num4));
					}
				}
				else
				{
					Array.Copy(this._z.InputBuffer, this._z.NextIn, array, 0, array.Length);
				}
				int num5 = BitConverter.ToInt32(array, 0);
				int crc32Result2 = this.crc.Crc32Result;
				int num6 = BitConverter.ToInt32(array, 4);
				int num7 = (int)(this._z.TotalBytesOut & (long)((ulong)(-1)));
				if (crc32Result2 != num5)
				{
					throw new ZlibException(string.Format("Bad CRC32 in GZIP trailer. (actual({0:X8})!=expected({1:X8}))", crc32Result2, num5));
				}
				if (num7 != num6)
				{
					throw new ZlibException(string.Format("Bad size in GZIP trailer. (actual({0})!=expected({1}))", num7, num6));
				}
			}
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x00073660 File Offset: 0x00071860
		private void end()
		{
			if (this.z == null)
			{
				return;
			}
			if (this._wantCompress)
			{
				this._z.EndDeflate();
			}
			else
			{
				this._z.EndInflate();
			}
			this._z = null;
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x000736A8 File Offset: 0x000718A8
		public override void Close()
		{
			if (this._stream == null)
			{
				return;
			}
			try
			{
				this.finish();
			}
			finally
			{
				this.end();
				if (!this._leaveOpen)
				{
					this._stream.Close();
				}
				this._stream = null;
			}
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x0007370C File Offset: 0x0007190C
		public override void Flush()
		{
			this._stream.Flush();
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x0007371C File Offset: 0x0007191C
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x00073724 File Offset: 0x00071924
		public override void SetLength(long value)
		{
			this._stream.SetLength(value);
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x00073734 File Offset: 0x00071934
		private string ReadZeroTerminatedString()
		{
			List<byte> list = new List<byte>();
			bool flag = false;
			for (;;)
			{
				int num = this._stream.Read(this._buf1, 0, 1);
				if (num != 1)
				{
					break;
				}
				if (this._buf1[0] == 0)
				{
					flag = true;
				}
				else
				{
					list.Add(this._buf1[0]);
				}
				if (flag)
				{
					goto Block_3;
				}
			}
			throw new ZlibException("Unexpected EOF reading GZIP header.");
			Block_3:
			byte[] array = list.ToArray();
			return GZipStream.iso8859dash1.GetString(array, 0, array.Length);
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x000737B0 File Offset: 0x000719B0
		private int _ReadAndValidateGzipHeader()
		{
			int num = 0;
			byte[] array = new byte[10];
			int num2 = this._stream.Read(array, 0, array.Length);
			if (num2 == 0)
			{
				return 0;
			}
			if (num2 != 10)
			{
				throw new ZlibException("Not a valid GZIP stream.");
			}
			if (array[0] != 31 || array[1] != 139 || array[2] != 8)
			{
				throw new ZlibException("Bad GZIP header.");
			}
			int num3 = BitConverter.ToInt32(array, 4);
			this._GzipMtime = GZipStream._unixEpoch.AddSeconds((double)num3);
			num += num2;
			if ((array[3] & 4) == 4)
			{
				num2 = this._stream.Read(array, 0, 2);
				num += num2;
				short num4 = (short)((int)array[0] + (int)array[1] * 256);
				byte[] array2 = new byte[(int)num4];
				num2 = this._stream.Read(array2, 0, array2.Length);
				if (num2 != (int)num4)
				{
					throw new ZlibException("Unexpected end-of-file reading GZIP header.");
				}
				num += num2;
			}
			if ((array[3] & 8) == 8)
			{
				this._GzipFileName = this.ReadZeroTerminatedString();
			}
			if ((array[3] & 16) == 16)
			{
				this._GzipComment = this.ReadZeroTerminatedString();
			}
			if ((array[3] & 2) == 2)
			{
				this.Read(this._buf1, 0, 1);
			}
			return num;
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x000738EC File Offset: 0x00071AEC
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				if (!this._stream.CanRead)
				{
					throw new ZlibException("The stream is not readable.");
				}
				this._streamMode = ZlibBaseStream.StreamMode.Reader;
				this.z.AvailableBytesIn = 0;
				if (this._flavor == ZlibStreamFlavor.GZIP)
				{
					this._gzipHeaderByteCount = this._ReadAndValidateGzipHeader();
					if (this._gzipHeaderByteCount == 0)
					{
						return 0;
					}
				}
			}
			if (this._streamMode != ZlibBaseStream.StreamMode.Reader)
			{
				throw new ZlibException("Cannot Read after Writing.");
			}
			if (count == 0)
			{
				return 0;
			}
			if (this.nomoreinput && this._wantCompress)
			{
				return 0;
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (offset < buffer.GetLowerBound(0))
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + count > buffer.GetLength(0))
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this._z.OutputBuffer = buffer;
			this._z.NextOut = offset;
			this._z.AvailableBytesOut = count;
			this._z.InputBuffer = this.workingBuffer;
			int num;
			for (;;)
			{
				if (this._z.AvailableBytesIn == 0 && !this.nomoreinput)
				{
					this._z.NextIn = 0;
					this._z.AvailableBytesIn = this._stream.Read(this._workingBuffer, 0, this._workingBuffer.Length);
					if (this._z.AvailableBytesIn == 0)
					{
						this.nomoreinput = true;
					}
				}
				num = ((!this._wantCompress) ? this._z.Inflate(this._flushMode) : this._z.Deflate(this._flushMode));
				if (this.nomoreinput && num == -5)
				{
					break;
				}
				if (num != 0 && num != 1)
				{
					goto Block_20;
				}
				if ((this.nomoreinput || num == 1) && this._z.AvailableBytesOut == count)
				{
					goto Block_23;
				}
				if (this._z.AvailableBytesOut <= 0 || this.nomoreinput || num != 0)
				{
					goto IL_0263;
				}
			}
			return 0;
			Block_20:
			throw new ZlibException(string.Format("{0}flating:  rc={1}  msg={2}", (!this._wantCompress) ? "in" : "de", num, this._z.Message));
			Block_23:
			IL_0263:
			if (this._z.AvailableBytesOut > 0)
			{
				if (num != 0 || this._z.AvailableBytesIn == 0)
				{
				}
				if (this.nomoreinput && this._wantCompress)
				{
					num = this._z.Deflate(FlushType.Finish);
					if (num != 0 && num != 1)
					{
						throw new ZlibException(string.Format("Deflating:  rc={0}  msg={1}", num, this._z.Message));
					}
				}
			}
			num = count - this._z.AvailableBytesOut;
			if (this.crc != null)
			{
				this.crc.SlurpBlock(buffer, offset, num);
			}
			return num;
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600178E RID: 6030 RVA: 0x00073BFC File Offset: 0x00071DFC
		public override bool CanRead
		{
			get
			{
				return this._stream.CanRead;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x0600178F RID: 6031 RVA: 0x00073C0C File Offset: 0x00071E0C
		public override bool CanSeek
		{
			get
			{
				return this._stream.CanSeek;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001790 RID: 6032 RVA: 0x00073C1C File Offset: 0x00071E1C
		public override bool CanWrite
		{
			get
			{
				return this._stream.CanWrite;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001791 RID: 6033 RVA: 0x00073C2C File Offset: 0x00071E2C
		public override long Length
		{
			get
			{
				return this._stream.Length;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06001792 RID: 6034 RVA: 0x00073C3C File Offset: 0x00071E3C
		// (set) Token: 0x06001793 RID: 6035 RVA: 0x00073C44 File Offset: 0x00071E44
		public override long Position
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x00073C4C File Offset: 0x00071E4C
		public static void CompressString(string s, Stream compressor)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			try
			{
				compressor.Write(bytes, 0, bytes.Length);
			}
			finally
			{
				if (compressor != null)
				{
					((IDisposable)compressor).Dispose();
				}
			}
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x00073CA0 File Offset: 0x00071EA0
		public static void CompressBuffer(byte[] b, Stream compressor)
		{
			try
			{
				compressor.Write(b, 0, b.Length);
			}
			finally
			{
				if (compressor != null)
				{
					((IDisposable)compressor).Dispose();
				}
			}
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x00073CE8 File Offset: 0x00071EE8
		public static string UncompressString(byte[] compressed, Stream decompressor)
		{
			byte[] array = new byte[1024];
			Encoding utf = Encoding.UTF8;
			string text;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				try
				{
					int num;
					while ((num = decompressor.Read(array, 0, array.Length)) != 0)
					{
						memoryStream.Write(array, 0, num);
					}
				}
				finally
				{
					if (decompressor != null)
					{
						((IDisposable)decompressor).Dispose();
					}
				}
				memoryStream.Seek(0L, SeekOrigin.Begin);
				StreamReader streamReader = new StreamReader(memoryStream, utf);
				text = streamReader.ReadToEnd();
			}
			return text;
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x00073DAC File Offset: 0x00071FAC
		public static byte[] UncompressBuffer(byte[] compressed, Stream decompressor)
		{
			byte[] array = new byte[1024];
			byte[] array2;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				try
				{
					int num;
					while ((num = decompressor.Read(array, 0, array.Length)) != 0)
					{
						memoryStream.Write(array, 0, num);
					}
				}
				finally
				{
					if (decompressor != null)
					{
						((IDisposable)decompressor).Dispose();
					}
				}
				array2 = memoryStream.ToArray();
			}
			return array2;
		}

		// Token: 0x0400100B RID: 4107
		protected internal ZlibCodec _z;

		// Token: 0x0400100C RID: 4108
		protected internal ZlibBaseStream.StreamMode _streamMode = ZlibBaseStream.StreamMode.Undefined;

		// Token: 0x0400100D RID: 4109
		protected internal FlushType _flushMode;

		// Token: 0x0400100E RID: 4110
		protected internal ZlibStreamFlavor _flavor;

		// Token: 0x0400100F RID: 4111
		protected internal CompressionMode _compressionMode;

		// Token: 0x04001010 RID: 4112
		protected internal CompressionLevel _level;

		// Token: 0x04001011 RID: 4113
		protected internal bool _leaveOpen;

		// Token: 0x04001012 RID: 4114
		protected internal byte[] _workingBuffer;

		// Token: 0x04001013 RID: 4115
		protected internal int _bufferSize = 16384;

		// Token: 0x04001014 RID: 4116
		protected internal byte[] _buf1 = new byte[1];

		// Token: 0x04001015 RID: 4117
		protected internal Stream _stream;

		// Token: 0x04001016 RID: 4118
		protected internal CompressionStrategy Strategy;

		// Token: 0x04001017 RID: 4119
		private CRC32 crc;

		// Token: 0x04001018 RID: 4120
		protected internal string _GzipFileName;

		// Token: 0x04001019 RID: 4121
		protected internal string _GzipComment;

		// Token: 0x0400101A RID: 4122
		protected internal DateTime _GzipMtime;

		// Token: 0x0400101B RID: 4123
		protected internal int _gzipHeaderByteCount;

		// Token: 0x0400101C RID: 4124
		private bool nomoreinput;

		// Token: 0x0200032B RID: 811
		internal enum StreamMode
		{
			// Token: 0x0400101E RID: 4126
			Writer,
			// Token: 0x0400101F RID: 4127
			Reader,
			// Token: 0x04001020 RID: 4128
			Undefined
		}
	}
}
