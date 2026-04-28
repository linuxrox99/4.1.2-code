using System;

namespace EB.Collections
{
	// Token: 0x02000054 RID: 84
	public class Tuple<T1, T2>
	{
		// Token: 0x0600034B RID: 843 RVA: 0x00010BC4 File Offset: 0x0000EDC4
		public Tuple(T1 item1, T2 item2)
		{
			this.Item1 = item1;
			this.Item2 = item2;
		}

		// Token: 0x040001E2 RID: 482
		public T1 Item1;

		// Token: 0x040001E3 RID: 483
		public T2 Item2;
	}
}
