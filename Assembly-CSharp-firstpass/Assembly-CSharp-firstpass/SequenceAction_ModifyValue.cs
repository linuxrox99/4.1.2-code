using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000E9 RID: 233
[MenuItem(Path = "Actions/Modify Value")]
public class SequenceAction_ModifyValue : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000716 RID: 1814 RVA: 0x000247B0 File Offset: 0x000229B0
	[Entry]
	public void Increment()
	{
		this.Modify(this.IncDecVal);
		this.Activate();
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x000247C8 File Offset: 0x000229C8
	[Entry]
	public void Decrement()
	{
		this.Modify(this.IncDecVal);
		this.Activate();
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x000247E0 File Offset: 0x000229E0
	[Entry]
	public void Zero()
	{
		this.Value.Value = 0f;
		this.Activate();
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x00024800 File Offset: 0x00022A00
	public override bool Update()
	{
		this.Finished.Invoke();
		return false;
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x00024810 File Offset: 0x00022A10
	private void Modify(float by)
	{
		float num = (float)this.Value.Value;
		Debug.Log("Original Value:" + num, new object[0]);
		num += by;
		this.Value.Value = num;
		Debug.Log("Modified Value:" + num, new object[0]);
	}

	// Token: 0x04000459 RID: 1113
	[Variable(ExpectedType = typeof(float))]
	public Variable Value = Variable.Null;

	// Token: 0x0400045A RID: 1114
	[Property]
	public float IncDecVal = 1f;

	// Token: 0x0400045B RID: 1115
	[Trigger]
	public Trigger Finished = new Trigger();
}
