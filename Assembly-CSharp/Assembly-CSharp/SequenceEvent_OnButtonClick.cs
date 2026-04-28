using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200016C RID: 364
[MenuItem(Path = "Events/OnButtonClick")]
public class SequenceEvent_OnButtonClick : EB.Sequence.Runtime.Event
{
	// Token: 0x0600077B RID: 1915 RVA: 0x0002CB10 File Offset: 0x0002AD10
	public override bool CheckActivate(GameObject instigator, object target)
	{
		string text = target.ToString();
		return string.IsNullOrEmpty(this.TutorialId) || this.TutorialId == text;
	}

	// Token: 0x04000775 RID: 1909
	[Property]
	public string TutorialId = string.Empty;
}
