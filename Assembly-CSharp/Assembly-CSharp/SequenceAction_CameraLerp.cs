using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000AC RID: 172
[MenuItem(Path = "Actions/Camera Lerp")]
public class SequenceAction_CameraLerp : EB.Sequence.Runtime.Action
{
	// Token: 0x06000543 RID: 1347 RVA: 0x00021990 File Offset: 0x0001FB90
	[Entry]
	public void Enable()
	{
		DirectorInformation.LerpToNextCamera = true;
		Component.Activate(null, "OnCameraLerp", typeof(SequenceEvent_GameEvent));
		this.Finished.Invoke();
	}

	// Token: 0x06000544 RID: 1348 RVA: 0x000219C4 File Offset: 0x0001FBC4
	[Entry]
	public void Disable()
	{
		DirectorInformation.LerpToNextCamera = false;
		this.Finished.Invoke();
	}

	// Token: 0x040004DB RID: 1243
	[Trigger]
	public Trigger Finished = new Trigger();
}
