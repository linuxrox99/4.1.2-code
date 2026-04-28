using System;

namespace EB
{
	// Token: 0x02000086 RID: 134
	public struct SafeInt
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00016CC8 File Offset: 0x00014EC8
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x00016CF8 File Offset: 0x00014EF8
		public int Value
		{
			get
			{
				return (this._v == null) ? 0 : BitConverter.ToInt32(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00016D0C File Offset: 0x00014F0C
		public override bool Equals(object obj)
		{
			if (obj is int)
			{
				return this.Value == (int)obj;
			}
			if (obj is SafeInt)
			{
				return this.Value == ((SafeInt)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00016D68 File Offset: 0x00014F68
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00016D84 File Offset: 0x00014F84
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00016DA0 File Offset: 0x00014FA0
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00016DB0 File Offset: 0x00014FB0
		private void Deserialize(object src)
		{
			int num = 0;
			if (int.TryParse(src.ToString(), out num))
			{
				this.Value = num;
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00016DD8 File Offset: 0x00014FD8
		public static implicit operator SafeInt(int value)
		{
			return new SafeInt
			{
				Value = value
			};
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00016DF8 File Offset: 0x00014FF8
		public static implicit operator int(SafeInt rhs)
		{
			return rhs.Value;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00016E04 File Offset: 0x00015004
		public static SafeInt operator +(SafeInt a, SafeInt b)
		{
			return a.Value + b.Value;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00016E1C File Offset: 0x0001501C
		public static SafeInt operator -(SafeInt a, SafeInt b)
		{
			return a.Value - b.Value;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00016E34 File Offset: 0x00015034
		public static SafeInt operator --(SafeInt a)
		{
			return a.Value - 1;
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00016E44 File Offset: 0x00015044
		public static SafeInt operator ++(SafeInt a)
		{
			return a.Value + 1;
		}

		// Token: 0x0400029D RID: 669
		private SafeValue _v;
	}
}
