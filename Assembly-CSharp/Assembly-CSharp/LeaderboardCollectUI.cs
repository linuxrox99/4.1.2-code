using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002AA RID: 682
public class LeaderboardCollectUI : MonoBehaviour
{
	// Token: 0x06001327 RID: 4903 RVA: 0x000750D4 File Offset: 0x000732D4
	private void Awake()
	{
		this._mainContentContainer = Util.GetObjectExactMatch(base.gameObject, "MainContent");
		this._arrows = Util.GetObjectExactMatch(base.gameObject, "Arrows");
		this._collectLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Collect_btn"));
	}

	// Token: 0x06001328 RID: 4904 RVA: 0x00075128 File Offset: 0x00073328
	private void OnDestroy()
	{
		foreach (string text in this._loadedTextures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x00075194 File Offset: 0x00073394
	public void AddPrize(global::LeaderboardManager.TournamentPrizeClaimItem prize)
	{
		this._prizeList.Add(prize);
		if (this._prizeList.Count > 1)
		{
			this._collectLabel.text = "ID_UI_LEADERBOARD_COLLECT_ALL";
		}
		else
		{
			this._collectLabel.text = "ID_UI_ONLINE_COLLECT";
		}
		if (!this._prizeShowing)
		{
			this.ShowPrize(false, Vector3.zero);
			this._prizeShowing = true;
		}
		this.SetupArrows();
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x00075208 File Offset: 0x00073408
	public void ShowArrows(bool show)
	{
		NGUITools.SetActive(this._arrows, show);
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x00075218 File Offset: 0x00073418
	private void ShowNextPrize()
	{
		if (this._currentIndex >= this._prizeList.Count - 1)
		{
			global::EB.Debug.LogWarning("There is no prize at index {0}", new object[] { this._currentIndex });
			return;
		}
		this._arrowsDisabled = true;
		if (this._currentPrizeObj != null)
		{
			TweenPosition component = this._currentPrizeObj.GetComponent<TweenPosition>();
			component.to = this._prevPrizeStartPos;
			component.enabled = true;
			component.onFinished = SafeAction.Wrap<UITweener>(this, delegate(UITweener tweener)
			{
				global::UnityEngine.Object.Destroy(this._currentPrizeObj);
				this._currentPrizeObj = this._nextPrizeObj;
				TweenPosition component2 = this._currentPrizeObj.GetComponent<TweenPosition>();
				component2.from = Vector3.zero;
				component2.to = Vector3.zero;
				component2.Reset();
				component2.enabled = false;
				this._arrowsDisabled = false;
			});
		}
		this._currentIndex++;
		this.ShowPrize(true, this._nextPrizeStartPos);
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x000752C8 File Offset: 0x000734C8
	private void ShowPreviousPrize()
	{
		if (this._currentIndex <= 0)
		{
			global::EB.Debug.LogWarning("There is no prize at index {0}", new object[] { this._currentIndex });
			return;
		}
		this._arrowsDisabled = true;
		if (this._currentPrizeObj != null)
		{
			TweenPosition component = this._currentPrizeObj.GetComponent<TweenPosition>();
			component.to = this._nextPrizeStartPos;
			component.enabled = true;
			component.onFinished = SafeAction.Wrap<UITweener>(this, delegate(UITweener tweener)
			{
				global::UnityEngine.Object.Destroy(this._currentPrizeObj);
				this._currentPrizeObj = this._nextPrizeObj;
				TweenPosition component2 = this._currentPrizeObj.GetComponent<TweenPosition>();
				component2.from = Vector3.zero;
				component2.to = Vector3.zero;
				component2.Reset();
				component2.enabled = false;
				this._arrowsDisabled = false;
			});
		}
		this._currentIndex--;
		this.ShowPrize(true, this._prevPrizeStartPos);
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x0007536C File Offset: 0x0007356C
	private void ShowPrize(bool tweenIn, Vector3 startPosition)
	{
		if (this._prizeList.Count <= this._currentIndex)
		{
			global::EB.Debug.LogError("Invalid prize index {0}", new object[] { this._currentIndex });
			ScreenManager.Instance.ClosePopup("LeaderboardCollectUI");
			return;
		}
		global::LeaderboardManager.TournamentPrizeClaimItem tournamentPrizeClaimItem = this._prizeList[this._currentIndex];
		this._nextPrizeObj = NGUITools.AddChild(this._mainContentContainer, this.PrizeItemPrefab);
		UITexture prizeImage = Util.GetObjectExactMatch(this._nextPrizeObj, "RewardImage").GetComponent<UITexture>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._nextPrizeObj, "RewardName");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this._nextPrizeObj, "RewardQty");
		if (tweenIn)
		{
			TweenPosition component = this._nextPrizeObj.GetComponent<TweenPosition>();
			component.from = startPosition;
			component.enabled = true;
		}
		else
		{
			this._currentPrizeObj = this._nextPrizeObj;
		}
		objectExactMatch.GetComponent<UILabel>().text = Hub.Instance.RedeemerManager.GetLabel(tournamentPrizeClaimItem.Prize);
		objectExactMatch2.GetComponent<UILabel>().text = "x " + Localizer.FormatNumber((float)tournamentPrizeClaimItem.Prize.Quantity, true);
		string textureName = Hub.Instance.RedeemerManager.GetTextureName(tournamentPrizeClaimItem.Prize, false);
		if (tournamentPrizeClaimItem.Prize.Type == "car" || tournamentPrizeClaimItem.Prize.Type == "elite")
		{
			prizeImage.gameObject.transform.localScale = new Vector3(256f, 128f, 1f);
		}
		TexturePoolManager.Instance.LoadTexture(textureName, this, delegate(Texture2D t)
		{
			if (t != null && prizeImage != null)
			{
				prizeImage.mainTexture = t;
			}
		});
		this._loadedTextures.Add(textureName);
		this.SetupArrows();
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x00075548 File Offset: 0x00073748
	private void OnCollectClicked()
	{
		ScreenManager.Instance.ClosePopup("LeaderboardCollectUI");
		if (this._prizeList.Count == 1 && this._currentIndex <= this._prizeList.Count - 1 && this.OnCollectAll == null)
		{
			if (this._prizeList[this._currentIndex].Claimed > 0)
			{
				return;
			}
			this._prizeList[this._currentIndex].ClaimPrize(this.OnCollect);
		}
		else if (this.OnCollectAll != null)
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			Hub.Instance.PrizesManager.ClaimAll(this.OnCollectAll);
		}
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x0007560C File Offset: 0x0007380C
	private void SetupArrows()
	{
		UISprite component = Util.GetObjectExactMatch(this._arrows, "ArrowLeft").GetComponent<UISprite>();
		UISprite component2 = Util.GetObjectExactMatch(this._arrows, "ArrowRight").GetComponent<UISprite>();
		component.alpha = ((this._currentIndex > 0) ? 1f : 0.392156869f);
		component2.alpha = ((this._currentIndex < this._prizeList.Count - 1) ? 1f : 0.392156869f);
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x00075694 File Offset: 0x00073894
	private void OnNextClicked()
	{
		if (this._arrowsDisabled)
		{
			return;
		}
		this.ShowNextPrize();
	}

	// Token: 0x06001331 RID: 4913 RVA: 0x000756A8 File Offset: 0x000738A8
	private void OnPrevClicked()
	{
		if (this._arrowsDisabled)
		{
			return;
		}
		this.ShowPreviousPrize();
	}

	// Token: 0x04001314 RID: 4884
	public GameObject PrizeItemPrefab;

	// Token: 0x04001315 RID: 4885
	public global::EB.Action<bool> OnCollect;

	// Token: 0x04001316 RID: 4886
	public global::EB.Action<int> OnCollectAll;

	// Token: 0x04001317 RID: 4887
	private List<global::LeaderboardManager.TournamentPrizeClaimItem> _prizeList = new List<global::LeaderboardManager.TournamentPrizeClaimItem>();

	// Token: 0x04001318 RID: 4888
	private int _currentIndex;

	// Token: 0x04001319 RID: 4889
	private bool _prizeShowing;

	// Token: 0x0400131A RID: 4890
	private Vector3 _nextPrizeStartPos = new Vector3(600f, 0f, 0f);

	// Token: 0x0400131B RID: 4891
	private Vector3 _prevPrizeStartPos = new Vector3(-600f, 0f, 0f);

	// Token: 0x0400131C RID: 4892
	private GameObject _currentPrizeObj;

	// Token: 0x0400131D RID: 4893
	private GameObject _nextPrizeObj;

	// Token: 0x0400131E RID: 4894
	private GameObject _arrows;

	// Token: 0x0400131F RID: 4895
	private bool _arrowsDisabled;

	// Token: 0x04001320 RID: 4896
	private UILabel _collectLabel;

	// Token: 0x04001321 RID: 4897
	private List<string> _loadedTextures = new List<string>();

	// Token: 0x04001322 RID: 4898
	private GameObject _mainContentContainer;
}
