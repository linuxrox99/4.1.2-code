using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F0 RID: 240
[MenuItem(Path = "Actions/Set Position")]
public class SequenceAction_SetPosition : EB.Sequence.Runtime.Action
{
	// Token: 0x0600072C RID: 1836 RVA: 0x00024E68 File Offset: 0x00023068
	[Entry]
	public void Start()
	{
		if (this.Target.Value != null)
		{
			GameObject gameObject = (GameObject)this.Target.Value;
			if (this._local)
			{
				gameObject.transform.localPosition = this._newPosition;
			}
			else
			{
				gameObject.transform.position = this._newPosition;
			}
			if (this._setRotation)
			{
				gameObject.transform.localEulerAngles = this._newRotation;
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000474 RID: 1140
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000475 RID: 1141
	[Property]
	public Vector3 _newPosition = Vector3.zero;

	// Token: 0x04000476 RID: 1142
	[Property]
	public Vector3 _newRotation = Vector3.zero;

	// Token: 0x04000477 RID: 1143
	[Property]
	public bool _local;

	// Token: 0x04000478 RID: 1144
	[Property]
	public bool _setRotation;

	// Token: 0x04000479 RID: 1145
	[Trigger]
	public Trigger Finished = new Trigger();
}
