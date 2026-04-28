using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200015F RID: 351
	public class GachaManager : SubSystem, Updatable
	{
		// Token: 0x06000A4D RID: 2637 RVA: 0x0002FC74 File Offset: 0x0002DE74
		public int GetTokenCount(string box)
		{
			int num = 0;
			if (!this._tokens.TryGetValue(box, out num))
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0002FC9C File Offset: 0x0002DE9C
		public GachaSet GetGachaSet(string name)
		{
			GachaSet gachaSet = null;
			if (!this._sets.TryGetValue(name, out gachaSet))
			{
				gachaSet = null;
			}
			return gachaSet;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0002FCC4 File Offset: 0x0002DEC4
		public void PickFromBox(string group, string boxName, string payment, Action<string, GachaPickResult> onComplete)
		{
			GachaSet gachaSet = null;
			if (!this._sets.TryGetValue(group, out gachaSet))
			{
				gachaSet = null;
			}
			if (gachaSet != null)
			{
				GachaBox box = null;
				foreach (GachaBox gachaBox in gachaSet.Boxes)
				{
					if (gachaBox.Name == boxName)
					{
						box = gachaBox;
						break;
					}
				}
				if (box != null)
				{
					string text = gachaSet.Name;
					if (!string.IsNullOrEmpty(box.Set))
					{
						text = box.Set;
					}
					this._api.PickFromBox(group, gachaSet.Version, text, boxName, payment, delegate(string error, Hashtable data)
					{
						if (data != null)
						{
							GachaPickResult gachaPickResult = new GachaPickResult(data);
							if (gachaPickResult.Items.Count > 0)
							{
								if (payment == "token")
								{
									int num = Dot.Integer("balance", data, -1);
									if (num != -1)
									{
										this._tokens[boxName] = num;
									}
								}
								onComplete(null, gachaPickResult);
							}
							else
							{
								string text4 = ((error == null) ? string.Format("Couldn't afford the Gacha Spin {0}-{1}", box, payment) : error);
								Debug.LogError(text4, new object[0]);
								onComplete(text4, null);
							}
						}
						else
						{
							Debug.LogError("Server responded with error to Gacha Pick: '{0}'", new object[] { error });
							onComplete(error, null);
						}
					});
				}
				else
				{
					string text2 = string.Format("Requested a pick on an unknown box: {0} in group: {1}", boxName, group);
					Debug.LogError(text2, new object[0]);
					onComplete(text2, null);
				}
			}
			else
			{
				string text3 = string.Format("Requested a pick on an unknown group: {0}", group);
				Debug.LogError(text3, new object[0]);
				onComplete(text3, null);
			}
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0002FE74 File Offset: 0x0002E074
		public void Refresh(Action<bool> cb)
		{
			this._api.Refresh(this.CheckHash, delegate(string err, List<GachaGroup> groups, string updatedCheckHash)
			{
				if (!string.IsNullOrEmpty(err))
				{
					cb(false);
				}
				else if (this.CheckHash == updatedCheckHash)
				{
					cb(false);
				}
				else
				{
					this.OnGachaGroups(groups);
					this.CheckHash = updatedCheckHash;
					cb(true);
				}
			});
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0002FEB4 File Offset: 0x0002E0B4
		public void SyncTokens(Action<Dictionary<string, int>> cb)
		{
			this._api.SyncTokens(delegate(string err, List<GachaTokenCount> tokenCounts)
			{
				if (string.IsNullOrEmpty(err))
				{
					this.OnSyncTokens(tokenCounts);
				}
				if (cb != null)
				{
					cb(this._tokens);
				}
			});
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0002FEEC File Offset: 0x0002E0EC
		public string GetTokenTexture(string token)
		{
			foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
			{
				foreach (GachaBox gachaBox in keyValuePair.Value.Boxes)
				{
					if (gachaBox.Token == token && !string.IsNullOrEmpty(gachaBox.TokenImage))
					{
						return gachaBox.TokenImage;
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0002FFD8 File Offset: 0x0002E1D8
		public string GetTokenLabel(string token)
		{
			foreach (KeyValuePair<string, GachaSet> keyValuePair in this._sets)
			{
				foreach (GachaBox gachaBox in keyValuePair.Value.Boxes)
				{
					if (gachaBox.Token == token && !string.IsNullOrEmpty(gachaBox.DisplayName))
					{
						return gachaBox.DisplayName;
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x000300C4 File Offset: 0x0002E2C4
		public override void Initialize(Config config)
		{
			this._config = config.GachaConfig;
			this._api = new GachaAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x000300F4 File Offset: 0x0002E2F4
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x000300F8 File Offset: 0x0002E2F8
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("gacha", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this._api.OnGachaData(hashtable, delegate(List<GachaGroup> groups, string updatedCheckHash)
				{
					this.OnGachaGroups(groups);
					this.CheckHash = updatedCheckHash;
					base.State = SubSystemState.Connected;
				});
			}
			else
			{
				this.Refresh(delegate(bool updated)
				{
					base.State = SubSystemState.Connected;
				});
			}
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00030158 File Offset: 0x0002E358
		public void Update()
		{
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0003015C File Offset: 0x0002E35C
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x00030160 File Offset: 0x0002E360
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (GachaManager.<>f__switch$map6 == null)
				{
					GachaManager.<>f__switch$map6 = new Dictionary<string, int>(1) { { "sync", 0 } };
				}
				int num;
				if (GachaManager.<>f__switch$map6.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this.SyncTokens(null);
					}
				}
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x000301CC File Offset: 0x0002E3CC
		private void OnSyncTokens(List<GachaTokenCount> tokenCounts)
		{
			if (tokenCounts != null)
			{
				foreach (GachaTokenCount gachaTokenCount in tokenCounts)
				{
					this._tokens[gachaTokenCount.Name] = gachaTokenCount.Count;
				}
			}
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x00030244 File Offset: 0x0002E444
		private void OnGachaGroups(List<GachaGroup> groups)
		{
			if (groups != null)
			{
				foreach (GachaGroup gachaGroup in groups)
				{
					this._sets[gachaGroup.Name] = gachaGroup.Set;
					foreach (GachaBox gachaBox in gachaGroup.Set.Boxes)
					{
						if (gachaBox.IsValid)
						{
							if (gachaBox.BackgroundOnCDN && !string.IsNullOrEmpty(gachaBox.BackgroundImage))
							{
								Cache.Precache(gachaBox.BackgroundImage);
							}
							if (gachaBox.OpenOnCDN && !string.IsNullOrEmpty(gachaBox.OpenImage))
							{
								Cache.Precache(gachaBox.OpenImage);
							}
							if (gachaBox.ClosedOnCDN && !string.IsNullOrEmpty(gachaBox.ClosedImage))
							{
								Cache.Precache(gachaBox.ClosedImage);
							}
							if (gachaBox.TokenImageOnCDN && !string.IsNullOrEmpty(gachaBox.TokenImage))
							{
								Cache.Precache(gachaBox.TokenImage);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x000303B4 File Offset: 0x0002E5B4
		public override string ToString()
		{
			string text = string.Format("GachaManager Debug Dump : [{0}, {1}, {2}]", this._config.Groups.Length, this._sets.Count, this._tokens.Count);
			foreach (string text2 in this._config.Groups)
			{
				text = text + "\n\tGroup: " + text2;
			}
			foreach (KeyValuePair<string, int> keyValuePair in this._tokens)
			{
				string text3 = text;
				text = string.Concat(new object[] { text3, "\n\tToken: ", keyValuePair.Key, " -> ", keyValuePair.Value });
			}
			foreach (KeyValuePair<string, GachaSet> keyValuePair2 in this._sets)
			{
				string text3 = text;
				text = string.Concat(new string[]
				{
					text3,
					"\n\tSet: ",
					keyValuePair2.Key,
					" -> ",
					keyValuePair2.Value.ToString()
				});
			}
			return text;
		}

		// Token: 0x04000619 RID: 1561
		private GachaConfig _config = new GachaConfig();

		// Token: 0x0400061A RID: 1562
		private GachaAPI _api;

		// Token: 0x0400061B RID: 1563
		private Dictionary<string, GachaSet> _sets = new Dictionary<string, GachaSet>();

		// Token: 0x0400061C RID: 1564
		private string CheckHash = string.Empty;

		// Token: 0x0400061D RID: 1565
		private bool _initialTokensComplete;

		// Token: 0x0400061E RID: 1566
		private bool _setsComplete;

		// Token: 0x0400061F RID: 1567
		private Dictionary<string, int> _tokens = new Dictionary<string, int>();
	}
}
