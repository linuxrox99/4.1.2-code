using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000176 RID: 374
[MenuItem(Path = "Variables/Generic Object", VariableType = typeof(SequenceEvent_GenericGameEvent.GenericGameEventTarget))]
public class SequenceVariable_GenericObject : Variable
{
	// Token: 0x170000FB RID: 251
	// (get) Token: 0x06000793 RID: 1939 RVA: 0x0002CD40 File Offset: 0x0002AF40
	// (set) Token: 0x06000794 RID: 1940 RVA: 0x0002CD48 File Offset: 0x0002AF48
	public override object Value
	{
		get
		{
			return this._genericObject;
		}
		set
		{
			this._genericObject = (SequenceEvent_GenericGameEvent.GenericGameEventTarget)value;
		}
	}

	// Token: 0x0400077B RID: 1915
	private SequenceEvent_GenericGameEvent.GenericGameEventTarget _genericObject;
}
