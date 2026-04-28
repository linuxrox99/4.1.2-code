using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200012D RID: 301
[MenuItem(Path = "Actions/Unlock")]
public class SequenceAction_Unlock : EB.Sequence.Runtime.Action
{
	// Token: 0x060006E7 RID: 1767 RVA: 0x00029F28 File Offset: 0x00028128
	[Entry]
	public void Unlock()
	{
		switch (this._lockType)
		{
		case 0:
			if (!string.IsNullOrEmpty(this.prefabName))
			{
				UnlocksManager.Instance.Unlock(this.prefabName);
			}
			break;
		case 2:
			foreach (string text in this.Unlocks)
			{
				UnlocksManager.Instance.Unlock(text);
			}
			break;
		}
		this.Out.Invoke();
	}

	// Token: 0x04000686 RID: 1670
	[Property(MapTo = typeof(SequenceAction_Unlock.LockType))]
	public int _lockType;

	// Token: 0x04000687 RID: 1671
	[Property(Description = "prefab to unlock (vehicles, visual upgrades)")]
	public string prefabName;

	// Token: 0x04000688 RID: 1672
	[Property]
	public string[] Unlocks = new string[0];

	// Token: 0x04000689 RID: 1673
	[Trigger]
	public Trigger Out = new Trigger();

	// Token: 0x0200012E RID: 302
	public enum LockType
	{
		// Token: 0x0400068B RID: 1675
		VEHICLE,
		// Token: 0x0400068C RID: 1676
		PART,
		// Token: 0x0400068D RID: 1677
		MISC
	}
}
