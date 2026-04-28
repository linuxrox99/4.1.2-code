using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E7 RID: 231
[MenuItem(Path = "Actions/Load Bundle")]
public class SequenceAction_LoadBundle : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000710 RID: 1808 RVA: 0x000244FC File Offset: 0x000226FC
	[Entry]
	public void Load()
	{
		Assets.LoadBundle(this.BundleName);
		this.Activate();
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x00024514 File Offset: 0x00022714
	public override bool Update()
	{
		if (!Assets.IsBundleLoaded(this.BundleName))
		{
			return true;
		}
		this.Finished.Invoke();
		return false;
	}

	// Token: 0x0400044C RID: 1100
	[Property]
	public string BundleName = string.Empty;

	// Token: 0x0400044D RID: 1101
	[Trigger]
	public Trigger Finished = new Trigger();
}
