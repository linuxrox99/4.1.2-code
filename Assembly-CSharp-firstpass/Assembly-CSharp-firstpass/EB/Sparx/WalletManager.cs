using System;
using System.Collections;
using System.Collections.Generic;
using EB.IAP;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001A2 RID: 418
	public class WalletManager : SubSystem, Updatable
	{
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x00036AA0 File Offset: 0x00034CA0
		public int Balance
		{
			get
			{
				return this._balance;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x00036AB0 File Offset: 0x00034CB0
		public PayoutSale Sale
		{
			get
			{
				return this._sale;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x00036AB8 File Offset: 0x00034CB8
		public RedeemerItem[] BonusItems
		{
			get
			{
				return this._bonusItems.ToArray();
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x00036AC8 File Offset: 0x00034CC8
		public Item[] Payouts
		{
			get
			{
				return this._payouts.ToArray();
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x00036AD8 File Offset: 0x00034CD8
		public int LastFetchTime
		{
			get
			{
				return this._lastFetchTime;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x00036AE0 File Offset: 0x00034CE0
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00036AE4 File Offset: 0x00034CE4
		public bool PayoutsContainRedeemer(RedeemerItem candidate)
		{
			foreach (Item item in this._payouts)
			{
				if (item.ContainsRedeemer(candidate))
				{
					return true;
				}
			}
			foreach (RedeemerItem redeemerItem in this._bonusItems)
			{
				if (redeemerItem.IsSameItem(candidate))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00036BC0 File Offset: 0x00034DC0
		public override void Initialize(Config config)
		{
			this._balance = 0;
			this._api = new WalletAPI(base.Hub.ApiEndPoint);
			this._config = config.WalletConfig;
			this._bonusItems = new List<RedeemerItem>();
			this._payouts = new List<Item>();
			this._verify = new List<Transaction>();
			this._lastFetchTime = 0;
			if (this._config.Listener == null)
			{
				throw new ArgumentNullException("Missing wallet listener");
			}
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00036C40 File Offset: 0x00034E40
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			this._lastFetchTime = 0;
			this._sale = null;
			this._bonusItems.Clear();
			this._payouts.Clear();
			this._verify.Clear();
			if (this._iapManager == null)
			{
				Config config = new Config();
				Config config2 = config;
				config2.OnEnumerate = (Action)Delegate.Combine(config2.OnEnumerate, new Action(this.OnEnumerate));
				Config config3 = config;
				config3.Verify = (Action<Transaction>)Delegate.Combine(config3.Verify, new Action<Transaction>(this.OnVerify));
				Config config4 = config;
				config4.OnPurchaseFailed = (Action<string>)Delegate.Combine(config4.OnPurchaseFailed, new Action<string>(this.OnPurchaseFailed));
				Config config5 = config;
				config5.OnPurchaseCanceled = (Action)Delegate.Combine(config5.OnPurchaseCanceled, new Action(this.OnPurchaseCanceled));
				config.PublicKey = this._config.IAPPublicKey;
				config.ReceiptPersistance = this._config.ReceiptPersistance;
				this._iapManager = new Manager(config);
			}
			Hashtable hashtable = Dot.Object("wallet", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetch(null, hashtable);
			}
			else
			{
				this.Fetch();
			}
			this._fetchWait = Dot.Integer("offer_delay", base.Hub.LoginManager.LoginData, this._fetchWait);
			this.FetchOffersDelayed();
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00036DAC File Offset: 0x00034FAC
		public override void OnEnteredForeground()
		{
			base.OnEnteredForeground();
			if (this._fetchBalance)
			{
				this._fetchBalance = false;
				this.Fetch();
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00036DCC File Offset: 0x00034FCC
		private void FetchOffersDelayed()
		{
			this._enumerated = false;
			Coroutines.ClearTimeout(this._fetchTimeout);
			this._fetchTimeout = Coroutines.SetTimeout(new Action(this.FetchOffers), this._fetchWait * 1000);
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x00036E04 File Offset: 0x00035004
		public void GetOfferUrl(string offerName, Action<string, string> callback)
		{
			this._fetchBalance = true;
			this._api.FetchOfferUrl(this._iapManager.ProviderName, offerName, callback);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00036E28 File Offset: 0x00035028
		public void Update()
		{
			if (this._verify.Count > 0 && !string.IsNullOrEmpty(this._externalId) && this._enumerated)
			{
				Transaction transaction = this._verify[0];
				this._verify.RemoveAt(0);
				this.VerifyPayout(transaction);
			}
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x00036E84 File Offset: 0x00035084
		private void VerifyPayout(Transaction transaction)
		{
			Item payout = this._payouts.Find((Item obj) => obj.productId == transaction.productId);
			if (payout == null)
			{
				Debug.LogError("Failed to verify receipt! Cant find payout", new object[0]);
				this._verify.Add(transaction);
				return;
			}
			Hashtable hashtable = new Hashtable();
			hashtable["cents"] = payout.cents;
			hashtable["currency"] = payout.currencyCode;
			hashtable["externalTrkid"] = this._externalId;
			hashtable["payoutid"] = payout.payoutId;
			hashtable["platform"] = transaction.platform;
			hashtable["response-data"] = transaction.payload;
			hashtable["response-signature"] = transaction.signature;
			this._api.VerifyPayout(this._iapManager.ProviderName, hashtable, delegate(string err, Hashtable res)
			{
				this.OnVerifyPayout(payout, transaction, err, res);
			});
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x00036FB8 File Offset: 0x000351B8
		private void OnVerifyPayout(Item item, Transaction t, string err, Hashtable data)
		{
			if (!string.IsNullOrEmpty(err))
			{
				Debug.LogError("Fatal: failed to verify payout", new object[0]);
				this._config.Listener.OnOfferPurchaseFailed(err);
				this._verify.Add(t);
				this.FetchOffersDelayed();
				return;
			}
			this._lastFetchTime = 0;
			this.Fetch();
			this.FetchOffers();
			this._iapManager.Complete(t);
			Coroutines.Run(this.HandlePurchsedSuceeded(item));
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00037030 File Offset: 0x00035230
		private IEnumerator HandlePurchsedSuceeded(Item item)
		{
			if (base.Hub.InventoryManager != null)
			{
				int id = base.Hub.InventoryManager.Sync();
				yield return base.Hub.InventoryManager.Wait(id);
			}
			this._config.Listener.OnOfferPurchaseSuceeded(item);
			yield break;
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0003705C File Offset: 0x0003525C
		public override void Disconnect(bool isLogout)
		{
			this._balance = 0;
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0003706C File Offset: 0x0003526C
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			switch (text)
			{
			case "sync":
				this.Fetch();
				break;
			case "offers":
				this.FetchOffers();
				break;
			case "payouts":
				this.FetchPayouts();
				break;
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0003710C File Offset: 0x0003530C
		public void FetchOffers()
		{
			if (this._iapManager == null)
			{
				this._config.Listener.OnOffersFetched();
				return;
			}
			this._lastFetchTime = Time.Now;
			this.FetchPayouts();
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0003713C File Offset: 0x0003533C
		private void FetchPayouts()
		{
			if (this._iapManager == null)
			{
				this._config.Listener.OnOffersFetched();
				return;
			}
			this._api.FetchPayouts(this._iapManager.ProviderName, new Action<string, Hashtable>(this.OnLoadPayouts));
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00037188 File Offset: 0x00035388
		private void OnLoadPayouts(string err, Hashtable data)
		{
			if (!string.IsNullOrEmpty(err))
			{
				Debug.LogError("Failed to get payout: " + err, new object[0]);
				this._config.Listener.OnOffersFetched();
				return;
			}
			this._externalId = Dot.String("externalTrkid", data, this._externalId);
			this._sale = null;
			this._bonusItems.Clear();
			this._payouts.Clear();
			this._enumerated = false;
			object obj = Dot.Find("data.payoutSets.0", data);
			if (obj != null)
			{
				Hashtable hashtable = Dot.Object("sale", obj, null);
				if (hashtable != null)
				{
					this._sale = new PayoutSale(hashtable);
				}
				ArrayList arrayList = Dot.Array("redeemers", obj, new ArrayList());
				foreach (object obj2 in arrayList)
				{
					Hashtable hashtable2 = obj2 as Hashtable;
					if (hashtable2 != null)
					{
						RedeemerItem redeemerItem = new RedeemerItem(hashtable2);
						if (redeemerItem.IsValid)
						{
							this._bonusItems.Add(redeemerItem);
						}
					}
				}
				ArrayList arrayList2 = Dot.Array("payouts", obj, new ArrayList());
				foreach (object obj3 in arrayList2)
				{
					Hashtable hashtable3 = (Hashtable)obj3;
					Item item = new Item(this._externalId, hashtable3);
					this._payouts.Add(item);
				}
			}
			this._iapManager.Enumerate(this._payouts);
			string text = Dot.String("injection", data, string.Empty);
			if (text != string.Empty)
			{
				Application.ExternalEval(text);
			}
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00037394 File Offset: 0x00035594
		public void PurchaseOffer(Item item)
		{
			if (this._iapManager != null)
			{
				this._iapManager.PurchaseItem(item);
			}
			else
			{
				this._config.Listener.OnOfferPurchaseFailed("ID_SPARX_ERROR_MUST_BE_LOGGED_IN");
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x000373C8 File Offset: 0x000355C8
		public void Fetch()
		{
			Debug.Log("SparxWalletManager > Fetch > Async Calling Fetch", new object[0]);
			this._api.Fetch(new Action<string, Hashtable>(this.OnFetch));
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x000373F4 File Offset: 0x000355F4
		public int Credit(int value, string reason)
		{
			return this._api.Credit(value, reason, new Action<int, string, Hashtable>(this.OnCredit));
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00037410 File Offset: 0x00035610
		public int Debit(int value, string reason)
		{
			return this._api.Debit(value, reason, new Action<int, string, Hashtable>(this.OnDebit));
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x0003742C File Offset: 0x0003562C
		private void OnCredit(int id, string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				base.FatalError(error);
				return;
			}
			this.StoreBalance(data);
			this._config.Listener.OnCreditSuceeded(id);
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0003745C File Offset: 0x0003565C
		private void OnDebit(int id, string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				this._config.Listener.OnDebitFailed(id);
				return;
			}
			this.StoreBalance(data);
			this._config.Listener.OnDebitSuceeded(id);
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00037494 File Offset: 0x00035694
		public void StoreBalance(Hashtable data)
		{
			Debug.Log("SparxWalletManager > StoreBalance > data = " + JSON.Stringify(data), new object[0]);
			this._balance = Dot.Integer("balance", data, this.Balance);
			this._config.Listener.OnBalanceUpdated(this.Balance);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x000374F0 File Offset: 0x000356F0
		private void OnFetch(string error, Hashtable data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				base.FatalError(error);
				return;
			}
			this.StoreBalance(data);
			if (base.State == SubSystemState.Connecting)
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0003752C File Offset: 0x0003572C
		private void OnEnumerate()
		{
			this._payouts.RemoveAll((Item obj) => !obj.valid);
			Debug.Log("IAP OnEnumerate: " + this._payouts.Count, new object[0]);
			this._enumerated = true;
			this._config.Listener.OnOffersFetched();
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x000375A0 File Offset: 0x000357A0
		private void OnVerify(Transaction transaction)
		{
			Debug.Log("IAP Verify", new object[0]);
			this._verify.Add(transaction);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x000375C0 File Offset: 0x000357C0
		private void OnPurchaseFailed(string error)
		{
			Debug.Log("Purchase failed! " + error, new object[0]);
			this._config.Listener.OnOfferPurchaseFailed(error);
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x000375EC File Offset: 0x000357EC
		private void OnPurchaseCanceled()
		{
			Debug.Log("OnPurchaseCancled", new object[0]);
			this._config.Listener.OnOfferPurchaseCanceled();
		}

		// Token: 0x0400071A RID: 1818
		private WalletConfig _config;

		// Token: 0x0400071B RID: 1819
		private WalletAPI _api;

		// Token: 0x0400071C RID: 1820
		private SafeInt _balance;

		// Token: 0x0400071D RID: 1821
		private Manager _iapManager;

		// Token: 0x0400071E RID: 1822
		private PayoutSale _sale;

		// Token: 0x0400071F RID: 1823
		private List<RedeemerItem> _bonusItems;

		// Token: 0x04000720 RID: 1824
		private List<Item> _payouts;

		// Token: 0x04000721 RID: 1825
		private List<Transaction> _verify;

		// Token: 0x04000722 RID: 1826
		private int _lastFetchTime;

		// Token: 0x04000723 RID: 1827
		private object _fetchTimeout;

		// Token: 0x04000724 RID: 1828
		private int _fetchWait = 1;

		// Token: 0x04000725 RID: 1829
		private string _externalId = string.Empty;

		// Token: 0x04000726 RID: 1830
		private bool _enumerated;

		// Token: 0x04000727 RID: 1831
		private bool _fetchBalance;
	}
}
