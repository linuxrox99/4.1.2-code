using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D3 RID: 211
[MenuItem(Path = "Actions/Load Garage Lightmaps")]
public class SequenceAction_LoadGarageLightmaps : EB.Sequence.Runtime.Action
{
	// Token: 0x060005E4 RID: 1508 RVA: 0x00024AE0 File Offset: 0x00022CE0
	[Entry]
	public void LoadLightmaps()
	{
		LightmapController.Instance.LoadGarageLightMaps();
		this.Finished.Invoke();
	}

	// Token: 0x04000562 RID: 1378
	[Trigger]
	public Trigger Finished = new Trigger();
}
