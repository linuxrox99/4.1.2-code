using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F7 RID: 247
[MenuItem(Path = "Conditions/In Range")]
public class SequenceCondition_InRange : Condition
{
	// Token: 0x06000741 RID: 1857 RVA: 0x000254B4 File Offset: 0x000236B4
	public override bool Update()
	{
		GameObject gameObject = (GameObject)this.A.Value;
		GameObject gameObject2 = (GameObject)this.B.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogError("SequenceCondition_Distance: A is null", new object[0]);
			return false;
		}
		if (gameObject2 == null)
		{
			global::EB.Debug.LogError("SequenceCondition_Distance: B is null", new object[0]);
			return false;
		}
		Vector3 vector = gameObject.transform.position - gameObject2.transform.position;
		if (this.OnlyXZ)
		{
			vector.y = 0f;
		}
		float magnitude = vector.magnitude;
		if (magnitude <= this.Distance)
		{
			this.InRange.Invoke();
		}
		else
		{
			this.OutOfRange.Invoke();
		}
		return false;
	}

	// Token: 0x0400049A RID: 1178
	[Property]
	public float Distance;

	// Token: 0x0400049B RID: 1179
	[Property]
	public bool OnlyXZ = true;

	// Token: 0x0400049C RID: 1180
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable A = Variable.Null;

	// Token: 0x0400049D RID: 1181
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable B = Variable.Null;

	// Token: 0x0400049E RID: 1182
	[Trigger]
	public Trigger InRange = new Trigger();

	// Token: 0x0400049F RID: 1183
	[Trigger]
	public Trigger OutOfRange = new Trigger();
}
