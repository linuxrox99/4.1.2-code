using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001BF RID: 447
	public class QosProbe : IDisposable
	{
		// Token: 0x06000DE0 RID: 3552 RVA: 0x0003A350 File Offset: 0x00038550
		public QosProbe(int numProbes, int timeoutMs, int size, string hostname, int port)
		{
			this._num = numProbes;
			this._sent = 0;
			this._size = size;
			this._host = hostname;
			this._port = port;
			this._timeout = timeoutMs;
			this._min = 2.14748365E+09f;
			this._max = 0f;
			int num = 10000;
			while (this._client == null)
			{
				try
				{
					this._client = new UdpClient(num, AddressFamily.InterNetwork);
				}
				catch
				{
					num++;
				}
			}
			Debug.Log(string.Concat(new object[] { "QosProbe Bound to ", num, " for  ", hostname }), new object[0]);
			this.SendProbe();
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000DE1 RID: 3553 RVA: 0x0003A430 File Offset: 0x00038630
		// (remove) Token: 0x06000DE2 RID: 3554 RVA: 0x0003A44C File Offset: 0x0003864C
		public event Action OnComplete;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000DE3 RID: 3555 RVA: 0x0003A468 File Offset: 0x00038668
		// (remove) Token: 0x06000DE4 RID: 3556 RVA: 0x0003A484 File Offset: 0x00038684
		public event Action<string> OnError;

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0003A4A0 File Offset: 0x000386A0
		public int AvgPing
		{
			get
			{
				if (this._received == 0)
				{
					return 0;
				}
				return Mathf.RoundToInt(this._sum / (float)this._received);
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0003A4D0 File Offset: 0x000386D0
		public byte[] Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0003A4D8 File Offset: 0x000386D8
		public void Dispose()
		{
			this.OnComplete = null;
			try
			{
				this._client.Close();
			}
			catch
			{
			}
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0003A520 File Offset: 0x00038720
		private void SendProbe()
		{
			if (this._sent < this._num)
			{
				Coroutines.Run(this._Send());
			}
			else if (this.OnComplete != null)
			{
				this.OnComplete();
			}
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0003A568 File Offset: 0x00038768
		private IEnumerator _Send()
		{
			this._sent++;
			byte[] bytes = Crypto.RandomBytes(this._size);
			if (this._hostEntry == null)
			{
				IAsyncResult dns = Dns.BeginGetHostAddresses(this._host, null, null);
				while (!dns.IsCompleted)
				{
					yield return 1;
				}
				try
				{
					IPAddress[] ips = Dns.EndGetHostAddresses(dns);
					foreach (IPAddress ip in ips)
					{
						if (ip.AddressFamily == AddressFamily.InterNetwork)
						{
							this._hostEntry = ip;
							break;
						}
					}
				}
				catch
				{
				}
			}
			if (this._hostEntry == null && this.OnError != null)
			{
				this.OnError(Localizer.GetString("ID_SPARX_ERROR_FAILED_DNS"));
				yield break;
			}
			IPEndPoint ep = new IPEndPoint(this._hostEntry, this._port);
			try
			{
				this._client.Send(bytes, bytes.Length, ep);
			}
			catch
			{
				this.OnError(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"));
				yield break;
			}
			float ping = 0f;
			DateTime start = DateTime.Now;
			IAsyncResult async = this._client.BeginReceive(delegate(IAsyncResult ar)
			{
				ping = (float)(DateTime.Now - start).TotalMilliseconds;
			}, null);
			float timeout = Time.realtimeSinceStartup + (float)this._timeout / 1000f;
			while (!async.IsCompleted)
			{
				if (Time.realtimeSinceStartup >= timeout)
				{
					Debug.LogWarning("QosProbe timed out to " + this._host, new object[0]);
					yield return new WaitForFixedUpdate();
					this.SendProbe();
					yield break;
				}
				yield return 1;
			}
			this._received++;
			this._data = this._client.EndReceive(async, ref ep);
			this._sum += ping;
			this._max = Mathf.Max(this._max, ping);
			this._min = Mathf.Min(this._min, ping);
			this.SendProbe();
			yield break;
		}

		// Token: 0x040007B8 RID: 1976
		private UdpClient _client;

		// Token: 0x040007B9 RID: 1977
		private int _sent;

		// Token: 0x040007BA RID: 1978
		private int _received;

		// Token: 0x040007BB RID: 1979
		private int _size;

		// Token: 0x040007BC RID: 1980
		private int _num;

		// Token: 0x040007BD RID: 1981
		private string _host;

		// Token: 0x040007BE RID: 1982
		private int _port;

		// Token: 0x040007BF RID: 1983
		private int _timeout;

		// Token: 0x040007C0 RID: 1984
		private IPAddress _hostEntry;

		// Token: 0x040007C1 RID: 1985
		private byte[] _data;

		// Token: 0x040007C2 RID: 1986
		private float _sum;

		// Token: 0x040007C3 RID: 1987
		private float _min;

		// Token: 0x040007C4 RID: 1988
		private float _max;
	}
}
