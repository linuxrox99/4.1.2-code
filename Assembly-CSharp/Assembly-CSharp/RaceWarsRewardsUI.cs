using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002F3 RID: 755
public class RaceWarsRewardsUI : PopupScript
{
	// Token: 0x060016D5 RID: 5845 RVA: 0x00096F7C File Offset: 0x0009517C
	private void Awake()
	{
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		base.transform.localPosition = new Vector3(2000f, base.transform.localPosition.y, 100f);
		this._startPoint = base.transform.localPosition;
		this._endPoint = new Vector3(0f, base.transform.localPosition.y, -110f);
		this._topBox = Util.GetObjectExactMatch(base.gameObject, "TopBox");
		this._nextRewardLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "NextRewardDescription_Label"));
		this._titleLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Title_Label"));
		this._currentRewardsHolder = Util.GetObjectExactMatch(base.gameObject, "AlignRewards");
		this._nextRewardsHolder = Util.GetObjectExactMatch(base.gameObject, "AlignNextRewards");
		this._collectBtn = Util.GetObjectExactMatch(base.gameObject, "Collect_btn");
		base.OnAwake();
	}

	// Token: 0x060016D6 RID: 5846 RVA: 0x00097094 File Offset: 0x00095294
	private void Start()
	{
		if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			this.SetRewards(this._nextRewardsHolder, this._playerInfo.nextPtsRewards);
			this._currentMStoneIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsRewardsUI._rewardType) - 1;
		}
		else if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			if (this._playerInfo.currentStreak >= this._finalStreak)
			{
				NGUITools.SetActive(this._topBox, false);
				this._currentMStoneIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsRewardsUI._rewardType);
			}
			else
			{
				this.SetRewards(this._nextRewardsHolder, this._playerInfo.nextStkRewards);
				this._currentMStoneIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsRewardsUI._rewardType) - 1;
			}
		}
		this.SetRewards(this._currentRewardsHolder, RaceWarsManager.Instance.GetRewardListAtIndex(RaceWarsRewardsUI._rewardType, this._currentMStoneIndex));
		base.StartCoroutine(this.SlideInOutAnimation(base.gameObject, this._animationDuration, this._startPoint, this._endPoint));
		this.SetLabels();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceWarsRewardsUIOpened", typeof(SequenceEvent_GameEvent));
		base.OnStart();
	}

	// Token: 0x060016D7 RID: 5847 RVA: 0x000971C4 File Offset: 0x000953C4
	private IEnumerator OnCollectRewardsClicked()
	{
		this._collectBtn.collider.enabled = false;
		base.StartCoroutine(this.SlideInOutAnimation(base.gameObject, this._animationDuration, base.transform.localPosition, base.transform.localPosition + new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration);
		this.OnClose();
		yield break;
	}

	// Token: 0x060016D8 RID: 5848 RVA: 0x000971E0 File Offset: 0x000953E0
	private IEnumerator SlideInOutAnimation(GameObject objectToAnimate, float duration, Vector3 startPoint, Vector3 endPoint)
	{
		base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -310f);
		TweenPosition slideAnim = objectToAnimate.AddComponent<TweenPosition>();
		slideAnim.duration = duration;
		slideAnim.from = startPoint;
		slideAnim.to = endPoint;
		slideAnim.Play(true);
		yield return new WaitForSeconds(slideAnim.duration);
		yield break;
	}

	// Token: 0x060016D9 RID: 5849 RVA: 0x00097238 File Offset: 0x00095438
	private void SetLabels()
	{
		if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			if (this._playerInfo.currentStreak == this._finalStreak)
			{
				this._nextRewardLabel.text = "ID_UI_RACEWARS_REWARDS_FINAL_STREAK";
				GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "NextRewardDescription_Label");
				NGUITools.SetActive(objectExactMatch, false);
			}
			else
			{
				this._nextRewardLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_WIN_STREAK_MSTONE", new object[] { this._playerInfo.nextStkMStone });
			}
			this._titleLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_REACHED_STREAK_MSTONE", new object[] { RaceWarsManager.Instance.GetMileStoneAtIndex(RaceWarsRewardsUI._rewardType, this._currentMStoneIndex) });
		}
		else if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			this._nextRewardLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_POINT_MSTONE", new object[] { this._playerInfo.nextPtsMStone });
			this._titleLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_REACHED_POINT_MSTONE", new object[] { RaceWarsManager.Instance.GetMileStoneAtIndex(RaceWarsRewardsUI._rewardType, this._currentMStoneIndex) });
		}
	}

	// Token: 0x060016DA RID: 5850 RVA: 0x00097374 File Offset: 0x00095574
	private void SetRewards(GameObject rewardsHolder, List<RaceWarsManager.MileStoneReward> rewards)
	{
		if (rewards == null)
		{
			for (int i = 0; i < this._maxRewards; i++)
			{
				GameObject gameObject = Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Holder");
				if (!(gameObject == null))
				{
					NGUITools.SetActive(gameObject, false);
				}
			}
			return;
		}
		if (rewardsHolder != null)
		{
			for (int j = 0; j < this._maxRewards; j++)
			{
				GameObject gameObject = Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Holder");
				if (!(gameObject == null))
				{
					NGUITools.SetActive(gameObject, true);
					UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(gameObject, "Reward" + j.ToString() + "_Label"));
					UISprite uisprite = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(gameObject, "Reward" + j.ToString() + "_Icon"));
					UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(gameObject, "Reward" + j.ToString() + "_BG"));
					UITexture uitexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(gameObject, "Reward" + j.ToString() + "_Texture"));
					if (j < rewards.Count)
					{
						NGUITools.SetActive(uilabel.gameObject, true);
						if (uislicedSprite != null)
						{
							NGUITools.SetActive(uislicedSprite.gameObject, true);
						}
						uilabel.text = rewards[j].quantity.ToString();
						if (rewards[j].type == 2 || rewards[j].type == 3 || rewards[j].type == 9 || rewards[j].type == 11)
						{
							NGUITools.SetActive(uisprite.gameObject, false);
							NGUITools.SetActive(uitexture.gameObject, true);
							RewardTextureHelper rewardTextureHelper = Util.FindComponent<RewardTextureHelper>(uitexture.gameObject);
							rewardTextureHelper.LoadTexture(rewards[j].GetRewardIconName());
							uitexture.transform.localScale = rewards[j].GetImgScale();
						}
						else if (rewards[j].type == 8 || rewards[j].type == 7)
						{
							NGUITools.SetActive(uisprite.gameObject, true);
							NGUITools.SetActive(uitexture.gameObject, false);
							uisprite.atlas = this._inGameAtlas;
							uisprite.spriteName = rewards[j].GetRewardIconName();
							uisprite.transform.localScale = rewards[j].GetImgScale();
						}
						else
						{
							uisprite.atlas = this._screenAtlas;
							NGUITools.SetActive(uisprite.gameObject, true);
							NGUITools.SetActive(uitexture.gameObject, false);
							uisprite.spriteName = rewards[j].GetRewardIconName();
							uisprite.transform.localScale = rewards[j].GetImgScale();
						}
					}
					else
					{
						NGUITools.SetActive(gameObject, false);
					}
				}
			}
		}
	}

	// Token: 0x060016DB RID: 5851 RVA: 0x00097684 File Offset: 0x00095884
	protected override void OnClose()
	{
		base.OnClose();
	}

	// Token: 0x040016EA RID: 5866
	private float _animationDuration = 0.5f;

	// Token: 0x040016EB RID: 5867
	private Vector3 _startPoint;

	// Token: 0x040016EC RID: 5868
	private Vector3 _endPoint;

	// Token: 0x040016ED RID: 5869
	private GameObject _currentRewardsHolder;

	// Token: 0x040016EE RID: 5870
	private GameObject _nextRewardsHolder;

	// Token: 0x040016EF RID: 5871
	private GameObject _collectBtn;

	// Token: 0x040016F0 RID: 5872
	private GameObject _topBox;

	// Token: 0x040016F1 RID: 5873
	private UILabel _nextRewardLabel;

	// Token: 0x040016F2 RID: 5874
	private UILabel _titleLabel;

	// Token: 0x040016F3 RID: 5875
	private UIPanel _UIPanel;

	// Token: 0x040016F4 RID: 5876
	private int _currentMStoneIndex;

	// Token: 0x040016F5 RID: 5877
	private int _finalStreak = 21;

	// Token: 0x040016F6 RID: 5878
	private int _maxRewards = 3;

	// Token: 0x040016F7 RID: 5879
	public static RaceWarsManager.REWARD_TYPE _rewardType;

	// Token: 0x040016F8 RID: 5880
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x040016F9 RID: 5881
	public UIAtlas _screenAtlas;

	// Token: 0x040016FA RID: 5882
	public UIAtlas _inGameAtlas;
}
