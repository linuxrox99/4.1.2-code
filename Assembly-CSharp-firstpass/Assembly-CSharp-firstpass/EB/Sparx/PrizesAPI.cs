using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200013A RID: 314
	public class PrizesAPI
	{
		// Token: 0x060008F3 RID: 2291 RVA: 0x0002B794 File Offset: 0x00029994
		public PrizesAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0002B7AC File Offset: 0x000299AC
		public void Refresh(string checkHash, Action<string, List<PrizeBox>, string> cb)
		{
			Request request = this.EndPoint.Get("/prizes/refresh");
			request.AddData("api", this.PrizesAPIVersion);
			request.AddData("hash", checkHash);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					this.OnPrizesData(response.hashtable, delegate(string err, List<PrizeBox> prizes, string updatedCheck)
					{
						cb(err, prizes, updatedCheck);
					});
				}
				else
				{
					List<PrizeBox> list = new List<PrizeBox>();
					cb(response.error.ToString(), list, checkHash);
				}
			});
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0002B828 File Offset: 0x00029A28
		public void Claim(PrizeBox box, Action<string, List<PrizeBox>> cb)
		{
			Request request = this.EndPoint.Post("/prizes/claim");
			request.AddData("api", this.PrizesAPIVersion);
			request.AddData("id", box.Id);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					this.OnPrizesClaimed(response.hashtable, delegate(string err, List<PrizeBox> claimed)
					{
						cb(err, claimed);
					});
				}
				else
				{
					cb(response.error.ToString(), new List<PrizeBox>());
				}
			});
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0002B89C File Offset: 0x00029A9C
		public void ClaimAll(Action<string, List<PrizeBox>> cb)
		{
			Request request = this.EndPoint.Post("/prizes/claimall");
			request.AddData("api", this.PrizesAPIVersion);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					this.OnPrizesClaimed(response.hashtable, delegate(string err, List<PrizeBox> claimed)
					{
						cb(err, claimed);
					});
				}
				else
				{
					cb(response.error.ToString(), new List<PrizeBox>());
				}
			});
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0002B900 File Offset: 0x00029B00
		private void OnPrizesClaimed(Hashtable data, Action<string, List<PrizeBox>> cb)
		{
			List<PrizeBox> list = new List<PrizeBox>();
			if (data != null)
			{
				List<PrizeBox> list2 = Dot.List<PrizeBox>("claimed", data, null);
				if (list2 != null)
				{
					foreach (PrizeBox prizeBox in list2)
					{
						if (prizeBox.IsValid)
						{
							list.Add(prizeBox);
						}
					}
				}
			}
			cb(null, list);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0002B994 File Offset: 0x00029B94
		public void OnPrizesData(Hashtable data, Action<string, List<PrizeBox>, string> cb)
		{
			string text = null;
			List<PrizeBox> list = new List<PrizeBox>();
			string empty = string.Empty;
			string text2 = Dot.String("check", data, null);
			if (text2 != null && text2 != empty)
			{
				ArrayList arrayList = Dot.Array("prizes", data, new ArrayList());
				foreach (object obj in arrayList)
				{
					Hashtable hashtable = (Hashtable)obj;
					PrizeBox prizeBox = new PrizeBox(hashtable);
					if (prizeBox.IsValid)
					{
						list.Add(prizeBox);
					}
				}
			}
			if (cb != null)
			{
				cb(text, list, text2);
			}
		}

		// Token: 0x04000585 RID: 1413
		private readonly int PrizesAPIVersion = 1;

		// Token: 0x04000586 RID: 1414
		private EndPoint EndPoint;
	}
}
