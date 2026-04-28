using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014C RID: 332
[MenuItem(Path = "Conditions/Is Screen Open")]
public class SequenceCondition_IsScreenOpen : Condition
{
	// Token: 0x0600072F RID: 1839 RVA: 0x0002B400 File Offset: 0x00029600
	public override bool Update()
	{
		if (ScreenManager.Instance.IsScreenOpen(this.ScreenName))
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

	// Token: 0x040006F3 RID: 1779
	[Property]
	public string ScreenName = string.Empty;

	// Token: 0x040006F4 RID: 1780
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006F5 RID: 1781
	[Trigger]
	public Trigger IsOpen = new Trigger();

	// Token: 0x040006F6 RID: 1782
	[Trigger]
	public Trigger IsNotOpen = new Trigger();
}
