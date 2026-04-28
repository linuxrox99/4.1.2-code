using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EB RID: 235
[MenuItem(Path = "Actions/Random")]
public class SequenceAction_Random : EB.Sequence.Runtime.Action
{
	// Token: 0x0600071E RID: 1822 RVA: 0x00024958 File Offset: 0x00022B58
	public override void Init()
	{
		base.Init();
		float num = 0f;
		for (int i = 0; i < this.Probabilities.Length; i++)
		{
			num += (float)this.Probabilities[i];
		}
		float num2 = 0f;
		this._ranges = new float[this.Probabilities.Length];
		for (int j = 0; j < this.Probabilities.Length; j++)
		{
			num2 += (float)this.Probabilities[j] / num;
			this._ranges[j] = num2;
		}
		this.Triggers = new Trigger[this.Probabilities.Length];
		for (int k = 0; k < this.Triggers.Length; k++)
		{
			this.Triggers[k] = new Trigger();
		}
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x00024A20 File Offset: 0x00022C20
	[Entry]
	public void RollTheDice()
	{
		this.Activate();
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x00024A2C File Offset: 0x00022C2C
	public override bool Update()
	{
		float value = global::UnityEngine.Random.value;
		for (int i = 0; i < this._ranges.Length; i++)
		{
			if (value <= this._ranges[i])
			{
				this.Triggers[i].Invoke();
				break;
			}
		}
		return false;
	}

	// Token: 0x0400045F RID: 1119
	[Property]
	public int[] Probabilities = new int[0];

	// Token: 0x04000460 RID: 1120
	private float[] _ranges;

	// Token: 0x04000461 RID: 1121
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];
}
