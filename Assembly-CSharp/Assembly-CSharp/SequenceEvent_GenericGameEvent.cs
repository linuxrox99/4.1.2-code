using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000168 RID: 360
[MenuItem(Path = "Events/Generic Game Event")]
public class SequenceEvent_GenericGameEvent : EB.Sequence.Runtime.Event
{
	// Token: 0x06000774 RID: 1908 RVA: 0x0002C9F4 File Offset: 0x0002ABF4
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_GenericGameEvent.GenericGameEventTarget genericGameEventTarget = (SequenceEvent_GenericGameEvent.GenericGameEventTarget)target;
		if (genericGameEventTarget._eventName == this.eventName)
		{
			this.eventObject.Value = genericGameEventTarget;
			return true;
		}
		return false;
	}

	// Token: 0x0400076B RID: 1899
	[Property]
	public string eventName = string.Empty;

	// Token: 0x0400076C RID: 1900
	[Variable(ExpectedType = typeof(SequenceEvent_GenericGameEvent.GenericGameEventTarget), Direction = Direction.Out)]
	public Variable eventObject = Variable.Null;

	// Token: 0x02000169 RID: 361
	public class GenericGameEventTarget
	{
		// Token: 0x06000775 RID: 1909 RVA: 0x0002CA30 File Offset: 0x0002AC30
		public GenericGameEventTarget(string eventName, object eventObject)
		{
			this._eventName = eventName;
			this._eventObject = eventObject;
		}

		// Token: 0x0400076D RID: 1901
		public string _eventName = string.Empty;

		// Token: 0x0400076E RID: 1902
		public object _eventObject;
	}
}
