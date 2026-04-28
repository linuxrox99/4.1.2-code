using System;
using System.Collections.Generic;
using EB;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x0200029E RID: 670
public class GameCenterChallengeSelectFriendsUI : MonoBehaviour
{
	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x060012B2 RID: 4786 RVA: 0x00071CF4 File Offset: 0x0006FEF4
	// (set) Token: 0x060012B3 RID: 4787 RVA: 0x00071CFC File Offset: 0x0006FEFC
	private bool ChallengeAllowed
	{
		get
		{
			return this._challengeAllowed;
		}
		set
		{
			this._challengeAllowed = value;
			float num = ((!this._challengeAllowed) ? 0.1f : 1f);
			if (this._challengeButtonBg != null)
			{
				this._challengeButtonBg.alpha = num;
			}
			if (this._challengeButtonLbl != null)
			{
				this._challengeButtonLbl.alpha = num;
			}
		}
	}

	// Token: 0x060012B4 RID: 4788 RVA: 0x00071D68 File Offset: 0x0006FF68
	private void Awake()
	{
		this._grid = Util.GetObjectExactMatch(base.gameObject, "Grid").GetComponent<UIGrid>();
		this._friends = new List<GameCenterChallengeFriendItem>();
		this._processingInput = false;
		this._challengeAllowed = false;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonChallenge");
		if (objectExactMatch != null)
		{
			this._challengeButtonBg = Util.GetObjectExactMatch(objectExactMatch, "Background").GetComponent<UIWidget>();
			this._challengeButtonLbl = Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>();
		}
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x00071DF4 File Offset: 0x0006FFF4
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonCancel");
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
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x00071E70 File Offset: 0x00070070
	public void Init(bool isAchievement, List<IUserProfile> challengeableFriends, global::EB.Action<List<IUserProfile>, string> callback)
	{
		this._callback = callback;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
		this.message = objectExactMatch.GetComponent<UIInput>();
		string text = ((!isAchievement) ? Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_SCORE", new object[0]) : Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_ACHIEVEMENT", new object[0]));
		this.message.text = text;
		this.message.defaultText = text;
		foreach (IUserProfile userProfile in challengeableFriends)
		{
			GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this.friendPrefab);
			GameCenterChallengeFriendItem component = gameObject.GetComponent<GameCenterChallengeFriendItem>();
			component.Initialize(userProfile, new global::EB.Action(this.UpdateSelectedCount));
			this._friends.Add(component);
		}
		this._grid.repositionNow = true;
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x00071F80 File Offset: 0x00070180
	private void OnDeclineToChallenge(GameObject caller)
	{
		if (!this._processingInput && this._callback != null)
		{
			this._processingInput = true;
			this._callback(null, null);
		}
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x00071FB8 File Offset: 0x000701B8
	private void UpdateSelectedCount()
	{
		List<IUserProfile> list = new List<IUserProfile>();
		foreach (GameCenterChallengeFriendItem gameCenterChallengeFriendItem in this._friends)
		{
			if (gameCenterChallengeFriendItem.Selected)
			{
				this.ChallengeAllowed = true;
				return;
			}
		}
		this.ChallengeAllowed = false;
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x0007203C File Offset: 0x0007023C
	private void OnChallenge(GameObject caller)
	{
		if (this.ChallengeAllowed && !this._processingInput && this._callback != null)
		{
			this._processingInput = true;
			List<IUserProfile> list = new List<IUserProfile>();
			foreach (GameCenterChallengeFriendItem gameCenterChallengeFriendItem in this._friends)
			{
				if (gameCenterChallengeFriendItem.Selected)
				{
					list.Add(gameCenterChallengeFriendItem.UserProfile);
				}
			}
			this._callback(list, this.message.text);
		}
	}

	// Token: 0x040012B0 RID: 4784
	public GameObject friendPrefab;

	// Token: 0x040012B1 RID: 4785
	private UIGrid _grid;

	// Token: 0x040012B2 RID: 4786
	private List<GameCenterChallengeFriendItem> _friends;

	// Token: 0x040012B3 RID: 4787
	private UIWidget _challengeButtonBg;

	// Token: 0x040012B4 RID: 4788
	private UILabel _challengeButtonLbl;

	// Token: 0x040012B5 RID: 4789
	private bool _processingInput;

	// Token: 0x040012B6 RID: 4790
	private bool _challengeAllowed;

	// Token: 0x040012B7 RID: 4791
	private global::EB.Action<List<IUserProfile>, string> _callback;

	// Token: 0x040012B8 RID: 4792
	private UIInput message;
}
