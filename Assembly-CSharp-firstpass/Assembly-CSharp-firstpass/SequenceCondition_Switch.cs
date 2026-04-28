using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F8 RID: 248
[MenuItem(Path = "Conditions/Switch")]
public class SequenceCondition_Switch : Condition
{
	// Token: 0x06000743 RID: 1859 RVA: 0x000255C8 File Offset: 0x000237C8
	public override void Init()
	{
		base.Init();
		this.Triggers = new Trigger[this.TestValues.Length];
		for (int i = 0; i < this.Triggers.Length; i++)
		{
			this.Triggers[i] = new Trigger();
		}
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x00025614 File Offset: 0x00023814
	public override bool Update()
	{
		string text = this.Value.Value.ToString();
		for (int i = 0; i < this.TestValues.Length; i++)
		{
			if (this.TestValues[i] == text)
			{
				this.Triggers[i].Invoke();
				return false;
			}
		}
		this.Default.Invoke();
		return false;
	}

	// Token: 0x040004A0 RID: 1184
	[Variable(ExpectedType = typeof(object))]
	public Variable Value = Variable.Null;

	// Token: 0x040004A1 RID: 1185
	[Property]
	public string[] TestValues = new string[0];

	// Token: 0x040004A2 RID: 1186
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];

	// Token: 0x040004A3 RID: 1187
	[Trigger(EditorName = "Default")]
	public Trigger Default = new Trigger();
}
