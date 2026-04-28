using System;
using EB.Sparx;

namespace EB.IAP.Internal
{
	// Token: 0x020000CA RID: 202
	internal class ProviderFactory
	{
		// Token: 0x06000618 RID: 1560 RVA: 0x0001F3F0 File Offset: 0x0001D5F0
		public static Provider Create(Config config)
		{
			if (Device.MobilePlatform == "amazonapp")
			{
				return AmazonProvider.Create(config);
			}
			return GoogleProvider.Create(config);
		}
	}
}
