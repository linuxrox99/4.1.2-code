using System;

namespace EB.Sparx
{
	// Token: 0x0200016D RID: 365
	public class LeaderboardManager : Manager
	{
		// Token: 0x06000AC3 RID: 2755 RVA: 0x00031E7C File Offset: 0x0003007C
		public override void Initialize(Config config)
		{
			this._ep = base.Hub.ApiEndPoint;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00031E90 File Offset: 0x00030090
		public void ReportScore(int leaderboardId, string platformLeaderboardId, string context, LeaderboardManager.UpdateType update, int score, params string[] info)
		{
			if (base.Hub.State != HubState.Connected)
			{
				if (update != LeaderboardManager.UpdateType.Inc && update != LeaderboardManager.UpdateType.Dec && base.Hub.GameCenterManager != null)
				{
					base.Hub.GameCenterManager.ReportScore(platformLeaderboardId, score);
				}
				return;
			}
			Request request = this._ep.Post("/leaderboards/" + leaderboardId);
			request.AddData("score", score);
			request.AddData("info", info);
			request.AddData("update", update.ToString().ToLower());
			request.AddData("nonce", Nonce.Generate());
			if (!string.IsNullOrEmpty(context))
			{
				request.AddData("context", context);
			}
			this._ep.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					score = Dot.Integer("global.score", result.hashtable, score);
					if (this.Hub.GameCenterManager != null)
					{
						this.Hub.GameCenterManager.ReportScore(platformLeaderboardId, score);
					}
				}
			});
		}

		// Token: 0x04000656 RID: 1622
		private EndPoint _ep;

		// Token: 0x0200016E RID: 366
		public enum UpdateType
		{
			// Token: 0x04000658 RID: 1624
			Set,
			// Token: 0x04000659 RID: 1625
			Max,
			// Token: 0x0400065A RID: 1626
			Min,
			// Token: 0x0400065B RID: 1627
			Inc,
			// Token: 0x0400065C RID: 1628
			Dec
		}
	}
}
