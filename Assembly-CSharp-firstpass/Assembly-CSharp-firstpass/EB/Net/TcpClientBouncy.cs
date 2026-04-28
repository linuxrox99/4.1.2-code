using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Tls;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x020000CE RID: 206
	public class TcpClientBouncy : ITcpClient
	{
		// Token: 0x06000628 RID: 1576 RVA: 0x0001F4E0 File Offset: 0x0001D6E0
		public TcpClientBouncy(bool secure)
		{
			this._client = new TcpClient();
			this._client.NoDelay = true;
			this._secure = secure;
			this._readBuffer = new byte[4096];
			this._readOffset = 0;
			this._readCount = 0;
			TcpClientBouncy.RefCount++;
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0001F550 File Offset: 0x0001D750
		public NetworkFailure Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001F558 File Offset: 0x0001D758
		public static void AddCertificate(byte[] certData)
		{
			try
			{
				X509CertificateParser x509CertificateParser = new X509CertificateParser();
				X509Certificate x509Certificate = x509CertificateParser.ReadCertificate(certData);
				if (x509Certificate != null)
				{
					Debug.Log("Adding cert " + x509Certificate.SubjectDN.ToString(), new object[0]);
					TcpClientBouncy._validCerts.Add(Encoding.ToBase64String(x509Certificate.GetEncoded()));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to load certificate! " + ex, new object[0]);
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0001F5EC File Offset: 0x0001D7EC
		public int Available
		{
			get
			{
				return this._readCount - this._readOffset;
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001F5FC File Offset: 0x0001D7FC
		private bool TryConnect(string hostname, IPAddress ip, int port, int connectTimeout)
		{
			Debug.Log("Try connect " + ip, new object[0]);
			IAsyncResult asyncResult = this._client.BeginConnect(ip, port, null, null);
			DateTime dateTime = DateTime.Now + TimeSpan.FromMilliseconds((double)connectTimeout);
			while (!asyncResult.IsCompleted && DateTime.Now < dateTime)
			{
				Thread.Sleep(100);
			}
			if (!asyncResult.IsCompleted)
			{
				return false;
			}
			this._client.EndConnect(asyncResult);
			if (!this._client.Connected)
			{
				Debug.LogError("Failed to connect to " + ip, new object[0]);
				this._error = NetworkFailure.CannotConnectToHost;
				return false;
			}
			this._net = this._client.GetStream();
			this._stream = this._net;
			if (this._secure)
			{
				Debug.Log("doing ssl connect", new object[0]);
				try
				{
					global::System.Random random = new global::System.Random();
					byte[] array = new byte[20];
					random.NextBytes(array);
					SecureRandom secureRandom = new SecureRandom(array);
					this._auth = new TcpClientBouncy.MyTlsAuthentication();
					this._tlsClient = new TcpClientBouncy.MyTlsClient(this._auth);
					this._handler = new TlsProtocolHandler(this._net, secureRandom);
					this._handler.Connect(this._tlsClient);
					this._stream = this._handler.Stream;
					if (this._stream == null)
					{
						Debug.LogError("stream is null", new object[0]);
						this._error = NetworkFailure.SecureConnectionFailed;
						return false;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("ssl connect failed " + ex, new object[0]);
					this._error = NetworkFailure.SecureConnectionFailed;
					return false;
				}
			}
			Debug.Log("Connected to  " + ip, new object[0]);
			this.LastTime = DateTime.Now;
			return true;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001F800 File Offset: 0x0001DA00
		public bool Connect(string host, int port, int connectTimeout)
		{
			IPAddress[] array = DNS.Lookup(host);
			if (array.Length == 0)
			{
				Debug.LogError("failed to lookup " + host, new object[0]);
				this._error = NetworkFailure.DNSLookupFailed;
				return false;
			}
			foreach (IPAddress ipaddress in array)
			{
				if (this.TryConnect(host, ipaddress, port, connectTimeout))
				{
					DNS.StoreLast(host, ipaddress);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001F874 File Offset: 0x0001DA74
		public void Close()
		{
			TcpClientBouncy.RefCount--;
			try
			{
				if (this._client != null)
				{
					IDisposable client = this._client;
					client.Dispose();
				}
			}
			catch
			{
			}
			this._client = null;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001F8D4 File Offset: 0x0001DAD4
		private void CheckRead()
		{
			if (this._stream == null)
			{
				return;
			}
			if (this._async != null)
			{
				if (this._async.IsCompleted)
				{
					this._readCount = this._stream.EndRead(this._async);
					this._readOffset = 0;
					this._async = null;
					if (this._readCount > 0)
					{
						this.LastTime = DateTime.Now;
					}
				}
			}
			else if (this.Available == 0)
			{
				this._async = this._stream.BeginRead(this._readBuffer, 0, this._readBuffer.Length, null, null);
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001F978 File Offset: 0x0001DB78
		public int Read(byte[] buffer, int offset, int count)
		{
			this.CheckRead();
			int num = 0;
			if (this.Available > 0)
			{
				num = Mathf.Min(count, this.Available);
				Array.Copy(this._readBuffer, this._readOffset, buffer, offset, num);
				this._readOffset += num;
			}
			return num;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001F9CC File Offset: 0x0001DBCC
		public void Write(byte[] buffer, int offset, int count)
		{
			IAsyncResult asyncResult = this._stream.BeginWrite(buffer, offset, count, null, null);
			this._stream.EndWrite(asyncResult);
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001F9F8 File Offset: 0x0001DBF8
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x0001FA08 File Offset: 0x0001DC08
		public int ReadTimeout
		{
			get
			{
				return this._client.ReceiveTimeout;
			}
			set
			{
				this._client.ReceiveTimeout = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0001FA18 File Offset: 0x0001DC18
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x0001FA28 File Offset: 0x0001DC28
		public int WriteTimeout
		{
			get
			{
				return this._client.SendTimeout;
			}
			set
			{
				this._client.SendTimeout = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001FA38 File Offset: 0x0001DC38
		public bool Connected
		{
			get
			{
				return this._client.Connected && (!this._secure || (this._handler != null && this._handler.Stream != null));
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0001FA84 File Offset: 0x0001DC84
		public bool DataAvailable
		{
			get
			{
				return this._net != null && this._net.DataAvailable;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001FAA0 File Offset: 0x0001DCA0
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x0001FAA8 File Offset: 0x0001DCA8
		public DateTime LastTime { get; private set; }

		// Token: 0x040003B0 RID: 944
		private TcpClient _client;

		// Token: 0x040003B1 RID: 945
		private NetworkStream _net;

		// Token: 0x040003B2 RID: 946
		private NetworkFailure _error;

		// Token: 0x040003B3 RID: 947
		private TlsProtocolHandler _handler;

		// Token: 0x040003B4 RID: 948
		private TcpClientBouncy.MyTlsAuthentication _auth;

		// Token: 0x040003B5 RID: 949
		private TcpClientBouncy.MyTlsClient _tlsClient;

		// Token: 0x040003B6 RID: 950
		private Stream _stream;

		// Token: 0x040003B7 RID: 951
		private bool _secure;

		// Token: 0x040003B8 RID: 952
		private IAsyncResult _async;

		// Token: 0x040003B9 RID: 953
		private byte[] _readBuffer;

		// Token: 0x040003BA RID: 954
		private int _readCount;

		// Token: 0x040003BB RID: 955
		private int _readOffset;

		// Token: 0x040003BC RID: 956
		private static List<string> _validCerts = new List<string>();

		// Token: 0x040003BD RID: 957
		private static int RefCount = 0;

		// Token: 0x020000CF RID: 207
		private class MyTlsAuthentication : TlsAuthentication
		{
			// Token: 0x0600063C RID: 1596 RVA: 0x0001FABC File Offset: 0x0001DCBC
			public void NotifyServerCertificate(Certificate serverCertificate)
			{
				X509CertificateStructure[] certs = serverCertificate.GetCerts();
				foreach (X509CertificateStructure x509CertificateStructure in certs)
				{
					byte[] derEncoded = x509CertificateStructure.GetDerEncoded();
					string text = Encoding.ToBase64String(derEncoded);
					if (TcpClientBouncy._validCerts.IndexOf(text) >= 0)
					{
						return;
					}
				}
				throw new TlsFatalAlert(AlertDescription.bad_certificate);
			}

			// Token: 0x0600063D RID: 1597 RVA: 0x0001FB18 File Offset: 0x0001DD18
			public TlsCredentials GetClientCredentials(CertificateRequest certificateRequest)
			{
				return null;
			}
		}

		// Token: 0x020000D0 RID: 208
		private class MyTlsClient : DefaultTlsClient
		{
			// Token: 0x0600063E RID: 1598 RVA: 0x0001FB1C File Offset: 0x0001DD1C
			public MyTlsClient(TlsAuthentication auth)
			{
				this._auth = auth;
			}

			// Token: 0x0600063F RID: 1599 RVA: 0x0001FB2C File Offset: 0x0001DD2C
			public override TlsAuthentication GetAuthentication()
			{
				return this._auth;
			}

			// Token: 0x040003BF RID: 959
			private TlsAuthentication _auth;
		}
	}
}
