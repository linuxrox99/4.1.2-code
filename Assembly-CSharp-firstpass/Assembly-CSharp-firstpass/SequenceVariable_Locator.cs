using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000100 RID: 256
[MenuItem(Path = "Variables/Locator", VariableType = typeof(GameObject))]
public class SequenceVariable_Locator : Variable
{
	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x06000758 RID: 1880 RVA: 0x000259F8 File Offset: 0x00023BF8
	// (set) Token: 0x06000759 RID: 1881 RVA: 0x00025A08 File Offset: 0x00023C08
	public override object Value
	{
		get
		{
			return GameObject.Find(this.LocatorName);
		}
		set
		{
			throw new EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}

	// Token: 0x040004B2 RID: 1202
	[Property(Hint = "Scene")]
	public string targetScene = string.Empty;

	// Token: 0x040004B3 RID: 1203
	[Property(Description = "Locator Name", Hint = "Locator")]
	public string LocatorName = string.Empty;
}
