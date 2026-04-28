using System;
using System.IO;

namespace Ionic.Zlib
{
	// Token: 0x02000316 RID: 790
	public class DeflateStream : Stream
	{
		// Token: 0x0600170E RID: 5902 RVA: 0x0006E094 File Offset: 0x0006C294
		public DeflateStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x0006E0A0 File Offset: 0x0006C2A0
		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x0006E0AC File Offset: 0x0006C2AC
		public DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x0006E0B8 File Offset: 0x0006C2B8
		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._innerStream = stream;
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.DEFLATE, leaveOpen);
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06001712 RID: 5906 RVA: 0x0006E0E8 File Offset: 0x0006C2E8
		// (set) Token: 0x06001713 RID: 5907 RVA: 0x0006E0F8 File Offset: 0x0006C2F8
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
					throw new ObjectDisposedException("DeflateStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001714 RID: 5908 RVA: 0x0006E128 File Offset: 0x0006C328
		// (set) Token: 0x06001715 RID: 5909 RVA: 0x0006E138 File Offset: 0x0006C338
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
					throw new ObjectDisposedException("DeflateStream");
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

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001716 RID: 5910 RVA: 0x0006E1B0 File Offset: 0x0006C3B0
		// (set) Token: 0x06001717 RID: 5911 RVA: 0x0006E1C0 File Offset: 0x0006C3C0
		public CompressionStrategy Strategy
		{
			get
			{
				return this._baseStream.Strategy;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				this._baseStream.Strategy = value;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001718 RID: 5912 RVA: 0x0006E1F0 File Offset: 0x0006C3F0
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001719 RID: 5913 RVA: 0x0006E204 File Offset: 0x0006C404
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x0006E218 File Offset: 0x0006C418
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

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x0600171B RID: 5915 RVA: 0x0006E27C File Offset: 0x0006C47C
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x0600171C RID: 5916 RVA: 0x0006E2B0 File Offset: 0x0006C4B0
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x0600171D RID: 5917 RVA: 0x0006E2B4 File Offset: 0x0006C4B4
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x0006E2E8 File Offset: 0x0006C4E8
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x0600171F RID: 5919 RVA: 0x0006E30C File Offset: 0x0006C50C
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06001720 RID: 5920 RVA: 0x0006E314 File Offset: 0x0006C514
		// (set) Token: 0x06001721 RID: 5921 RVA: 0x0006E368 File Offset: 0x0006C568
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
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x0006E370 File Offset: 0x0006C570
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			return this._baseStream.Read(buffer, offset, count);
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x0006E3A4 File Offset: 0x0006C5A4
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x0006E3AC File Offset: 0x0006C5AC
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x0006E3B4 File Offset: 0x0006C5B4
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x0006E3E8 File Offset: 0x0006C5E8
		public static byte[] CompressString(string s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x0006E448 File Offset: 0x0006C648
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x0006E4A8 File Offset: 0x0006C6A8
		public static string UncompressString(byte[] compressed)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Decompress);
				text = ZlibBaseStream.UncompressString(compressed, stream);
			}
			return text;
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x0006E500 File Offset: 0x0006C700
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Decompress);
				array = ZlibBaseStream.UncompressBuffer(compressed, stream);
			}
			return array;
		}

		// Token: 0x04000F4D RID: 3917
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000F4E RID: 3918
		internal Stream _innerStream;

		// Token: 0x04000F4F RID: 3919
		private bool _disposed;
	}
}
