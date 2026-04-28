using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000100 RID: 256
[MenuItem(Path = "Actions/Show Loading Screen")]
public class SequenceAction_ShowLoadingScreen : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600065B RID: 1627 RVA: 0x00027238 File Offset: 0x00025438
	[Entry]
	public void Open()
	{
		global::EB.Debug.Log("ShowLoadingScreen: " + this.Show.ToString(), new object[0]);
		ScreenManager.Instance.DisplayLoadingScreen(this.Show, "ResetGarage");
		if (!this.Show)
		{
			this.Out.Invoke();
		}
		else
		{
			this.Activate();
		}
	}

	// Token: 0x0600065C RID: 1628 RVA: 0x0002729C File Offset: 0x0002549C
	public override bool Update()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(ScreenManager.Instance.gameObject, "LoadingUI");
		if (objectExactMatch != null && objectExactMatch.activeInHierarchy)
		{
			this.Out.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x040005E2 RID: 1506
	[Property]
	public bool Show = true;

	// Token: 0x040005E3 RID: 1507
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
