using System;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x02000317 RID: 791
	public class GZipStream : Stream
	{
		// Token: 0x0600172A RID: 5930 RVA: 0x0006E558 File Offset: 0x0006C758
		public GZipStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x0006E564 File Offset: 0x0006C764
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x0006E570 File Offset: 0x0006C770
		public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x0006E57C File Offset: 0x0006C77C
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.GZIP, leaveOpen);
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x0006E5D8 File Offset: 0x0006C7D8
		// (set) Token: 0x06001730 RID: 5936 RVA: 0x0006E5E0 File Offset: 0x0006C7E0
		public string Comment
		{
			get
			{
				return this._Comment;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._Comment = value;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001731 RID: 5937 RVA: 0x0006E600 File Offset: 0x0006C800
		// (set) Token: 0x06001732 RID: 5938 RVA: 0x0006E608 File Offset: 0x0006C808
		public string FileName
		{
			get
			{
				return this._FileName;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._FileName = value;
				if (this._FileName == null)
				{
					return;
				}
				if (this._FileName.IndexOf("/") != -1)
				{
					this._FileName = this._FileName.Replace("/", "\\");
				}
				if (this._FileName.EndsWith("\\"))
				{
					throw new Exception("Illegal filename");
				}
				if (this._FileName.IndexOf("\\") != -1)
				{
					this._FileName = Path.GetFileName(this._FileName);
				}
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001733 RID: 5939 RVA: 0x0006E6B8 File Offset: 0x0006C8B8
		public int Crc32
		{
			get
			{
				return this._Crc32;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001734 RID: 5940 RVA: 0x0006E6C0 File Offset: 0x0006C8C0
		// (set) Token: 0x06001735 RID: 5941 RVA: 0x0006E6D0 File Offset: 0x0006C8D0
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
					throw new ObjectDisposedException("GZipStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001736 RID: 5942 RVA: 0x0006E700 File Offset: 0x0006C900
		// (set) Token: 0x06001737 RID: 5943 RVA: 0x0006E710 File Offset: 0x0006C910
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
					throw new ObjectDisposedException("GZipStream");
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

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x0006E788 File Offset: 0x0006C988
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001739 RID: 5945 RVA: 0x0006E79C File Offset: 0x0006C99C
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x0006E7B0 File Offset: 0x0006C9B0
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
						this._Crc32 = this._baseStream.Crc32;
					}
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x0600173B RID: 5947 RVA: 0x0006E828 File Offset: 0x0006CA28
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x0600173C RID: 5948 RVA: 0x0006E85C File Offset: 0x0006CA5C
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x0006E860 File Offset: 0x0006CA60
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x0006E894 File Offset: 0x0006CA94
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x0600173F RID: 5951 RVA: 0x0006E8B8 File Offset: 0x0006CAB8
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001740 RID: 5952 RVA: 0x0006E8C0 File Offset: 0x0006CAC0
		// (set) Token: 0x06001741 RID: 5953 RVA: 0x0006E928 File Offset: 0x0006CB28
		public override long Position
		{
			get
			{
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					return this._baseStream._z.TotalBytesOut + (long)this._headerByteCount;
				}
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					return this._baseStream._z.TotalBytesIn + (long)this._baseStream._gzipHeaderByteCount;
				}
				return 0L;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001742 RID: 5954 RVA: 0x0006E930 File Offset: 0x0006CB30
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			int num = this._baseStream.Read(buffer, offset, count);
			if (!this._firstReadDone)
			{
				this._firstReadDone = true;
				this.FileName = this._baseStream._GzipFileName;
				this.Comment = this._baseStream._GzipComment;
			}
			return num;
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x0006E998 File Offset: 0x0006CB98
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x0006E9A0 File Offset: 0x0006CBA0
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x0006E9A8 File Offset: 0x0006CBA8
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				if (!this._baseStream._wantCompress)
				{
					throw new InvalidOperationException();
				}
				this._headerByteCount = this.EmitHeader();
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x0006EA14 File Offset: 0x0006CC14
		private int EmitHeader()
		{
			byte[] array = ((this.Comment != null) ? GZipStream.iso8859dash1.GetBytes(this.Comment) : null);
			byte[] array2 = ((this.FileName != null) ? GZipStream.iso8859dash1.GetBytes(this.FileName) : null);
			int num = ((this.Comment != null) ? (array.Length + 1) : 0);
			int num2 = ((this.FileName != null) ? (array2.Length + 1) : 0);
			int num3 = 10 + num + num2;
			byte[] array3 = new byte[num3];
			int num4 = 0;
			array3[num4++] = 31;
			array3[num4++] = 139;
			array3[num4++] = 8;
			byte b = 0;
			if (this.Comment != null)
			{
				b ^= 16;
			}
			if (this.FileName != null)
			{
				b ^= 8;
			}
			array3[num4++] = b;
			if (this.LastModified == null)
			{
				this.LastModified = new DateTime?(DateTime.Now);
			}
			int num5 = (int)(this.LastModified.Value - GZipStream._unixEpoch).TotalSeconds;
			Array.Copy(BitConverter.GetBytes(num5), 0, array3, num4, 4);
			num4 += 4;
			array3[num4++] = 0;
			array3[num4++] = byte.MaxValue;
			if (num2 != 0)
			{
				Array.Copy(array2, 0, array3, num4, num2 - 1);
				num4 += num2 - 1;
				array3[num4++] = 0;
			}
			if (num != 0)
			{
				Array.Copy(array, 0, array3, num4, num - 1);
				num4 += num - 1;
				array3[num4++] = 0;
			}
			this._baseStream._stream.Write(array3, 0, array3.Length);
			return array3.Length;
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x0006EBE0 File Offset: 0x0006CDE0
		public static byte[] CompressString(string s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x0006EC40 File Offset: 0x0006CE40
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x0006ECA0 File Offset: 0x0006CEA0
		public static string UncompressString(byte[] compressed)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Decompress);
				text = ZlibBaseStream.UncompressString(compressed, stream);
			}
			return text;
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x0006ECF8 File Offset: 0x0006CEF8
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Decompress);
				array = ZlibBaseStream.UncompressBuffer(compressed, stream);
			}
			return array;
		}

		// Token: 0x04000F50 RID: 3920
		public DateTime? LastModified;

		// Token: 0x04000F51 RID: 3921
		private int _headerByteCount;

		// Token: 0x04000F52 RID: 3922
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000F53 RID: 3923
		private bool _disposed;

		// Token: 0x04000F54 RID: 3924
		private bool _firstReadDone;

		// Token: 0x04000F55 RID: 3925
		private string _FileName;

		// Token: 0x04000F56 RID: 3926
		private string _Comment;

		// Token: 0x04000F57 RID: 3927
		private int _Crc32;

		// Token: 0x04000F58 RID: 3928
		internal static readonly DateTime _unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		// Token: 0x04000F59 RID: 3929
		internal static readonly Encoding iso8859dash1 = Encoding.GetEncoding("iso-8859-1");
	}
}
