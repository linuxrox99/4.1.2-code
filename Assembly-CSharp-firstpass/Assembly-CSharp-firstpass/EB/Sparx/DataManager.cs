using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000159 RID: 345
	public class DataManager : Manager
	{
		// Token: 0x06000A1B RID: 2587 RVA: 0x0002EF74 File Offset: 0x0002D174
		public override void Initialize(Config config)
		{
			this._api = new DataAPI(base.Hub.ApiEndPoint);
			this._data = new Dictionary<Id, Data>();
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0002EF98 File Offset: 0x0002D198
		public void ClearOfflineData()
		{
			SecurePrefs.DeleteKey(new string[] { "offline-data" });
			this._data.Clear();
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0002EFB8 File Offset: 0x0002D1B8
		public Data GetData(Id userId)
		{
			Data data;
			if (!this._data.TryGetValue(userId, out data))
			{
				data = new Data(userId);
				this._data.Add(userId, data);
			}
			return data;
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0002EFF0 File Offset: 0x0002D1F0
		public void Load(Id userId, string key, Action<string, Data> callback, bool ignoreLoginData)
		{
			if (userId == Id.Offline)
			{
				callback(null, this.GetData(userId));
				return;
			}
			Data data = this.GetData(userId);
			if (userId == base.Hub.LoginManager.LocalUserId && !ignoreLoginData)
			{
				Hashtable hashtable = Dot.Object("ds", base.Hub.LoginManager.LoginData, null);
				if (hashtable != null)
				{
					data.StoreResult(hashtable, true);
					callback(null, data);
					return;
				}
			}
			this._api.Load(userId, key, delegate(string error, Hashtable result)
			{
				if (!string.IsNullOrEmpty(error))
				{
					callback(error, data);
					return;
				}
				bool flag = string.IsNullOrEmpty(key);
				data.StoreResult(result, flag);
				callback(null, data);
			});
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0002F0C4 File Offset: 0x0002D2C4
		public void Save(Id userId, Hashtable obj, Action<string> callback)
		{
			Data data = this.GetData(userId);
			Hashtable hashtable = data.Delta(obj);
			if (hashtable.Count == 0)
			{
				Debug.Log("Nothing to save", new object[0]);
				callback(null);
				return;
			}
			data.StoreResult(obj, false);
			data.Save("offline-data");
			if (base.Hub.State != HubState.Idle && userId != Id.Offline)
			{
				this._api.Save(userId, hashtable, callback);
			}
			else
			{
				callback(string.Empty);
			}
		}

		// Token: 0x04000602 RID: 1538
		public const string kOfflineDataKey = "offline-data";

		// Token: 0x04000603 RID: 1539
		private DataAPI _api;

		// Token: 0x04000604 RID: 1540
		private Dictionary<Id, Data> _data;
	}
}
