using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000164 RID: 356
[MenuItem(Path = "Events/Drift Lights Message")]
public class SequenceEvent_DriftLightsMessage : EB.Sequence.Runtime.Event
{
	// Token: 0x0600076C RID: 1900 RVA: 0x0002C8E0 File Offset: 0x0002AAE0
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget driftLightsMessageTarget = new SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget(target as string);
		if (driftLightsMessageTarget.EventName == "OnMessage")
		{
			this.Message.Value = driftLightsMessageTarget;
			return true;
		}
		return false;
	}

	// Token: 0x04000763 RID: 1891
	private const string EVENT_NAME = "OnMessage";

	// Token: 0x04000764 RID: 1892
	[Variable(ExpectedType = typeof(SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget), Direction = Direction.Out)]
	public Variable Message = Variable.Null;

	// Token: 0x02000165 RID: 357
	public class DriftLightsMessageTarget
	{
		// Token: 0x0600076D RID: 1901 RVA: 0x0002C920 File Offset: 0x0002AB20
		public DriftLightsMessageTarget(string message)
		{
			this._message = message;
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0002C948 File Offset: 0x0002AB48
		public string EventName
		{
			get
			{
				return this._eventName;
			}
		}

		// Token: 0x04000765 RID: 1893
		public string _message = string.Empty;

		// Token: 0x04000766 RID: 1894
		private string _eventName = "OnMessage";
	}
}
