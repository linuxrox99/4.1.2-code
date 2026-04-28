using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000278 RID: 632
public class DailyGoalUI : MonoBehaviour
{
	// Token: 0x06001125 RID: 4389 RVA: 0x00066B1C File Offset: 0x00064D1C
	private void Awake()
	{
		this._title = Util.GetObjectExactMatch(base.gameObject, "Title");
		this._subtitle = Util.GetObjectExactMatch(base.gameObject, "SubTitle");
		this._noGoalsLabel = Util.GetObjectExactMatch(base.gameObject, "NoGoalsLabel");
		this._okBtn = Util.GetObjectExactMatch(base.gameObject, "Next_btn");
		this._outterBG = Util.GetObjectExactMatch(base.gameObject, "OutterBG");
		this._innerBG = Util.GetObjectExactMatch(base.gameObject, "InnerBG");
		this._dailyGoalList = ObjectivesManager.Instance.Objectives;
		this._originalPositions.Add(this._outterBG, this._outterBG.transform.localPosition);
		this._originalPositions.Add(this._innerBG, this._innerBG.transform.localPosition);
		this._originalPositions.Add(this._title, this._title.transform.localPosition);
		this._originalPositions.Add(this._subtitle, this._subtitle.transform.localPosition);
		this._originalPositions.Add(this._noGoalsLabel, this._noGoalsLabel.transform.localPosition);
		NGUITools.SetActive(this._noGoalsLabel, false);
		for (int i = 0; i < 3; i++)
		{
			this._goalObjects.Add(Util.GetObjectExactMatch(base.gameObject, "Goal" + i));
			if (this._dailyGoalList.Count == 2 && i < 2)
			{
				this._goalObjects[i].transform.localPosition = this._twoGoalPositions[i];
			}
			else if (this._dailyGoalList.Count == 1 && i < 1)
			{
				this._goalObjects[i].transform.localPosition = new Vector3(0f, 17f, 0f);
			}
			this._originalPositions.Add(this._goalObjects[i], this._goalObjects[i].transform.localPosition);
			NGUITools.SetActive(this._goalObjects[i], false);
		}
		this._originalPositions.Add(this._okBtn, this._okBtn.transform.localPosition);
		foreach (KeyValuePair<GameObject, Vector3> keyValuePair in this._originalPositions)
		{
			keyValuePair.Key.transform.localPosition += new Vector3(2000f, 0f, 0f);
		}
		if (ObjectivesManager.Instance.AllObjectivesComplete())
		{
			this._subtitle.GetComponent<UILabel>().color = this._title.GetComponent<UILabel>().color;
			this._subtitle.GetComponent<UILabel>().text = "ID_UI_DAILY_GOALS_COMPLETED";
		}
	}

	// Token: 0x06001126 RID: 4390 RVA: 0x00066E50 File Offset: 0x00065050
	private void Start()
	{
		base.gameObject.transform.localPosition = new Vector3(0f, 0f, -225f);
		base.StartCoroutine(this.AnimateIn());
		this.ShowObjectives(ObjectivesManager.Instance.Objectives);
		ObjectivesManager.Instance.ShowingObjectivesScreen();
		Profile.Instance.NewGoalsCompleted = ObjectivesManager.Instance.GetCompletedCount();
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x00066EBC File Offset: 0x000650BC
	private void ShowObjectives(List<ObjectivesManager.ObjectiveData> data)
	{
		this._dailyGoalList = data;
		if (this._dailyGoalList.Count > 0)
		{
			int num = 0;
			foreach (DailyGoalItem dailyGoalItem in this.GoalItems)
			{
				if (this._dailyGoalList.Count > num)
				{
					if (this._goalObjects == null || this._goalObjects[num] == null)
					{
						return;
					}
					NGUITools.SetActive(this._goalObjects[num], true);
					dailyGoalItem.Setup(this._dailyGoalList[num]);
				}
				num++;
			}
		}
		else
		{
			NGUITools.SetActive(this._noGoalsLabel, true);
		}
		base.StartCoroutine(this.AnimateGoalsIn());
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x00066FB8 File Offset: 0x000651B8
	private IEnumerator AnimateIn()
	{
		float animateInTime = 0f;
		AnimatePosition.Do(this._outterBG, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._outterBG], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0f, null, null);
		AnimatePosition.Do(this._innerBG, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._innerBG], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0f, null, null);
		AnimatePosition.Do(this._noGoalsLabel, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._noGoalsLabel], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0f, null, null);
		animateInTime += 0.3f;
		AnimatePosition.Do(this._title, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._title], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0.2f, null, null);
		AnimatePosition.Do(this._subtitle, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._subtitle], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, 0.3f, null, null);
		animateInTime += 0.2f;
		yield return new WaitForSeconds(animateInTime);
		this._animateInComplete = true;
		yield break;
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x00066FD4 File Offset: 0x000651D4
	private IEnumerator AnimateGoalsIn()
	{
		while (!this._animateInComplete)
		{
			yield return null;
		}
		float delay = 0f;
		int i;
		for (i = 0; i < this._goalObjects.Count; i++)
		{
			AnimatePosition.Do(this._goalObjects[i], EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._goalObjects[i]], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, delay, null, null);
			delay += 0.1f;
		}
		AnimatePosition.Do(this._okBtn, EZAnimation.ANIM_MODE.FromTo, this._originalPositions[this._okBtn], new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.3f, delay + 0.1f, null, null);
		yield return new WaitForSeconds(delay);
		bool shouldResync = false;
		i = 0;
		foreach (DailyGoalItem goalItemComponent in this.GoalItems)
		{
			if (this._dailyGoalList.Count > i)
			{
				goalItemComponent.RunProgressBarAnimations();
				if (this._dailyGoalList[i].Objective.IsComplete && !this._dailyGoalList[i].Rewarded)
				{
					goalItemComponent.RunCompleteAnimations();
					shouldResync = true;
				}
			}
			i++;
		}
		if (shouldResync)
		{
			ObjectivesManager.Instance.ResyncObjectives(null);
		}
		yield break;
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x00066FF0 File Offset: 0x000651F0
	private void OnNextClicked()
	{
		if (this.OnClose != null)
		{
			this.OnClose();
		}
		ScreenManager.Instance.CloseScreen("DailyGoalUI");
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x00067018 File Offset: 0x00065218
	private void OnBackClicked()
	{
		if (this._okBtn.activeInHierarchy)
		{
			this.OnNextClicked();
		}
	}

	// Token: 0x040010F3 RID: 4339
	public List<DailyGoalItem> GoalItems = new List<DailyGoalItem>();

	// Token: 0x040010F4 RID: 4340
	public global::EB.Action OnClose;

	// Token: 0x040010F5 RID: 4341
	private List<ObjectivesManager.ObjectiveData> _dailyGoalList = new List<ObjectivesManager.ObjectiveData>();

	// Token: 0x040010F6 RID: 4342
	private GameObject _title;

	// Token: 0x040010F7 RID: 4343
	private GameObject _subtitle;

	// Token: 0x040010F8 RID: 4344
	private GameObject _noGoalsLabel;

	// Token: 0x040010F9 RID: 4345
	private GameObject _okBtn;

	// Token: 0x040010FA RID: 4346
	private GameObject _outterBG;

	// Token: 0x040010FB RID: 4347
	private GameObject _innerBG;

	// Token: 0x040010FC RID: 4348
	private List<GameObject> _goalObjects = new List<GameObject>();

	// Token: 0x040010FD RID: 4349
	private List<Vector3> _twoGoalPositions = new List<Vector3>
	{
		new Vector3(-175f, 17f, 0f),
		new Vector3(175f, 17f, 0f)
	};

	// Token: 0x040010FE RID: 4350
	private bool _animateInComplete;

	// Token: 0x040010FF RID: 4351
	private Dictionary<GameObject, Vector3> _originalPositions = new Dictionary<GameObject, Vector3>();
}
