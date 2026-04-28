using System;

namespace EB
{
	// Token: 0x02000099 RID: 153
	public class Uri
	{
		// Token: 0x060004EE RID: 1262 RVA: 0x00018AC8 File Offset: 0x00016CC8
		public Uri(string url)
		{
			this.Parse(url);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00018AE4 File Offset: 0x00016CE4
		public Uri()
		{
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00018AF8 File Offset: 0x00016CF8
		public string Protocol
		{
			get
			{
				return this.GetComponent(Uri.Component.Protocol, string.Empty);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00018B08 File Offset: 0x00016D08
		public string Scheme
		{
			get
			{
				return this.GetComponent(Uri.Component.Protocol, string.Empty);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00018B18 File Offset: 0x00016D18
		public string User
		{
			get
			{
				return this.GetComponent(Uri.Component.User, string.Empty);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00018B28 File Offset: 0x00016D28
		public string Password
		{
			get
			{
				return this.GetComponent(Uri.Component.Password, string.Empty);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00018B38 File Offset: 0x00016D38
		public string Host
		{
			get
			{
				return this.GetComponent(Uri.Component.Host, string.Empty);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00018B48 File Offset: 0x00016D48
		public string Query
		{
			get
			{
				return this.GetComponent(Uri.Component.Query, string.Empty);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00018B58 File Offset: 0x00016D58
		public string Path
		{
			get
			{
				return this.GetComponent(Uri.Component.Path, "/");
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x00018B68 File Offset: 0x00016D68
		public int Port
		{
			get
			{
				return int.Parse(this.GetComponent(Uri.Component.Port, this.GetDefaultPort().ToString()));
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00018B90 File Offset: 0x00016D90
		public string HostAndPort
		{
			get
			{
				string text = this.Host;
				if (this.Port != this.GetDefaultPort())
				{
					text = text + ":" + this.Port;
				}
				return text;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x00018BD0 File Offset: 0x00016DD0
		public string PathAndQuery
		{
			get
			{
				string text = this.Path;
				if (!string.IsNullOrEmpty(this.Query))
				{
					text = text + '?' + this.Query;
				}
				return text;
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00018C0C File Offset: 0x00016E0C
		public bool Parse(string url)
		{
			this.SetComponent(Uri.Component.Original, url);
			int num = url.IndexOf(':');
			if (num <= 0)
			{
				return false;
			}
			string text = url.Substring(0, num);
			this.SetComponent(Uri.Component.Protocol, text);
			url = url.Substring(num);
			if (!url.StartsWith("://"))
			{
				return false;
			}
			url = url.Substring(3);
			if (this.Scheme.Equals("file"))
			{
				num = url.IndexOf(":/");
				if (num > 0)
				{
					url = url.Substring(num + 1);
				}
			}
			int num2 = url.IndexOf('/');
			int num3 = url.IndexOf('@');
			if (num3 >= 0 && (num2 < 0 || num2 > num3))
			{
				string text2 = url.Substring(0, num3);
				url = url.Substring(num3 + 1);
				num = text2.IndexOf(':');
				if (num >= 0)
				{
					this.SetComponent(Uri.Component.User, text2.Substring(0, num));
					this.SetComponent(Uri.Component.User, text2.Substring(num + 1));
				}
				else
				{
					this.SetComponent(Uri.Component.User, text2);
				}
			}
			num = url.IndexOfAny(new char[] { '/', '?', ':' });
			if (num < 0)
			{
				this.SetComponent(Uri.Component.Host, url);
			}
			else
			{
				this.SetComponent(Uri.Component.Host, url.Substring(0, num));
				char c = url[num];
				url = url.Substring(num + 1);
				if (c == ':')
				{
					num = url.IndexOfAny(new char[] { '/', '?' });
					string text3 = string.Empty;
					if (num < 0)
					{
						text3 = url;
						url = string.Empty;
					}
					else
					{
						text3 = url.Substring(0, num);
						url = url.Substring(num + 1);
					}
					int num4 = 0;
					if (!int.TryParse(text3, out num4))
					{
						return false;
					}
					this.SetComponent(Uri.Component.Port, num4.ToString());
				}
				num = url.IndexOf('?');
				if (num < 0)
				{
					this.SetComponent(Uri.Component.Path, "/" + url);
				}
				else
				{
					this.SetComponent(Uri.Component.Path, "/" + url.Substring(0, num));
					this.SetComponent(Uri.Component.Query, url.Substring(num + 1));
				}
			}
			return true;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00018E30 File Offset: 0x00017030
		public int GetDefaultPort()
		{
			string protocol = this.Protocol;
			switch (protocol)
			{
			case "http":
			case "ws":
				return 80;
			case "https":
			case "wss":
				return 443;
			case "ssh":
				return 22;
			case "ftp":
				return 21;
			}
			return 0;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00018EE8 File Offset: 0x000170E8
		public void Print()
		{
			for (int i = 0; i < this._components.Length; i++)
			{
				Debug.Log("Component {0}:{1}", new object[]
				{
					(Uri.Component)i,
					this._components[i]
				});
			}
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00018F34 File Offset: 0x00017134
		public override string ToString()
		{
			string text = this.Protocol + "://";
			if (!string.IsNullOrEmpty(this.User))
			{
				text += this.User;
				if (!string.IsNullOrEmpty(this.Password))
				{
					text = text + ":" + this.Password;
				}
				text += "@";
			}
			text += this.HostAndPort;
			return text + this.PathAndQuery;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00018FB8 File Offset: 0x000171B8
		public void SetComponent(Uri.Component c, string value)
		{
			this._components[(int)c] = value;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00018FC4 File Offset: 0x000171C4
		public string GetComponent(Uri.Component c, string def)
		{
			string text = this._components[(int)c];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return def;
		}

		// Token: 0x040002C5 RID: 709
		private string[] _components = new string[8];

		// Token: 0x0200009A RID: 154
		public enum Component
		{
			// Token: 0x040002C8 RID: 712
			Original,
			// Token: 0x040002C9 RID: 713
			Protocol,
			// Token: 0x040002CA RID: 714
			User,
			// Token: 0x040002CB RID: 715
			Password,
			// Token: 0x040002CC RID: 716
			Host,
			// Token: 0x040002CD RID: 717
			Port,
			// Token: 0x040002CE RID: 718
			Path,
			// Token: 0x040002CF RID: 719
			Query,
			// Token: 0x040002D0 RID: 720
			Count
		}
	}
}
