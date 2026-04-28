using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x0200010E RID: 270
	public abstract class Condition : Operation
	{
		// Token: 0x06000798 RID: 1944 RVA: 0x00026028 File Offset: 0x00024228
		public override void OnInputChanged()
		{
			if (this.AutoCheck)
			{
				this.Activate();
			}
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0002603C File Offset: 0x0002423C
		public override void Init()
		{
			base.Init();
			if (this.AutoCheck)
			{
				this.Activate();
			}
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00026058 File Offset: 0x00024258
		[Entry]
		public void Check()
		{
			this.Activate();
		}

		// Token: 0x040004CA RID: 1226
		[Property]
		public bool AutoCheck = true;
	}
}
