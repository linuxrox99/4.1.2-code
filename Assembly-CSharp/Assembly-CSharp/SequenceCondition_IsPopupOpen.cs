using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000144 RID: 324
[MenuItem(Path = "Conditions/Is Popup Open")]
public class SequenceCondition_IsPopupOpen : Condition
{
	// Token: 0x0600071D RID: 1821 RVA: 0x0002AEB8 File Offset: 0x000290B8
	public override bool Update()
	{
		if (ScreenManager.Instance.IsPopupOpen(this.PopupName))
		{
			this.IsOpen.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		else
		{
			this.IsNotOpen.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006D7 RID: 1751
	[Property]
	public string PopupName = string.Empty;

	// Token: 0x040006D8 RID: 1752
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006D9 RID: 1753
	[Trigger]
	public Trigger IsOpen = new Trigger();

	// Token: 0x040006DA RID: 1754
	[Trigger]
	public Trigger IsNotOpen = new Trigger();
}
