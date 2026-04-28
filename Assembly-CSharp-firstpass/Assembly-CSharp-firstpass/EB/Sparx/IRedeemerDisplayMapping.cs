using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000187 RID: 391
	public abstract class IRedeemerDisplayMapping
	{
		// Token: 0x06000BDD RID: 3037 RVA: 0x00034BBC File Offset: 0x00032DBC
		public IRedeemerDisplayMapping(string type, string data)
		{
			this.Type = type;
			this.Data = data;
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x00034BD4 File Offset: 0x00032DD4
		// (set) Token: 0x06000BDF RID: 3039 RVA: 0x00034BDC File Offset: 0x00032DDC
		public string Type { get; protected set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x00034BE8 File Offset: 0x00032DE8
		// (set) Token: 0x06000BE1 RID: 3041 RVA: 0x00034BF0 File Offset: 0x00032DF0
		public string Data { get; protected set; }

		// Token: 0x06000BE2 RID: 3042
		public abstract string GetTexture(RedeemerItem item, bool large = false);

		// Token: 0x06000BE3 RID: 3043
		public abstract Color GetQuantityColour(RedeemerItem item);

		// Token: 0x06000BE4 RID: 3044
		public abstract Color GetBackgroundColour(RedeemerItem item);

		// Token: 0x06000BE5 RID: 3045
		public abstract string GetLabel(RedeemerItem item);

		// Token: 0x06000BE6 RID: 3046
		public abstract string GetDescription(RedeemerItem item);

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000BE7 RID: 3047
		public abstract bool IsValid { get; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x00034BFC File Offset: 0x00032DFC
		public bool UseForAllData
		{
			get
			{
				return this.Data == "*";
			}
		}
	}
}
