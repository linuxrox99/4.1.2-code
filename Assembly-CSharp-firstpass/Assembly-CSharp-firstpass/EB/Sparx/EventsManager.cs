using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200015B RID: 347
	public class EventsManager : SubSystem, Updatable
	{
		// Token: 0x06000A22 RID: 2594 RVA: 0x0002F18C File Offset: 0x0002D38C
		public List<EventsEvent> GetEvents(EventsEvent.EventState type)
		{
			List<EventsEvent> list = new List<EventsEvent>();
			foreach (EventsEvent eventsEvent in this.Events)
			{
				if (eventsEvent.State == type)
				{
					list.Add(eventsEvent);
				}
			}
			return list;
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0002F208 File Offset: 0x0002D408
		public EventsEvent GetEventById(string eventID)
		{
			foreach (EventsEvent eventsEvent in this.Events)
			{
				if (eventsEvent.Id == eventID)
				{
					return eventsEvent;
				}
			}
			return null;
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0002F284 File Offset: 0x0002D484
		public List<EventsEvent> GetAllEvents()
		{
			List<EventsEvent> list = new List<EventsEvent>();
			foreach (EventsEvent eventsEvent in this.Events)
			{
				list.Add(eventsEvent);
			}
			return list;
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0002F2F4 File Offset: 0x0002D4F4
		public void Refresh(Action<bool> cb)
		{
			this.Api.Refresh(this.CheckHash, delegate(string err, List<EventsEvent> events, string updatedCheckHash)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(false);
				}
				else if (this.CheckHash == updatedCheckHash)
				{
					cb(false);
				}
				else
				{
					this.Events = events;
					this.CheckHash = updatedCheckHash;
					cb(true);
				}
			});
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0002F334 File Offset: 0x0002D534
		public override void Initialize(Config config)
		{
			this.Config = config.EventsConfig;
			this.Api = new EventsAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x0002F364 File Offset: 0x0002D564
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0002F368 File Offset: 0x0002D568
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("events", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.Api.OnEventsData(hashtable, delegate(string err, List<EventsEvent> events, string updatedCheckHash)
				{
					this.Events = events;
					this.CheckHash = updatedCheckHash;
					base.State = SubSystemState.Connected;
				});
			}
			else
			{
				this.Refresh(delegate(bool updated)
				{
					base.State = SubSystemState.Connected;
				});
			}
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0002F3C8 File Offset: 0x0002D5C8
		public void Update()
		{
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x0002F3CC File Offset: 0x0002D5CC
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0002F3D0 File Offset: 0x0002D5D0
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (EventsManager.<>f__switch$map5 == null)
				{
					EventsManager.<>f__switch$map5 = new Dictionary<string, int>(1) { { "refresh", 0 } };
				}
				int num;
				if (EventsManager.<>f__switch$map5.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this.Refresh(delegate(bool updated)
						{
						});
					}
				}
			}
		}

		// Token: 0x04000605 RID: 1541
		private EventsConfig Config = new EventsConfig();

		// Token: 0x04000606 RID: 1542
		private EventsAPI Api;

		// Token: 0x04000607 RID: 1543
		private string CheckHash = string.Empty;

		// Token: 0x04000608 RID: 1544
		private List<EventsEvent> Events = new List<EventsEvent>();
	}
}
