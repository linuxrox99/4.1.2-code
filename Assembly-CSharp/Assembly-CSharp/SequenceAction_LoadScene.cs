using System;
using System.Collections;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D5 RID: 213
[MenuItem(Path = "Actions/Load Scene")]
public class SequenceAction_LoadScene : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005E9 RID: 1513 RVA: 0x00024B5C File Offset: 0x00022D5C
	[Entry]
	public void LoadScene()
	{
		base.Parent.StartCoroutine(this.LoadAsync());
	}

	// Token: 0x060005EA RID: 1514 RVA: 0x00024B70 File Offset: 0x00022D70
	private IEnumerator LoadAsync()
	{
		if (this.Additive)
		{
			yield return Assets.LoadLevelAdditive(this.LevelName);
		}
		else
		{
			yield return Assets.ForceLoadLevel(this.LevelName);
		}
		this.Finished.Invoke();
		yield break;
	}

	// Token: 0x04000564 RID: 1380
	[Property]
	public string LevelName = string.Empty;

	// Token: 0x04000565 RID: 1381
	[Property]
	public bool Additive;

	// Token: 0x04000566 RID: 1382
	[Property]
	public bool Async;

	// Token: 0x04000567 RID: 1383
	[Trigger]
	public Trigger Finished = new Trigger();
}
