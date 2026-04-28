using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using Ionic.Zlib;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x020000D5 RID: 213
	public class WebRequest
	{
		// Token: 0x06000662 RID: 1634 RVA: 0x000209C4 File Offset: 0x0001EBC4
		public WebRequest(string url)
		{
			url = this.GetUrl(url);
			this._url = url;
			this._uri = new Uri(url);
			this._method = "GET";
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00020A20 File Offset: 0x0001EC20
		public WebRequest(string url, byte[] postData, Hashtable headers)
		{
			url = this.GetUrl(url);
			this._url = url;
			this._uri = new Uri(url);
			this._method = "POST";
			foreach (object obj in headers)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this._requestHeaders[dictionaryEntry.Key.ToString()] = dictionaryEntry.Value.ToString();
			}
			this._requestHeaders["Content-Length"] = postData.Length.ToString();
			this._body = postData;
			this._bytesSent = postData.LongLength;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00020B50 File Offset: 0x0001ED50
		public void Dispose()
		{
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00020B54 File Offset: 0x0001ED54
		public string url
		{
			get
			{
				return this._url;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00020B5C File Offset: 0x0001ED5C
		public Dictionary<string, string> responseHeaders
		{
			get
			{
				return this._responseHeaders;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00020B64 File Offset: 0x0001ED64
		public bool isDone
		{
			get
			{
				return this._done;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x00020B6C File Offset: 0x0001ED6C
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x00020B74 File Offset: 0x0001ED74
		public Action<byte[]> OnDataCallback { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00020B80 File Offset: 0x0001ED80
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x00020B88 File Offset: 0x0001ED88
		public Action<WebRequest> OnHeaders { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00020B94 File Offset: 0x0001ED94
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x00020B9C File Offset: 0x0001ED9C
		public int statusCode { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x00020BA8 File Offset: 0x0001EDA8
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x00020BB0 File Offset: 0x0001EDB0
		public string statusText { get; set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00020BBC File Offset: 0x0001EDBC
		public byte[] bytes
		{
			get
			{
				return this._data.ToArray();
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x00020BCC File Offset: 0x0001EDCC
		public int size
		{
			get
			{
				return this._data.Count;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00020BDC File Offset: 0x0001EDDC
		public NetworkFailure failure
		{
			get
			{
				return this._failure;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x00020BE4 File Offset: 0x0001EDE4
		public int responseTime
		{
			get
			{
				if (this.statusCode == 200)
				{
					return (int)(this._headersReceived - this._requestSent).TotalMilliseconds;
				}
				return -1;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00020C20 File Offset: 0x0001EE20
		public NewRelicPlugin.Timer NRTimer
		{
			get
			{
				return this._timer;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x00020C28 File Offset: 0x0001EE28
		public string text
		{
			get
			{
				if (this._data != null && this._data.Count > 0)
				{
					return Encoding.UTF8.GetString(this._data.ToArray());
				}
				return null;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00020C68 File Offset: 0x0001EE68
		public string error
		{
			get
			{
				if (this._error != null)
				{
					return this._error;
				}
				if (this.statusCode != 200)
				{
					return string.Format("Non-200 error ({0})", this.statusCode);
				}
				return null;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00020CA4 File Offset: 0x0001EEA4
		private string connectionKey
		{
			get
			{
				return this._uri.HostAndPort;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x00020CB4 File Offset: 0x0001EEB4
		public long bytesSent
		{
			get
			{
				return this._bytesSent;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x00020CBC File Offset: 0x0001EEBC
		public long bytesRecieved
		{
			get
			{
				return this._bytesRecieved;
			}
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00020CC4 File Offset: 0x0001EEC4
		private string GetUrl(string url)
		{
			return url;
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00020CC8 File Offset: 0x0001EEC8
		public void Start()
		{
			if (WebRequest._randomSeed == 0)
			{
				WebRequest._randomSeed = global::UnityEngine.Random.Range(0, int.MaxValue);
			}
			if (WebRequest._pool == null)
			{
				WebRequest._pool = new ThreadPool(1);
			}
			WebRequest._pool.Queue(new Action<object>(this.ThreadTask), this);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00020D1C File Offset: 0x0001EF1C
		private void ThreadTask(object ignore)
		{
			this._timer = NewRelicPlugin.CreateTimer();
			ITcpClient tcpClient = null;
			try
			{
				tcpClient = this.GetClient();
				if (this.Connect(tcpClient))
				{
					if (this.WriteRequest(tcpClient))
					{
						this.ReadResponse(tcpClient);
					}
				}
				else
				{
					WebRequest._connectionFailures++;
				}
			}
			catch (Exception ex)
			{
				WebRequest._connectionFailures++;
				NetworkFailure networkFailure = NetworkFailure.None;
				if (tcpClient != null)
				{
					networkFailure = tcpClient.Error;
				}
				if (networkFailure == NetworkFailure.None && ex is IOException)
				{
					networkFailure = NetworkFailure.TimedOut;
				}
				this.Error(ex.Message, networkFailure, new object[0]);
			}
			if (tcpClient != null)
			{
				this.ReturnClient(tcpClient);
			}
			this._timer.Stop();
			this._done = true;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00020DFC File Offset: 0x0001EFFC
		private ITcpClient GetClient()
		{
			Dictionary<string, List<ITcpClient>> connections = WebRequest._connections;
			lock (connections)
			{
				List<ITcpClient> list = null;
				if (WebRequest._connections.TryGetValue(this.connectionKey, out list))
				{
					list.RemoveAll(delegate(ITcpClient client)
					{
						if (!client.Connected || Time.Since(client.LastTime) >= 45)
						{
							client.Close();
							return true;
						}
						return false;
					});
					if (list.Count > 0)
					{
						ITcpClient tcpClient = list[list.Count - 1];
						list.RemoveAt(list.Count - 1);
						return tcpClient;
					}
				}
			}
			return TcpClientFactory.Create(this._uri.Scheme == "https");
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00020EC8 File Offset: 0x0001F0C8
		private void ReturnClient(ITcpClient client)
		{
			try
			{
				if (this.statusCode == 200 && client.Connected && this.GetResponseHeader("Connection") != "close" && string.IsNullOrEmpty(this._error))
				{
					Dictionary<string, List<ITcpClient>> connections = WebRequest._connections;
					lock (connections)
					{
						List<ITcpClient> list = null;
						if (!WebRequest._connections.TryGetValue(this.connectionKey, out list))
						{
							list = new List<ITcpClient>();
							WebRequest._connections[this.connectionKey] = list;
						}
						list.Add(client);
					}
				}
				else
				{
					client.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00020FB4 File Offset: 0x0001F1B4
		private bool Connect(ITcpClient client)
		{
			if (client.Connected)
			{
				return true;
			}
			Debug.Log(string.Concat(new object[]
			{
				"Connecting to ",
				this._uri.Host,
				" on port ",
				this._uri.Port
			}), new object[0]);
			if (!client.Connect(this._uri.Host, this._uri.Port, 5000))
			{
				client.Close();
				this.Error("Connect failed", client.Error, new object[0]);
				return false;
			}
			client.ReadTimeout = 25000;
			client.WriteTimeout = 10000;
			WebRequest._connectionFailures = 0;
			return true;
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00021078 File Offset: 0x0001F278
		private void Error(string fmt, NetworkFailure failure, params object[] args)
		{
			if (failure != NetworkFailure.None)
			{
				this._failure = failure;
			}
			else
			{
				this._failure = NetworkFailure.Unknown;
			}
			WebRequest._randomSeed = 0;
			if (args.Length > 0)
			{
				this._error = string.Format(fmt, args);
			}
			else
			{
				this._error = fmt;
			}
			Debug.LogError(string.Concat(new object[] { "http error: (", this.url, "): ", this._error, " ", this._failure }), new object[0]);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00021114 File Offset: 0x0001F314
		private void AddData(byte[] bytes)
		{
			if (this.OnDataCallback != null)
			{
				this.OnDataCallback(bytes);
			}
			else if (bytes != null && bytes.Length > 0)
			{
				foreach (byte b in bytes)
				{
					this._data.Add(b);
				}
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00021174 File Offset: 0x0001F374
		private byte[] Decompress(byte[] src)
		{
			MemoryStream memoryStream = new MemoryStream(src);
			GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
			MemoryStream memoryStream2 = new MemoryStream(src.Length * 5);
			byte[] array = new byte[4096];
			for (;;)
			{
				int num = gzipStream.Read(array, 0, array.Length);
				if (num == 0)
				{
					break;
				}
				memoryStream2.Write(array, 0, num);
			}
			return memoryStream2.ToArray();
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x000211D4 File Offset: 0x0001F3D4
		private bool WriteRequest(ITcpClient stream)
		{
			if (!this.WriteHeaders(stream))
			{
				return false;
			}
			if (this._body != null && this._body.Length > 0)
			{
				return this.WriteRequestBody(stream);
			}
			this._requestSent = DateTime.Now;
			return true;
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0002121C File Offset: 0x0001F41C
		private bool WriteHeaders(ITcpClient stream)
		{
			this._requestHeaders["Host"] = this._uri.Host;
			if (this.OnDataCallback == null)
			{
				this._requestHeaders["Accept-Encoding"] = "gzip";
			}
			this._requestHeaders["User-Agent"] = "Sparx/1.0";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0} {1} HTTP/1.1\r\n", this._method, this._uri.PathAndQuery);
			foreach (KeyValuePair<string, string> keyValuePair in this._requestHeaders)
			{
				stringBuilder.AppendFormat("{0}:{1}\r\n", keyValuePair.Key, keyValuePair.Value);
			}
			stringBuilder.Append("\r\n");
			byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
			stream.Write(bytes, 0, bytes.Length);
			return true;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00021334 File Offset: 0x0001F534
		private bool WriteRequestBody(ITcpClient stream)
		{
			stream.Write(this._body, 0, this._body.Length);
			return true;
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0002134C File Offset: 0x0001F54C
		private bool ReadResponse(ITcpClient stream)
		{
			string text = this.ReadLine(stream);
			if (!this.ParseStatus(text))
			{
				this.Error("Failed to parse status header: " + text, NetworkFailure.BadServerResponse, new object[0]);
				return false;
			}
			string text2;
			for (;;)
			{
				text2 = this.ReadLine(stream);
				if (text2.Length == 0)
				{
					break;
				}
				if (!this.ParseHeader(text2))
				{
					goto Block_3;
				}
			}
			if (this.OnHeaders != null)
			{
				this.OnHeaders(this);
			}
			this._headersReceived = DateTime.Now;
			bool flag;
			if (this.GetResponseHeader("Transfer-Encoding") == "chunked")
			{
				flag = this.ReadBodyChunked(stream);
			}
			else
			{
				flag = this.ReadBody(stream);
			}
			this._bytesRecieved = (long)this._data.Count;
			if (flag && this.GetResponseHeader("Content-Encoding") == "gzip")
			{
				byte[] array = this._data.ToArray();
				this._data = new List<byte>(array.Length * 5);
				foreach (byte b in this.Decompress(array))
				{
					this._data.Add(b);
				}
			}
			return flag;
			Block_3:
			this.Error("Failed to parse header: " + text2, NetworkFailure.BadServerResponse, new object[0]);
			return false;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x000214AC File Offset: 0x0001F6AC
		private bool ReadBody(ITcpClient stream)
		{
			string responseHeader = this.GetResponseHeader("Content-Length");
			if (string.IsNullOrEmpty(responseHeader))
			{
				if (!(this.GetResponseHeader("Connection") == "close"))
				{
					this.Error("Missing Content-Length header!", NetworkFailure.BadServerResponse, new object[0]);
					return false;
				}
				List<byte> list = new List<byte>();
				byte[] array = new byte[1024];
				for (;;)
				{
					try
					{
						int num = stream.Read(array, 0, array.Length);
						if (num > 0)
						{
							for (int i = 0; i < num; i++)
							{
								list.Add(array[i]);
							}
						}
					}
					catch
					{
						break;
					}
				}
			}
			int j = 0;
			if (!int.TryParse(responseHeader, out j))
			{
				this.Error("Failed to read body, content length header is missing", NetworkFailure.BadServerResponse, new object[0]);
				return false;
			}
			if (j == 0)
			{
				Debug.LogWarning("Zero length response for url " + this.url, new object[0]);
				return true;
			}
			int num2 = 65536;
			while (j > 0)
			{
				int num3 = Mathf.Min(j, num2);
				this.AddData(this.Read(stream, num3));
				j -= num3;
			}
			return true;
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00021600 File Offset: 0x0001F800
		private bool ReadBodyChunked(ITcpClient stream)
		{
			for (;;)
			{
				int num = this.ReadChunk(stream);
				if (num < 0)
				{
					break;
				}
				if (num == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00021630 File Offset: 0x0001F830
		private int ReadChunk(ITcpClient stream)
		{
			string text = this.ReadLine(stream);
			int num = 0;
			try
			{
				num = int.Parse(text, NumberStyles.HexNumber);
			}
			catch
			{
				this.Error("Failed to decoded chunked response, line:" + text, NetworkFailure.BadServerResponse, new object[0]);
				return -1;
			}
			if (num == 0)
			{
				this.ReadLine(stream);
				return 0;
			}
			byte[] array = this.Read(stream, num);
			this.AddData(array);
			this.ReadLine(stream);
			return array.Length;
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x000216CC File Offset: 0x0001F8CC
		private byte[] Read(ITcpClient stream, int count)
		{
			byte[] array = new byte[count];
			int i = 0;
			DateTime dateTime = DateTime.Now + WebRequest._span;
			while (i < count)
			{
				int num = stream.Read(array, i, count - i);
				if (num < 0)
				{
					throw new IOException("Read Failed");
				}
				if (num == 0)
				{
					if (DateTime.Now > dateTime)
					{
						throw new IOException("Read Timed out");
					}
					Thread.Sleep(TimeSpan.FromMilliseconds(1.0));
				}
				else
				{
					dateTime = DateTime.Now + WebRequest._span;
					i += num;
				}
			}
			return array;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0002176C File Offset: 0x0001F96C
		private string ReadLine(ITcpClient s)
		{
			List<byte> list = new List<byte>(64);
			for (;;)
			{
				byte[] array = this.Read(s, 1);
				byte b = array[0];
				if (b == 10)
				{
					break;
				}
				if (b != 13)
				{
					list.Add(b);
				}
			}
			return Encoding.GetString(list.ToArray());
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000217BC File Offset: 0x0001F9BC
		public string GetResponseHeader(string key)
		{
			string text;
			if (this._responseHeaders.TryGetValue(key.ToLower(), out text))
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x000217E8 File Offset: 0x0001F9E8
		private bool ParseHeader(string header)
		{
			int num = header.IndexOf(':');
			if (num < 0)
			{
				Debug.LogError("Failed to parse header: " + header, new object[0]);
				return false;
			}
			string text = header.Substring(0, num).Trim().ToLower();
			string text2 = header.Substring(num + 1).Trim();
			this._responseHeaders[text] = text2;
			return true;
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00021850 File Offset: 0x0001FA50
		private bool ParseStatus(string status)
		{
			string[] array = status.Split(new char[] { ' ' });
			if (array.Length < 3)
			{
				return false;
			}
			int num = 0;
			if (!int.TryParse(array[1], out num))
			{
				return false;
			}
			this.statusCode = num;
			this.statusText = array[2];
			for (int i = 3; i < array.Length; i++)
			{
				this.statusText = this.statusText + " " + array[3];
			}
			return true;
		}

		// Token: 0x040003D6 RID: 982
		private const int NUM_THREAD = 1;

		// Token: 0x040003D7 RID: 983
		private const int kReadTimeout = 25;

		// Token: 0x040003D8 RID: 984
		private const int kConnectionTimeout = 45;

		// Token: 0x040003D9 RID: 985
		private string _url;

		// Token: 0x040003DA RID: 986
		private Uri _uri;

		// Token: 0x040003DB RID: 987
		private Dictionary<string, string> _requestHeaders = new Dictionary<string, string>();

		// Token: 0x040003DC RID: 988
		private Dictionary<string, string> _responseHeaders = new Dictionary<string, string>();

		// Token: 0x040003DD RID: 989
		private string _method;

		// Token: 0x040003DE RID: 990
		private byte[] _body;

		// Token: 0x040003DF RID: 991
		private string _error;

		// Token: 0x040003E0 RID: 992
		private bool _done;

		// Token: 0x040003E1 RID: 993
		private List<byte> _data = new List<byte>();

		// Token: 0x040003E2 RID: 994
		private DateTime _requestSent;

		// Token: 0x040003E3 RID: 995
		private DateTime _headersReceived;

		// Token: 0x040003E4 RID: 996
		private NewRelicPlugin.Timer _timer;

		// Token: 0x040003E5 RID: 997
		private long _bytesSent;

		// Token: 0x040003E6 RID: 998
		private long _bytesRecieved;

		// Token: 0x040003E7 RID: 999
		private static Dictionary<string, List<ITcpClient>> _connections = new Dictionary<string, List<ITcpClient>>();

		// Token: 0x040003E8 RID: 1000
		private NetworkFailure _failure;

		// Token: 0x040003E9 RID: 1001
		private static int _randomSeed = 0;

		// Token: 0x040003EA RID: 1002
		private static int _connectionFailures = 0;

		// Token: 0x040003EB RID: 1003
		private static ThreadPool _pool;

		// Token: 0x040003EC RID: 1004
		private static TimeSpan _span = TimeSpan.FromSeconds(25.0);
	}
}
