using System;
using System.IO;

namespace Ionic.Zlib
{
	// Token: 0x0200032E RID: 814
	public class ZlibStream : Stream
	{
		// Token: 0x060017AF RID: 6063 RVA: 0x00074378 File Offset: 0x00072578
		public ZlibStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x00074384 File Offset: 0x00072584
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x00074390 File Offset: 0x00072590
		public ZlibStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x0007439C File Offset: 0x0007259C
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.ZLIB, leaveOpen);
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x000743C4 File Offset: 0x000725C4
		// (set) Token: 0x060017B4 RID: 6068 RVA: 0x000743D4 File Offset: 0x000725D4
		public virtual FlushType FlushMode
		{
			get
			{
				return this._baseStream._flushMode;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x00074404 File Offset: 0x00072604
		// (set) Token: 0x060017B6 RID: 6070 RVA: 0x00074414 File Offset: 0x00072614
		public int BufferSize
		{
			get
			{
				return this._baseStream._bufferSize;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				if (this._baseStream._workingBuffer != null)
				{
					throw new ZlibException("The working buffer is already set.");
				}
				if (value < 1024)
				{
					throw new ZlibException(string.Format("Don't be silly. {0} bytes?? Use a bigger buffer, at least {1}.", value, 1024));
				}
				this._baseStream._bufferSize = value;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x060017B7 RID: 6071 RVA: 0x0007448C File Offset: 0x0007268C
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x060017B8 RID: 6072 RVA: 0x000744A0 File Offset: 0x000726A0
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x000744B4 File Offset: 0x000726B4
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
					}
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x060017BA RID: 6074 RVA: 0x00074518 File Offset: 0x00072718
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x060017BB RID: 6075 RVA: 0x0007454C File Offset: 0x0007274C
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x060017BC RID: 6076 RVA: 0x00074550 File Offset: 0x00072750
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x00074584 File Offset: 0x00072784
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x060017BE RID: 6078 RVA: 0x000745A8 File Offset: 0x000727A8
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x060017BF RID: 6079 RVA: 0x000745B0 File Offset: 0x000727B0
		// (set) Token: 0x060017C0 RID: 6080 RVA: 0x00074604 File Offset: 0x00072804
		public override long Position
		{
			get
			{
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					return this._baseStream._z.TotalBytesOut;
				}
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					return this._baseStream._z.TotalBytesIn;
				}
				return 0L;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x0007460C File Offset: 0x0007280C
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			return this._baseStream.Read(buffer, offset, count);
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x00074640 File Offset: 0x00072840
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x00074648 File Offset: 0x00072848
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x00074650 File Offset: 0x00072850
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x00074684 File Offset: 0x00072884
		public static byte[] CompressString(string s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x000746E4 File Offset: 0x000728E4
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x00074744 File Offset: 0x00072944
		public static string UncompressString(byte[] compressed)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Decompress);
				text = ZlibBaseStream.UncompressString(compressed, stream);
			}
			return text;
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x0007479C File Offset: 0x0007299C
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Decompress);
				array = ZlibBaseStream.UncompressBuffer(compressed, stream);
			}
			return array;
		}

		// Token: 0x0400103A RID: 4154
		internal ZlibBaseStream _baseStream;

		// Token: 0x0400103B RID: 4155
		private bool _disposed;
	}
}
