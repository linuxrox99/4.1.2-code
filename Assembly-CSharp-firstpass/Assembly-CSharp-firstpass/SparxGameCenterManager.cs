using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000162 RID: 354
public class SparxGameCenterManager : MonoBehaviour
{
	// Token: 0x06000A7A RID: 2682 RVA: 0x00030AE4 File Offset: 0x0002ECE4
	private void OnAchievementChallengePlayerList(string playerString)
	{
		global::EB.Debug.Log("OnAchievementChallengePlayerList: " + playerString, new object[0]);
		object obj = JSON.Parse(playerString);
		this.emitter.Emit<object>("achievementChallengePlayers", obj);
	}

	// Token: 0x06000A7B RID: 2683 RVA: 0x00030B20 File Offset: 0x0002ED20
	private void OnScoreChallengePlayerList(string playerString)
	{
		global::EB.Debug.Log("OnScoreChallengePlayerList: " + playerString, new object[0]);
		object obj = JSON.Parse(playerString);
		this.emitter.Emit<object>("scoreChallengePlayers", obj);
	}

	// Token: 0x06000A7C RID: 2684 RVA: 0x00030B5C File Offset: 0x0002ED5C
	private void OnActiveChallengeList(string challengeString)
	{
		global::EB.Debug.Log("OnActiveChallengeList: " + challengeString, new object[0]);
		object obj = JSON.Parse(challengeString);
		this.emitter.Emit<object>("activeChallenges", obj);
	}

	// Token: 0x06000A7D RID: 2685 RVA: 0x00030B98 File Offset: 0x0002ED98
	private void OnLeaderboardTitle(string dataString)
	{
		global::EB.Debug.Log("OnLeaderboardTitle: " + dataString, new object[0]);
		object obj = new Hashtable { { "data", dataString } };
		this.emitter.Emit<object>("leaderboardTitle", obj);
	}

	// Token: 0x0400062D RID: 1581
	public EventEmitter emitter = new EventEmitter();
}
