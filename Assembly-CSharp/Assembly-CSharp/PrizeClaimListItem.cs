using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000334 RID: 820
public class PrizeClaimListItem : DynamicListItem
{
	// Token: 0x17000306 RID: 774
	// (get) Token: 0x06001971 RID: 6513 RVA: 0x000B0110 File Offset: 0x000AE310
	// (set) Token: 0x06001972 RID: 6514 RVA: 0x000B0118 File Offset: 0x000AE318
	public global::LeaderboardManager.TournamentPrizeClaimItem PrizeData
	{
		get
		{
			return this._prizeData;
		}
		set
		{
			this._prizeData = value;
			this.SetupPrizeData();
		}
	}

	// Token: 0x06001973 RID: 6515 RVA: 0x000B0128 File Offset: 0x000AE328
	private void Awake()
	{
		this._prizeImage = Util.GetObjectExactMatch(base.gameObject, "PrizeImage");
		this._prizeLabel = Util.GetObjectExactMatch(base.gameObject, "PrizeLabel");
		this._rankLabel = Util.GetObjectExactMatch(base.gameObject, "RankTitle");
		this._timerObj = Util.GetObjectExactMatch(base.gameObject, "Timer");
		this._timerLabel = Util.GetObjectExactMatch(base.gameObject, "TimerLabel");
		this._timerImage = Util.GetObjectExactMatch(base.gameObject, "TimerIcon");
		this._titleLabel = Util.GetObjectExactMatch(base.gameObject, "Title");
		this._claimBtn = Util.GetObjectExactMatch(base.gameObject, "Claim_btn");
	}

	// Token: 0x06001974 RID: 6516 RVA: 0x000B01E8 File Offset: 0x000AE3E8
	private void Update()
	{
		if (this.PrizeData != null && this.PrizeData.ExpireTime != -1)
		{
			int num = this.PrizeData.ExpireTime - global::EB.Time.Now;
			int num2 = 86400;
			if ((num < this._lastTimerSeconds || this._lastTimerSeconds <= 0) && num > 0)
			{
				this._lastTimerSeconds = num;
				int num3 = Mathf.FloorToInt((float)this._lastTimerSeconds / (float)num2);
				int num4 = Mathf.FloorToInt((float)this._lastTimerSeconds % (float)num2 / 3600f);
				int num5 = Mathf.FloorToInt((float)(this._lastTimerSeconds - num3 * num2 - num4 * 60 * 60) / 60f);
				int num6 = this._lastTimerSeconds - num3 * num2 - num4 * 60 * 60 - num5 * 60;
				this._timerLabel.GetComponent<UILabel>().text = string.Concat(new string[]
				{
					(num3 <= 0) ? string.Empty : (num3.ToString() + "D "),
					num4.ToString(),
					":",
					(num5 >= 10) ? num5.ToString() : ("0" + num5.ToString()),
					":",
					(num6 >= 10) ? num6.ToString() : ("0" + num6.ToString())
				});
			}
			else if (num <= 0)
			{
				this._timerLabel.GetComponent<UILabel>().text = "0";
			}
		}
		if (!string.IsNullOrEmpty(this._prizeTexture) && this._prizeImage != null && !this._textureLoaded)
		{
			TexturePoolManager.Instance.LoadTexture(this._prizeTexture, this, new global::EB.Action<Texture2D>(this.OnPrizeTextureLoaded));
		}
	}

	// Token: 0x06001975 RID: 6517 RVA: 0x000B03C8 File Offset: 0x000AE5C8
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._prizeTexture);
	}

	// Token: 0x06001976 RID: 6518 RVA: 0x000B03DC File Offset: 0x000AE5DC
	private void SetupPrizeData()
	{
		if (this.PrizeData.ExpireTime == -1)
		{
			NGUITools.SetActive(this._timerObj, false);
		}
		else
		{
			int num = 86400;
			if (global::EB.Time.Now - this.PrizeData.ExpireTime < num)
			{
				this._timerLabel.GetComponent<UILabel>().color = this.AlertTimerColor;
				this._timerImage.GetComponent<UISprite>().color = this.AlertTimerColor;
			}
			else
			{
				this._timerLabel.GetComponent<UILabel>().color = this.TimerColor;
				this._timerImage.GetComponent<UISprite>().color = this.TimerColor;
			}
		}
		this._rankLabel.GetComponent<UILabel>().text = this.PrizeData.TournamentRankString;
		this._prizeLabel.GetComponent<UILabel>().text = Localizer.FormatNumber((float)this.PrizeData.Prize.Quantity, true);
		this._prizeTexture = Hub.Instance.RedeemerManager.GetTextureName(this.PrizeData.Prize, false);
		if (this.PrizeData.Prize.Type == "car" || this.PrizeData.Prize.Type == "elite")
		{
			this._prizeImage.transform.localPosition = new Vector3(-30f, -5f, -1f);
			this._prizeImage.transform.localScale = new Vector3(128f, 60f, -1f);
		}
		UILabel component = this._titleLabel.GetComponent<UILabel>();
		component.text = this.PrizeData.TournamentName;
		Vector2 vector = UIUtils.GetLabelTextSize(component, true);
		string text = this.PrizeData.TournamentName;
		while (vector.x > 475f)
		{
			text = text.Substring(0, text.Length - 1);
			this._titleLabel.GetComponent<UILabel>().text = text + this._ellipsis;
			vector = UIUtils.GetLabelTextSize(component, true);
		}
		if (this.PrizeData.Claimed > 0)
		{
			this._claimBtn.GetComponentInChildren<UISprite>().spriteName = "Button_Grey";
			this._claimBtn.GetComponentInChildren<UIButton>().isEnabled = false;
			this._claimBtn.GetComponentInChildren<UILabel>().text = "ID_UI_DAILY_REWARD_COLLECTED";
		}
	}

	// Token: 0x06001977 RID: 6519 RVA: 0x000B0638 File Offset: 0x000AE838
	private void OnClaimClicked()
	{
		if (this.PrizeData.Claimed < 0)
		{
			LeaderboardCollectUI component = ScreenManager.Instance.OpenPopup("LeaderboardCollectUI", true).GetComponent<LeaderboardCollectUI>();
			component.AddPrize(this._prizeData);
			component.ShowArrows(false);
			component.OnCollect = SafeAction.Wrap<bool>(this, new global::EB.Action<bool>(this.OnPrizeCollected));
		}
	}

	// Token: 0x06001978 RID: 6520 RVA: 0x000B0698 File Offset: 0x000AE898
	private void OnPrizeCollected(bool result)
	{
		if (result)
		{
			global::LeaderboardManager.Instance.RemovePrizeAt(this.Index);
			base.ContainerList.RemoveElement(this.Index);
			this.OnPrizeClaim();
		}
	}

	// Token: 0x06001979 RID: 6521 RVA: 0x000B06D8 File Offset: 0x000AE8D8
	private void OnPrizeTextureLoaded(Texture2D t)
	{
		this._textureLoaded = true;
		if (t != null)
		{
			this._prizeImage.GetComponent<UITexture>().mainTexture = t;
		}
	}

	// Token: 0x04001A1C RID: 6684
	private const float TITLE_SIZE_LIMIT = 475f;

	// Token: 0x04001A1D RID: 6685
	public Color TimerColor;

	// Token: 0x04001A1E RID: 6686
	public Color AlertTimerColor;

	// Token: 0x04001A1F RID: 6687
	public int AlertColorThreshold;

	// Token: 0x04001A20 RID: 6688
	public global::EB.Action OnPrizeClaim;

	// Token: 0x04001A21 RID: 6689
	private global::LeaderboardManager.TournamentPrizeClaimItem _prizeData;

	// Token: 0x04001A22 RID: 6690
	private GameObject _prizeImage;

	// Token: 0x04001A23 RID: 6691
	private GameObject _prizeLabel;

	// Token: 0x04001A24 RID: 6692
	private GameObject _rankLabel;

	// Token: 0x04001A25 RID: 6693
	private GameObject _timerObj;

	// Token: 0x04001A26 RID: 6694
	private GameObject _timerLabel;

	// Token: 0x04001A27 RID: 6695
	private GameObject _timerImage;

	// Token: 0x04001A28 RID: 6696
	private GameObject _titleLabel;

	// Token: 0x04001A29 RID: 6697
	private GameObject _claimBtn;

	// Token: 0x04001A2A RID: 6698
	private int _lastTimerSeconds;

	// Token: 0x04001A2B RID: 6699
	private string _prizeTexture;

	// Token: 0x04001A2C RID: 6700
	private string _ellipsis = "...";

	// Token: 0x04001A2D RID: 6701
	private bool _textureLoaded;
}
