using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001DB RID: 475
public class MessengerManager : SubSystem
{
	// Token: 0x170001DD RID: 477
	// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00046C98 File Offset: 0x00044E98
	// (set) Token: 0x06000B9E RID: 2974 RVA: 0x00046CA0 File Offset: 0x00044EA0
	public int Count { get; set; }

	// Token: 0x06000B9F RID: 2975 RVA: 0x00046CAC File Offset: 0x00044EAC
	public override void Async(string message, object payload)
	{
		string text = message.ToLower();
		if (text != null)
		{
			if (MessengerManager.<>f__switch$map4 == null)
			{
				MessengerManager.<>f__switch$map4 = new Dictionary<string, int>(2)
				{
					{ "count", 0 },
					{ "sync", 1 }
				};
			}
			int num;
			if (MessengerManager.<>f__switch$map4.TryGetValue(text, out num))
			{
				if (num != 0)
				{
					if (num == 1)
					{
						this.FetchCounts();
					}
				}
				else
				{
					this.Count = int.Parse(payload.ToString());
					this.NotifyChanged();
				}
			}
		}
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x00046D40 File Offset: 0x00044F40
	public override void Initialize(Config config)
	{
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x00046D44 File Offset: 0x00044F44
	public override void Connect()
	{
		base.State = SubSystemState.Connected;
		this.Count = 0;
		this.FetchCounts();
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x00046D5C File Offset: 0x00044F5C
	public void LoadMotd(global::EB.Action<Hashtable> callback)
	{
		EndPoint apiEndPoint = base.Hub.ApiEndPoint;
		Request request = apiEndPoint.Get("/messenger/motd");
		apiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				callback(res.hashtable);
			}
		});
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x00046DA4 File Offset: 0x00044FA4
	public override void Disconnect(bool isLogout)
	{
		this.Count = 0;
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x00046DB0 File Offset: 0x00044FB0
	public void FetchCounts()
	{
		EndPoint apiEndPoint = base.Hub.ApiEndPoint;
		Request request = apiEndPoint.Get("/messenger/count");
		apiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.Count = (int)res.number;
				this.NotifyChanged();
			}
		});
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x00046DEC File Offset: 0x00044FEC
	private void NotifyChanged()
	{
		ScreenManager.Instance.BroadcastMessage("OnMessageCountChanged", SendMessageOptions.DontRequireReceiver);
	}
}
