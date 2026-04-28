using System;

namespace EB
{
	// Token: 0x02000084 RID: 132
	public class SafeValue
	{
		// Token: 0x06000467 RID: 1127 RVA: 0x00016B04 File Offset: 0x00014D04
		public SafeValue(byte[] v)
		{
			this._v = v;
			this._r = DateTime.Now.Ticks;
			this._h = Hash.FNV64(this._v, this._r);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00016B4C File Offset: 0x00014D4C
		public byte[] Get()
		{
			long num = Hash.FNV64(this._v, this._r);
			if (num != this._h)
			{
				SafeValue.Breach = true;
				return new byte[this._v.Length];
			}
			return this._v;
		}

		// Token: 0x04000298 RID: 664
		private byte[] _v;

		// Token: 0x04000299 RID: 665
		private long _h;

		// Token: 0x0400029A RID: 666
		private long _r;

		// Token: 0x0400029B RID: 667
		public static bool Breach;
	}
}
