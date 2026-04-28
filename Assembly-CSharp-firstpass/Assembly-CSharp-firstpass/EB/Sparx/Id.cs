using System;

namespace EB.Sparx
{
	// Token: 0x020001B8 RID: 440
	public class Id
	{
		// Token: 0x06000D83 RID: 3459 RVA: 0x00039AD0 File Offset: 0x00037CD0
		public Id()
		{
			this._value = 0L;
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x00039AE0 File Offset: 0x00037CE0
		public Id(object value)
		{
			string text = ((value == null) ? string.Empty : value.ToString());
			if (!long.TryParse(text, out this._value))
			{
				this._value = 0L;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x00039B54 File Offset: 0x00037D54
		public long Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x00039B5C File Offset: 0x00037D5C
		public bool Valid
		{
			get
			{
				return this._value != 0L;
			}
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x00039B6C File Offset: 0x00037D6C
		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				Id id = new Id(obj);
				return id._value == this._value;
			}
			return false;
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x00039B98 File Offset: 0x00037D98
		public override int GetHashCode()
		{
			return Hash.StringHash(this.ToString());
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x00039BA8 File Offset: 0x00037DA8
		public override string ToString()
		{
			return this._value.ToString();
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x00039BB8 File Offset: 0x00037DB8
		public static bool operator ==(Id a, Id b)
		{
			Id id = a ?? Id.Null;
			Id id2 = b ?? Id.Null;
			return id._value == id2._value;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x00039BF0 File Offset: 0x00037DF0
		public static bool operator !=(Id a, Id b)
		{
			return !(a == b);
		}

		// Token: 0x04000792 RID: 1938
		public static Id Null = new Id(0);

		// Token: 0x04000793 RID: 1939
		public static Id Offline = new Id(-1);

		// Token: 0x04000794 RID: 1940
		private long _value;
	}
}
