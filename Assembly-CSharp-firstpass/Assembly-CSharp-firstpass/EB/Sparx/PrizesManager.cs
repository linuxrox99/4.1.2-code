using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000183 RID: 387
	public class PrizesManager : SubSystem, Updatable
	{
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0003415C File Offset: 0x0003235C
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x00034164 File Offset: 0x00032364
		public List<PrizeBox> Prizes { get; private set; }

		// Token: 0x06000BAD RID: 2989 RVA: 0x00034170 File Offset: 0x00032370
		public void Refresh(Action<bool> cb)
		{
			this.Api.Refresh(this.CheckHash, delegate(string err, List<PrizeBox> prizes, string updatedCheckHash)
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
					this.Prizes = prizes;
					this.CheckHash = updatedCheckHash;
					cb(true);
				}
			});
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x000341B0 File Offset: 0x000323B0
		public void ClaimPrize(PrizeBox prize, Action<bool> cb)
		{
			this.Api.Claim(prize, delegate(string err, List<PrizeBox> claimed)
			{
				this.OnPrizesClaimed(claimed);
				if (!string.IsNullOrEmpty(err))
				{
					cb(false);
				}
				else
				{
					cb(claimed.Count == 1);
				}
			});
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x000341EC File Offset: 0x000323EC
		public void ClaimAll(Action<int> cb)
		{
			this.Api.ClaimAll(delegate(string err, List<PrizeBox> claimed)
			{
				this.OnPrizesClaimed(claimed);
				if (!string.IsNullOrEmpty(err))
				{
					cb(-1);
				}
				else
				{
					cb(claimed.Count);
				}
			});
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00034224 File Offset: 0x00032424
		private void OnPrizesClaimed(List<PrizeBox> claimed)
		{
			PrizeBox box;
			foreach (PrizeBox prizeBox in claimed)
			{
				box = prizeBox;
				this.Prizes.RemoveAll((PrizeBox candidate) => candidate.Id == box.Id);
			}
			foreach (PrizeBox prizeBox2 in claimed)
			{
				this.Prizes.Add(prizeBox2);
			}
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x000342F8 File Offset: 0x000324F8
		public override void Initialize(Config config)
		{
			this.Config = config.PrizesConfig;
			this.Prizes = new List<PrizeBox>();
			this.Api = new PrizesAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x00034334 File Offset: 0x00032534
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00034338 File Offset: 0x00032538
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("prizes", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.Api.OnPrizesData(hashtable, delegate(string err, List<PrizeBox> prizes, string updatedCheckHash)
				{
					this.Prizes = prizes;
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

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00034398 File Offset: 0x00032598
		public void Update()
		{
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0003439C File Offset: 0x0003259C
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x000343A0 File Offset: 0x000325A0
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (PrizesManager.<>f__switch$map9 == null)
				{
					PrizesManager.<>f__switch$map9 = new Dictionary<string, int>(1) { { "refresh", 0 } };
				}
				int num;
				if (PrizesManager.<>f__switch$map9.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this.Refresh(delegate(bool updated)
						{
						});
					}
				}
			}
		}

		// Token: 0x040006BC RID: 1724
		private PrizesConfig Config = new PrizesConfig();

		// Token: 0x040006BD RID: 1725
		private PrizesAPI Api;

		// Token: 0x040006BE RID: 1726
		private string CheckHash = string.Empty;
	}
}
