using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000101 RID: 257
[MenuItem(Path = "Variables/Number", VariableType = typeof(float))]
public class SequenceVariable_Number : Variable
{
	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x0600075B RID: 1883 RVA: 0x00025A2C File Offset: 0x00023C2C
	public bool IsGlobal
	{
		get
		{
			return !string.IsNullOrEmpty(this.Name);
		}
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x0600075C RID: 1884 RVA: 0x00025A3C File Offset: 0x00023C3C
	// (set) Token: 0x0600075D RID: 1885 RVA: 0x00025A9C File Offset: 0x00023C9C
	public override object Value
	{
		get
		{
			if (this.IsGlobal)
			{
				return (float)VariableManager.Instance.GetNumber(this.Name, (double)this.IntialValue);
			}
			float? value = this._value;
			return (value == null) ? this.IntialValue : value.Value;
		}
		set
		{
			if (this.IsGlobal)
			{
				VariableManager.Instance.SetVariable(this.Name, (float)value);
			}
			else
			{
				this._value = new float?((float)value);
				base.ValueChanged();
			}
		}
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x00025AEC File Offset: 0x00023CEC
	public override void Init()
	{
		base.Init();
		if (this.IsGlobal)
		{
			Debug.LogWarning("SequenceVariable_Number Sequence: " + base.Parent.name + " Name:" + this.Name, new object[0]);
			if (VariableManager.Instance == null)
			{
				Debug.LogWarning("SEQUENCE VAR MANAGER IS NULL!", new object[0]);
			}
			VariableManager.Instance.AddNode(this, this.Name);
		}
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x00025B68 File Offset: 0x00023D68
	public override void Dispose()
	{
		if (this.IsGlobal)
		{
			VariableManager.Instance.RmvNode(this, this.Name);
		}
		base.Dispose();
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x00025B98 File Offset: 0x00023D98
	[Entry]
	public void Inc()
	{
		this.Value = (float)this.Value + 1f;
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x00025BB8 File Offset: 0x00023DB8
	[Entry]
	public void Dec()
	{
		this.Value = (float)this.Value - 1f;
	}

	// Token: 0x040004B4 RID: 1204
	[Property]
	public float IntialValue;

	// Token: 0x040004B5 RID: 1205
	[Property]
	public string Name = string.Empty;

	// Token: 0x040004B6 RID: 1206
	private float? _value;
}
