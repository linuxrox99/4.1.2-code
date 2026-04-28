using System;
using EB;
using UnityEngine;

// Token: 0x0200029B RID: 667
public class GameCenterChallengeChallengerItem : MonoBehaviour
{
	// Token: 0x060012A0 RID: 4768 RVA: 0x00071760 File Offset: 0x0006F960
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonDecline");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnDeclineChallenge;
		}
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x000717A4 File Offset: 0x0006F9A4
	public void Initialize(GameCenterChallengeManager.Challenge challenge, global::EB.Action<GameObject> callback)
	{
		this._updateCallback = callback;
		this._challengeData = challenge;
		if (this._challengeData != null)
		{
			global::EB.Debug.Log("Initialize friend item", new object[0]);
			if (this._challengeData.challengerProfile != null)
			{
				UITexture component = Util.GetObjectExactMatch(base.gameObject, "texture").GetComponent<UITexture>();
				component.mainTexture = this._challengeData.challengerProfile.image;
				if (component.mainTexture == null)
				{
					global::EB.Debug.Log("texture is null for " + this._challengeData.challengerProfile.userName, new object[0]);
				}
				string text = ((!string.IsNullOrEmpty(this._challengeData.message)) ? Localizer.Format("ID_UI_GAMECENTERCHALLENGE_SCORE_CHALLENGER_DESC", new object[]
				{
					this._challengeData.challengerProfile.userName,
					this._challengeData.message
				}) : this._challengeData.challengerProfile.userName);
				UIUtils.SetLabelContents(base.gameObject, "LabelDesc", text);
			}
			UIUtils.SetLabelContents(base.gameObject, "LabelTitle", this._challengeData.title);
		}
	}

	// Token: 0x060012A2 RID: 4770 RVA: 0x000718D8 File Offset: 0x0006FAD8
	private void OnDeclineChallenge(GameObject caller)
	{
		GameCenterChallengeManager.Instance.DeclineChallenge(this._challengeData);
		if (this._updateCallback != null)
		{
			this._updateCallback(base.gameObject);
		}
	}

	// Token: 0x040012A6 RID: 4774
	private GameCenterChallengeManager.Challenge _challengeData;

	// Token: 0x040012A7 RID: 4775
	private global::EB.Action<GameObject> _updateCallback;
}
