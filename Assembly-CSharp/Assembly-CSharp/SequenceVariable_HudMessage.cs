using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000177 RID: 375
[MenuItem(Path = "Variables/Hud Message", VariableType = typeof(SequenceEvent_HudMessage.HudMessageSETarget))]
public class SequenceVariable_HudMessage : Variable
{
	// Token: 0x170000FC RID: 252
	// (get) Token: 0x06000796 RID: 1942 RVA: 0x0002CD60 File Offset: 0x0002AF60
	// (set) Token: 0x06000797 RID: 1943 RVA: 0x0002CD68 File Offset: 0x0002AF68
	public override object Value
	{
		get
		{
			return this._hudMessage;
		}
		set
		{
			this._hudMessage = (SequenceEvent_HudMessage.HudMessageSETarget)value;
		}
	}

	// Token: 0x0400077C RID: 1916
	private SequenceEvent_HudMessage.HudMessageSETarget _hudMessage;
}
