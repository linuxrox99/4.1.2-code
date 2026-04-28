using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000166 RID: 358
[MenuItem(Path = "Events/Drift Quality Message")]
public class SequenceEvent_DriftQualityMessage : EB.Sequence.Runtime.Event
{
	// Token: 0x06000770 RID: 1904 RVA: 0x0002C964 File Offset: 0x0002AB64
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget driftQualityMessageTarget = new SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget(target as string);
		if (driftQualityMessageTarget.EventName == "OnMessage")
		{
			this.Message.Value = driftQualityMessageTarget;
			return true;
		}
		return false;
	}

	// Token: 0x04000767 RID: 1895
	private const string EVENT_NAME = "OnMessage";

	// Token: 0x04000768 RID: 1896
	[Variable(ExpectedType = typeof(SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget), Direction = Direction.Out)]
	public Variable Message = Variable.Null;

	// Token: 0x02000167 RID: 359
	public class DriftQualityMessageTarget
	{
		// Token: 0x06000771 RID: 1905 RVA: 0x0002C9A4 File Offset: 0x0002ABA4
		public DriftQualityMessageTarget(string message)
		{
			this._message = message;
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x0002C9CC File Offset: 0x0002ABCC
		public string EventName
		{
			get
			{
				return this._eventName;
			}
		}

		// Token: 0x04000769 RID: 1897
		public string _message = string.Empty;

		// Token: 0x0400076A RID: 1898
		private string _eventName = "OnMessage";
	}
}
