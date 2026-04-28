using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200010C RID: 268
[MenuItem(Path = "Actions/Telemetry Event")]
public class SequenceAction_TelemetryEvent : EB.Sequence.Runtime.Action
{
	// Token: 0x0600067A RID: 1658 RVA: 0x00027F18 File Offset: 0x00026118
	[Entry]
	public void Record()
	{
		string text = this.name;
		if (!string.IsNullOrEmpty(this.category))
		{
			text = this.category + "/" + this.name;
		}
		Telemetry.Event(text, this.value, null);
		if (this.flush)
		{
			Telemetry.Flush();
		}
	}

	// Token: 0x0400060D RID: 1549
	[Property]
	public string name = string.Empty;

	// Token: 0x0400060E RID: 1550
	[Property]
	public string category = "tut";

	// Token: 0x0400060F RID: 1551
	[Property]
	public int value = 1;

	// Token: 0x04000610 RID: 1552
	[Property]
	public bool flush = true;
}
