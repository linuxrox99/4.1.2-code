using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F8 RID: 248
[MenuItem(Path = "Actions/Set Label String")]
public class SequenceAction_SetLabelString : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000649 RID: 1609 RVA: 0x00026E88 File Offset: 0x00025088
	[Entry]
	public void Set()
	{
		GameObject gameObject = GameObject.Find(this.ParentName);
		if (gameObject != null)
		{
			UIUtils.SetLabelContents(gameObject, this.LabelName, this.StringId);
		}
		this.Out.Invoke();
	}

	// Token: 0x040005CB RID: 1483
	[Property]
	public string StringId = string.Empty;

	// Token: 0x040005CC RID: 1484
	[Property]
	public string ParentName = string.Empty;

	// Token: 0x040005CD RID: 1485
	[Property]
	public string LabelName = string.Empty;

	// Token: 0x040005CE RID: 1486
	[Trigger]
	public Trigger Out = new Trigger();
}
