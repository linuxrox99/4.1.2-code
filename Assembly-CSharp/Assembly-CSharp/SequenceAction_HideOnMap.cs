using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000CC RID: 204
[MenuItem(Path = "Actions/Hide On Map")]
public class SequenceAction_HideOnMap : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000597 RID: 1431 RVA: 0x00022F84 File Offset: 0x00021184
	[Entry]
	public void HideOnMap()
	{
		if (this.MapID == null)
		{
			Debug.LogError("MapID: " + this.MapID + " not found.", new object[0]);
		}
		else
		{
			MapManager.Instance.EnableMapID(this.MapID, false);
			if (MapManager.Instance != null)
			{
				MapManager.Instance.HideOnMap(this.MapID);
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000534 RID: 1332
	[Property]
	public string MapID = string.Empty;

	// Token: 0x04000535 RID: 1333
	[Trigger]
	public Trigger Finished = new Trigger();
}
