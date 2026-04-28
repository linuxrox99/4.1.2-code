using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E8 RID: 232
[MenuItem(Path = "Actions/Lock Position Rotation")]
public class SequenceAction_LockPositionRotation : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000713 RID: 1811 RVA: 0x00024554 File Offset: 0x00022754
	[Entry]
	public void Start()
	{
		if (this.Target.Value != null)
		{
			this._gameObject = (GameObject)this.Target.Value;
			this.Activate();
			this._started.Invoke();
		}
		else
		{
			global::EB.Debug.LogError("GameObject does not exist attached to SequenceAction_LockPositionRotation!", new object[0]);
		}
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x000245B0 File Offset: 0x000227B0
	public override bool Update()
	{
		if (this._gameObject != null)
		{
			if (this._lockHeight)
			{
				this._gameObject.transform.position = new Vector3(this._gameObject.transform.position.x, this._originalPosition.y, this._gameObject.transform.position.z);
			}
			else if (this._lockLocalHeight)
			{
				this._gameObject.transform.localPosition = new Vector3(this._gameObject.transform.localPosition.x, this._originalLocalPosition.y, this._gameObject.transform.localPosition.z);
			}
			if (this._onlyRotateAroundX)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._gameObject.transform.eulerAngles.x, this._originalEulerAngles.y, this._originalEulerAngles.z);
			}
			else if (this._onlyRotateAroundY)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._originalEulerAngles.x, this._gameObject.transform.eulerAngles.y, this._originalEulerAngles.z);
			}
			else if (this._onlyRotateAroundZ)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._originalEulerAngles.x, this._originalEulerAngles.y, this._gameObject.transform.eulerAngles.z);
			}
		}
		return true;
	}

	// Token: 0x0400044E RID: 1102
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x0400044F RID: 1103
	[Property]
	public bool _lockHeight;

	// Token: 0x04000450 RID: 1104
	[Property]
	public bool _lockLocalHeight;

	// Token: 0x04000451 RID: 1105
	[Property]
	public bool _onlyRotateAroundX;

	// Token: 0x04000452 RID: 1106
	[Property]
	public bool _onlyRotateAroundY;

	// Token: 0x04000453 RID: 1107
	[Property]
	public bool _onlyRotateAroundZ;

	// Token: 0x04000454 RID: 1108
	private Vector3 _originalLocalPosition;

	// Token: 0x04000455 RID: 1109
	private Vector3 _originalPosition;

	// Token: 0x04000456 RID: 1110
	private Vector3 _originalEulerAngles;

	// Token: 0x04000457 RID: 1111
	private GameObject _gameObject;

	// Token: 0x04000458 RID: 1112
	[Trigger]
	public Trigger _started = new Trigger();
}
