using System;
using System.Collections;
using UnityEngine;

namespace EB.Sequence.Runtime
{
	// Token: 0x0200010C RID: 268
	public abstract class Event : Operation
	{
		// Token: 0x06000791 RID: 1937 RVA: 0x00025ED4 File Offset: 0x000240D4
		public virtual bool CheckActivate(GameObject instigator, object target)
		{
			return true;
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00025ED8 File Offset: 0x000240D8
		public override bool Update()
		{
			this.Out.Invoke();
			return false;
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00025EE8 File Offset: 0x000240E8
		public override void Init()
		{
			base.Init();
			EventList eventList = (EventList)Event._active[base.GetType()];
			if (eventList == null)
			{
				eventList = new EventList();
				Event._active[base.GetType()] = eventList;
			}
			eventList.Add(this);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00025F38 File Offset: 0x00024138
		public override void Dispose()
		{
			EventList eventList = (EventList)Event._active[base.GetType()];
			eventList.Remove(this);
			base.Dispose();
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00025F68 File Offset: 0x00024168
		public static void Activate(GameObject instigator, object target, Type eventType)
		{
			EventList eventList = (EventList)Event._active[eventType];
			if (eventList == null)
			{
				return;
			}
			eventList.Check();
			foreach (object obj in eventList)
			{
				Event @event = (Event)obj;
				if (@event.CheckActivate(instigator, target))
				{
					@event.Activate();
					if (!@event.AllowPropagation)
					{
						break;
					}
				}
			}
		}

		// Token: 0x040004C6 RID: 1222
		private static Hashtable _active = new Hashtable();

		// Token: 0x040004C7 RID: 1223
		[Property]
		public int Priority;

		// Token: 0x040004C8 RID: 1224
		[Property]
		public bool AllowPropagation = true;

		// Token: 0x040004C9 RID: 1225
		[Trigger]
		public Trigger Out = new Trigger();
	}
}
