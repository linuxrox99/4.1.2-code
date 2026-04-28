using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EF RID: 239
[MenuItem(Path = "Actions/Set Layer")]
public class SequenceAction_SetLayer : EB.Sequence.Runtime.Action
{
	// Token: 0x06000729 RID: 1833 RVA: 0x00024DA0 File Offset: 0x00022FA0
	public override void Init()
	{
		base.Init();
		if (!string.IsNullOrEmpty(this.Layer))
		{
			this._layer = LayerMask.NameToLayer(this.Layer);
		}
	}

	// Token: 0x0600072A RID: 1834 RVA: 0x00024DCC File Offset: 0x00022FCC
	[Entry]
	public void SetLayer()
	{
		GameObject[] objectList = Utils.GetObjectList<GameObject>(this.Target.Value);
		foreach (GameObject gameObject in objectList)
		{
			if (gameObject != null)
			{
				gameObject.layer = this._layer;
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000470 RID: 1136
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x04000471 RID: 1137
	[Property]
	public string Layer = string.Empty;

	// Token: 0x04000472 RID: 1138
	private int _layer;

	// Token: 0x04000473 RID: 1139
	[Trigger]
	public Trigger Finished = new Trigger();
}
