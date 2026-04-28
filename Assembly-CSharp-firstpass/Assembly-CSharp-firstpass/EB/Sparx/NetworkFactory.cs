using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020001AC RID: 428
	public static class NetworkFactory
	{
		// Token: 0x06000D13 RID: 3347 RVA: 0x00038B94 File Offset: 0x00036D94
		public static void Register(string scheme, Type type)
		{
			NetworkFactory._types.Add(scheme, type);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00038BA4 File Offset: 0x00036DA4
		public static Network Create(string url)
		{
			Uri uri = new Uri(url);
			Type type = null;
			if (NetworkFactory._types.TryGetValue(uri.Scheme, out type))
			{
				return (Network)Activator.CreateInstance(type);
			}
			throw new Exception("Uknown network type: " + uri.Scheme);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x00038BF4 File Offset: 0x00036DF4
		public static void Unregister(string scheme)
		{
			NetworkFactory._types.Remove(scheme);
		}

		// Token: 0x04000760 RID: 1888
		private static Dictionary<string, Type> _types = new Dictionary<string, Type>();
	}
}
