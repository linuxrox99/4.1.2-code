using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200016A RID: 362
[MenuItem(Path = "Events/Hud Message")]
public class SequenceEvent_HudMessage : EB.Sequence.Runtime.Event
{
	// Token: 0x06000777 RID: 1911 RVA: 0x0002CA68 File Offset: 0x0002AC68
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_HudMessage.HudMessageSETarget hudMessageSETarget = (SequenceEvent_HudMessage.HudMessageSETarget)target;
		if (hudMessageSETarget.EventName == "OnHudMessage")
		{
			this.Message.Value = hudMessageSETarget;
			return true;
		}
		return false;
	}

	// Token: 0x0400076F RID: 1903
	private const string EVENT_NAME = "OnHudMessage";

	// Token: 0x04000770 RID: 1904
	[Variable(ExpectedType = typeof(SequenceEvent_HudMessage.HudMessageSETarget), Direction = Direction.Out)]
	public Variable Message = Variable.Null;

	// Token: 0x0200016B RID: 363
	public class HudMessageSETarget
	{
		// Token: 0x06000778 RID: 1912 RVA: 0x0002CAA0 File Offset: 0x0002ACA0
		public HudMessageSETarget(string message, Color color, float duration)
		{
			this._message = message;
			this._color = color;
			this._duration = duration;
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x0002CAF4 File Offset: 0x0002ACF4
		public string EventName
		{
			get
			{
				return this._eventName;
			}
		}

		// Token: 0x04000771 RID: 1905
		public string _message = string.Empty;

		// Token: 0x04000772 RID: 1906
		public Color _color = Color.white;

		// Token: 0x04000773 RID: 1907
		public float _duration = 1f;

		// Token: 0x04000774 RID: 1908
		private string _eventName = "OnHudMessage";
	}
}
