using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000128 RID: 296
	public class EventsAPI
	{
		// Token: 0x06000837 RID: 2103 RVA: 0x0002877C File Offset: 0x0002697C
		public EventsAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00028794 File Offset: 0x00026994
		public void Refresh(string checkHash, Action<string, List<EventsEvent>, string> cb)
		{
			Request request = this.EndPoint.Get("/events/refresh");
			request.AddData("api", this.EventsAPIVersion);
			request.AddData("hash", checkHash);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					this.OnEventsData(response.hashtable, delegate(string err, List<EventsEvent> events, string updatedCheck)
					{
						cb(err, events, updatedCheck);
					});
				}
				else
				{
					List<EventsEvent> list = new List<EventsEvent>();
					cb(response.error.ToString(), list, checkHash);
				}
			});
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00028810 File Offset: 0x00026A10
		public void OnEventsData(Hashtable data, Action<string, List<EventsEvent>, string> cb)
		{
			string text = null;
			List<EventsEvent> list = new List<EventsEvent>();
			string empty = string.Empty;
			string text2 = Dot.String("check", data, null);
			if (text2 != null && text2 != empty)
			{
				ArrayList arrayList = Dot.Array("events", data, new ArrayList());
				foreach (object obj in arrayList)
				{
					Hashtable hashtable = (Hashtable)obj;
					EventsEvent eventsEvent = new EventsEvent(hashtable);
					if (eventsEvent.IsValid)
					{
						list.Add(eventsEvent);
						if (!string.IsNullOrEmpty(eventsEvent.Description.CDN) && !string.IsNullOrEmpty(eventsEvent.Description.Banner))
						{
							Cache.Precache(eventsEvent.Description.Banner);
						}
					}
				}
			}
			if (cb != null)
			{
				cb(text, list, text2);
			}
		}

		// Token: 0x0400053B RID: 1339
		private readonly int EventsAPIVersion = 1;

		// Token: 0x0400053C RID: 1340
		private EndPoint EndPoint;
	}
}
