using System;

namespace EB.Sparx
{
	// Token: 0x020001A9 RID: 425
	public struct Tracker
	{
		// Token: 0x06000CF3 RID: 3315 RVA: 0x00038940 File Offset: 0x00036B40
		public void Add(int v)
		{
			this.counter += v;
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00038950 File Offset: 0x00036B50
		public void Update(float dT)
		{
			this.interval += dT;
			if (this.interval > 1f)
			{
				this.rate = (float)this.counter / this.interval;
				this.counter = 0;
				this.interval = 0f;
			}
		}

		// Token: 0x04000752 RID: 1874
		public int counter;

		// Token: 0x04000753 RID: 1875
		public int total;

		// Token: 0x04000754 RID: 1876
		public float interval;

		// Token: 0x04000755 RID: 1877
		public float rate;
	}
}
