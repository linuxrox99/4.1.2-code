using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020001B5 RID: 437
	public static class EndPointFactory
	{
		// Token: 0x06000D6D RID: 3437 RVA: 0x00039848 File Offset: 0x00037A48
		public static EndPoint Create(string url, EndPointOptions options)
		{
			Uri uri = new Uri(url);
			string scheme = uri.Scheme;
			if (scheme != null)
			{
				if (EndPointFactory.<>f__switch$mapE == null)
				{
					EndPointFactory.<>f__switch$mapE = new Dictionary<string, int>(4)
					{
						{ "http", 0 },
						{ "https", 0 },
						{ "ws", 1 },
						{ "wss", 1 }
					};
				}
				int num;
				if (EndPointFactory.<>f__switch$mapE.TryGetValue(scheme, out num))
				{
					if (num == 0)
					{
						return new HttpEndPoint(url, options);
					}
					if (num == 1)
					{
						return new WebSocketEndPoint(url, options);
					}
				}
			}
			throw new ArgumentException("Unknown scheme " + uri.Scheme);
		}
	}
}
