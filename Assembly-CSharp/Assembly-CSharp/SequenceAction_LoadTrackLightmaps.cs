using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D6 RID: 214
[MenuItem(Path = "Actions/Load Track Lightmaps")]
public class SequenceAction_LoadTrackLightmaps : EB.Sequence.Runtime.Action
{
	// Token: 0x060005EC RID: 1516 RVA: 0x00024BA0 File Offset: 0x00022DA0
	[Entry]
	public void LoadLightmaps()
	{
		LightmapController.Instance.ResetLightMaps();
		this.Finished.Invoke();
	}

	// Token: 0x04000568 RID: 1384
	[Trigger]
	public Trigger Finished = new Trigger();
}
