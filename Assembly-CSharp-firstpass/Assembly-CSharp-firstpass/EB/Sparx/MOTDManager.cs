using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200017C RID: 380
	public class MOTDManager : SubSystem, Updatable
	{
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x000337F8 File Offset: 0x000319F8
		public bool IsActive
		{
			get
			{
				return this._status.Active;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x00033808 File Offset: 0x00031A08
		public string Url
		{
			get
			{
				string text = this._status.Url;
				if (!this._config.UseSecureEndpoint)
				{
					text = text.Replace("https://", "http://");
				}
				return text;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00033844 File Offset: 0x00031A44
		public List<MOTDTemplate> Templates
		{
			get
			{
				return this._status.Templates;
			}
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x00033854 File Offset: 0x00031A54
		public void Sync(Action<bool, string> cb)
		{
			this._api.FetchStatus(this._config.TemplatesWithStatus, delegate(string error, Hashtable data)
			{
				this.OnFetchStatus(error, data);
				cb(this.IsActive, this.Url);
			});
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00033898 File Offset: 0x00031A98
		private void OnFetchStatus(string error, Hashtable data)
		{
			this._status = new MOTDStatus(data);
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x000338A8 File Offset: 0x00031AA8
		public override void Initialize(Config config)
		{
			this._config = config.MOTDConfig;
			this._api = new MOTDAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x000338D8 File Offset: 0x00031AD8
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x000338DC File Offset: 0x00031ADC
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("motd", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetchStatus(null, hashtable);
				base.State = SubSystemState.Connected;
			}
			else
			{
				this.Sync(delegate(bool active, string url)
				{
					base.State = SubSystemState.Connected;
				});
			}
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x00033934 File Offset: 0x00031B34
		public void Update()
		{
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x00033938 File Offset: 0x00031B38
		public override void Disconnect(bool isLogout)
		{
			this._status = new MOTDStatus(null);
		}

		// Token: 0x040006A1 RID: 1697
		private MOTDConfig _config;

		// Token: 0x040006A2 RID: 1698
		private MOTDAPI _api;

		// Token: 0x040006A3 RID: 1699
		private MOTDStatus _status = new MOTDStatus(null);
	}
}
