using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000ED RID: 237
[MenuItem(Path = "Actions/Run Sequence")]
public class SequenceAction_RunSequence : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000724 RID: 1828 RVA: 0x00024B30 File Offset: 0x00022D30
	[Entry]
	public void RunSequence()
	{
		global::UnityEngine.Object @object = Assets.Load("Prefab_Sequences/" + this.sequenceName);
		if (@object != null)
		{
			this.sequence = global::UnityEngine.Object.Instantiate(@object, Vector3.zero, Quaternion.identity) as GameObject;
			this.sequence.name = @object.name;
			if (GameObject.Find("Sequences") == null)
			{
				new GameObject("Sequences");
			}
			this.sequence.transform.parent = GameObject.Find("Sequences").transform;
			this.isRun = true;
			this.Started.Invoke();
			if (this.Sequence.IsNull)
			{
				return;
			}
			this.Sequence.Value = this.sequence;
		}
		else
		{
			global::EB.Debug.LogError("Unable to find sequence " + this.sequenceName + " in Prefab_Sequences", new object[0]);
		}
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x00024C24 File Offset: 0x00022E24
	public override bool Update()
	{
		if (this.sequence == null && this.isRun)
		{
			this.Finished.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x04000466 RID: 1126
	[Property(Hint = "Sequence", NonEditable = true)]
	public string sequenceName = string.Empty;

	// Token: 0x04000467 RID: 1127
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Sequence = Variable.Null;

	// Token: 0x04000468 RID: 1128
	private GameObject sequence;

	// Token: 0x04000469 RID: 1129
	private bool isRun;

	// Token: 0x0400046A RID: 1130
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x0400046B RID: 1131
	[Trigger]
	public Trigger Started = new Trigger();
}
