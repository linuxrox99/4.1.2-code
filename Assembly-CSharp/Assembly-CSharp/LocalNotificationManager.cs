using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001F9 RID: 505
public class LocalNotificationManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x17000204 RID: 516
	// (get) Token: 0x06000C83 RID: 3203 RVA: 0x0004B8C4 File Offset: 0x00049AC4
	// (set) Token: 0x06000C84 RID: 3204 RVA: 0x0004B8CC File Offset: 0x00049ACC
	public static LocalNotificationManager Instance { get; private set; }

	// Token: 0x06000C85 RID: 3205 RVA: 0x0004B8D4 File Offset: 0x00049AD4
	public void Reset()
	{
		this.notifications = new List<LocalNotificationManager.Notification>();
		this.RefreshNotifications();
	}

	// Token: 0x06000C86 RID: 3206 RVA: 0x0004B8E8 File Offset: 0x00049AE8
	public void AddNotification(string localizedNotification, DateTime newFireDate, LocalNotificationManager.NotificationType t)
	{
		LocalNotificationManager.Notification notification = new LocalNotificationManager.Notification();
		notification.alertBody = localizedNotification;
		notification.fireDate = newFireDate;
		notification.notificationType = t;
		this.notifications.Add(notification);
		this.RefreshNotifications();
		this.Save();
	}

	// Token: 0x06000C87 RID: 3207 RVA: 0x0004B92C File Offset: 0x00049B2C
	public void RemoveNotifications(LocalNotificationManager.NotificationType t)
	{
		List<LocalNotificationManager.Notification> list = this.notifications.FindAll((LocalNotificationManager.Notification item) => item.notificationType == t);
		foreach (LocalNotificationManager.Notification notification in list)
		{
			this.notifications.Remove(notification);
		}
		if (list.Count > 0)
		{
			this.RefreshNotifications();
			this.Save();
		}
	}

	// Token: 0x06000C88 RID: 3208 RVA: 0x0004B9D4 File Offset: 0x00049BD4
	public void RemoveNotifications(string localizedNotification)
	{
		List<LocalNotificationManager.Notification> list = this.notifications.FindAll((LocalNotificationManager.Notification item) => item.alertBody == localizedNotification);
		foreach (LocalNotificationManager.Notification notification in list)
		{
			this.notifications.Remove(notification);
		}
		if (list.Count > 0)
		{
			this.RefreshNotifications();
			this.Save();
		}
	}

	// Token: 0x06000C89 RID: 3209 RVA: 0x0004BA7C File Offset: 0x00049C7C
	public void AddUniqueNotification(string localizedNotification, DateTime newFireDate, LocalNotificationManager.NotificationType t)
	{
		this.RemoveNotifications(t);
		this.AddNotification(localizedNotification, newFireDate, t);
	}

	// Token: 0x06000C8A RID: 3210 RVA: 0x0004BA90 File Offset: 0x00049C90
	private void RefreshNotifications()
	{
		if (this.debugLocalNotifications)
		{
			string text = string.Format("LocalNotificationManager > RefreshNotifications > There are {0} notifications.\n", this.notifications.Count);
			int num = 0;
			foreach (LocalNotificationManager.Notification notification in this.notifications)
			{
				text += string.Format("[{0}] msg:'{1}' Fire:'{2}' Type:'{3}'\n", new object[]
				{
					num,
					notification.alertBody,
					notification.fireDate.ToString(),
					notification.notificationType.ToString()
				});
				num++;
			}
			global::EB.Debug.Log(text, new object[0]);
		}
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x0004BB74 File Offset: 0x00049D74
	private void Awake()
	{
		LocalNotificationManager.Instance = this;
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x0004BB8C File Offset: 0x00049D8C
	public Coroutine Save()
	{
		return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x0004BBA8 File Offset: 0x00049DA8
	public IEnumerator Save(Id userId, Hashtable data)
	{
		data["entries"] = this.notifications.Count;
		for (int i = 0; i < this.notifications.Count; i++)
		{
			Hashtable h = new Hashtable();
			h["alertBody"] = this.notifications[i].alertBody;
			h["fireDate"] = this.notifications[i].fireDate.ToBinary().ToString();
			h["notificationType"] = this.notifications[i].notificationType.ToString();
			data[i.ToString()] = h;
		}
		yield break;
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x0004BBD4 File Offset: 0x00049DD4
	public IEnumerator Load(Id userId, Hashtable data)
	{
		int count = Dot.Integer("entries", data, 0);
		this.notifications = new List<LocalNotificationManager.Notification>();
		for (int i = 0; i < count; i++)
		{
			Hashtable h = Dot.Object(i.ToString(), data, new Hashtable());
			LocalNotificationManager.Notification j = new LocalNotificationManager.Notification();
			j.alertBody = Dot.String("alertBody", h, string.Empty);
			j.fireDate = DateTime.FromBinary(Dot.Long("fireDate", h, 0L));
			j.notificationType = (LocalNotificationManager.NotificationType)((int)Enum.Parse(typeof(LocalNotificationManager.NotificationType), Dot.String("notificationType", h, "None")));
			if (j.IsValid())
			{
				this.notifications.Add(j);
			}
		}
		this.RefreshNotifications();
		yield break;
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x0004BC00 File Offset: 0x00049E00
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x17000205 RID: 517
	// (get) Token: 0x06000C90 RID: 3216 RVA: 0x0004BC14 File Offset: 0x00049E14
	public string Key
	{
		get
		{
			return "notifications";
		}
	}

	// Token: 0x17000206 RID: 518
	// (get) Token: 0x06000C91 RID: 3217 RVA: 0x0004BC1C File Offset: 0x00049E1C
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04000BAC RID: 2988
	private List<LocalNotificationManager.Notification> notifications = new List<LocalNotificationManager.Notification>();

	// Token: 0x04000BAD RID: 2989
	private bool debugLocalNotifications;

	// Token: 0x020001FA RID: 506
	public enum NotificationType
	{
		// Token: 0x04000BB0 RID: 2992
		FullEnergy,
		// Token: 0x04000BB1 RID: 2993
		SaleExpiryWarning,
		// Token: 0x04000BB2 RID: 2994
		None
	}

	// Token: 0x020001FB RID: 507
	private class Notification
	{
		// Token: 0x06000C93 RID: 3219 RVA: 0x0004BC28 File Offset: 0x00049E28
		public bool IsValid()
		{
			return this.notificationType != LocalNotificationManager.NotificationType.None && this.fireDate.CompareTo(DateTime.Now) > 0 && this.alertBody != string.Empty;
		}

		// Token: 0x04000BB3 RID: 2995
		public string alertBody;

		// Token: 0x04000BB4 RID: 2996
		public DateTime fireDate;

		// Token: 0x04000BB5 RID: 2997
		public LocalNotificationManager.NotificationType notificationType;
	}
}
