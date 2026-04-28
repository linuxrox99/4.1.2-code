using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000181 RID: 385
	public class ObjectivesManager : SubSystem, Updatable
	{
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000B9B RID: 2971 RVA: 0x00033EE0 File Offset: 0x000320E0
		// (remove) Token: 0x06000B9C RID: 2972 RVA: 0x00033EFC File Offset: 0x000320FC
		public event Action<List<ObjectiveItem>> OnFetchedObjectivesComplete;

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00033F18 File Offset: 0x00032118
		public List<ObjectiveItem> Objectives
		{
			get
			{
				return this.objectives;
			}
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00033F20 File Offset: 0x00032120
		public void Sync(Action<List<ObjectiveItem>> cb)
		{
			this._api.FetchObjectives(delegate(string error, Hashtable data)
			{
				this.OnFetchedObjectives(error, data);
				cb(this.objectives);
			});
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00033F58 File Offset: 0x00032158
		public void Report(List<ObjectiveReport> updates, Action<List<ObjectiveItem>> cb)
		{
			this._api.ReportObjectives(updates, delegate(string error, Hashtable data)
			{
				this.OnFetchedObjectives(error, data);
				cb(this.objectives);
			});
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00033F94 File Offset: 0x00032194
		public void ResetObjectives()
		{
			this._api.ResetObjectives(delegate(string error, Hashtable data)
			{
				if (!string.IsNullOrEmpty(error))
				{
					Debug.LogError("Could not reset objectives: {0}", new object[] { error });
				}
				else
				{
					this.objectives.Clear();
				}
			});
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00033FB0 File Offset: 0x000321B0
		private void OnFetchedObjectives(string error, Hashtable data)
		{
			this.objectives.Clear();
			if (!string.IsNullOrEmpty(error))
			{
				Debug.LogError("OnFetchedObjectives {0}", new object[] { error });
			}
			if (data != null)
			{
				foreach (object obj in data.Values)
				{
					Hashtable hashtable = (Hashtable)obj;
					ObjectiveItem objectiveItem = new ObjectiveItem(hashtable);
					this.objectives.Add(objectiveItem);
				}
			}
			if (this.OnFetchedObjectivesComplete != null)
			{
				this.OnFetchedObjectivesComplete(this.objectives);
			}
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00034078 File Offset: 0x00032278
		public override void Initialize(Config config)
		{
			this._api = new ObjectivesAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x00034090 File Offset: 0x00032290
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00034094 File Offset: 0x00032294
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("sobjs", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetchedObjectives(null, hashtable);
				base.State = SubSystemState.Connected;
			}
			else
			{
				this.Sync(delegate(List<ObjectiveItem> objectives)
				{
					base.State = SubSystemState.Connected;
				});
			}
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x000340EC File Offset: 0x000322EC
		public void Update()
		{
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x000340F0 File Offset: 0x000322F0
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x040006B9 RID: 1721
		private List<ObjectiveItem> objectives = new List<ObjectiveItem>();

		// Token: 0x040006BA RID: 1722
		private ObjectivesAPI _api;
	}
}
