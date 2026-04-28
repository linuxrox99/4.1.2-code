using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000136 RID: 310
[MenuItem(Path = "Conditions/Find Game Object")]
public class SequenceCondition_FindGameObject : Condition
{
	// Token: 0x060006F9 RID: 1785 RVA: 0x0002A378 File Offset: 0x00028578
	public override bool Update()
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(this._name))
		{
			GameObject gameObject = GameObject.Find(this._name);
			if (gameObject != null)
			{
				flag = true;
				this._gameObject.Value = gameObject;
			}
		}
		if (flag)
		{
			this.True.Invoke();
		}
		else
		{
			this.False.Invoke();
		}
		return false;
	}

	// Token: 0x040006A1 RID: 1697
	[Property]
	public string _name = string.Empty;

	// Token: 0x040006A2 RID: 1698
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable _gameObject = new Variable();

	// Token: 0x040006A3 RID: 1699
	[Trigger]
	public Trigger True = new Trigger();

	// Token: 0x040006A4 RID: 1700
	[Trigger]
	public Trigger False = new Trigger();
}
