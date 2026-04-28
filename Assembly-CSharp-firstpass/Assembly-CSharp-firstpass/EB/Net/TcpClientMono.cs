using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x020000D1 RID: 209
	public class TcpClientMono : ITcpClient
	{
		// Token: 0x06000640 RID: 1600 RVA: 0x0001FB34 File Offset: 0x0001DD34
		public TcpClientMono(bool secure)
		{
			this._client = new TcpClient();
			this._client.SendTimeout = 10000;
			this._client.ReceiveTimeout = 10000;
			this._secure = secure;
			this._readBuffer = new byte[4096];
			this._readOffset = 0;
			this._readCount = 0;
			TcpClientMono.RefCount++;
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0001FBB8 File Offset: 0x0001DDB8
		public NetworkFailure Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0001FBC0 File Offset: 0x0001DDC0
		public int Available
		{
			get
			{
				return this._readCount - this._readOffset;
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001FBD0 File Offset: 0x0001DDD0
		public static void AddCertificate(byte[] certData)
		{
			try
			{
				X509Certificate2 x509Certificate = new X509Certificate2(certData);
				string text = Encoding.ToHexString(x509Certificate.GetCertHash(), 0);
				TcpClientMono._validCerts.Add(text);
				Debug.Log("got cert hash: " + text, new object[0]);
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to load certificate! " + ex, new object[0]);
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001FC50 File Offset: 0x0001DE50
		private bool TryConnect(string hostname, IPAddress ip, int port, int connectTimeout)
		{
			Debug.Log(string.Concat(new object[] { "Try connect ", ip, " ", port }), new object[0]);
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
				return false;
			}
			this._net = this._client.GetStream();
			this._stream = this._net;
			if (this._secure)
			{
				this._ssl = new SslStream(this._stream, true, new RemoteCertificateValidationCallback(this.RemoteCertificateValidationCallback), null);
				try
				{
					this._ssl.AuthenticateAsClient(hostname);
				}
				catch (Exception ex)
				{
					Debug.LogError("Failed to authenticate: " + ex, new object[0]);
					return false;
				}
				this._stream = this._ssl;
			}
			Debug.Log("Connected to  " + ip, new object[0]);
			this.LastTime = DateTime.Now;
			return true;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001FDE4 File Offset: 0x0001DFE4
		public bool Connect(string host, int port, int connectTimeout)
		{
			IPAddress[] array = DNS.Lookup(host);
			if (array.Length == 0)
			{
				Debug.LogError("failed to lookup " + host, new object[0]);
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

		// Token: 0x06000647 RID: 1607 RVA: 0x0001FE4C File Offset: 0x0001E04C
		public void Close()
		{
			TcpClientMono.RefCount--;
			try
			{
				if (this._ssl != null)
				{
					this._ssl.Dispose();
				}
			}
			catch
			{
			}
			this._ssl = null;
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

		// Token: 0x06000648 RID: 1608 RVA: 0x0001FEEC File Offset: 0x0001E0EC
		private bool RemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			if (sslPolicyErrors == SslPolicyErrors.None)
			{
				return true;
			}
			string text = Encoding.ToHexString(certificate.GetCertHash(), 0);
			Debug.Log("checking cert hash: " + text + " - " + Encoding.ToHexString(certificate.GetPublicKey(), 0), new object[0]);
			foreach (string text2 in TcpClientMono._validCerts)
			{
				if (text == text2)
				{
					return true;
				}
			}
			Debug.LogError("Cant find certificate in pinned certificate!", new object[0]);
			return false;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001FFB0 File Offset: 0x0001E1B0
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
					else if (this._readCount == 0)
					{
						this._readCount = -1;
					}
				}
			}
			else if (this.Available == 0)
			{
				this._async = this._stream.BeginRead(this._readBuffer, 0, this._readBuffer.Length, null, null);
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0002006C File Offset: 0x0001E26C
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

		// Token: 0x0600064B RID: 1611 RVA: 0x000200C0 File Offset: 0x0001E2C0
		public void Write(byte[] buffer, int offset, int count)
		{
			this._stream.Write(buffer, offset, count);
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x000200D0 File Offset: 0x0001E2D0
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x000200E0 File Offset: 0x0001E2E0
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x000200F0 File Offset: 0x0001E2F0
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x00020100 File Offset: 0x0001E300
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

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x00020110 File Offset: 0x0001E310
		public bool Connected
		{
			get
			{
				if (!this._client.Connected)
				{
					Debug.Log("Client Is Disconnected", new object[0]);
					return false;
				}
				if (this._readCount < 0)
				{
					Debug.Log("Socket Is Disconnected", new object[0]);
					return false;
				}
				return this._ssl == null || this._ssl.IsAuthenticated;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x00020178 File Offset: 0x0001E378
		public bool DataAvailable
		{
			get
			{
				this.CheckRead();
				return this.Available > 0;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x0002018C File Offset: 0x0001E38C
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x00020194 File Offset: 0x0001E394
		public DateTime LastTime { get; private set; }

		// Token: 0x040003C0 RID: 960
		private TcpClient _client;

		// Token: 0x040003C1 RID: 961
		private NetworkStream _net;

		// Token: 0x040003C2 RID: 962
		private NetworkFailure _error;

		// Token: 0x040003C3 RID: 963
		private SslStream _ssl;

		// Token: 0x040003C4 RID: 964
		private Stream _stream;

		// Token: 0x040003C5 RID: 965
		private bool _secure;

		// Token: 0x040003C6 RID: 966
		private IAsyncResult _async;

		// Token: 0x040003C7 RID: 967
		private byte[] _readBuffer;

		// Token: 0x040003C8 RID: 968
		private int _readCount;

		// Token: 0x040003C9 RID: 969
		private int _readOffset;

		// Token: 0x040003CA RID: 970
		private static int RefCount = 0;

		// Token: 0x040003CB RID: 971
		private static List<string> _validCerts = new List<string>();
	}
}
