using System;

namespace Kabam.SimpleJSON
{
	// Token: 0x020001EE RID: 494
	internal class JSONLazyCreator : JSONNode
	{
		// Token: 0x06000F8B RID: 3979 RVA: 0x00040384 File Offset: 0x0003E584
		public JSONLazyCreator(JSONNode aNode)
		{
			this.m_Node = aNode;
			this.m_Key = null;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x0004039C File Offset: 0x0003E59C
		public JSONLazyCreator(JSONNode aNode, string aKey)
		{
			this.m_Node = aNode;
			this.m_Key = aKey;
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x000403B4 File Offset: 0x0003E5B4
		private void Set(JSONNode aVal)
		{
			if (this.m_Key == null)
			{
				this.m_Node.Add(aVal);
			}
			else
			{
				this.m_Node.Add(this.m_Key, aVal);
			}
			this.m_Node = null;
		}

		// Token: 0x17000287 RID: 647
		public override JSONNode this[int aIndex]
		{
			get
			{
				return new JSONLazyCreator(this);
			}
			set
			{
				this.Set(new JSONArray { value });
			}
		}

		// Token: 0x17000288 RID: 648
		public override JSONNode this[string aKey]
		{
			get
			{
				return new JSONLazyCreator(this, aKey);
			}
			set
			{
				this.Set(new JSONClass { { aKey, value } });
			}
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x00040448 File Offset: 0x0003E648
		public override void Add(JSONNode aItem)
		{
			this.Set(new JSONArray { aItem });
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0004046C File Offset: 0x0003E66C
		public override void Add(string aKey, JSONNode aItem)
		{
			this.Set(new JSONClass { { aKey, aItem } });
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x00040490 File Offset: 0x0003E690
		public override bool Equals(object obj)
		{
			return obj == null || object.ReferenceEquals(this, obj);
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x000404A4 File Offset: 0x0003E6A4
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x000404AC File Offset: 0x0003E6AC
		public override string ToString()
		{
			return string.Empty;
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x000404B4 File Offset: 0x0003E6B4
		public override string ToString(string aPrefix)
		{
			return string.Empty;
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x000404BC File Offset: 0x0003E6BC
		// (set) Token: 0x06000F99 RID: 3993 RVA: 0x000404D8 File Offset: 0x0003E6D8
		public override int AsInt
		{
			get
			{
				JSONData jsondata = new JSONData(0);
				this.Set(jsondata);
				return 0;
			}
			set
			{
				JSONData jsondata = new JSONData(value);
				this.Set(jsondata);
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x000404F4 File Offset: 0x0003E6F4
		// (set) Token: 0x06000F9B RID: 3995 RVA: 0x00040514 File Offset: 0x0003E714
		public override long AsLong
		{
			get
			{
				JSONData jsondata = new JSONData(0L);
				this.Set(jsondata);
				return 0L;
			}
			set
			{
				JSONData jsondata = new JSONData(value);
				this.Set(jsondata);
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000F9C RID: 3996 RVA: 0x00040530 File Offset: 0x0003E730
		// (set) Token: 0x06000F9D RID: 3997 RVA: 0x00040554 File Offset: 0x0003E754
		public override float AsFloat
		{
			get
			{
				JSONData jsondata = new JSONData(0f);
				this.Set(jsondata);
				return 0f;
			}
			set
			{
				JSONData jsondata = new JSONData(value);
				this.Set(jsondata);
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x00040570 File Offset: 0x0003E770
		// (set) Token: 0x06000F9F RID: 3999 RVA: 0x0004059C File Offset: 0x0003E79C
		public override double AsDouble
		{
			get
			{
				JSONData jsondata = new JSONData(0.0);
				this.Set(jsondata);
				return 0.0;
			}
			set
			{
				JSONData jsondata = new JSONData(value);
				this.Set(jsondata);
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x000405B8 File Offset: 0x0003E7B8
		// (set) Token: 0x06000FA1 RID: 4001 RVA: 0x000405D4 File Offset: 0x0003E7D4
		public override bool AsBool
		{
			get
			{
				JSONData jsondata = new JSONData(false);
				this.Set(jsondata);
				return false;
			}
			set
			{
				JSONData jsondata = new JSONData(value);
				this.Set(jsondata);
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x000405F0 File Offset: 0x0003E7F0
		public override JSONArray AsArray
		{
			get
			{
				JSONArray jsonarray = new JSONArray();
				this.Set(jsonarray);
				return jsonarray;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x0004060C File Offset: 0x0003E80C
		public override JSONClass AsObject
		{
			get
			{
				JSONClass jsonclass = new JSONClass();
				this.Set(jsonclass);
				return jsonclass;
			}
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x00040628 File Offset: 0x0003E828
		public static bool operator ==(JSONLazyCreator a, object b)
		{
			return b == null || object.ReferenceEquals(a, b);
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0004063C File Offset: 0x0003E83C
		public static bool operator !=(JSONLazyCreator a, object b)
		{
			return !(a == b);
		}

		// Token: 0x04000843 RID: 2115
		private JSONNode m_Node;

		// Token: 0x04000844 RID: 2116
		private string m_Key;
	}
}
