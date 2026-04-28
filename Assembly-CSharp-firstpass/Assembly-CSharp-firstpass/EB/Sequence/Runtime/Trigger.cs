using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000107 RID: 263
	public class Trigger
	{
		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000777 RID: 1911 RVA: 0x00025D0C File Offset: 0x00023F0C
		// (remove) Token: 0x06000778 RID: 1912 RVA: 0x00025D28 File Offset: 0x00023F28
		public event Action trigger;

		// Token: 0x06000779 RID: 1913 RVA: 0x00025D44 File Offset: 0x00023F44
		public bool IsValid()
		{
			return this.trigger != null;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00025D54 File Offset: 0x00023F54
		public void Invoke()
		{
			if (this.trigger != null)
			{
				this.trigger();
			}
		}
	}
}
