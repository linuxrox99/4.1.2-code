using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F5 RID: 245
[MenuItem(Path = "Actions/Set Camera Lerp Time")]
public class SequenceAction_SetCameraLerpTime : EB.Sequence.Runtime.Action
{
	// Token: 0x06000643 RID: 1603 RVA: 0x00026D94 File Offset: 0x00024F94
	[Entry]
	public void SetLerpTime()
	{
		DirectorInformation.LerpTime = this.LerpTime;
		this.Finish.Invoke();
	}

	// Token: 0x040005C7 RID: 1479
	[Property]
	public float LerpTime = 1f;

	// Token: 0x040005C8 RID: 1480
	[Trigger]
	public Trigger Finish = new Trigger();
}
