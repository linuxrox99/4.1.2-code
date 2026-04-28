using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000216 RID: 534
public static class MiniJsonExtensions
{
	// Token: 0x060010AC RID: 4268 RVA: 0x00045984 File Offset: 0x00043B84
	public static string toJson(this Hashtable obj)
	{
		return MiniJSON.jsonEncode(obj);
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x0004598C File Offset: 0x00043B8C
	public static string toJson(this Dictionary<string, string> obj)
	{
		return MiniJSON.jsonEncode(obj);
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x00045994 File Offset: 0x00043B94
	public static ArrayList arrayListFromJson(this string json)
	{
		return MiniJSON.jsonDecode(json) as ArrayList;
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x000459A4 File Offset: 0x00043BA4
	public static Hashtable hashtableFromJson(this string json)
	{
		return MiniJSON.jsonDecode(json) as Hashtable;
	}
}
