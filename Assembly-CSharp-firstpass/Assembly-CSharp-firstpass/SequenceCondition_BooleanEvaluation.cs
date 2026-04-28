using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F4 RID: 244
[MenuItem(Path = "Conditions/Boolean Evaluation")]
public class SequenceCondition_BooleanEvaluation : Condition
{
	// Token: 0x06000739 RID: 1849 RVA: 0x0002511C File Offset: 0x0002331C
	public override void Init()
	{
		base.Init();
		this.Triggers = new Trigger[this.Input.Length];
		for (int i = 0; i < this.Triggers.Length; i++)
		{
			this.Triggers[i] = new Trigger();
		}
	}

	// Token: 0x0600073A RID: 1850 RVA: 0x00025168 File Offset: 0x00023368
	public void EvaluationExpression(string eval, Trigger trigger)
	{
		if (eval.Length == 0)
		{
			return;
		}
		string text = eval;
		for (int i = 0; i < this.Input.Length; i++)
		{
			Variable variable = this.Input[i] ?? Variable.Null;
			object value = variable.Value;
			if (value != null)
			{
				text = text.Replace(Node.kAlphabet.Substring(i, 1), value.ToString());
			}
		}
		bool flag = BooleanEvaluator.Evaluate(text);
		Debug.Log("SequenceCondition_BooleanEvaluation Result:" + flag, new object[0]);
		Debug.Log("SequenceCondition_BooleanEvaluation Evaluation:" + text, new object[0]);
		if (flag && trigger != null)
		{
			trigger.Invoke();
		}
	}

	// Token: 0x0600073B RID: 1851 RVA: 0x00025224 File Offset: 0x00023424
	public override bool Update()
	{
		for (int i = 0; i < this.Evaluations.Length; i++)
		{
			this.EvaluationExpression(this.Evaluations[i], this.Triggers[i]);
		}
		return false;
	}

	// Token: 0x0400048A RID: 1162
	[Property]
	public int Inputs;

	// Token: 0x0400048B RID: 1163
	[Property]
	public string[] Evaluations = new string[0];

	// Token: 0x0400048C RID: 1164
	[Variable(ExpectedType = typeof(float), Show = false)]
	public Variable[] Input = new Variable[0];

	// Token: 0x0400048D RID: 1165
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];
}
