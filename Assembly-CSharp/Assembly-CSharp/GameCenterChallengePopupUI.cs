using System;
using EB;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x0200029D RID: 669
public class GameCenterChallengePopupUI : PopupScript
{
	// Token: 0x060012AA RID: 4778 RVA: 0x00071AB8 File Offset: 0x0006FCB8
	public void SetAchievementData(IAchievementDescription achievementData)
	{
		this._achievementData = achievementData;
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x00071AC4 File Offset: 0x0006FCC4
	public void SetScoreData(GameCenterChallengeManager.Leaderboard lb, int score)
	{
		this._leaderboard = lb;
		this._score = score;
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x00071AD4 File Offset: 0x0006FCD4
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnDeclineToChallenge;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonChallenge");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnChallenge;
		}
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
		UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle").GetComponent<UILabel>();
		UILabel component3 = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle").GetComponent<UILabel>();
		UILabel component4 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc").GetComponent<UILabel>();
		if (this._achievementData != null)
		{
			component.mainTexture = this._achievementData.image;
			component2.text = "ID_UI_GAMECENTERCHALLENGE_ACHIEVEMENT";
			component3.text = this._achievementData.title;
			component4.text = this._achievementData.achievedDescription;
		}
		else if (this._leaderboard != null)
		{
			component2.text = "ID_UI_GAMECENTERCHALLENGE_SCORE";
			component3.text = this._leaderboard.title;
			component4.text = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_SCORE_DESC", new object[] { Localizer.FormatTimeHundredthsSeconds(this._score) });
			TexturePoolManager.Instance.LoadTexture("ui_misc/leaderboard_challenge", this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
		else
		{
			global::EB.Debug.LogError("Neither achievement nor score? What kind of challenge is this?", new object[0]);
		}
	}

	// Token: 0x060012AD RID: 4781 RVA: 0x00071C7C File Offset: 0x0006FE7C
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
			component.mainTexture = texture;
			component.MakePixelPerfect();
		}
	}

	// Token: 0x060012AE RID: 4782 RVA: 0x00071CB8 File Offset: 0x0006FEB8
	private void OnDeclineToChallenge(GameObject caller)
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}

	// Token: 0x060012AF RID: 4783 RVA: 0x00071CC8 File Offset: 0x0006FEC8
	private void OnChallenge(GameObject caller)
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x060012B0 RID: 4784 RVA: 0x00071CD8 File Offset: 0x0006FED8
	private new void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_misc/leaderboard_challenge");
	}

	// Token: 0x040012AD RID: 4781
	private IAchievementDescription _achievementData;

	// Token: 0x040012AE RID: 4782
	private GameCenterChallengeManager.Leaderboard _leaderboard;

	// Token: 0x040012AF RID: 4783
	private int _score;
}
