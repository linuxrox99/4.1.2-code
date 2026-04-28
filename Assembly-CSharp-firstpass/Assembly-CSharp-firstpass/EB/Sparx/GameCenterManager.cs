using System;
using UnityEngine;
using UnityEngine.SocialPlatforms;

namespace EB.Sparx
{
	// Token: 0x02000161 RID: 353
	public class GameCenterManager : SubSystem
	{
		// Token: 0x06000A60 RID: 2656 RVA: 0x0003059C File Offset: 0x0002E79C
		public GameCenterManager()
		{
			GameObject gameObject = new GameObject("gc_callbacks", new Type[] { typeof(SparxGameCenterManager) });
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			this._callbacks = gameObject.GetComponent<SparxGameCenterManager>();
			if (this._callbacks == null)
			{
				Debug.LogError("Callbacks is null !!!", new object[0]);
			}
			this._callbacks.emitter.On<object>("leaderboardTitle", new Action<object>(this.OnLeaderboardTitle));
			this._callbacks.emitter.On<object>("achievementChallengePlayers", new Action<object>(this.OnAchievementChallengePlayers));
			this._callbacks.emitter.On<object>("scoreChallengePlayers", new Action<object>(this.OnScoreChallengePlayers));
			this._callbacks.emitter.On<object>("activeChallenges", new Action<object>(this.OnActiveChallenges));
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00030688 File Offset: 0x0002E888
		public override void Initialize(Config config)
		{
			this._config = config.GameCenterConfig;
			this._api = new GameCenterAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x000306B8 File Offset: 0x0002E8B8
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
			this.ConnectToGameCenter();
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x000306C8 File Offset: 0x0002E8C8
		public void ReportScore(string platformLeaderboardId, int score)
		{
			if (!string.IsNullOrEmpty(this._config.LeaderboardPrefix))
			{
				Debug.Log(string.Concat(new object[] { "Report score: ", platformLeaderboardId, " ", score }), new object[0]);
				Social.ReportScore((long)score, platformLeaderboardId, new Action<bool>(this.OnReportScore));
			}
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x00030734 File Offset: 0x0002E934
		private void OnReportScore(bool success)
		{
			Debug.Log("OnReportScore: " + success, new object[0]);
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x00030754 File Offset: 0x0002E954
		public void ReportProgress(string achievementId, double progress)
		{
			if (!string.IsNullOrEmpty(this._config.AchievementPrefix))
			{
				if (progress > 100.0)
				{
					progress = 100.0;
				}
				if (progress < 0.0)
				{
					progress = 0.0;
				}
				Debug.Log(string.Concat(new object[] { "Report progress: ", achievementId, " ", progress }), new object[0]);
				Social.ReportProgress(this._config.AchievementPrefix + achievementId, progress, new Action<bool>(this.OnReportProgress));
			}
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00030800 File Offset: 0x0002EA00
		private void OnReportProgress(bool success)
		{
			Debug.Log("OnReportProgress: " + success, new object[0]);
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00030820 File Offset: 0x0002EA20
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0003082C File Offset: 0x0002EA2C
		public void ShowLeaderboardUI()
		{
			Debug.Log("ShowLeaderboardUI", new object[0]);
			Social.ShowLeaderboardUI();
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00030844 File Offset: 0x0002EA44
		public void ShowAchievementsUI()
		{
			Debug.Log("ShowAchievementsUI", new object[0]);
			Social.ShowAchievementsUI();
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0003085C File Offset: 0x0002EA5C
		public void IssueChallengeAchievement(string achievementName, string players, string message)
		{
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00030860 File Offset: 0x0002EA60
		public void StartAchievementChallengeFlow(string achievementName, string message, Action<object> callback)
		{
			this._achievementPlayersCallback = callback;
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0003086C File Offset: 0x0002EA6C
		public void IssueChallengeScore(string leaderboardId, string players, string message)
		{
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00030870 File Offset: 0x0002EA70
		public void StartScoreChallengeFlow(int leaderboardId, int playerScore, string message, Action<object> callback)
		{
			this._scorePlayersCallback = callback;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0003087C File Offset: 0x0002EA7C
		public void GetLeaderboardTitle(int leaderboardId, Action<string, string> callback)
		{
			this._leaderboardTitleCallback = callback;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00030888 File Offset: 0x0002EA88
		private void OnLeaderboardTitle(object result)
		{
			string text = Dot.String("data", result, string.Empty);
			char[] array = new char[] { ';' };
			string[] array2 = text.Split(array, StringSplitOptions.RemoveEmptyEntries);
			if (this._leaderboardTitleCallback != null && array2.Length == 2)
			{
				this._leaderboardTitleCallback(array2[0], array2[1]);
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x000308E0 File Offset: 0x0002EAE0
		private void OnAchievementChallengePlayers(object result)
		{
			if (this._achievementPlayersCallback != null)
			{
				this._achievementPlayersCallback(result);
			}
			else
			{
				Debug.LogError("_achievementPlayersCallback is null!!!!", new object[0]);
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0003091C File Offset: 0x0002EB1C
		private void OnScoreChallengePlayers(object result)
		{
			if (this._scorePlayersCallback != null)
			{
				this._scorePlayersCallback(result);
			}
			else
			{
				Debug.LogError("_scorePlayersCallback is null!!!", new object[0]);
			}
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00030958 File Offset: 0x0002EB58
		private void OnActiveChallenges(object result)
		{
			if (this._challengeListCallback != null)
			{
				this._challengeListCallback(result);
			}
			else
			{
				Debug.LogError("_challengeListCallback is null!!!", new object[0]);
			}
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00030994 File Offset: 0x0002EB94
		public void GetActiveChallenges(Action<object> callback)
		{
			this._challengeListCallback = callback;
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x000309A0 File Offset: 0x0002EBA0
		public void DeclineChallenge(string challengerId, string challengeId)
		{
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x000309A4 File Offset: 0x0002EBA4
		public void DisplayGcChallengeUI()
		{
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x000309A8 File Offset: 0x0002EBA8
		private void ConnectToGameCenter()
		{
			if (Device.MobilePlatform != "amazonapp")
			{
				ILocalUser localUser = Social.localUser;
				if (localUser != null)
				{
					if (localUser.authenticated)
					{
						this.OnAuthenticate(true);
					}
					else if (!this._isAuthenticating)
					{
						this._isAuthenticating = true;
						if (this._config.PlayGamesSilentAuthenticate != null)
						{
							this._config.PlayGamesSilentAuthenticate(new Action<bool>(this.OnAuthenticate));
						}
					}
				}
			}
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00030A2C File Offset: 0x0002EC2C
		private void OnSetGameCenterId(string error)
		{
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00030A30 File Offset: 0x0002EC30
		private void OnAuthenticate(bool success)
		{
			this._isAuthenticating = false;
			Debug.Log("On Gamecenter auth " + success, new object[0]);
			if (success && base.State == SubSystemState.Connected)
			{
				User localUser = base.Hub.LoginManager.LocalUser;
				if (localUser != null)
				{
					string gameCenterId = localUser.GameCenterId;
					if (gameCenterId != Social.localUser.id)
					{
						this._api.SetGameCenterId(Social.localUser.id, Social.localUser.userName, new Action<string>(this.OnSetGameCenterId));
					}
				}
			}
		}

		// Token: 0x04000625 RID: 1573
		private SparxGameCenterManager _callbacks;

		// Token: 0x04000626 RID: 1574
		private GameCenterAPI _api;

		// Token: 0x04000627 RID: 1575
		private GameCenterConfig _config;

		// Token: 0x04000628 RID: 1576
		private bool _isAuthenticating;

		// Token: 0x04000629 RID: 1577
		private Action<string, string> _leaderboardTitleCallback;

		// Token: 0x0400062A RID: 1578
		private Action<object> _achievementPlayersCallback;

		// Token: 0x0400062B RID: 1579
		private Action<object> _scorePlayersCallback;

		// Token: 0x0400062C RID: 1580
		private Action<object> _challengeListCallback;
	}
}
