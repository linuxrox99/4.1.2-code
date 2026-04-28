using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F9 RID: 249
[MenuItem(Path = "Actions/Set Local Position")]
public class SequenceAction_SetLocalPosition : EB.Sequence.Runtime.Action
{
	// Token: 0x0600064B RID: 1611 RVA: 0x00026F08 File Offset: 0x00025108
	[Entry]
	public void Start()
	{
		if (this.Target.Value != null)
		{
			GameObject gameObject = (GameObject)this.Target.Value;
			if (this._setPosition)
			{
				gameObject.transform.localPosition = this._localPosition;
			}
			if (this._setRotation)
			{
				gameObject.transform.localEulerAngles = this._localRotation;
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x040005CF RID: 1487
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040005D0 RID: 1488
	[Property]
	public bool _setPosition = true;

	// Token: 0x040005D1 RID: 1489
	[Property]
	public Vector3 _localPosition = Vector3.zero;

	// Token: 0x040005D2 RID: 1490
	[Property]
	public bool _setRotation;

	// Token: 0x040005D3 RID: 1491
	[Property]
	public Vector3 _localRotation = Vector3.zero;

	// Token: 0x040005D4 RID: 1492
	[Trigger]
	public Trigger Finished = new Trigger();
}
