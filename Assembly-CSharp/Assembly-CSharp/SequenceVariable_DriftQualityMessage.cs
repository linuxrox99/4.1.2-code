using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000175 RID: 373
[MenuItem(Path = "Variables/Drift Quality Message", VariableType = typeof(SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget))]
public class SequenceVariable_DriftQualityMessage : Variable
{
	// Token: 0x170000FA RID: 250
	// (get) Token: 0x06000790 RID: 1936 RVA: 0x0002CD20 File Offset: 0x0002AF20
	// (set) Token: 0x06000791 RID: 1937 RVA: 0x0002CD28 File Offset: 0x0002AF28
	public override object Value
	{
		get
		{
			return this._DriftQualityMessage;
		}
		set
		{
			this._DriftQualityMessage = (SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget)value;
		}
	}

	// Token: 0x0400077A RID: 1914
	private SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget _DriftQualityMessage;
}
