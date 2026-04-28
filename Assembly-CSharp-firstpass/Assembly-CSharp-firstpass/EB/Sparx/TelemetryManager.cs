using System;
using System.Collections;
using System.Collections.Generic;
using EB.Collections;

namespace EB.Sparx
{
	// Token: 0x02000198 RID: 408
	public class TelemetryManager : SubSystem, Updatable
	{
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x00035C30 File Offset: 0x00033E30
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x00035C38 File Offset: 0x00033E38
		public static int UserLevel { get; set; }

		// Token: 0x06000C48 RID: 3144 RVA: 0x00035C40 File Offset: 0x00033E40
		public override void Initialize(Config config)
		{
			TelemetryManager.UserLevel = 1;
			this._ep = base.Hub.ApiEndPoint;
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x00035C5C File Offset: 0x00033E5C
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x00035C60 File Offset: 0x00033E60
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("tele", base.Hub.LoginManager.LoginData, null);
			TelemetryManager._flushInterval = Dot.Single("interval", hashtable, TelemetryManager._flushInterval);
			TelemetryManager._flushTimer = ((TelemetryManager._buffer.Count <= 0) ? TelemetryManager._flushInterval : 0f);
			ArrayList arrayList = Dot.Array("filter", hashtable, null);
			if (arrayList != null)
			{
				TelemetryManager._filter.Clear();
				foreach (object obj in arrayList)
				{
					TelemetryManager._filter.Add(obj.ToString());
				}
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00035D4C File Offset: 0x00033F4C
		public void Update()
		{
			TelemetryManager._flushTimer -= Time.deltaTime;
			if (TelemetryManager._flushTimer < 0f)
			{
				this.Flush();
			}
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x00035D74 File Offset: 0x00033F74
		public override void Disconnect(bool isLogout)
		{
			if (isLogout)
			{
				this.Flush();
			}
			TelemetryManager._buffer.Clear();
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00035D8C File Offset: 0x00033F8C
		private static bool IsFiltered(string name)
		{
			foreach (string text in TelemetryManager._filter)
			{
				if (name.StartsWith(text))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00035E00 File Offset: 0x00034000
		public static void Event(string name, int value, object eventData)
		{
			TelemetryManager.EventInternal(Time.Now, name, value, eventData);
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00035E10 File Offset: 0x00034010
		private static void EventInternal(int time, string name, int value, object eventData)
		{
			name = StringUtil.SafeKey(name);
			if (TelemetryManager.IsFiltered(name))
			{
				Debug.Log("filtering out event " + name, new object[0]);
				return;
			}
			Debug.Log(string.Concat(new object[] { "Event: ", name, " ", value }), new object[0]);
			TelemetryManager._buffer.Push(new object[]
			{
				time,
				name,
				value,
				TelemetryManager.UserLevel,
				eventData
			});
			if (TelemetryManager._flushTimer < 0f)
			{
				TelemetryManager._flushTimer = 0.5f;
			}
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00035ECC File Offset: 0x000340CC
		public void Flush()
		{
			if (TelemetryManager._buffer.Count > 0 && base.Hub.State == HubState.Connected)
			{
				object[] array = TelemetryManager._buffer.ToArray();
				TelemetryManager._buffer.Clear();
				Request request = this._ep.Post("/telemetry");
				request.AddData("events", array);
				this._ep.Service(request, delegate(Response r)
				{
				});
				TelemetryManager._flushTimer = TelemetryManager._flushInterval;
			}
			else
			{
				TelemetryManager._flushTimer = 1f;
			}
		}

		// Token: 0x040006FE RID: 1790
		public static TelemetryManager.GetPremiumAccountType getPremiumAccountType;

		// Token: 0x040006FF RID: 1791
		private static CircularBuffer _buffer = new CircularBuffer(256);

		// Token: 0x04000700 RID: 1792
		private static List<string> _filter = new List<string>();

		// Token: 0x04000701 RID: 1793
		private static float _flushInterval = 60f;

		// Token: 0x04000702 RID: 1794
		private static float _flushTimer = 0f;

		// Token: 0x04000703 RID: 1795
		private EndPoint _ep;

		// Token: 0x02000337 RID: 823
		// (Invoke) Token: 0x060017F2 RID: 6130
		public delegate string GetPremiumAccountType();
	}
}
