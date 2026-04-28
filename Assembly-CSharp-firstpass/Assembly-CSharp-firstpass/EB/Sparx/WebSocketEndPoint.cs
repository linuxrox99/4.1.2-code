using System;
using System.Collections;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x020001A4 RID: 420
	public class WebSocketEndPoint : HttpEndPoint
	{
		// Token: 0x06000CC8 RID: 3272 RVA: 0x00037D38 File Offset: 0x00035F38
		public WebSocketEndPoint(string endPoint, EndPointOptions options)
			: base(WebSocketEndPoint.MakeHttpEndpoint(endPoint), options)
		{
			this._wsUrl = new Uri(endPoint);
			this._socket = new TalkWebSocket();
			this._socket.ActivityTimeout = options.ActivityTimeout;
			this._socket.OnError += this.OnError;
			if (options.KeepAlive)
			{
				this.ConnectIfNeeded();
			}
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00037DB0 File Offset: 0x00035FB0
		private static string MakeHttpEndpoint(string endPoint)
		{
			return endPoint.Replace("wss://", "https://").Replace("ws://", "http://");
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00037DD4 File Offset: 0x00035FD4
		public override void Dispose()
		{
			base.Dispose();
			if (this._socket != null)
			{
				this._socket.Dispose();
				this._socket = null;
			}
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00037DFC File Offset: 0x00035FFC
		private void OnError(string error)
		{
			if (base.Options.KeepAlive)
			{
				this._deferred.Defer(new Action(delegate
				{
					Coroutines.SetTimeout(delegate
					{
						Debug.Log("Reconnecting", new object[0]);
						this.ConnectIfNeeded();
					}, 1000);
				}), new object[0]);
			}
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00037E3C File Offset: 0x0003603C
		private void ConnectIfNeeded()
		{
			if (this._socket.State < WebSocketState.Connecting)
			{
				this._socket.ConnectAsync(this._wsUrl, base.Options.Protocol, base.Options.Key);
			}
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x00037E88 File Offset: 0x00036088
		public override void Update()
		{
			base.Update();
			this._deferred.Dispatch();
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00037E9C File Offset: 0x0003609C
		public override void RPC(string name, ArrayList args, Action<string, object> callback)
		{
			this.ConnectIfNeeded();
			this._socket.RPC(name, args, delegate(string err, object result)
			{
				this._deferred.Defer(callback, new object[] { err, result });
			});
		}

		// Token: 0x04000735 RID: 1845
		private TalkWebSocket _socket;

		// Token: 0x04000736 RID: 1846
		private Deferred _deferred = new Deferred(8);

		// Token: 0x04000737 RID: 1847
		private Uri _wsUrl;
	}
}
