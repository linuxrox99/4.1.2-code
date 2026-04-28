using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200016D RID: 365
[MenuItem(Path = "Events/OnButtonPressed")]
public class SequenceEvent_OnButtonPressed : EB.Sequence.Runtime.Event
{
	// Token: 0x0600077D RID: 1917 RVA: 0x0002CB58 File Offset: 0x0002AD58
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target.ToString();
		return string.IsNullOrEmpty(this.TutorialId) || this.TutorialId == text;
	}

	// Token: 0x04000776 RID: 1910
	[Property]
	public string TutorialId = string.Empty;
}
