using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x020001F5 RID: 501
public class GameCenterChallengeManager : MonoBehaviour
{
	// Token: 0x17000202 RID: 514
	// (get) Token: 0x06000C61 RID: 3169 RVA: 0x0004A6C4 File Offset: 0x000488C4
	// (set) Token: 0x06000C62 RID: 3170 RVA: 0x0004A6CC File Offset: 0x000488CC
	public static GameCenterChallengeManager Instance { get; private set; }

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x06000C63 RID: 3171 RVA: 0x0004A6D4 File Offset: 0x000488D4
	public List<GameCenterChallengeManager.Challenge> ActiveChallengeData
	{
		get
		{
			return this.activeChallengeData;
		}
	}

	// Token: 0x06000C64 RID: 3172 RVA: 0x0004A6DC File Offset: 0x000488DC
	public void Awake()
	{
		GameCenterChallengeManager.Instance = this;
		this.friendProfilesForChallenge = new Dictionary<string, List<IUserProfile>>();
		this.scoresToChallenge = new Dictionary<string, int>();
		this.activeChallengeData = new List<GameCenterChallengeManager.Challenge>();
	}

	// Token: 0x06000C65 RID: 3173 RVA: 0x0004A708 File Offset: 0x00048908
	public void Start()
	{
		this._config = Hub.Instance.Config.GameCenterConfig;
	}

	// Token: 0x06000C66 RID: 3174 RVA: 0x0004A720 File Offset: 0x00048920
	private void Update()
	{
		if (this.achievementData == null && !this._initializingAchievements && Social.localUser.authenticated)
		{
			this.InitializeAchievements();
		}
		if (this.leaderboardData == null && !this._initializingLeaderboards && Social.localUser.authenticated)
		{
			this.InitializeLeaderboards();
		}
	}

	// Token: 0x06000C67 RID: 3175 RVA: 0x0004A784 File Offset: 0x00048984
	public void RefreshReceivedChallenges()
	{
		if (Social.localUser.authenticated && this.achievementData != null && this.leaderboardData != null)
		{
			Hub.Instance.GameCenterManager.GetActiveChallenges(new global::EB.Action<object>(this.OnActiveChallenges));
		}
	}

	// Token: 0x06000C68 RID: 3176 RVA: 0x0004A7D4 File Offset: 0x000489D4
	private void OnActiveChallenges(object res)
	{
		ArrayList arrayList = Dot.Array("challenges", res, null);
		if (arrayList != null)
		{
			List<string> list = new List<string>();
			this.activeChallengeData.Clear();
			foreach (object obj in arrayList)
			{
				GameCenterChallengeManager.Challenge challenge = new GameCenterChallengeManager.Challenge();
				challenge.challengerId = Dot.String("issuer", obj, string.Empty);
				double.TryParse(Dot.String("time", obj, string.Empty), out challenge.time);
				challenge.id = Dot.String("identifier", obj, string.Empty);
				challenge.message = Dot.String("message", obj, string.Empty);
				ulong.TryParse(Dot.String("score", obj, string.Empty), out challenge.targetValue);
				string text = Dot.String("type", obj, string.Empty);
				if (text.ToLower().Equals("achievement"))
				{
					challenge.challengeType = GameCenterChallengeManager.Challenge.ChallengeType.Achievement;
					foreach (IAchievementDescription achievementDescription in this.achievementData)
					{
						if (achievementDescription.id.Equals(challenge.id))
						{
							challenge.title = achievementDescription.title;
							break;
						}
					}
					global::EB.Debug.Log(string.Concat(new object[] { "Retrieved achievement challenge details: challengerId = ", challenge.challengerId, ", issued at = ", challenge.time, ", for achievement ", challenge.id }), new object[0]);
				}
				else if (text.ToLower().Equals("score"))
				{
					challenge.challengeType = GameCenterChallengeManager.Challenge.ChallengeType.Score;
					foreach (GameCenterChallengeManager.Leaderboard leaderboard in this.leaderboardData)
					{
						if (leaderboard.id.Equals(challenge.id))
						{
							string text2 = Localizer.FormatTimeHundredthsSeconds((int)challenge.targetValue);
							challenge.title = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_SCORE_CHALLENGER_TITLE", new object[] { text2, leaderboard.title });
							break;
						}
					}
					global::EB.Debug.Log(string.Concat(new object[] { "Retrieved score challenge details: challengerId = ", challenge.challengerId, ", issued at = ", challenge.time, ", for leaderboard ", challenge.id, ", with score ", challenge.targetValue }), new object[0]);
				}
				else
				{
					global::EB.Debug.LogError("Unknown challenge type: " + text, new object[0]);
				}
				this.activeChallengeData.Add(challenge);
				list.Add(challenge.challengerId);
			}
			string[] array = list.ToArray();
			Social.LoadUsers(array, delegate(IUserProfile[] profiles)
			{
				foreach (GameCenterChallengeManager.Challenge challenge2 in this.activeChallengeData)
				{
					foreach (IUserProfile userProfile in profiles)
					{
						if (challenge2.challengerId.Equals(userProfile.id))
						{
							challenge2.challengerProfile = userProfile;
							break;
						}
					}
				}
			});
			ScreenManager.Instance.BroadcastMessage("UpdateMessageBadge");
		}
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x0004AB6C File Offset: 0x00048D6C
	public void DeclineChallenge(GameCenterChallengeManager.Challenge challenge)
	{
		foreach (GameCenterChallengeManager.Challenge challenge2 in this.activeChallengeData)
		{
			if (challenge.id.Equals(challenge2.id) && challenge.challengerId.Equals(challenge2.challengerId))
			{
				this.activeChallengeData.Remove(challenge2);
				break;
			}
		}
		Hub.Instance.GameCenterManager.DeclineChallenge(challenge.challengerId, challenge.id);
		ScreenManager.Instance.BroadcastMessage("UpdateMessageBadge");
	}

	// Token: 0x06000C6A RID: 3178 RVA: 0x0004AC34 File Offset: 0x00048E34
	private void InitializeAchievements()
	{
		this._initializingAchievements = true;
		Social.LoadAchievementDescriptions(delegate(IAchievementDescription[] achievements)
		{
			global::EB.Debug.Log("achievements loaded", new object[0]);
			this.achievementData = new List<IAchievementDescription>(achievements);
		});
	}

	// Token: 0x06000C6B RID: 3179 RVA: 0x0004AC50 File Offset: 0x00048E50
	private void InitializeLeaderboards()
	{
		this._initializingLeaderboards = true;
		this.leaderboardData = new List<GameCenterChallengeManager.Leaderboard>();
		foreach (object obj in Enum.GetValues(typeof(Leaderboards.LeaderboardIndex)))
		{
			Leaderboards.LeaderboardIndex leaderboardIndex = (Leaderboards.LeaderboardIndex)((int)obj);
			this.InitLeaderboard(leaderboardIndex);
		}
	}

	// Token: 0x06000C6C RID: 3180 RVA: 0x0004ACDC File Offset: 0x00048EDC
	private void InitLeaderboard(Leaderboards.LeaderboardIndex leaderboardIndex)
	{
		if (this.leaderboardData != null)
		{
			GameCenterChallengeManager.Leaderboard leaderboard = new GameCenterChallengeManager.Leaderboard();
			leaderboard.id = this._config.LeaderboardPrefix + (int)leaderboardIndex;
			leaderboard.title = string.Empty;
			Hub.Instance.GameCenterManager.GetLeaderboardTitle((int)leaderboardIndex, new global::EB.Action<string, string>(this.OnLeaderboardTitle));
			this.leaderboardData.Add(leaderboard);
		}
	}

	// Token: 0x06000C6D RID: 3181 RVA: 0x0004AD4C File Offset: 0x00048F4C
	private void OnLeaderboardTitle(string categoryId, string title)
	{
		foreach (GameCenterChallengeManager.Leaderboard leaderboard in this.leaderboardData)
		{
			if (leaderboard.id.Equals(categoryId))
			{
				leaderboard.title = title;
				break;
			}
		}
	}

	// Token: 0x06000C6E RID: 3182 RVA: 0x0004ADC8 File Offset: 0x00048FC8
	public void OnScoreReported(int leaderboardId, int score)
	{
		global::EB.Debug.Log("on score reported: " + this._config.LeaderboardPrefix + leaderboardId, new object[0]);
		this.scoresToChallenge[this._config.LeaderboardPrefix + leaderboardId] = score;
		string text = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_SCORE", new object[0]);
		Hub.Instance.GameCenterManager.StartScoreChallengeFlow(leaderboardId, score, text, new global::EB.Action<object>(this.OnScoreChallengeablePlayers));
	}

	// Token: 0x06000C6F RID: 3183 RVA: 0x0004AE4C File Offset: 0x0004904C
	private void OnScoreChallengeablePlayers(object res)
	{
		if (res != null)
		{
			string categoryId = Dot.String("lbCategory", res, string.Empty);
			global::EB.Debug.Log("OnScoreChallengeablePlayers for: " + categoryId, new object[0]);
			ArrayList arrayList = Dot.Array("players", res, null);
			if (arrayList != null)
			{
				this.friendProfilesForChallenge[categoryId] = new List<IUserProfile>();
				string[] array = (string[])arrayList.ToArray(typeof(string));
				foreach (string text in array)
				{
					global::EB.Debug.Log("found player " + text, new object[0]);
				}
				Social.LoadUsers(array, delegate(IUserProfile[] profiles)
				{
					global::EB.Debug.Log("Loaded users from Social API! Adding to friendProfilesForChallenge[" + categoryId + "]", new object[0]);
					foreach (IUserProfile userProfile in profiles)
					{
						global::EB.Debug.Log(userProfile.userName, new object[0]);
						this.friendProfilesForChallenge[categoryId].Add(userProfile);
					}
				});
			}
		}
	}

	// Token: 0x06000C70 RID: 3184 RVA: 0x0004AF2C File Offset: 0x0004912C
	public void OnAchievementPosted(string achievementId)
	{
		global::EB.Debug.Log("OnAchievementPosted: " + achievementId, new object[0]);
		char[] array = new char[] { '&' };
		string[] array2 = Tuning.Instance.achievementsToChallenge.Split(array, StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array2)
		{
			if (text.Equals(achievementId))
			{
				string text2 = this._config.AchievementPrefix + achievementId;
				global::EB.Debug.Log("Checking for challengeable friends for achievement: " + text2, new object[0]);
				string text3 = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_ACHIEVEMENT", new object[0]);
				Hub.Instance.GameCenterManager.StartAchievementChallengeFlow(text2, text3, new global::EB.Action<object>(this.OnAchievementChallengeablePlayers));
				break;
			}
		}
	}

	// Token: 0x06000C71 RID: 3185 RVA: 0x0004AFF8 File Offset: 0x000491F8
	private void OnAchievementChallengeablePlayers(object res)
	{
		if (res != null)
		{
			string reportedAchievement = Dot.String("achievementName", res, string.Empty);
			global::EB.Debug.Log("OnAchievementChallengeablePlayers for: " + reportedAchievement, new object[0]);
			ArrayList arrayList = Dot.Array("players", res, null);
			if (arrayList != null)
			{
				this.friendProfilesForChallenge[reportedAchievement] = new List<IUserProfile>();
				string[] array = (string[])arrayList.ToArray(typeof(string));
				foreach (string text in array)
				{
					global::EB.Debug.Log("found player " + text, new object[0]);
				}
				Social.LoadUsers(array, delegate(IUserProfile[] profiles)
				{
					global::EB.Debug.Log("Loaded users from Social API for achievement " + reportedAchievement, new object[0]);
					foreach (IUserProfile userProfile in profiles)
					{
						global::EB.Debug.Log(userProfile.userName, new object[0]);
						this.friendProfilesForChallenge[reportedAchievement].Add(userProfile);
					}
					if (ScreenManager.Instance.IsScreenOpen("GarageUI"))
					{
						this.GameCenterChallengeDisplayUI();
					}
				});
			}
		}
		else
		{
			global::EB.Debug.Log("res is null!!!!", new object[0]);
		}
	}

	// Token: 0x06000C72 RID: 3186 RVA: 0x0004B0EC File Offset: 0x000492EC
	public void IssueChallengeAchievement(string reportedAchievement, IUserProfile[] players, string message)
	{
		if (this.friendProfilesForChallenge.ContainsKey(reportedAchievement))
		{
			this.friendProfilesForChallenge.Remove(reportedAchievement);
			string text = string.Empty;
			string text2 = ";";
			foreach (IUserProfile userProfile in players)
			{
				text = text + userProfile.id + text2;
			}
			text = text.TrimEnd(text2.ToCharArray());
			global::EB.Debug.LogWarning("Issuing achievement challenge with playerstring: " + text, new object[0]);
			Hub.Instance.GameCenterManager.IssueChallengeAchievement(reportedAchievement, text, message);
		}
		else
		{
			global::EB.Debug.LogError("Attempted to issue a challenge for an achievement that we don't about! " + reportedAchievement, new object[0]);
		}
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x0004B1A0 File Offset: 0x000493A0
	public void IssueChallengeScore(string categoryId, IUserProfile[] players, string message)
	{
		if (this.friendProfilesForChallenge.ContainsKey(categoryId))
		{
			this.friendProfilesForChallenge.Remove(categoryId);
			string text = string.Empty;
			string text2 = ";";
			foreach (IUserProfile userProfile in players)
			{
				text = text + userProfile.id + text2;
			}
			text = text.TrimEnd(text2.ToCharArray());
			global::EB.Debug.LogWarning("Issuing achievement challenge with playerstring: " + text, new object[0]);
			Hub.Instance.GameCenterManager.IssueChallengeScore(categoryId, text, message);
		}
		else
		{
			global::EB.Debug.LogError("Attempted to issue a challenge for a leaderboard that we don't about! " + categoryId, new object[0]);
		}
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x0004B254 File Offset: 0x00049454
	private void DeclineToChallenge(string id)
	{
		if (this.friendProfilesForChallenge.ContainsKey(id))
		{
			this.friendProfilesForChallenge.Remove(id);
		}
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x0004B274 File Offset: 0x00049474
	private bool ShouldDisplayChallenge()
	{
		return !this._uiDisplayed && this.friendProfilesForChallenge.Count > 0;
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x0004B294 File Offset: 0x00049494
	private IAchievementDescription GetAchievementToChallenge()
	{
		if (this.achievementData != null)
		{
			foreach (string text in this.friendProfilesForChallenge.Keys)
			{
				global::EB.Debug.Log("key is " + text, new object[0]);
				if (text.StartsWith(this._config.AchievementPrefix))
				{
					foreach (IAchievementDescription achievementDescription in this.achievementData)
					{
						global::EB.Debug.Log("achievement is " + achievementDescription.id, new object[0]);
						if (achievementDescription.id.Equals(text))
						{
							return achievementDescription;
						}
					}
					break;
				}
			}
		}
		return null;
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x0004B3BC File Offset: 0x000495BC
	private GameCenterChallengeManager.Leaderboard GetLeaderboardToChallenge()
	{
		if (this.leaderboardData != null)
		{
			foreach (string text in this.friendProfilesForChallenge.Keys)
			{
				global::EB.Debug.Log("key is " + text, new object[0]);
				if (this.scoresToChallenge.ContainsKey(text))
				{
					foreach (GameCenterChallengeManager.Leaderboard leaderboard in this.leaderboardData)
					{
						if (leaderboard.id.Equals(text))
						{
							return leaderboard;
						}
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x0004B4C0 File Offset: 0x000496C0
	public void GameCenterChallengeDisplayUI()
	{
		if (this.ShouldDisplayChallenge())
		{
			IAchievementDescription achievementToChallenge = this.GetAchievementToChallenge();
			if (achievementToChallenge != null)
			{
				GameObject gameObject = ScreenManager.Instance.OpenPopup("GameCenterChallengePopupUI", true);
				if (gameObject != null)
				{
					GameCenterChallengePopupUI component = gameObject.GetComponent<GameCenterChallengePopupUI>();
					component.SetAchievementData(achievementToChallenge);
					component._callback = new global::EB.Action<PopupScript.CALLBACK_BUTTON>(this.OnChallengeFriendsAchievement);
					this._uiDisplayed = true;
					return;
				}
			}
			GameCenterChallengeManager.Leaderboard leaderboardToChallenge = this.GetLeaderboardToChallenge();
			if (leaderboardToChallenge != null)
			{
				GameObject gameObject2 = ScreenManager.Instance.OpenPopup("GameCenterChallengePopupUI", true);
				if (gameObject2 != null)
				{
					GameCenterChallengePopupUI component2 = gameObject2.GetComponent<GameCenterChallengePopupUI>();
					component2.SetScoreData(leaderboardToChallenge, this.scoresToChallenge[leaderboardToChallenge.id]);
					component2._callback = new global::EB.Action<PopupScript.CALLBACK_BUTTON>(this.OnChallengeFriendsScore);
					this._uiDisplayed = true;
					return;
				}
			}
		}
	}

	// Token: 0x06000C79 RID: 3193 RVA: 0x0004B594 File Offset: 0x00049794
	private void OnChallengeFriendsAchievement(PopupScript.CALLBACK_BUTTON button)
	{
		IAchievementDescription achievementToChallenge = this.GetAchievementToChallenge();
		if (button == PopupScript.CALLBACK_BUTTON.OK)
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("GameCenterChallengeSelectFriendsUI", false);
			if (gameObject != null)
			{
				GameCenterChallengeSelectFriendsUI component = gameObject.GetComponent<GameCenterChallengeSelectFriendsUI>();
				component.Init(true, this.friendProfilesForChallenge[achievementToChallenge.id], new global::EB.Action<List<IUserProfile>, string>(this.OnChallengeFriendsSelectedAchievement));
			}
		}
		else
		{
			this.DeclineToChallenge(achievementToChallenge.id);
			base.StartCoroutine(this.MarkScreenClosed());
		}
	}

	// Token: 0x06000C7A RID: 3194 RVA: 0x0004B614 File Offset: 0x00049814
	private void OnChallengeFriendsSelectedAchievement(List<IUserProfile> challengedFriends, string message)
	{
		IAchievementDescription achievementToChallenge = this.GetAchievementToChallenge();
		if (challengedFriends == null || challengedFriends.Count == 0)
		{
			this.DeclineToChallenge(achievementToChallenge.id);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
		else
		{
			this.IssueChallengeAchievement(achievementToChallenge.id, challengedFriends.ToArray(), message);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
	}

	// Token: 0x06000C7B RID: 3195 RVA: 0x0004B698 File Offset: 0x00049898
	private void OnChallengeFriendsScore(PopupScript.CALLBACK_BUTTON button)
	{
		GameCenterChallengeManager.Leaderboard leaderboardToChallenge = this.GetLeaderboardToChallenge();
		if (button == PopupScript.CALLBACK_BUTTON.OK)
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("GameCenterChallengeSelectFriendsUI", false);
			if (gameObject != null)
			{
				GameCenterChallengeSelectFriendsUI component = gameObject.GetComponent<GameCenterChallengeSelectFriendsUI>();
				component.Init(false, this.friendProfilesForChallenge[leaderboardToChallenge.id], new global::EB.Action<List<IUserProfile>, string>(this.OnChallengeFriendsSelectedScore));
			}
		}
		else
		{
			this.DeclineToChallenge(leaderboardToChallenge.id);
			base.StartCoroutine(this.MarkScreenClosed());
		}
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x0004B718 File Offset: 0x00049918
	private void OnChallengeFriendsSelectedScore(List<IUserProfile> challengedFriends, string message)
	{
		GameCenterChallengeManager.Leaderboard leaderboardToChallenge = this.GetLeaderboardToChallenge();
		if (challengedFriends == null || challengedFriends.Count == 0)
		{
			this.DeclineToChallenge(leaderboardToChallenge.id);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
		else
		{
			this.IssueChallengeScore(leaderboardToChallenge.id, challengedFriends.ToArray(), message);
			ScreenManager.Instance.ClosePopup("GameCenterChallengeSelectFriendsUI");
			base.StartCoroutine(this.MarkScreenClosed());
		}
		this.scoresToChallenge.Remove(leaderboardToChallenge.id);
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x0004B7AC File Offset: 0x000499AC
	private IEnumerator MarkScreenClosed()
	{
		yield return new WaitForSeconds(0.5f);
		this._uiDisplayed = false;
		yield break;
	}

	// Token: 0x04000B94 RID: 2964
	private GameCenterConfig _config;

	// Token: 0x04000B95 RID: 2965
	private Dictionary<string, List<IUserProfile>> friendProfilesForChallenge;

	// Token: 0x04000B96 RID: 2966
	private List<IAchievementDescription> achievementData;

	// Token: 0x04000B97 RID: 2967
	private List<GameCenterChallengeManager.Leaderboard> leaderboardData;

	// Token: 0x04000B98 RID: 2968
	private Dictionary<string, int> scoresToChallenge;

	// Token: 0x04000B99 RID: 2969
	private List<GameCenterChallengeManager.Challenge> activeChallengeData;

	// Token: 0x04000B9A RID: 2970
	private bool _initializingAchievements;

	// Token: 0x04000B9B RID: 2971
	private bool _initializingLeaderboards;

	// Token: 0x04000B9C RID: 2972
	private bool _challengesChecked;

	// Token: 0x04000B9D RID: 2973
	private bool _uiDisplayed;

	// Token: 0x020001F6 RID: 502
	public class Leaderboard
	{
		// Token: 0x04000B9F RID: 2975
		public string id = string.Empty;

		// Token: 0x04000BA0 RID: 2976
		public string title = string.Empty;
	}

	// Token: 0x020001F7 RID: 503
	public class Challenge
	{
		// Token: 0x04000BA1 RID: 2977
		public string challengerId;

		// Token: 0x04000BA2 RID: 2978
		public IUserProfile challengerProfile;

		// Token: 0x04000BA3 RID: 2979
		public GameCenterChallengeManager.Challenge.ChallengeType challengeType;

		// Token: 0x04000BA4 RID: 2980
		public string id;

		// Token: 0x04000BA5 RID: 2981
		public ulong targetValue;

		// Token: 0x04000BA6 RID: 2982
		public string message;

		// Token: 0x04000BA7 RID: 2983
		public double time;

		// Token: 0x04000BA8 RID: 2984
		public string title;

		// Token: 0x020001F8 RID: 504
		public enum ChallengeType
		{
			// Token: 0x04000BAA RID: 2986
			Achievement,
			// Token: 0x04000BAB RID: 2987
			Score
		}
	}
}
