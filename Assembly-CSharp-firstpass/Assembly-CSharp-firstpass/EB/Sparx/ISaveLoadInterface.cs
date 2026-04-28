using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200018E RID: 398
	public interface ISaveLoadInterface
	{
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000C0A RID: 3082
		string Key { get; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000C0B RID: 3083
		bool PostLoadSaveRequired { get; }

		// Token: 0x06000C0C RID: 3084
		IEnumerator Save(Id userId, Hashtable data);

		// Token: 0x06000C0D RID: 3085
		IEnumerator Load(Id userId, Hashtable data);

		// Token: 0x06000C0E RID: 3086
		IEnumerator PostLoad(Id userId);
	}
}
