using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000120 RID: 288
	public class EventsEvent
	{
		// Token: 0x060007D9 RID: 2009 RVA: 0x00027A84 File Offset: 0x00025C84
		public EventsEvent(Hashtable data = null)
		{
			this.Id = string.Empty;
			this.ServerName = string.Empty;
			this.Type = string.Empty;
			this.State = EventsEvent.EventState.Unknown;
			this.Start = -1;
			this.End = -1;
			this.Final = -1;
			this.TopContenders = null;
			this.LocalContenders = null;
			Hashtable hashtable = null;
			Hashtable hashtable2 = null;
			Hashtable hashtable3 = null;
			if (data != null)
			{
				this.Id = Dot.String("_id", data, string.Empty);
				this.ServerName = Dot.String("name", data, string.Empty);
				this.Type = Dot.String("eventtype", data, string.Empty);
				this.State = Dot.Enum<EventsEvent.EventState>("state", data, EventsEvent.EventState.Unknown);
				this.Start = Dot.Integer("start", data, -1);
				this.End = Dot.Integer("end", data, -1);
				this.Final = Dot.Integer("final", data, -1);
				hashtable = Dot.Object("messaging", data, null);
				hashtable2 = Dot.Object("milestones", data, null);
				hashtable3 = Dot.Object("rankedprizes", data, null);
				this.TopContenders = Dot.List<EventsEvent.CompetitorRank>("top", data, null);
				this.LocalContenders = Dot.List<EventsEvent.CompetitorRank>("local", data, null);
			}
			this.Description = new EventsEvent.Messaging(hashtable);
			this.Milestones = new EventsEvent.MilestoneInfo(hashtable2);
			this.RankedRanges = new EventsEvent.RankedRangesInfo(hashtable3);
			if (this.TopContenders == null)
			{
				this.TopContenders = new List<EventsEvent.CompetitorRank>();
			}
			if (this.LocalContenders == null)
			{
				this.LocalContenders = new List<EventsEvent.CompetitorRank>();
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x00027C20 File Offset: 0x00025E20
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Id) && this.Start != -1 && this.End != -1 && this.Final != -1 && this.State != EventsEvent.EventState.Unknown && this.Description.IsValid;
			}
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00027C80 File Offset: 0x00025E80
		public override string ToString()
		{
			string text = string.Empty;
			text = text + "Id:" + this.Id + "\n";
			text = text + "ServerName:" + this.ServerName + "\n";
			text = text + "Type:" + this.Type + "\n";
			string text2 = text;
			text = string.Concat(new object[] { text2, "State:", this.State, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "Start:", this.Start, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "End:", this.End, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "Final:", this.Final, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "Messaging:", this.Description, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "Milestones:", this.Milestones, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "RankedRanges:", this.RankedRanges, "\n" });
			text2 = text;
			text = string.Concat(new object[]
			{
				text2,
				"TopContenders:",
				this.TopContenders.Count,
				"\n"
			});
			text2 = text;
			return string.Concat(new object[]
			{
				text2,
				"LocalContenders:",
				this.LocalContenders.Count,
				"\n"
			});
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x00027E84 File Offset: 0x00026084
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x00027E8C File Offset: 0x0002608C
		public string Id { get; private set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x00027E98 File Offset: 0x00026098
		// (set) Token: 0x060007E0 RID: 2016 RVA: 0x00027EA0 File Offset: 0x000260A0
		public string ServerName { get; private set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x00027EAC File Offset: 0x000260AC
		// (set) Token: 0x060007E2 RID: 2018 RVA: 0x00027EB4 File Offset: 0x000260B4
		public string Type { get; private set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x00027EC0 File Offset: 0x000260C0
		// (set) Token: 0x060007E4 RID: 2020 RVA: 0x00027EC8 File Offset: 0x000260C8
		public EventsEvent.EventState State { get; private set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x00027ED4 File Offset: 0x000260D4
		// (set) Token: 0x060007E6 RID: 2022 RVA: 0x00027EDC File Offset: 0x000260DC
		public int Start { get; private set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x00027EE8 File Offset: 0x000260E8
		// (set) Token: 0x060007E8 RID: 2024 RVA: 0x00027EF0 File Offset: 0x000260F0
		public int End { get; private set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x00027EFC File Offset: 0x000260FC
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x00027F04 File Offset: 0x00026104
		public int Final { get; private set; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x00027F10 File Offset: 0x00026110
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x00027F18 File Offset: 0x00026118
		public EventsEvent.Messaging Description { get; private set; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00027F24 File Offset: 0x00026124
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x00027F2C File Offset: 0x0002612C
		public EventsEvent.MilestoneInfo Milestones { get; private set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00027F38 File Offset: 0x00026138
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x00027F40 File Offset: 0x00026140
		public EventsEvent.RankedRangesInfo RankedRanges { get; private set; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00027F4C File Offset: 0x0002614C
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x00027F54 File Offset: 0x00026154
		public List<EventsEvent.CompetitorRank> TopContenders { get; private set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00027F60 File Offset: 0x00026160
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x00027F68 File Offset: 0x00026168
		public List<EventsEvent.CompetitorRank> LocalContenders { get; private set; }

		// Token: 0x0400050E RID: 1294
		private static ArrayList kEmptyArray = new ArrayList();

		// Token: 0x02000121 RID: 289
		public enum EventState
		{
			// Token: 0x0400051C RID: 1308
			Running,
			// Token: 0x0400051D RID: 1309
			Finalizing,
			// Token: 0x0400051E RID: 1310
			Pending,
			// Token: 0x0400051F RID: 1311
			Ended,
			// Token: 0x04000520 RID: 1312
			Unknown
		}

		// Token: 0x02000122 RID: 290
		public class Messaging
		{
			// Token: 0x060007F5 RID: 2037 RVA: 0x00027F74 File Offset: 0x00026174
			public Messaging(Hashtable data = null)
			{
				this.CDN = string.Empty;
				this.Name = string.Empty;
				this.ShortDescription = string.Empty;
				this.LongDescription = string.Empty;
				this.Banner = string.Empty;
				this.Data = data;
				if (data != null)
				{
					this.CDN = Dot.String("cdn", data, string.Empty);
					this.Name = Dot.String("name", data, string.Empty);
					this.ShortDescription = Dot.String("short", data, string.Empty);
					this.LongDescription = Dot.String("long", data, string.Empty);
					this.Banner = Dot.String("banner", data, string.Empty);
					if (!string.IsNullOrEmpty(this.Banner))
					{
						this.Banner = this.CDN + "/" + this.Banner;
					}
				}
			}

			// Token: 0x060007F6 RID: 2038 RVA: 0x00028068 File Offset: 0x00026268
			public string GetMessageField(string field)
			{
				string text = string.Empty;
				if (this.Data != null)
				{
					text = Dot.String(field, this.Data, string.Empty);
				}
				return text;
			}

			// Token: 0x060007F7 RID: 2039 RVA: 0x0002809C File Offset: 0x0002629C
			public string GetMessageFieldAsImage(string field)
			{
				string text = string.Empty;
				if (!string.IsNullOrEmpty(this.CDN))
				{
					string text2 = Dot.String(field, this.Data, string.Empty);
					if (!string.IsNullOrEmpty(text2))
					{
						text = this.CDN + "/" + text2;
					}
				}
				return text;
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x060007F8 RID: 2040 RVA: 0x000280F0 File Offset: 0x000262F0
			public bool IsValid
			{
				get
				{
					return !string.IsNullOrEmpty(this.Name) && !string.IsNullOrEmpty(this.LongDescription);
				}
			}

			// Token: 0x060007F9 RID: 2041 RVA: 0x00028120 File Offset: 0x00026320
			public override string ToString()
			{
				return string.Format("Name:{0} Description:{1} Field Count:{2} Banner:{3}", new object[]
				{
					this.Name,
					this.ShortDescription,
					this.Data.Keys.Count,
					this.Banner
				});
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x060007FA RID: 2042 RVA: 0x00028170 File Offset: 0x00026370
			// (set) Token: 0x060007FB RID: 2043 RVA: 0x00028178 File Offset: 0x00026378
			public string CDN { get; private set; }

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x060007FC RID: 2044 RVA: 0x00028184 File Offset: 0x00026384
			// (set) Token: 0x060007FD RID: 2045 RVA: 0x0002818C File Offset: 0x0002638C
			public string Name { get; private set; }

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x060007FE RID: 2046 RVA: 0x00028198 File Offset: 0x00026398
			// (set) Token: 0x060007FF RID: 2047 RVA: 0x000281A0 File Offset: 0x000263A0
			public string ShortDescription { get; private set; }

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x06000800 RID: 2048 RVA: 0x000281AC File Offset: 0x000263AC
			// (set) Token: 0x06000801 RID: 2049 RVA: 0x000281B4 File Offset: 0x000263B4
			public string LongDescription { get; private set; }

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x06000802 RID: 2050 RVA: 0x000281C0 File Offset: 0x000263C0
			// (set) Token: 0x06000803 RID: 2051 RVA: 0x000281C8 File Offset: 0x000263C8
			public string Banner { get; private set; }

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x06000804 RID: 2052 RVA: 0x000281D4 File Offset: 0x000263D4
			// (set) Token: 0x06000805 RID: 2053 RVA: 0x000281DC File Offset: 0x000263DC
			private Hashtable Data { get; set; }
		}

		// Token: 0x02000123 RID: 291
		public class MilestoneInfo
		{
			// Token: 0x06000806 RID: 2054 RVA: 0x000281E8 File Offset: 0x000263E8
			public MilestoneInfo(Hashtable data = null)
			{
				this.Group = string.Empty;
				this.Milestones = null;
				if (data != null)
				{
					this.Group = Dot.String("group", data, string.Empty);
					this.Milestones = Dot.List<EventsEvent.MilestoneInfo.Milestone>("items", data, null);
				}
				if (this.Milestones == null)
				{
					this.Milestones = new List<EventsEvent.MilestoneInfo.Milestone>();
				}
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x06000807 RID: 2055 RVA: 0x00028254 File Offset: 0x00026454
			// (set) Token: 0x06000808 RID: 2056 RVA: 0x0002825C File Offset: 0x0002645C
			public string Group { get; private set; }

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x06000809 RID: 2057 RVA: 0x00028268 File Offset: 0x00026468
			// (set) Token: 0x0600080A RID: 2058 RVA: 0x00028270 File Offset: 0x00026470
			public List<EventsEvent.MilestoneInfo.Milestone> Milestones { get; private set; }

			// Token: 0x02000124 RID: 292
			public class Milestone : Dot.IDotListItem
			{
				// Token: 0x0600080B RID: 2059 RVA: 0x0002827C File Offset: 0x0002647C
				public Milestone(Hashtable data = null)
				{
					this.Id = string.Empty;
					this.Points = -1;
					this.Prizes = null;
					if (data != null)
					{
						this.Id = Dot.String("pgrid", data, string.Empty);
						this.Points = Dot.Integer("points", data, -1);
						this.Prizes = Dot.List<RedeemerItem>("prizes", data, null);
					}
					if (this.Prizes == null)
					{
						this.Prizes = new List<RedeemerItem>();
					}
				}

				// Token: 0x170000D5 RID: 213
				// (get) Token: 0x0600080C RID: 2060 RVA: 0x00028300 File Offset: 0x00026500
				public bool IsValid
				{
					get
					{
						return !string.IsNullOrEmpty(this.Id) && this.Points > 0 && this.Prizes.Count > 0;
					}
				}

				// Token: 0x170000D6 RID: 214
				// (get) Token: 0x0600080D RID: 2061 RVA: 0x0002833C File Offset: 0x0002653C
				// (set) Token: 0x0600080E RID: 2062 RVA: 0x00028344 File Offset: 0x00026544
				public string Id { get; private set; }

				// Token: 0x170000D7 RID: 215
				// (get) Token: 0x0600080F RID: 2063 RVA: 0x00028350 File Offset: 0x00026550
				// (set) Token: 0x06000810 RID: 2064 RVA: 0x00028358 File Offset: 0x00026558
				public int Points { get; private set; }

				// Token: 0x170000D8 RID: 216
				// (get) Token: 0x06000811 RID: 2065 RVA: 0x00028364 File Offset: 0x00026564
				// (set) Token: 0x06000812 RID: 2066 RVA: 0x0002836C File Offset: 0x0002656C
				public List<RedeemerItem> Prizes { get; private set; }
			}
		}

		// Token: 0x02000125 RID: 293
		public class RankedRangesInfo
		{
			// Token: 0x06000813 RID: 2067 RVA: 0x00028378 File Offset: 0x00026578
			public RankedRangesInfo(Hashtable data = null)
			{
				this.Group = string.Empty;
				this.RankedRanges = null;
				if (data != null)
				{
					this.Group = Dot.String("group", data, string.Empty);
					this.RankedRanges = Dot.List<EventsEvent.RankedRangesInfo.RankedRange>("items", data, null);
				}
				if (this.RankedRanges == null)
				{
					this.RankedRanges = new List<EventsEvent.RankedRangesInfo.RankedRange>();
				}
			}

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x06000814 RID: 2068 RVA: 0x000283E4 File Offset: 0x000265E4
			// (set) Token: 0x06000815 RID: 2069 RVA: 0x000283EC File Offset: 0x000265EC
			public string Group { get; private set; }

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x06000816 RID: 2070 RVA: 0x000283F8 File Offset: 0x000265F8
			// (set) Token: 0x06000817 RID: 2071 RVA: 0x00028400 File Offset: 0x00026600
			public List<EventsEvent.RankedRangesInfo.RankedRange> RankedRanges { get; private set; }

			// Token: 0x02000126 RID: 294
			public class RankedRange : Dot.IDotListItem
			{
				// Token: 0x06000818 RID: 2072 RVA: 0x0002840C File Offset: 0x0002660C
				public RankedRange(Hashtable data = null)
				{
					this.Id = string.Empty;
					this.Min = -1;
					this.Max = -1;
					this.Prizes = null;
					if (data != null)
					{
						this.Id = Dot.String("pgrid", data, string.Empty);
						this.Min = Dot.Integer("min", data, -1);
						this.Max = Dot.Integer("max", data, -1);
						this.Prizes = Dot.List<RedeemerItem>("prizes", data, null);
					}
					if (this.Prizes == null)
					{
						this.Prizes = new List<RedeemerItem>();
					}
				}

				// Token: 0x170000DB RID: 219
				// (get) Token: 0x06000819 RID: 2073 RVA: 0x000284A8 File Offset: 0x000266A8
				public bool IsValid
				{
					get
					{
						return !string.IsNullOrEmpty(this.Id) && this.Min > 0 && this.Max > 0 && this.Max >= this.Min && this.Prizes.Count > 0;
					}
				}

				// Token: 0x170000DC RID: 220
				// (get) Token: 0x0600081A RID: 2074 RVA: 0x00028500 File Offset: 0x00026700
				// (set) Token: 0x0600081B RID: 2075 RVA: 0x00028508 File Offset: 0x00026708
				public string Id { get; private set; }

				// Token: 0x170000DD RID: 221
				// (get) Token: 0x0600081C RID: 2076 RVA: 0x00028514 File Offset: 0x00026714
				// (set) Token: 0x0600081D RID: 2077 RVA: 0x0002851C File Offset: 0x0002671C
				public int Min { get; private set; }

				// Token: 0x170000DE RID: 222
				// (get) Token: 0x0600081E RID: 2078 RVA: 0x00028528 File Offset: 0x00026728
				// (set) Token: 0x0600081F RID: 2079 RVA: 0x00028530 File Offset: 0x00026730
				public int Max { get; private set; }

				// Token: 0x170000DF RID: 223
				// (get) Token: 0x06000820 RID: 2080 RVA: 0x0002853C File Offset: 0x0002673C
				// (set) Token: 0x06000821 RID: 2081 RVA: 0x00028544 File Offset: 0x00026744
				public List<RedeemerItem> Prizes { get; private set; }
			}
		}

		// Token: 0x02000127 RID: 295
		public class CompetitorRank : Dot.IDotListItem
		{
			// Token: 0x06000822 RID: 2082 RVA: 0x00028550 File Offset: 0x00026750
			public CompetitorRank(Hashtable data = null)
			{
				this.Source = data;
				this.UserID = EB.Sparx.Id.Null;
				this.Name = string.Empty;
				this.Score = -1;
				this.Rank = -1;
				this.BonusPool = 0;
				this.Joined = -1;
				this.LastUpdated = -1;
				if (data != null)
				{
					this.UserID = new Id(Dot.Find("_id", data));
					this.Name = Dot.String("n", data, string.Empty);
					this.Score = Dot.Integer("s", data, -1);
					this.Rank = Dot.Integer("r", data, -1);
					this.BonusPool = Dot.Integer("xp", data, 0);
					this.Joined = Dot.Integer("j", data, -1);
					this.LastUpdated = Dot.Integer("u", data, -1);
					this.FacebookID = Dot.String("fbid", data, string.Empty);
				}
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x06000823 RID: 2083 RVA: 0x00028648 File Offset: 0x00026848
			public bool IsValid
			{
				get
				{
					return this.Source != null && this.UserID != EB.Sparx.Id.Null && !string.IsNullOrEmpty(this.Name) && this.Score >= 0 && this.Rank > 0;
				}
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x06000824 RID: 2084 RVA: 0x000286A0 File Offset: 0x000268A0
			public bool IsLocalPlayer
			{
				get
				{
					return Hub.Instance.LoginManager.LocalUserId == this.UserID;
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x06000825 RID: 2085 RVA: 0x000286C8 File Offset: 0x000268C8
			// (set) Token: 0x06000826 RID: 2086 RVA: 0x000286D0 File Offset: 0x000268D0
			public Id UserID { get; private set; }

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x06000827 RID: 2087 RVA: 0x000286DC File Offset: 0x000268DC
			// (set) Token: 0x06000828 RID: 2088 RVA: 0x000286E4 File Offset: 0x000268E4
			public string Name { get; private set; }

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x06000829 RID: 2089 RVA: 0x000286F0 File Offset: 0x000268F0
			// (set) Token: 0x0600082A RID: 2090 RVA: 0x000286F8 File Offset: 0x000268F8
			public int Score { get; private set; }

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x0600082B RID: 2091 RVA: 0x00028704 File Offset: 0x00026904
			// (set) Token: 0x0600082C RID: 2092 RVA: 0x0002870C File Offset: 0x0002690C
			public int Rank { get; private set; }

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x0600082D RID: 2093 RVA: 0x00028718 File Offset: 0x00026918
			// (set) Token: 0x0600082E RID: 2094 RVA: 0x00028720 File Offset: 0x00026920
			public int BonusPool { get; private set; }

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x0600082F RID: 2095 RVA: 0x0002872C File Offset: 0x0002692C
			// (set) Token: 0x06000830 RID: 2096 RVA: 0x00028734 File Offset: 0x00026934
			public int Joined { get; private set; }

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x06000831 RID: 2097 RVA: 0x00028740 File Offset: 0x00026940
			// (set) Token: 0x06000832 RID: 2098 RVA: 0x00028748 File Offset: 0x00026948
			public int LastUpdated { get; private set; }

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x06000833 RID: 2099 RVA: 0x00028754 File Offset: 0x00026954
			// (set) Token: 0x06000834 RID: 2100 RVA: 0x0002875C File Offset: 0x0002695C
			public string FacebookID { get; private set; }

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x06000835 RID: 2101 RVA: 0x00028768 File Offset: 0x00026968
			// (set) Token: 0x06000836 RID: 2102 RVA: 0x00028770 File Offset: 0x00026970
			public Hashtable Source { get; private set; }
		}
	}
}
