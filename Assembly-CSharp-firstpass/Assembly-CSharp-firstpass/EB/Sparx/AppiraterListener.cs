using System;

namespace EB.Sparx
{
	// Token: 0x0200014B RID: 331
	public interface AppiraterListener
	{
		// Token: 0x060009AD RID: 2477
		void OnDisplay();

		// Token: 0x060009AE RID: 2478
		void OnRated();

		// Token: 0x060009AF RID: 2479
		void OnDeclined();

		// Token: 0x060009B0 RID: 2480
		void OnRemind();
	}
}
