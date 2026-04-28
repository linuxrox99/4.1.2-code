using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x02000324 RID: 804
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000E")]
	public class ZlibException : Exception
	{
		// Token: 0x06001772 RID: 6002 RVA: 0x00072C50 File Offset: 0x00070E50
		public ZlibException()
		{
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x00072C58 File Offset: 0x00070E58
		public ZlibException(string s)
			: base(s)
		{
		}
	}
}
