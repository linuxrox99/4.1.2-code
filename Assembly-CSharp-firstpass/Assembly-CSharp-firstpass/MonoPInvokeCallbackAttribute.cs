using System;

// Token: 0x02000098 RID: 152
public class MonoPInvokeCallbackAttribute : Attribute
{
	// Token: 0x060004ED RID: 1261 RVA: 0x00018AB8 File Offset: 0x00016CB8
	public MonoPInvokeCallbackAttribute(Type t)
	{
		this.type = t;
	}

	// Token: 0x040002C4 RID: 708
	protected Type type;
}
