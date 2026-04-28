using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200017F RID: 383
[MenuItem(Path = "Variables/String", VariableType = typeof(string))]
public class SequenceVariable_String : Variable
{
	// Token: 0x17000103 RID: 259
	// (get) Token: 0x060007AB RID: 1963 RVA: 0x0002CF3C File Offset: 0x0002B13C
	public bool IsGlobal
	{
		get
		{
			return !string.IsNullOrEmpty(this.Name);
		}
	}

	// Token: 0x17000104 RID: 260
	// (get) Token: 0x060007AC RID: 1964 RVA: 0x0002CF4C File Offset: 0x0002B14C
	// (set) Token: 0x060007AD RID: 1965 RVA: 0x0002CF84 File Offset: 0x0002B184
	public override object Value
	{
		get
		{
			if (this.IsGlobal)
			{
				return VariableManager.Instance.GetString(this.Name, this.IntialValue);
			}
			return this._value;
		}
		set
		{
			if (this.IsGlobal)
			{
				VariableManager.Instance.SetVariable(this.Name, (string)value);
			}
			else
			{
				this._value = (string)value;
				base.ValueChanged();
			}
		}
	}

	// Token: 0x060007AE RID: 1966 RVA: 0x0002CFCC File Offset: 0x0002B1CC
	public override void Init()
	{
		this._value = this.IntialValue;
		base.Init();
		if (this.IsGlobal)
		{
			Debug.Log(base.Parent.name, new object[0]);
			Debug.Log("Name: " + this.Name, new object[0]);
			VariableManager.Instance.AddNode(this, this.Name);
		}
	}

	// Token: 0x060007AF RID: 1967 RVA: 0x0002D038 File Offset: 0x0002B238
	public override void Dispose()
	{
		if (this.IsGlobal)
		{
			VariableManager.Instance.RmvNode(this, this.Name);
		}
		base.Dispose();
	}

	// Token: 0x04000783 RID: 1923
	[Property]
	public string IntialValue = string.Empty;

	// Token: 0x04000784 RID: 1924
	[Property]
	public string Name = string.Empty;

	// Token: 0x04000785 RID: 1925
	private string _value;
}
