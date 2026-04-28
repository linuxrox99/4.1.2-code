using System;
using System.Collections;
using System.Collections.Generic;
using EB.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000190 RID: 400
	public class SaveLoadManager : SubSystem, Updatable
	{
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x00035238 File Offset: 0x00033438
		public bool UpdateOffline
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000C13 RID: 3091 RVA: 0x0003523C File Offset: 0x0003343C
		public Id LoadedId
		{
			get
			{
				if (this._loadedId != null)
				{
					return this._loadedId;
				}
				return base.Hub.LoginManager.LocalUserId;
			}
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00035274 File Offset: 0x00033474
		public void Register(ISaveLoadInterface obj)
		{
			this.Unregister(obj);
			this._saveMap.Add(obj);
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0003528C File Offset: 0x0003348C
		public void Unregister(ISaveLoadInterface obj)
		{
			this._saveMap.Remove(obj);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0003529C File Offset: 0x0003349C
		public void Update()
		{
			if (this.IsSaving || this.IsLoading)
			{
				return;
			}
			if (this._saves.Count > 0)
			{
				this._saveDelay -= Time.deltaTime;
				if (this._saveDelay > 0f)
				{
					return;
				}
				Id localUserId = base.Hub.LoginManager.LocalUserId;
				if (localUserId == this._loadedId)
				{
					base.StartCoroutine(this.DoSave(this._saves.Dequeue()));
					return;
				}
				Debug.LogError("Cant save because we havent loaded yet!", new object[0]);
			}
			if (this._doLoad)
			{
				this._doLoad = false;
				base.StartCoroutine(this.DoLoad(this._loadId ?? base.Hub.LoginManager.LocalUserId));
				return;
			}
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0003537C File Offset: 0x0003357C
		public Coroutine Save(params ISaveLoadInterface[] saveLoad)
		{
			return this._SaveInternal(saveLoad);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00035388 File Offset: 0x00033588
		public void Load(Id userId, bool ignoreLoginData = false)
		{
			this._doLoad = true;
			this._ignoreLoginData = ignoreLoginData;
			this._loadId = userId;
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x000353A0 File Offset: 0x000335A0
		public override void Async(string message, object options)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (SaveLoadManager.<>f__switch$mapA == null)
				{
					SaveLoadManager.<>f__switch$mapA = new Dictionary<string, int>(2)
					{
						{ "save", 0 },
						{ "load", 1 }
					};
				}
				int num;
				if (SaveLoadManager.<>f__switch$mapA.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this.Save(null);
						return;
					}
					if (num == 1)
					{
						this.Load(base.Hub.LoginManager.LocalUserId, true);
						return;
					}
				}
			}
			Debug.LogError(string.Concat(new object[] { "SaveLoadManager > Unknown Async Message: ", message, " -> ", options }), new object[0]);
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0003546C File Offset: 0x0003366C
		public Coroutine LoadSingle(Id userId, ISaveLoadInterface loader)
		{
			return base.StartCoroutine(this.DoLoadSingle(userId, loader));
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0003547C File Offset: 0x0003367C
		public Coroutine _SaveInternal(ISaveLoadInterface[] saveLoad)
		{
			if (saveLoad == null || saveLoad.Length == 0)
			{
				Debug.Log("Full Save Requested", new object[0]);
				saveLoad = this._saveMap.ToArray();
			}
			SaveLoadManager.SaveInfo saveInfo;
			if (this._saves.Count > 0)
			{
				saveInfo = this._saves.Peek();
			}
			else
			{
				saveInfo = new SaveLoadManager.SaveInfo();
				saveInfo.id = this._nextSaveId++;
				this._saves.Enqueue(saveInfo);
			}
			this._saveDelay = this._config.SaveDelay;
			saveInfo.Add(saveLoad);
			return this.Wait(saveInfo.id);
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x00035528 File Offset: 0x00033728
		public Coroutine Wait(int saveId)
		{
			return base.StartCoroutine(this.DoWait(saveId));
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x00035538 File Offset: 0x00033738
		private IEnumerator DoWait(int saveId)
		{
			while (this._doneSaveId < saveId)
			{
				yield return this._waiter;
			}
			yield break;
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x00035564 File Offset: 0x00033764
		private IEnumerator DoLoadSingle(Id userId, ISaveLoadInterface loader)
		{
			bool complete = false;
			base.Hub.DataManager.Load(userId, loader.Key, delegate(string err, Data result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					base.Hub.FatalError(err ?? "Failed to load data");
					complete = true;
					return;
				}
			}, this._ignoreLoginData);
			while (!complete)
			{
				yield return 1;
			}
			Data data = base.Hub.DataManager.GetData(userId);
			object obj = data.data[loader.Key];
			Hashtable value = obj as Hashtable;
			if (value == null)
			{
				value = new Hashtable();
			}
			yield return base.StartCoroutine(loader.Load(userId, value));
			yield return base.StartCoroutine(loader.PostLoad(userId));
			this._ignoreLoginData = false;
			yield break;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0003559C File Offset: 0x0003379C
		private IEnumerator DoSave(SaveLoadManager.SaveInfo info)
		{
			this.IsSaving = true;
			Debug.Log("Do Save: " + info, new object[0]);
			Id userId = base.Hub.LoginManager.LocalUserId;
			Hashtable master = new Hashtable();
			for (int i = 0; i < info.interfaces.Count; i++)
			{
				ISaveLoadInterface saveLoad = info.interfaces[i];
				Hashtable data = new Hashtable();
				yield return base.StartCoroutine(saveLoad.Save(userId, data));
				master[saveLoad.Key] = data;
			}
			master["version"] = SaveLoadManager.Version.ToString();
			master["platform"] = Application.platform.ToString();
			bool complete = false;
			base.Hub.DataManager.Save(userId, master, delegate(string error)
			{
				if (!string.IsNullOrEmpty(error))
				{
					base.Hub.FatalError(error);
				}
				complete = true;
			});
			while (!complete)
			{
				yield return 1;
			}
			this.IsSaving = false;
			this._doneSaveId++;
			yield break;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x000355C8 File Offset: 0x000337C8
		public Coroutine DebugClear()
		{
			return base.StartCoroutine(this.DoDebugClear());
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x000355D8 File Offset: 0x000337D8
		private IEnumerator DoDebugClear()
		{
			Hashtable tmp = new Hashtable();
			foreach (ISaveLoadInterface saveload in this._saveMap)
			{
				tmp[saveload.Key] = new Hashtable();
			}
			tmp["version"] = 0;
			bool complete = false;
			base.Hub.DataManager.Save(base.Hub.LoginManager.LocalUserId, tmp, delegate(string obj)
			{
				complete = true;
			});
			while (!complete)
			{
				yield return 1;
			}
			yield break;
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x000355F4 File Offset: 0x000337F4
		private int GetVersion(IDictionary data)
		{
			if (data == null)
			{
				return 0;
			}
			object obj = data["version"];
			if (obj != null)
			{
				int num = 0;
				if (int.TryParse(obj.ToString(), out num))
				{
					return num;
				}
			}
			return SaveLoadManager.Version;
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x00035638 File Offset: 0x00033838
		private IEnumerator DoLoad(Id userId)
		{
			this.IsLoading = true;
			bool complete = false;
			base.Hub.DataManager.Load(userId, string.Empty, delegate(string err, Data res)
			{
				if (!string.IsNullOrEmpty(err))
				{
					base.Hub.FatalError(err);
				}
				complete = true;
			}, this._ignoreLoginData);
			while (!complete)
			{
				yield return 1;
			}
			this._loadedId = userId;
			IDictionary master = base.Hub.DataManager.GetData(userId).data;
			if (this.GetVersion(master) != SaveLoadManager.Version)
			{
				Debug.Log("Version Mismatch, defaulting data!!", new object[0]);
				master = new Hashtable();
			}
			for (int i = 0; i < this._saveMap.Count; i++)
			{
				ISaveLoadInterface saveLoad = this._saveMap[i];
				object obj = master[saveLoad.Key];
				Hashtable data = obj as Hashtable;
				if (data == null)
				{
					data = new Hashtable();
				}
				yield return base.StartCoroutine(saveLoad.Load(userId, data));
			}
			for (int j = 0; j < this._saveMap.Count; j++)
			{
				ISaveLoadInterface saveLoad2 = this._saveMap[j];
				yield return base.StartCoroutine(saveLoad2.PostLoad(userId));
			}
			if (userId == base.Hub.LoginManager.LocalUserId)
			{
				Hashtable saveData = new Hashtable();
				for (int k = 0; k < this._saveMap.Count; k++)
				{
					ISaveLoadInterface saveLoad3 = this._saveMap[k];
					if (saveLoad3.PostLoadSaveRequired)
					{
						Debug.LogWarning("PostLoadSave: " + saveLoad3.Key, new object[0]);
						Hashtable data2 = new Hashtable();
						yield return base.StartCoroutine(saveLoad3.Save(userId, data2));
						saveData[saveLoad3.Key] = data2;
					}
				}
				if (saveData.Count > 0)
				{
					Debug.Log("Handling post load save", new object[0]);
					complete = false;
					base.Hub.DataManager.Save(userId, saveData, delegate(string error)
					{
						complete = true;
					});
					while (!complete)
					{
						yield return 1;
					}
				}
				base.State = SubSystemState.Connected;
			}
			this.IsLoading = false;
			SaveLoadManager.IsReady = true;
			this._ignoreLoginData = false;
			yield break;
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x00035664 File Offset: 0x00033864
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			this.Load(base.Hub.LoginManager.LocalUserId, false);
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x00035690 File Offset: 0x00033890
		public override void Initialize(Config config)
		{
			this._config = config.SaveLoadConfig;
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x000356A0 File Offset: 0x000338A0
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
			this._loadedId = Id.Null;
			this._saves.Clear();
		}

		// Token: 0x040006DE RID: 1758
		private const string kVersionKey = "version";

		// Token: 0x040006DF RID: 1759
		public static int Version = 1;

		// Token: 0x040006E0 RID: 1760
		private List<ISaveLoadInterface> _saveMap = new List<ISaveLoadInterface>();

		// Token: 0x040006E1 RID: 1761
		private SaveLoadManagerConfig _config;

		// Token: 0x040006E2 RID: 1762
		private bool _doLoad;

		// Token: 0x040006E3 RID: 1763
		private bool _ignoreLoginData;

		// Token: 0x040006E4 RID: 1764
		private Id _loadId = Id.Null;

		// Token: 0x040006E5 RID: 1765
		private Id _loadedId;

		// Token: 0x040006E6 RID: 1766
		private float _saveDelay;

		// Token: 0x040006E7 RID: 1767
		public bool IsLoading;

		// Token: 0x040006E8 RID: 1768
		public bool IsSaving;

		// Token: 0x040006E9 RID: 1769
		public bool IsError;

		// Token: 0x040006EA RID: 1770
		public static bool IsReady;

		// Token: 0x040006EB RID: 1771
		private EB.Collections.Queue<SaveLoadManager.SaveInfo> _saves = new EB.Collections.Queue<SaveLoadManager.SaveInfo>();

		// Token: 0x040006EC RID: 1772
		private int _nextSaveId = 1;

		// Token: 0x040006ED RID: 1773
		private int _doneSaveId;

		// Token: 0x040006EE RID: 1774
		private WaitForFixedUpdate _waiter = new WaitForFixedUpdate();

		// Token: 0x02000191 RID: 401
		private class SaveInfo
		{
			// Token: 0x06000C28 RID: 3112 RVA: 0x000356D4 File Offset: 0x000338D4
			public void Add(ISaveLoadInterface[] other)
			{
				foreach (ISaveLoadInterface saveLoadInterface in other)
				{
					if (!this.interfaces.Contains(saveLoadInterface))
					{
						this.interfaces.Add(saveLoadInterface);
					}
				}
			}

			// Token: 0x06000C29 RID: 3113 RVA: 0x00035718 File Offset: 0x00033918
			public override string ToString()
			{
				string text = string.Empty;
				for (int i = 0; i < this.interfaces.Count; i++)
				{
					text = text + this.interfaces[i].Key + ",";
				}
				return text;
			}

			// Token: 0x040006F0 RID: 1776
			public int id;

			// Token: 0x040006F1 RID: 1777
			public List<ISaveLoadInterface> interfaces = new List<ISaveLoadInterface>();
		}
	}
}
