using System;

namespace EB
{
	// Token: 0x02000085 RID: 133
	public struct SafeBool
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x00016B94 File Offset: 0x00014D94
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x00016BC4 File Offset: 0x00014DC4
		public bool Value
		{
			get
			{
				return this._v != null && BitConverter.ToBoolean(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00016BD8 File Offset: 0x00014DD8
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00016BE8 File Offset: 0x00014DE8
		private void Deserialize(object src)
		{
			bool flag = false;
			if (bool.TryParse(src.ToString(), out flag))
			{
				this.Value = flag;
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00016C10 File Offset: 0x00014E10
		public override bool Equals(object obj)
		{
			if (obj is bool)
			{
				return this.Value == (bool)obj;
			}
			if (obj is SafeBool)
			{
				return this.Value == ((SafeBool)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00016C6C File Offset: 0x00014E6C
		public override int GetHashCode()
		{
			return (!this.Value) ? 0 : 1;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00016C80 File Offset: 0x00014E80
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00016C9C File Offset: 0x00014E9C
		public static implicit operator SafeBool(bool value)
		{
			return new SafeBool
			{
				Value = value
			};
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00016CBC File Offset: 0x00014EBC
		public static implicit operator bool(SafeBool rhs)
		{
			return rhs.Value;
		}

		// Token: 0x0400029C RID: 668
		private SafeValue _v;
	}
}
