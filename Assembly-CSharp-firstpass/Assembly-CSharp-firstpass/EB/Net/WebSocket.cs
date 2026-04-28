using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace EB.Net
{
	// Token: 0x020000D9 RID: 217
	public class WebSocket : IDisposable
	{
		// Token: 0x06000691 RID: 1681 RVA: 0x00021900 File Offset: 0x0001FB00
		public WebSocket()
		{
			this.PingTimeout = 10000;
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000692 RID: 1682 RVA: 0x00021914 File Offset: 0x0001FB14
		// (remove) Token: 0x06000693 RID: 1683 RVA: 0x00021930 File Offset: 0x0001FB30
		public event Action OnConnect;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000694 RID: 1684 RVA: 0x0002194C File Offset: 0x0001FB4C
		// (remove) Token: 0x06000695 RID: 1685 RVA: 0x00021968 File Offset: 0x0001FB68
		public event Action<string> OnError;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000696 RID: 1686 RVA: 0x00021984 File Offset: 0x0001FB84
		// (remove) Token: 0x06000697 RID: 1687 RVA: 0x000219A0 File Offset: 0x0001FBA0
		public event Action<string> OnMessage;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000698 RID: 1688 RVA: 0x000219BC File Offset: 0x0001FBBC
		// (remove) Token: 0x06000699 RID: 1689 RVA: 0x000219D8 File Offset: 0x0001FBD8
		public event Action<byte[]> OnData;

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x000219F4 File Offset: 0x0001FBF4
		public WebSocketState State
		{
			get
			{
				return (this._impl == null) ? WebSocketState.None : this._impl._state;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x00021A14 File Offset: 0x0001FC14
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x00021A1C File Offset: 0x0001FC1C
		public int PingTimeout { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x00021A28 File Offset: 0x0001FC28
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x00021A30 File Offset: 0x0001FC30
		public int ActivityTimeout { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00021A3C File Offset: 0x0001FC3C
		public int Ping
		{
			get
			{
				return (this._impl == null) ? 0 : this._impl._ping;
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00021A5C File Offset: 0x0001FC5C
		private void DisposeImpl()
		{
			if (this._impl != null)
			{
				Debug.Log("[NetWebSocket] Disposing web socket: " + this._impl._uri.ToString(), new object[0]);
				this._impl._running = false;
				this._impl = null;
			}
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00021AAC File Offset: 0x0001FCAC
		private void QueueFrame(WebSocket.WebSocketFrame frame)
		{
			if (this._impl != null)
			{
				this._impl.QueueFrame(frame);
			}
			else
			{
				this.Error("[NetWebSocket] sending without connecting");
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00021AD8 File Offset: 0x0001FCD8
		public virtual void Dispose()
		{
			this.OnError = null;
			this.OnMessage = null;
			this.OnData = null;
			this.DisposeImpl();
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00021AF8 File Offset: 0x0001FCF8
		public void ConnectAsync(Uri uri, string protocol, byte[] key)
		{
			this.DisposeImpl();
			this._impl = new WebSocket.Impl(this);
			this._impl.Connect(uri, protocol, key);
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00021B28 File Offset: 0x0001FD28
		public void SendUTF8(string message)
		{
			this.QueueFrame(new WebSocket.WebSocketFrame
			{
				fin = true,
				opcode = 1,
				payload = Encoding.GetBytes(message)
			});
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00021B5C File Offset: 0x0001FD5C
		public void SendBinary(byte[] binary)
		{
			this.QueueFrame(new WebSocket.WebSocketFrame
			{
				fin = true,
				opcode = 2,
				payload = binary
			});
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00021B8C File Offset: 0x0001FD8C
		public void SendBinary(ArraySegment<byte> segment)
		{
			WebSocket.WebSocketFrame webSocketFrame = new WebSocket.WebSocketFrame();
			webSocketFrame.fin = true;
			webSocketFrame.opcode = 2;
			webSocketFrame.payload = new byte[segment.Count];
			Array.Copy(segment.Array, segment.Offset, webSocketFrame.payload, 0, segment.Count);
			this.QueueFrame(webSocketFrame);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00021BE8 File Offset: 0x0001FDE8
		protected virtual void Error(string err)
		{
			Debug.LogError("[NetWebSocket] WebSocketError: " + err, new object[0]);
			this.DisposeImpl();
			if (this.OnError != null)
			{
				this.OnError(err);
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00021C20 File Offset: 0x0001FE20
		public void SendBinary(Buffer buffer)
		{
			this.SendBinary(buffer.ToArraySegment(false));
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00021C30 File Offset: 0x0001FE30
		protected virtual void DidClose(WebSocket.Impl impl)
		{
		}

		// Token: 0x0400040B RID: 1035
		private WebSocket.Impl _impl;

		// Token: 0x020000DA RID: 218
		public class WebSocketFrame
		{
			// Token: 0x04000412 RID: 1042
			public bool fin;

			// Token: 0x04000413 RID: 1043
			public bool rsv1;

			// Token: 0x04000414 RID: 1044
			public bool rsv2;

			// Token: 0x04000415 RID: 1045
			public bool rsv3;

			// Token: 0x04000416 RID: 1046
			public int opcode;

			// Token: 0x04000417 RID: 1047
			public int mask;

			// Token: 0x04000418 RID: 1048
			public byte[] payload;
		}

		// Token: 0x020000DB RID: 219
		protected class Impl
		{
			// Token: 0x060006AB RID: 1707 RVA: 0x00021C3C File Offset: 0x0001FE3C
			public Impl(WebSocket parent)
			{
				this._parent = parent;
			}

			// Token: 0x060006AC RID: 1708 RVA: 0x00021C78 File Offset: 0x0001FE78
			public void Connect(Uri uri, string protocol, byte[] key)
			{
				this.GenerateKeyAndAccept(key);
				this._uri = uri;
				this._protocol = protocol;
				this._state = WebSocketState.Connecting;
				this._running = true;
				this._thread = new Thread(new ParameterizedThreadStart(this.DoConnectSafe), 262144);
				this._thread.Start();
			}

			// Token: 0x060006AD RID: 1709 RVA: 0x00021CD0 File Offset: 0x0001FED0
			public void QueueFrame(WebSocket.WebSocketFrame frame)
			{
				Queue<WebSocket.WebSocketFrame> writeQueue = this._writeQueue;
				lock (writeQueue)
				{
					this._writeQueue.Enqueue(frame);
				}
			}

			// Token: 0x060006AE RID: 1710 RVA: 0x00021D20 File Offset: 0x0001FF20
			private void Error(string err)
			{
				if (this.IsActive())
				{
					this._parent.Error(err);
				}
			}

			// Token: 0x060006AF RID: 1711 RVA: 0x00021D3C File Offset: 0x0001FF3C
			private bool IsActive()
			{
				return this._parent._impl == this;
			}

			// Token: 0x060006B0 RID: 1712 RVA: 0x00021D4C File Offset: 0x0001FF4C
			private void OnConnect()
			{
				if (this.IsActive() && this._parent.OnConnect != null)
				{
					this._parent.OnConnect();
				}
			}

			// Token: 0x060006B1 RID: 1713 RVA: 0x00021D7C File Offset: 0x0001FF7C
			private void OnMessage(string message)
			{
				if (this.IsActive() && this._parent.OnMessage != null)
				{
					this._parent.OnMessage(message);
				}
			}

			// Token: 0x060006B2 RID: 1714 RVA: 0x00021DB8 File Offset: 0x0001FFB8
			private void OnData(byte[] message)
			{
				if (this.IsActive() && this._parent.OnData != null)
				{
					this._parent.OnData(message);
				}
			}

			// Token: 0x060006B3 RID: 1715 RVA: 0x00021DF4 File Offset: 0x0001FFF4
			private void DoConnectSafe(object state)
			{
				try
				{
					Thread.CurrentThread.Name = "websocket";
				}
				catch
				{
				}
				try
				{
					if (this.DoConnect() && this.SendUpgradeRequest())
					{
						this.MainLoop();
					}
				}
				catch (ThreadAbortException)
				{
				}
				catch (Exception ex)
				{
					this.Error("[NetWebSocket] exception " + ex.ToString());
				}
				this._state = WebSocketState.None;
				Debug.Log("[NetWebSocket] Disconnecting from socket " + this._uri, new object[0]);
				try
				{
					this.SendClose();
				}
				catch
				{
				}
				try
				{
					if (this._client != null)
					{
						this._client.Close();
					}
				}
				catch
				{
				}
				this._client = null;
				if (this._parent != null)
				{
					this._parent.DidClose(this);
				}
			}

			// Token: 0x060006B4 RID: 1716 RVA: 0x00021F4C File Offset: 0x0002014C
			private bool DoConnect()
			{
				this._client = TcpClientFactory.Create(this._uri.Scheme == "wss");
				Debug.Log(string.Concat(new object[]
				{
					"[NetWebSocket] connect ",
					this._uri.Host,
					" ",
					this._uri.Port
				}), new object[0]);
				if (!this._client.Connect(this._uri.Host, this._uri.Port, 5000))
				{
					this._client.Close();
					this._client = null;
					this._state = WebSocketState.None;
					this.Error("failed to connect");
					return false;
				}
				this._client.ReadTimeout = ((this._parent.PingTimeout <= 0) ? 5000 : this._parent.PingTimeout);
				this._client.WriteTimeout = 5000;
				return this._running;
			}

			// Token: 0x060006B5 RID: 1717 RVA: 0x00022060 File Offset: 0x00020260
			private void AddRange(List<byte> dst, byte[] src)
			{
				foreach (byte b in src)
				{
					dst.Add(b);
				}
			}

			// Token: 0x060006B6 RID: 1718 RVA: 0x00022090 File Offset: 0x00020290
			private void GenerateKeyAndAccept(byte[] key)
			{
				if (key == null)
				{
					key = Crypto.RandomBytes(64);
				}
				this._key = Convert.ToBase64String(key);
				List<byte> list = new List<byte>();
				this.AddRange(list, Encoding.GetBytes(this._key));
				this.AddRange(list, Encoding.GetBytes("258EAFA5-E914-47DA-95CA-C5AB0DC85B11"));
				byte[] array = Digest.Sha1().Hash(list.ToArray());
				this._accept = Convert.ToBase64String(array);
			}

			// Token: 0x060006B7 RID: 1719 RVA: 0x00022100 File Offset: 0x00020300
			private string ReadLine(ITcpClient s)
			{
				List<byte> list = new List<byte>(64);
				byte[] array = new byte[1];
				for (;;)
				{
					int num = s.Read(array, 0, 1);
					if (num == 0)
					{
						Thread.Sleep(10);
					}
					else
					{
						if (num < 0)
						{
							break;
						}
						byte b = array[0];
						if (b == 10)
						{
							goto Block_3;
						}
						if (b != 13)
						{
							list.Add(b);
						}
					}
				}
				throw new IOException("Read Failed");
				Block_3:
				return Encoding.GetString(list.ToArray());
			}

			// Token: 0x060006B8 RID: 1720 RVA: 0x0002217C File Offset: 0x0002037C
			private bool ParseHeader(string header)
			{
				int num = header.IndexOf(':');
				if (num < 0)
				{
					Debug.LogError("[NetWebSocket] Failed to parse header: " + header, new object[0]);
					return false;
				}
				string text = header.Substring(0, num).Trim().ToLower();
				string text2 = header.Substring(num + 1).Trim();
				this._responseHeaders[text] = text2;
				return true;
			}

			// Token: 0x060006B9 RID: 1721 RVA: 0x000221E4 File Offset: 0x000203E4
			private string GetResponseHeader(string key)
			{
				string text;
				if (this._responseHeaders.TryGetValue(key.ToLower(), out text))
				{
					return text;
				}
				return string.Empty;
			}

			// Token: 0x060006BA RID: 1722 RVA: 0x00022210 File Offset: 0x00020410
			private byte[] Read(int count)
			{
				byte[] array = new byte[count];
				int i = 0;
				while (i < count)
				{
					if (!this._running)
					{
						throw new Exception("Read aborted");
					}
					int num = this._client.Read(array, i, count - i);
					if (num < 0)
					{
						throw new Exception("Read Failed");
					}
					i += num;
					if (num == 0)
					{
						Thread.Sleep(10);
					}
				}
				return array;
			}

			// Token: 0x060006BB RID: 1723 RVA: 0x00022280 File Offset: 0x00020480
			private short ReadInt16()
			{
				byte[] array = this.Read(2);
				Array.Reverse(array);
				return BitConverter.ToInt16(array, 0);
			}

			// Token: 0x060006BC RID: 1724 RVA: 0x000222A4 File Offset: 0x000204A4
			private int ReadInt32()
			{
				byte[] array = this.Read(4);
				Array.Reverse(array);
				return BitConverter.ToInt32(array, 0);
			}

			// Token: 0x060006BD RID: 1725 RVA: 0x000222C8 File Offset: 0x000204C8
			private long ReadInt64()
			{
				byte[] array = this.Read(8);
				Array.Reverse(array);
				return BitConverter.ToInt64(array, 0);
			}

			// Token: 0x060006BE RID: 1726 RVA: 0x000222EC File Offset: 0x000204EC
			private byte[] WriteInt16(short value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x060006BF RID: 1727 RVA: 0x00022308 File Offset: 0x00020508
			private byte[] WriteInt32(int value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x060006C0 RID: 1728 RVA: 0x00022324 File Offset: 0x00020524
			private byte[] WriteInt64(long value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x060006C1 RID: 1729 RVA: 0x00022340 File Offset: 0x00020540
			private WebSocket.WebSocketFrame ReadFrame()
			{
				WebSocket.WebSocketFrame webSocketFrame = new WebSocket.WebSocketFrame();
				byte[] array = this.Read(2);
				byte b = array[0];
				byte b2 = array[1];
				webSocketFrame.fin = (b & 128) != 0;
				webSocketFrame.rsv1 = (b & 64) != 0;
				webSocketFrame.rsv2 = (b & 32) != 0;
				webSocketFrame.rsv3 = (b & 16) != 0;
				webSocketFrame.opcode = (int)(b & 15);
				bool flag = (b2 & 128) != 0;
				int num = (int)(b2 & 127);
				if ((webSocketFrame.opcode & 8) != 0 && num > 125)
				{
					throw new Exception("Protocol error, control frame not allow to have payload > 125");
				}
				if (num == 126)
				{
					num = (int)this.ReadInt16();
				}
				else if (num == 127)
				{
					num = (int)this.ReadInt64();
				}
				if (flag)
				{
					webSocketFrame.mask = this.ReadInt32();
				}
				webSocketFrame.payload = this.Read(num);
				return webSocketFrame;
			}

			// Token: 0x060006C2 RID: 1730 RVA: 0x00022430 File Offset: 0x00020630
			private void WriteFrame(WebSocket.WebSocketFrame frame)
			{
				List<byte> list = new List<byte>();
				byte b = (byte)frame.opcode;
				if (frame.fin)
				{
					b |= 128;
				}
				list.Add(b);
				int num = ((frame.payload == null) ? 0 : frame.payload.Length);
				if (num <= 125)
				{
					list.Add((byte)(128 | num));
				}
				else if (num < 32767)
				{
					list.Add(254);
					this.AddRange(list, this.WriteInt16((short)num));
				}
				else
				{
					list.Add(byte.MaxValue);
					this.AddRange(list, this.WriteInt64((long)num));
				}
				frame.mask = this._random.Next();
				byte[] array = this.WriteInt32(frame.mask);
				this.AddRange(list, array);
				if (frame.payload != null)
				{
					for (int i = 0; i < frame.payload.Length; i++)
					{
						list.Add(frame.payload[i] ^ array[i % 4]);
					}
				}
				if (this._client != null)
				{
					this._client.Write(list.ToArray(), 0, list.Count);
				}
			}

			// Token: 0x060006C3 RID: 1731 RVA: 0x00022568 File Offset: 0x00020768
			private bool SendUpgradeRequest()
			{
				string hostAndPort = this._uri.HostAndPort;
				string text = "http://" + hostAndPort;
				string text2 = string.Concat(new string[]
				{
					"GET ",
					this._uri.PathAndQuery,
					" HTTP/1.1\r\nUpgrade: WebSocket\r\nConnection: Upgrade\r\nHost: ",
					hostAndPort,
					"\r\nOrigin: ",
					text,
					"\r\nSec-WebSocket-Key: ",
					this._key,
					"\r\nSec-WebSocket-Protocol: ",
					this._protocol,
					"\r\nSec-WebSocket-Version: 13\r\n\r\n"
				});
				byte[] bytes = Encoding.GetBytes(text2);
				this._client.Write(bytes, 0, bytes.Length);
				string text3 = this.ReadLine(this._client);
				if (text3 != "HTTP/1.1 101 Switching Protocols")
				{
					throw new IOException("Invalid handshake response: " + text3);
				}
				while (this._running)
				{
					string text4 = this.ReadLine(this._client);
					if (text4.Length != 0)
					{
						if (this.ParseHeader(text4))
						{
							continue;
						}
						Debug.LogError("[NetWebSocket] Failed to parse header: " + text4, new object[0]);
					}
					if (this.GetResponseHeader("connection").ToLower() != "upgrade")
					{
						throw new IOException("Unknow connection header: " + this.GetResponseHeader("connection"));
					}
					if (this.GetResponseHeader("upgrade").ToLower() != "websocket")
					{
						throw new IOException("Unknow upgrade header: " + this.GetResponseHeader("upgrade"));
					}
					if (this.GetResponseHeader("Sec-WebSocket-Accept") != this._accept)
					{
						throw new IOException("Unknow connection accpet key " + this.GetResponseHeader("Sec-WebSocket-Accept"));
					}
					this._state = WebSocketState.Open;
					this.OnConnect();
					return true;
				}
				return false;
			}

			// Token: 0x060006C4 RID: 1732 RVA: 0x00022750 File Offset: 0x00020950
			private int Since(DateTime dt)
			{
				return (int)(DateTime.Now - dt).TotalMilliseconds;
			}

			// Token: 0x060006C5 RID: 1733 RVA: 0x00022774 File Offset: 0x00020974
			private bool NeedPing()
			{
				if (this._parent.PingTimeout == 0)
				{
					return false;
				}
				int num = this.Since(this._lastPing);
				int num2 = this._parent.PingTimeout / 2;
				return num > num2;
			}

			// Token: 0x060006C6 RID: 1734 RVA: 0x000227B8 File Offset: 0x000209B8
			private void CheckTimeout()
			{
				if (this._parent.PingTimeout > 0 && this.Since(this._lastRead) > this._parent.PingTimeout)
				{
					throw new IOException("connection timed out");
				}
				if (this._parent.ActivityTimeout > 0 && this.Since(this._lastActivity) > this._parent.ActivityTimeout)
				{
					Debug.Log("[NetWebSocket] Closing idle connection", new object[0]);
					this._running = false;
				}
			}

			// Token: 0x060006C7 RID: 1735 RVA: 0x00022844 File Offset: 0x00020A44
			private void SendPing()
			{
				this._lastPing = DateTime.Now;
				this.WriteFrame(new WebSocket.WebSocketFrame
				{
					fin = true,
					opcode = 9
				});
			}

			// Token: 0x060006C8 RID: 1736 RVA: 0x00022878 File Offset: 0x00020A78
			private void SendClose()
			{
				this.WriteFrame(new WebSocket.WebSocketFrame
				{
					fin = true,
					opcode = 8
				});
			}

			// Token: 0x060006C9 RID: 1737 RVA: 0x000228A0 File Offset: 0x00020AA0
			private void MainLoop()
			{
				this._lastPing = DateTime.Now;
				this._lastActivity = DateTime.Now;
				this._lastRead = DateTime.Now;
				while (this._running)
				{
					WebSocket.WebSocketFrame webSocketFrame = null;
					Queue<WebSocket.WebSocketFrame> writeQueue = this._writeQueue;
					lock (writeQueue)
					{
						if (this._writeQueue.Count > 0)
						{
							webSocketFrame = this._writeQueue.Dequeue();
						}
					}
					if (!this._client.Connected)
					{
						this.Error("[NetWebSocket] Lost connection");
						return;
					}
					if (webSocketFrame != null)
					{
						this._lastActivity = DateTime.Now;
						this.WriteFrame(webSocketFrame);
					}
					else if (this._client.DataAvailable)
					{
						webSocketFrame = this.ReadFrame();
						switch (webSocketFrame.opcode)
						{
						case 1:
							this._lastActivity = DateTime.Now;
							this.OnMessage(Encoding.GetString(webSocketFrame.payload));
							break;
						case 2:
							this._lastActivity = DateTime.Now;
							this.OnData(webSocketFrame.payload);
							break;
						case 8:
							Debug.Log("Got close!", new object[0]);
							this.Error("[NetWebSocket] Connection Closed by Server");
							return;
						case 9:
							this.WriteFrame(new WebSocket.WebSocketFrame
							{
								fin = true,
								opcode = 10
							});
							break;
						case 10:
							this._ping = this.Since(this._lastPing);
							break;
						}
						this._lastPing = DateTime.Now;
						this._lastRead = DateTime.Now;
					}
					else if (this.NeedPing())
					{
						this.SendPing();
					}
					else
					{
						this.CheckTimeout();
						Thread.Sleep(5);
					}
				}
			}

			// Token: 0x04000419 RID: 1049
			public WebSocket _parent;

			// Token: 0x0400041A RID: 1050
			public ITcpClient _client;

			// Token: 0x0400041B RID: 1051
			public Uri _uri;

			// Token: 0x0400041C RID: 1052
			public bool _running;

			// Token: 0x0400041D RID: 1053
			public Thread _thread;

			// Token: 0x0400041E RID: 1054
			public Random _random = new Random();

			// Token: 0x0400041F RID: 1055
			public WebSocketState _state;

			// Token: 0x04000420 RID: 1056
			public string _protocol;

			// Token: 0x04000421 RID: 1057
			public int _ping;

			// Token: 0x04000422 RID: 1058
			public DateTime _lastPing;

			// Token: 0x04000423 RID: 1059
			public DateTime _lastRead;

			// Token: 0x04000424 RID: 1060
			public DateTime _lastActivity;

			// Token: 0x04000425 RID: 1061
			public string _key;

			// Token: 0x04000426 RID: 1062
			public string _accept;

			// Token: 0x04000427 RID: 1063
			public Dictionary<string, string> _responseHeaders = new Dictionary<string, string>();

			// Token: 0x04000428 RID: 1064
			public Queue<WebSocket.WebSocketFrame> _writeQueue = new Queue<WebSocket.WebSocketFrame>();
		}
	}
}
