using System;
using System.Collections;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000D2 RID: 210
[MenuItem(Path = "Actions/Load Current Race Scene")]
public class SequenceAction_LoadCurrentRaceScene : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005E1 RID: 1505 RVA: 0x00024A9C File Offset: 0x00022C9C
	[Entry]
	public void LoadScene()
	{
		base.Parent.StartCoroutine(this.LoadAsync());
	}

	// Token: 0x060005E2 RID: 1506 RVA: 0x00024AB0 File Offset: 0x00022CB0
	private IEnumerator LoadAsync()
	{
		string sceneName = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).sceneName;
		if (this.Additive)
		{
			yield return Assets.LoadLevelAdditive(sceneName);
		}
		else
		{
			yield return Assets.ForceLoadLevel(sceneName);
		}
		this.Finished.Invoke();
		yield break;
	}

	// Token: 0x0400055F RID: 1375
	[Property]
	public bool Additive;

	// Token: 0x04000560 RID: 1376
	[Property]
	public bool Async;

	// Token: 0x04000561 RID: 1377
	[Trigger]
	public Trigger Finished = new Trigger();
}
