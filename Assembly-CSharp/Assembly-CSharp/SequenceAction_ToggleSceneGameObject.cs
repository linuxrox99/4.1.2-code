using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000119 RID: 281
[MenuItem(Path = "Actions/Toggle Scene GameObject")]
public class SequenceAction_ToggleSceneGameObject : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060006A4 RID: 1700 RVA: 0x00028870 File Offset: 0x00026A70
	[Entry]
	public void Enable()
	{
		this.ToggleGameObj(true);
		this.Finished.Invoke();
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x00028884 File Offset: 0x00026A84
	[Entry]
	public void Disable()
	{
		this.ToggleGameObj(false);
		this.Finished.Invoke();
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x00028898 File Offset: 0x00026A98
	private void ToggleGameObj(bool enable)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(GameObject.Find(this._parentGameObjName), this._gameObjName);
		if (objectExactMatch != null)
		{
			objectExactMatch.SetActive(enable);
		}
	}

	// Token: 0x04000631 RID: 1585
	[Property]
	public string _gameObjName = string.Empty;

	// Token: 0x04000632 RID: 1586
	[Property]
	public string _parentGameObjName = string.Empty;

	// Token: 0x04000633 RID: 1587
	[Trigger]
	public Trigger Finished = new Trigger();
}
