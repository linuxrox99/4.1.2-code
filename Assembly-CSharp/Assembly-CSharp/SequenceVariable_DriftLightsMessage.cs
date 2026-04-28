using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000174 RID: 372
[MenuItem(Path = "Variables/Drift Lights Message", VariableType = typeof(SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget))]
public class SequenceVariable_DriftLightsMessage : Variable
{
	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x0600078D RID: 1933 RVA: 0x0002CD00 File Offset: 0x0002AF00
	// (set) Token: 0x0600078E RID: 1934 RVA: 0x0002CD08 File Offset: 0x0002AF08
	public override object Value
	{
		get
		{
			return this._DriftLightsMessage;
		}
		set
		{
			this._DriftLightsMessage = (SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget)value;
		}
	}

	// Token: 0x04000779 RID: 1913
	private SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget _DriftLightsMessage;
}
