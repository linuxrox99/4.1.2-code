using System;
using System.Collections;
using EB.Net;

namespace EB.Sparx
{
	// Token: 0x020001BA RID: 442
	public class Request
	{
		// Token: 0x06000D90 RID: 3472 RVA: 0x00039C24 File Offset: 0x00037E24
		public Request(string url, bool isPost)
		{
			this._url = new Uri(url);
			this._isPost = isPost;
			this.numRetries = 5;
			this._query = QueryString.Parse(this._url.Query);
			if (isPost)
			{
				this._data = new Hashtable();
			}
			else
			{
				this._data = this._query;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x00039C8C File Offset: 0x00037E8C
		// (set) Token: 0x06000D92 RID: 3474 RVA: 0x00039C94 File Offset: 0x00037E94
		public object userData { get; set; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x00039CA0 File Offset: 0x00037EA0
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x00039CA8 File Offset: 0x00037EA8
		public int id { get; set; }

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00039CB4 File Offset: 0x00037EB4
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x00039CBC File Offset: 0x00037EBC
		public Action<byte[]> dataCallback { get; set; }

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x00039CC8 File Offset: 0x00037EC8
		// (set) Token: 0x06000D98 RID: 3480 RVA: 0x00039CD0 File Offset: 0x00037ED0
		public Action<WebRequest> headersCallback { get; set; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x00039CDC File Offset: 0x00037EDC
		public Hashtable query
		{
			get
			{
				return this._query;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x00039CE4 File Offset: 0x00037EE4
		public Hashtable data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x00039CEC File Offset: 0x00037EEC
		public bool isPost
		{
			get
			{
				return this._isPost;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x00039CF4 File Offset: 0x00037EF4
		public Uri uri
		{
			get
			{
				return this._url;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x00039CFC File Offset: 0x00037EFC
		// (set) Token: 0x06000D9E RID: 3486 RVA: 0x00039D04 File Offset: 0x00037F04
		public int numRetries { get; set; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x00039D10 File Offset: 0x00037F10
		public string url
		{
			get
			{
				return string.Concat(new string[]
				{
					this._url.Scheme,
					"://",
					this._url.HostAndPort,
					this._url.Path,
					"?",
					QueryString.Stringify(this._query)
				});
			}
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x00039D74 File Offset: 0x00037F74
		public void AddQuery(string key, object value)
		{
			this._query[key] = value;
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00039D84 File Offset: 0x00037F84
		public void AddData(string key, object value)
		{
			this._data[key] = value;
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x00039D94 File Offset: 0x00037F94
		public void AddData(Hashtable data)
		{
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
			}
		}

		// Token: 0x04000796 RID: 1942
		private Hashtable _data;

		// Token: 0x04000797 RID: 1943
		private Hashtable _query;

		// Token: 0x04000798 RID: 1944
		private Uri _url;

		// Token: 0x04000799 RID: 1945
		private bool _isPost;
	}
}
