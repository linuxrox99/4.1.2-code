using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000279 RID: 633
public class GoalProgressPanel : MonoBehaviour
{
	// Token: 0x170002BB RID: 699
	// (get) Token: 0x0600112D RID: 4397 RVA: 0x00067088 File Offset: 0x00065288
	public bool ReportingInProgress
	{
		get
		{
			return this._reportingInProgress;
		}
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x00067090 File Offset: 0x00065290
	private void Awake()
	{
		this._data = new List<GoalProgressPanel.ProgressData>();
		this._progressItems = new GameObject[3];
		this._background = Util.GetObjectExactMatch(base.gameObject, "BG");
		this._border = Util.GetObjectExactMatch(base.gameObject, "Border");
		for (int i = 0; i < 3; i++)
		{
			this._progressItems[i] = Util.GetObjectExactMatch(base.gameObject, "Item" + i);
			NGUITools.SetActive(this._progressItems[i], false);
		}
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x00067124 File Offset: 0x00065324
	private void OnOpenScreen()
	{
		base.gameObject.transform.localPosition = new Vector3(base.gameObject.transform.localPosition.x, this._offScreenYPos, base.gameObject.transform.localPosition.z);
		this._background.transform.localScale = new Vector3(this._background.transform.localScale.x, this._initBGHeight, this._background.transform.localScale.z);
		this._border.transform.localScale = new Vector3(this._border.transform.localScale.x, this._initBorderHeight, this._border.transform.localScale.z);
	}

	// Token: 0x06001130 RID: 4400 RVA: 0x00067214 File Offset: 0x00065414
	private void SetupGoals()
	{
		for (int i = 0; i < this._data.Count; i++)
		{
			Util.GetObjectExactMatch(this._progressItems[i], "ItemName").GetComponent<UILabel>().text = this._data[i].Name;
			Util.GetObjectExactMatch(this._progressItems[i], "ProgressLabel").GetComponent<UILabel>().text = "[3AB1EA]" + (this._data[i].Current - this._data[i].Increment).ToString() + "[-] /" + this._data[i].Required.ToString();
		}
	}

	// Token: 0x06001131 RID: 4401 RVA: 0x000672DC File Offset: 0x000654DC
	private IEnumerator WaitToReport()
	{
		GameObject itemPanel = ScreenManager.Instance.FindScreen("ItemDeliveredPanelUI", true);
		bool deliveringItem = itemPanel != null && itemPanel.GetComponent<ItemDeliveredPanelUI>().DeliveryInProgress;
		while (this._reportingInProgress || deliveringItem)
		{
			yield return 1;
		}
		this._reportingInProgress = true;
		base.StartCoroutine(this.AnimateIn());
		yield break;
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x000672F8 File Offset: 0x000654F8
	private IEnumerator AnimateIn()
	{
		TweenPosition tp = base.gameObject.GetComponent<TweenPosition>();
		tp.enabled = true;
		tp.Play(true);
		yield return new WaitForSeconds(tp.duration);
		TweenScale ts = this._background.GetComponent<TweenScale>();
		float backgroundHeight = this._initBGHeight + this._itemHeight * (float)this._data.Count;
		float borderHeight = this._initBorderHeight + this._itemHeight * (float)this._data.Count;
		float duration = ts.duration - ts.duration * (float)((3 - this._data.Count) / 3);
		ts.from = new Vector3(this._background.transform.localScale.x, this._initBGHeight, this._background.transform.localScale.z);
		ts.to = new Vector3(this._background.transform.localScale.x, backgroundHeight, this._background.transform.localScale.z);
		ts.duration = duration;
		ts.enabled = true;
		ts.Play(true);
		TweenScale ts2 = this._border.GetComponent<TweenScale>();
		ts2.from = new Vector3(this._border.transform.localScale.x, this._initBorderHeight, this._border.transform.localScale.z);
		ts2.to = new Vector3(this._border.transform.localScale.x, borderHeight, this._border.transform.localScale.z);
		ts2.duration = duration;
		ts2.enabled = true;
		ts2.Play(true);
		for (int i = 0; i < this._data.Count; i++)
		{
			while (this._background.transform.localScale.y < this._initBGHeight + (float)(i + 1) * this._itemHeight)
			{
				yield return null;
			}
			NGUITools.SetActive(this._progressItems[i], true);
		}
		yield return new WaitForSeconds(0.2f);
		for (int j = 0; j < this._data.Count; j++)
		{
			UILabel component = Util.GetObjectExactMatch(this._progressItems[j], "ProgressLabel").GetComponent<UILabel>();
			string text = "[3AB1EA]";
			int num = this._data[j].Current;
			component.text = text + num.ToString() + "[-] /" + this._data[j].Required.ToString();
		}
		yield return new WaitForSeconds(this.SecondsToShow);
		tp.Play(false);
		ts.Play(false);
		ts2.Play(false);
		for (int k = this._data.Count - 1; k >= 0; k--)
		{
			while (this._background.transform.localScale.y > this._initBGHeight + (float)(k + 1) * this._itemHeight)
			{
				yield return null;
			}
			NGUITools.SetActive(this._progressItems[k], false);
		}
		yield return new WaitForSeconds(tp.duration);
		tp.enabled = false;
		ts.enabled = false;
		ts2.enabled = false;
		this._data.Clear();
		this._reportingInProgress = false;
		yield break;
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x00067314 File Offset: 0x00065514
	private void SetGoalProgress(string id, string name, int currentVal, int increment, int required)
	{
		GoalProgressPanel.ProgressData progressData = this._data.Find((GoalProgressPanel.ProgressData x) => x.Id == id);
		if (progressData == null && this._data.Count > 3)
		{
			global::EB.Debug.LogError("Adding too many goals to goal progress panel", new object[0]);
			return;
		}
		if (progressData != null)
		{
			progressData.IncrementProgress(increment);
		}
		else
		{
			GoalProgressPanel.ProgressData progressData2 = new GoalProgressPanel.ProgressData(id, name, currentVal, increment, required);
			this._data.Add(progressData2);
		}
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x000673A0 File Offset: 0x000655A0
	private void GlowText(UILabel label)
	{
		float num = 1f;
		float num2 = 1.5f;
		float num3 = 1f;
		float num4 = 0f;
		float num5 = 0.3f;
		GameObject bonusFX = global::UnityEngine.Object.Instantiate(label.gameObject) as GameObject;
		bonusFX.name += "GlowClone";
		bonusFX.transform.parent = bonusFX.transform.parent;
		bonusFX.transform.localPosition = bonusFX.transform.localPosition;
		bonusFX.transform.localScale = bonusFX.transform.localScale;
		bonusFX.transform.localRotation = bonusFX.transform.localRotation;
		UITweener[] components = bonusFX.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		TweenScale tweenScale = bonusFX.AddComponent<TweenScale>();
		tweenScale.from = bonusFX.transform.localScale * num;
		tweenScale.to = bonusFX.transform.localScale * num2;
		tweenScale.duration = num5;
		tweenScale.enabled = true;
		tweenScale.onFinished = delegate(UITweener obj)
		{
			global::UnityEngine.Object.Destroy(bonusFX);
		};
		TweenAlpha tweenAlpha = bonusFX.AddComponent<TweenAlpha>();
		tweenAlpha.from = num3;
		tweenAlpha.to = num4;
		tweenAlpha.duration = num5;
		tweenAlpha.enabled = true;
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x0006756C File Offset: 0x0006576C
	public void ShowProgress()
	{
		List<ObjectivesManager.ObjectiveData> objectiveProgress = ObjectivesManager.Instance.GetObjectiveProgress();
		if (objectiveProgress.Count > 0)
		{
			foreach (ObjectivesManager.ObjectiveData objectiveData in objectiveProgress)
			{
				this.SetGoalProgress(objectiveData.Objective.Id, objectiveData.Name, objectiveData.Objective.Current, objectiveData.LastProgressShown, objectiveData.Objective.Target);
			}
			this.SetupGoals();
			base.StartCoroutine(this.WaitToReport());
		}
	}

	// Token: 0x06001136 RID: 4406 RVA: 0x00067624 File Offset: 0x00065824
	public void ToggleProgressUI(bool enable)
	{
		NGUITools.SetActive(base.gameObject, enable);
	}

	// Token: 0x04001100 RID: 4352
	public float SecondsToShow = 2f;

	// Token: 0x04001101 RID: 4353
	private GameObject _background;

	// Token: 0x04001102 RID: 4354
	private GameObject _border;

	// Token: 0x04001103 RID: 4355
	private GameObject[] _progressItems;

	// Token: 0x04001104 RID: 4356
	private List<GoalProgressPanel.ProgressData> _data;

	// Token: 0x04001105 RID: 4357
	private float _itemHeight = 50f;

	// Token: 0x04001106 RID: 4358
	private float _initBGHeight = 60f;

	// Token: 0x04001107 RID: 4359
	private float _initBorderHeight = 80f;

	// Token: 0x04001108 RID: 4360
	private float _onScreenYPos = 220f;

	// Token: 0x04001109 RID: 4361
	private float _offScreenYPos = 280f;

	// Token: 0x0400110A RID: 4362
	private bool _reportingInProgress;

	// Token: 0x0200027A RID: 634
	public class ProgressData
	{
		// Token: 0x06001137 RID: 4407 RVA: 0x00067634 File Offset: 0x00065834
		public ProgressData(string id, string name, int currentVal, int increment, int required)
		{
			this.Id = id;
			this.Name = name;
			this.Current = currentVal;
			this.Increment = increment;
			this.Required = required;
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0006766C File Offset: 0x0006586C
		public void IncrementProgress(int amount)
		{
			amount = Mathf.Clamp(amount, 0, this.Required - this.Increment);
			this.Increment += amount;
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x000676A0 File Offset: 0x000658A0
		// (set) Token: 0x0600113A RID: 4410 RVA: 0x000676A8 File Offset: 0x000658A8
		public string Id { get; private set; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x000676B4 File Offset: 0x000658B4
		// (set) Token: 0x0600113C RID: 4412 RVA: 0x000676BC File Offset: 0x000658BC
		public string Name { get; private set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x000676C8 File Offset: 0x000658C8
		// (set) Token: 0x0600113E RID: 4414 RVA: 0x000676D0 File Offset: 0x000658D0
		public int Current { get; private set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x000676DC File Offset: 0x000658DC
		// (set) Token: 0x06001140 RID: 4416 RVA: 0x000676E4 File Offset: 0x000658E4
		public int Increment { get; private set; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x000676F0 File Offset: 0x000658F0
		// (set) Token: 0x06001142 RID: 4418 RVA: 0x000676F8 File Offset: 0x000658F8
		public int Required { get; private set; }
	}
}
