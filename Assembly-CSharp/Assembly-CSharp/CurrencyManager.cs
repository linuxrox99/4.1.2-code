using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000238 RID: 568
public class CurrencyManager : MonoBehaviour
{
	// Token: 0x17000272 RID: 626
	// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x00059098 File Offset: 0x00057298
	// (set) Token: 0x06000EF8 RID: 3832 RVA: 0x000590A0 File Offset: 0x000572A0
	public static CurrencyManager Instance { get; private set; }

	// Token: 0x06000EF9 RID: 3833 RVA: 0x000590A8 File Offset: 0x000572A8
	private void Awake()
	{
		CurrencyManager.Instance = this;
	}

	// Token: 0x17000273 RID: 627
	// (get) Token: 0x06000EFA RID: 3834 RVA: 0x000590B0 File Offset: 0x000572B0
	public int SoftCurrency
	{
		get
		{
			return Hub.Instance.InventoryManager.GetCount("sc");
		}
	}

	// Token: 0x06000EFB RID: 3835 RVA: 0x000590C8 File Offset: 0x000572C8
	public Coroutine CreditSoftCurrency(int quantity)
	{
		return this.Credit("sc", quantity);
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x000590D8 File Offset: 0x000572D8
	public Coroutine Credit(string type, int quantity)
	{
		Hub instance = Hub.Instance;
		Request request = instance.ApiEndPoint.Post("/currency/credit");
		request.AddData("q", quantity);
		request.AddData("t", type);
		request.AddData("nonce", Nonce.Generate());
		return instance.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hub.Instance.InventoryManager.Sync();
			}
			else
			{
				global::EB.Debug.LogError(res.localizedError, new object[0]);
			}
		});
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x00059154 File Offset: 0x00057354
	public Coroutine DebitSoftCurrency(int quantity, int xp, string reason, global::EB.Action<bool> callback)
	{
		return this.Debit("sc", quantity, xp, reason, callback);
	}

	// Token: 0x06000EFE RID: 3838 RVA: 0x00059168 File Offset: 0x00057368
	public Coroutine Debit(string type, int quantity, int xp, string reason, global::EB.Action<bool> callback)
	{
		Hub instance = Hub.Instance;
		Request request = instance.ApiEndPoint.Post("/currency/debit");
		request.AddData("q", quantity);
		request.AddData("t", type);
		request.AddData("nonce", Nonce.Generate());
		request.AddData("xp", xp);
		request.AddData("d", reason);
		return instance.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hub.Instance.InventoryManager.Sync();
				Hashtable hashtable = res.hashtable;
				if (hashtable != null)
				{
					int num = Dot.Integer("oldXp", hashtable, 0);
					int num2 = Dot.Integer("newXp", hashtable, 0);
					global::EB.Debug.Log("original xp is " + num, new object[0]);
					global::EB.Debug.Log("new xp is " + num2, new object[0]);
					Profile.Instance.UpdateXP(num, num2);
				}
			}
			else
			{
				global::EB.Debug.LogError(res.localizedError, new object[0]);
			}
			callback(res.sucessful);
		});
	}

	// Token: 0x06000EFF RID: 3839 RVA: 0x00059200 File Offset: 0x00057400
	public Coroutine ConsumeFuelToken(string type, int maxCapacity, global::EB.Action<string> callback)
	{
		Hub instance = Hub.Instance;
		Request request = instance.ApiEndPoint.Post("/currency/energyToken");
		request.AddData("m", maxCapacity);
		request.AddData("t", type);
		request.AddData("nonce", Nonce.Generate());
		return instance.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hub.Instance.InventoryManager.Sync();
				Hashtable hashtable = res.hashtable;
				if (hashtable != null)
				{
					int num = Dot.Integer("oldEnergy", hashtable, 0);
					int num2 = Dot.Integer("newEnergy", hashtable, 0);
					global::EB.Debug.Log(string.Concat(new object[]
					{
						"oldEnergy is ",
						num,
						", profile thinks it's ",
						Profile.Instance.Energy
					}), new object[0]);
					string type2 = type;
					switch (type2)
					{
					case "fuel":
						Profile.Instance.RefillEnergy();
						break;
					case "refill":
						Profile.Instance.RefillOnlineFuel();
						break;
					case "jcan":
						if (num2 > Profile.Instance.OnlineFuel)
						{
							Profile.Instance.AddOnlineFuel(num2 - Profile.Instance.OnlineFuel);
						}
						break;
					}
				}
				callback(string.Empty);
			}
			else
			{
				global::EB.Debug.LogError(res.error, new object[0]);
				if (res.error.ToString() == "nsf")
				{
					callback("nsf");
				}
				else
				{
					callback(res.localizedError);
				}
			}
		});
	}
}
