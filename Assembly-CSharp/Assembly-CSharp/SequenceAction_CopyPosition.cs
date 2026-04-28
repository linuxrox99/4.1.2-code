using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B0 RID: 176
[MenuItem(Path = "Actions/Copy Position")]
public class SequenceAction_CopyPosition : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600054E RID: 1358 RVA: 0x00021BB8 File Offset: 0x0001FDB8
	[Entry]
	public void Copy()
	{
		GameObject gameObject = (GameObject)this.From.Value;
		GameObject gameObject2 = (GameObject)this.To.Value;
		if (gameObject == null)
		{
			global::EB.Debug.LogWarning("'From' Value is null on CopyPosition node in Sequence: " + base.Parent.name, new object[0]);
		}
		if (gameObject2 == null)
		{
			global::EB.Debug.LogWarning("'To' Value is null on CopyPosition node in Sequence: " + base.Parent.name, new object[0]);
		}
		if (gameObject == null || gameObject2 == null)
		{
			this.Out.Invoke();
			return;
		}
		if (this._copyPosition)
		{
			gameObject2.transform.localPosition = gameObject.transform.localPosition + this._localPositionOffset;
			gameObject2.transform.position += this._positionOffset;
		}
		if (this._copyRotation)
		{
			gameObject2.transform.localRotation = Quaternion.Euler(gameObject.transform.localEulerAngles + this._localRotationOffset);
			gameObject2.transform.Rotate(this._rotationOffset);
		}
		this.Out.Invoke();
	}

	// Token: 0x040004E1 RID: 1249
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable From = Variable.Null;

	// Token: 0x040004E2 RID: 1250
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable To = Variable.Null;

	// Token: 0x040004E3 RID: 1251
	[Property]
	public bool _copyPosition = true;

	// Token: 0x040004E4 RID: 1252
	[Property]
	public Vector3 _positionOffset = Vector3.zero;

	// Token: 0x040004E5 RID: 1253
	[Property]
	public Vector3 _localPositionOffset = Vector3.zero;

	// Token: 0x040004E6 RID: 1254
	[Property]
	public bool _copyRotation = true;

	// Token: 0x040004E7 RID: 1255
	[Property]
	public Vector3 _rotationOffset = Vector3.zero;

	// Token: 0x040004E8 RID: 1256
	[Property]
	public Vector3 _localRotationOffset = Vector3.zero;

	// Token: 0x040004E9 RID: 1257
	[Trigger]
	public Trigger Out = new Trigger();
}
