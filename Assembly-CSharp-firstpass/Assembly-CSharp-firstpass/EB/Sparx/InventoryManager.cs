using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200016C RID: 364
	public class InventoryManager : SubSystem
	{
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x0003152C File Offset: 0x0002F72C
		private Hashtable _inventory
		{
			get
			{
				return (this._overrides.Count <= 0 && !this.ForceOverride) ? this._data : this._overrides;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x0003155C File Offset: 0x0002F75C
		public bool IsOverriden
		{
			get
			{
				return this._overrides.Count > 0 || this.ForceOverride;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x00031578 File Offset: 0x0002F778
		public int OverrideCount
		{
			get
			{
				return this._overrides.Count;
			}
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00031588 File Offset: 0x0002F788
		public string GetOverrideItem(int index)
		{
			if (index < this._overrideKeys.Count)
			{
				return this._overrideKeys[index];
			}
			Debug.LogWarning("Warning: index out of range, returning empty string", new object[0]);
			return string.Empty;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x000315C0 File Offset: 0x0002F7C0
		public override void Initialize(Config config)
		{
			Debug.LogWarning("Inventory initialize", new object[0]);
			this._config = config.InventoryConfig;
			if (this._config.Listener == null)
			{
				throw new ArgumentNullException("Must provide a valid inventory listener");
			}
			this._api = new InventoryAPI(base.Hub.ApiEndPoint);
			this._used = new Hashtable();
			this._data = new Hashtable();
			this._overrides = new Hashtable();
			this._overrideKeys = new List<string>();
			this.ForceOverride = false;
			this.EverythingFree = false;
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00031654 File Offset: 0x0002F854
		public override void Connect()
		{
			Debug.LogWarning("Inventory Connect", new object[0]);
			base.State = SubSystemState.Connecting;
			Hashtable hashtable = Dot.Object("inventory", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnSync(0, null, hashtable);
			}
			else
			{
				this.Sync();
			}
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x000316B0 File Offset: 0x0002F8B0
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x000316B4 File Offset: 0x0002F8B4
		public void Override(Hashtable items)
		{
			this._overrides = this.SafeNames(items);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x000316C4 File Offset: 0x0002F8C4
		public void ClearOverride()
		{
			this._overrides.Clear();
			this._overrideKeys.Clear();
			this.ForceOverride = false;
			this.EverythingFree = false;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x000316F8 File Offset: 0x0002F8F8
		public void AddOverride(string name, int count)
		{
			name = this.SafeName(name);
			this._overrides[name] = count;
			this.AddOverrideKey(name);
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00031728 File Offset: 0x0002F928
		public void AddOverrideKey(string key)
		{
			this._overrideKeys.Add(key);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00031738 File Offset: 0x0002F938
		public void ClearOverrideKeys()
		{
			this._overrideKeys.Clear();
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00031748 File Offset: 0x0002F948
		public void SinglePlayerClearUsedInventory()
		{
			this._used.Clear();
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00031758 File Offset: 0x0002F958
		public bool IsEmpty()
		{
			if (this.EverythingFree)
			{
				return false;
			}
			foreach (object obj in this._inventory.Keys)
			{
				string text = (string)obj;
				if (this.GetCount(text) > 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x000317EC File Offset: 0x0002F9EC
		public int GetCount(string item)
		{
			item = this.SafeName(item);
			int num = Dot.Integer(item, this._inventory, 0);
			int num2 = Dot.Integer(item, this._used, 0);
			return Mathf.Max(0, num - num2);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00031828 File Offset: 0x0002FA28
		public int AddItem(string item, int quantity)
		{
			Hashtable hashtable = new Hashtable { { item, quantity } };
			return this.AddItems(hashtable);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00031854 File Offset: 0x0002FA54
		public int UseItem(string item, int quantity)
		{
			Hashtable hashtable = new Hashtable { { item, quantity } };
			return this.UseItems(hashtable);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00031880 File Offset: 0x0002FA80
		public int UseItems(Hashtable items)
		{
			items = this.SafeNames(items);
			return this._api.Use(items, new Action<int, string, Hashtable>(this.OnSync));
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x000318A4 File Offset: 0x0002FAA4
		public bool UseInGame(string item, int quantity)
		{
			item = this.SafeName(item);
			if (this.GetCount(item) >= quantity)
			{
				int num = Dot.Integer(item, this._used, 0);
				num += quantity;
				this._used[item] = num;
				if (base.Hub.GameManager != null && base.Hub.GameManager.Game != null)
				{
					base.Hub.GameManager.Game.SendGameCommand(0U, "use", new Hashtable { { item, quantity } });
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00031944 File Offset: 0x0002FB44
		public int AddItems(Hashtable items)
		{
			items = this.SafeNames(items);
			return this._api.Add(items, new Action<int, string, Hashtable>(this.OnAdd));
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00031968 File Offset: 0x0002FB68
		public int PurchaseItems(Hashtable items, int cost)
		{
			items = this.SafeNames(items);
			if (cost > 0)
			{
				return this._api.Purchase(items, cost, new Action<int, string, Hashtable>(this.OnPurchase));
			}
			return this._api.Add(items, new Action<int, string, Hashtable>(this.OnAdd));
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x000319B8 File Offset: 0x0002FBB8
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (InventoryManager.<>f__switch$map7 == null)
				{
					InventoryManager.<>f__switch$map7 = new Dictionary<string, int>(1) { { "sync", 0 } };
				}
				int num;
				if (InventoryManager.<>f__switch$map7.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						Debug.Log("recieved sync notification", new object[0]);
						this.Sync();
					}
				}
			}
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00031A30 File Offset: 0x0002FC30
		public int Sync()
		{
			Debug.Log("SparxInventoryManager > Sync", new object[0]);
			return this._api.Sync(new Action<int, string, Hashtable>(this.OnSync));
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00031A5C File Offset: 0x0002FC5C
		public Coroutine Wait(int requestId)
		{
			return this._api.Wait(requestId);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00031A6C File Offset: 0x0002FC6C
		private void OnPurchase(int transId, string err, Hashtable data)
		{
			if (err == "nsf")
			{
				this._config.Listener.OnInventoryPurchaseFailed(transId);
				return;
			}
			if (!string.IsNullOrEmpty(err))
			{
				base.State = SubSystemState.Error;
				return;
			}
			Hashtable hashtable = Dot.Object("__wallet", data, null);
			if (hashtable != null)
			{
				base.Hub.WalletManager.StoreBalance(hashtable);
				data.Remove("__wallet");
			}
			else
			{
				base.Hub.WalletManager.Fetch();
			}
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this._inventory[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			this._config.Listener.OnInventoryItemsAdded(transId, data);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00031B84 File Offset: 0x0002FD84
		private void OnAdd(int transId, string err, Hashtable data)
		{
			if (!string.IsNullOrEmpty(err))
			{
				base.State = SubSystemState.Error;
				return;
			}
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this._inventory[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			this._config.Listener.OnInventoryItemsAdded(transId, data);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00031C30 File Offset: 0x0002FE30
		private void OnSync(int transId, string err, Hashtable data)
		{
			if (string.IsNullOrEmpty(err))
			{
				Debug.LogWarning("SparxInventoryManager > OnSync", new object[0]);
				base.State = SubSystemState.Connected;
				if (data == null)
				{
					Debug.LogWarning("SparxInventoryManager > data is null", new object[0]);
					this._data = new Hashtable();
					if (this._config.StartingInventory.Count > 0)
					{
						Debug.Log("SparxInventoryManager > OnSync > initializing inventory", new object[0]);
						this.AddItems(this._config.StartingInventory);
					}
				}
				else
				{
					string text = "SparxInventoryManager > OnSync > data.Count is " + data.Count;
					foreach (object obj in data)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						string text2 = text;
						text = string.Concat(new string[]
						{
							text2,
							"\nSparxInventoryManager > OnSync > Entry: ",
							dictionaryEntry.Key.ToString(),
							" : ",
							dictionaryEntry.Value.ToString()
						});
					}
					Debug.Log(text, new object[0]);
					this._data = this.SafeNames(data);
				}
				if (base.Hub.GameManager != null && base.Hub.GameManager.Game == null)
				{
					this._used.Clear();
				}
				this._config.Listener.OnInventorySynced(transId);
				return;
			}
			if (err == "nsf")
			{
				return;
			}
			base.FatalError(err);
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00031DE0 File Offset: 0x0002FFE0
		public string SafeName(string src)
		{
			return StringUtil.SafeKey(src);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00031DE8 File Offset: 0x0002FFE8
		private Hashtable SafeNames(Hashtable src)
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj in src)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				hashtable[this.SafeName(dictionaryEntry.Key.ToString())] = dictionaryEntry.Value;
			}
			return hashtable;
		}

		// Token: 0x0400064D RID: 1613
		private InventoryConfig _config;

		// Token: 0x0400064E RID: 1614
		private InventoryAPI _api;

		// Token: 0x0400064F RID: 1615
		private Hashtable _data;

		// Token: 0x04000650 RID: 1616
		private Hashtable _used;

		// Token: 0x04000651 RID: 1617
		private Hashtable _overrides;

		// Token: 0x04000652 RID: 1618
		public bool ForceOverride;

		// Token: 0x04000653 RID: 1619
		public bool EverythingFree;

		// Token: 0x04000654 RID: 1620
		private List<string> _overrideKeys;
	}
}
