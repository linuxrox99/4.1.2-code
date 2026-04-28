using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F1 RID: 241
[MenuItem(Path = "Actions/Run Target Sequence")]
public class SequenceAction_RunTargetSequence : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600063A RID: 1594 RVA: 0x00026A5C File Offset: 0x00024C5C
	[Entry]
	public void RunSequence()
	{
		global::UnityEngine.Object @object = Assets.Load("Prefab_Sequences/" + this.SequenceName.Value);
		if (@object != null)
		{
			this.sequence = global::UnityEngine.Object.Instantiate(@object, Vector3.zero, Quaternion.identity) as GameObject;
			this.sequence.name = @object.name;
			if (GameObject.Find("Sequences") == null)
			{
				GameObject gameObject = new GameObject("Sequences");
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
			global::EB.Debug.LogError("Unable to find sequence " + this.SequenceName + " in Prefab_Sequences", new object[0]);
		}
	}

	// Token: 0x0600063B RID: 1595 RVA: 0x00026B54 File Offset: 0x00024D54
	public override bool Update()
	{
		if (this.sequence == null && this.isRun)
		{
			this.Finished.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x040005B8 RID: 1464
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable SequenceName = Variable.Null;

	// Token: 0x040005B9 RID: 1465
	[Variable(ExpectedType = typeof(string), Direction = Direction.Out)]
	public Variable Sequence = Variable.Null;

	// Token: 0x040005BA RID: 1466
	private GameObject sequence;

	// Token: 0x040005BB RID: 1467
	private bool isRun;

	// Token: 0x040005BC RID: 1468
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x040005BD RID: 1469
	[Trigger]
	public Trigger Started = new Trigger();
}
