using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002A7 RID: 679
public class ItemDeliveredPanelUI : MonoBehaviour
{
	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x06001312 RID: 4882 RVA: 0x00074964 File Offset: 0x00072B64
	public bool DeliveryInProgress
	{
		get
		{
			return this._deliveryInProgress;
		}
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x0007496C File Offset: 0x00072B6C
	private void Awake()
	{
		this._itemPanel.GridItemPrefab = this._itemPrefab;
		this._contentsPanel = this._itemPanel.contents.GetComponent<UIPanel>();
		this._background = Util.GetObjectExactMatch(base.gameObject, "BG");
		this._border = Util.GetObjectExactMatch(base.gameObject, "Border");
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x000749CC File Offset: 0x00072BCC
	private void OnOpenScreen()
	{
		base.gameObject.transform.localPosition = new Vector3(base.gameObject.transform.localPosition.x, this._offScreenYPos, base.gameObject.transform.localPosition.z);
		this._background.transform.localScale = new Vector3(this._background.transform.localScale.x, this._initBGHeight, this._background.transform.localScale.z);
		this._border.transform.localScale = new Vector3(this._border.transform.localScale.x, this._initBorderHeight, this._border.transform.localScale.z);
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x00074ABC File Offset: 0x00072CBC
	private void PopulatePanel()
	{
		global::EB.Debug.Log("Populating panel, delivering " + this._itemsToDeliver.Count + " item(s)", new object[0]);
		foreach (KeyValuePair<CarDB.ENGINE_UPGRADE_CATEGORY, int> keyValuePair in this._itemsToDeliver)
		{
			this._itemPanel.AddItemToPanel(keyValuePair.Key, keyValuePair.Value, 0f);
			UIGrid uigrid = Util.FindComponent<UIGrid>(this._itemPanel.contents.gameObject);
			uigrid.Reposition();
		}
	}

	// Token: 0x06001316 RID: 4886 RVA: 0x00074B80 File Offset: 0x00072D80
	public void OnDeliverItems(Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> items)
	{
		base.StartCoroutine(this.PrepareDelivery(items));
	}

	// Token: 0x06001317 RID: 4887 RVA: 0x00074B90 File Offset: 0x00072D90
	private IEnumerator PrepareDelivery(Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> items)
	{
		if (items.Count == 0)
		{
			yield break;
		}
		GameObject goalPanel = ScreenManager.Instance.FindScreen("GoalProgressPanel", true);
		bool reportingGoal = goalPanel != null && goalPanel.GetComponent<GoalProgressPanel>().ReportingInProgress;
		while (this._deliveryInProgress || reportingGoal)
		{
			yield return 1;
		}
		if (ScreenManager.Instance.GetScreen("GarageUI") == null)
		{
			base.StopAllCoroutines();
			global::UnityEngine.Object.Destroy(base.gameObject);
			yield break;
		}
		foreach (KeyValuePair<CarDB.ENGINE_UPGRADE_CATEGORY, int> item in items)
		{
			if (!this._itemsToDeliver.ContainsKey(item.Key))
			{
				global::EB.Debug.Log("Preparing Item delivery, adding: " + item.Key.ToString(), new object[0]);
				this._itemsToDeliver.Add(item.Key, item.Value);
			}
		}
		this._deliveryInProgress = true;
		this.PopulatePanel();
		base.StartCoroutine(this.AnimateIn(items));
		yield break;
	}

	// Token: 0x06001318 RID: 4888 RVA: 0x00074BBC File Offset: 0x00072DBC
	private IEnumerator AnimateIn(Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> items)
	{
		this._contentsPanel.alpha = 0f;
		TweenPosition tp = base.gameObject.GetComponent<TweenPosition>();
		TweenScale ts = this._background.GetComponent<TweenScale>();
		TweenScale ts2 = this._border.GetComponent<TweenScale>();
		if (tp == null)
		{
			yield break;
		}
		tp.enabled = true;
		tp.Play(true);
		yield return new WaitForSeconds(tp.duration);
		int maxDisplay = ((items.Count >= 3) ? 3 : items.Count);
		float backgroundHeight = this._initBGHeight + this._itemHeight * (float)maxDisplay;
		float borderHeight = this._initBorderHeight + this._itemHeight * (float)maxDisplay;
		float duration = ts.duration;
		if (ts == null || ts2 == null)
		{
			yield break;
		}
		ts.from = new Vector3(this._background.transform.localScale.x, this._initBGHeight, this._background.transform.localScale.z);
		ts.to = new Vector3(this._background.transform.localScale.x, backgroundHeight, this._background.transform.localScale.z);
		ts.duration = duration;
		ts.enabled = true;
		ts.Play(true);
		ts2.from = new Vector3(this._border.transform.localScale.x, this._initBorderHeight, this._border.transform.localScale.z);
		ts2.to = new Vector3(this._border.transform.localScale.x, borderHeight, this._border.transform.localScale.z);
		ts2.duration = duration;
		ts2.enabled = true;
		ts2.Play(true);
		yield return new WaitForSeconds(0.2f);
		this._contentsPanel.alpha = 1f;
		this._contentsPanel.Refresh();
		yield return new WaitForSeconds(this._displayTime);
		if (items.Count > 3)
		{
			yield return base.StartCoroutine(this.DoScroll());
		}
		tp.Play(false);
		ts.Play(false);
		ts2.Play(false);
		this._contentsPanel.alpha = 0f;
		yield return new WaitForSeconds(tp.duration);
		tp.enabled = false;
		ts.enabled = false;
		ts2.enabled = false;
		this.ClearItems(items);
		this._deliveryInProgress = false;
		yield break;
	}

	// Token: 0x06001319 RID: 4889 RVA: 0x00074BE8 File Offset: 0x00072DE8
	private IEnumerator DoScroll()
	{
		float scrollDelta = this._itemPanel.PanelItems[2].transform.position.y;
		while (this._itemPanel.PanelItems[this._itemPanel.PanelItems.Count - 1].transform.position.y < scrollDelta)
		{
			this._itemPanel.contents.GetComponent<UIDraggablePanel>().Scroll(-0.2f);
			yield return 0;
		}
		if (ScreenManager.Instance.GetScreen("GarageUI") == null)
		{
			base.StopAllCoroutines();
			global::UnityEngine.Object.Destroy(base.gameObject);
			yield break;
		}
		yield return new WaitForSeconds(0.75f);
		yield break;
	}

	// Token: 0x0600131A RID: 4890 RVA: 0x00074C04 File Offset: 0x00072E04
	private void ResetContentsPanel()
	{
		if (this._contentsPanel == null)
		{
			return;
		}
		this._contentsPanel.clipRange = new Vector4(0f, -56f, 512f, 148f);
		this._contentsPanel.transform.localPosition = Vector3.zero;
	}

	// Token: 0x0600131B RID: 4891 RVA: 0x00074C5C File Offset: 0x00072E5C
	private void ClearItems(Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> items)
	{
		if (this._itemPanel == null || this._itemPanel.PanelItems == null)
		{
			return;
		}
		foreach (GameObject gameObject in this._itemPanel.PanelItems)
		{
			NGUITools.Destroy(gameObject);
		}
		this.ResetContentsPanel();
		this._itemPanel.PanelItems.Clear();
		foreach (KeyValuePair<CarDB.ENGINE_UPGRADE_CATEGORY, int> keyValuePair in items)
		{
			if (this._itemsToDeliver.ContainsKey(keyValuePair.Key))
			{
				this._itemsToDeliver.Remove(keyValuePair.Key);
			}
		}
	}

	// Token: 0x0600131C RID: 4892 RVA: 0x00074D74 File Offset: 0x00072F74
	public void ToggleItemDeliveredUI(bool enable)
	{
		NGUITools.SetActive(base.gameObject, enable);
	}

	// Token: 0x0600131D RID: 4893 RVA: 0x00074D84 File Offset: 0x00072F84
	private void OnDestroy()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x04001300 RID: 4864
	private GameObject _background;

	// Token: 0x04001301 RID: 4865
	private GameObject _border;

	// Token: 0x04001302 RID: 4866
	public GameObject _itemPrefab;

	// Token: 0x04001303 RID: 4867
	public Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int> _itemsToDeliver = new Dictionary<CarDB.ENGINE_UPGRADE_CATEGORY, int>();

	// Token: 0x04001304 RID: 4868
	public ScrollListPanel _itemPanel;

	// Token: 0x04001305 RID: 4869
	private UIPanel _contentsPanel;

	// Token: 0x04001306 RID: 4870
	public float _displayTime = 1.5f;

	// Token: 0x04001307 RID: 4871
	public float _scrollAnimationDelay = 1f;

	// Token: 0x04001308 RID: 4872
	public float _scrollAnimationSpeed = 2f;

	// Token: 0x04001309 RID: 4873
	private float _itemHeight = 48f;

	// Token: 0x0400130A RID: 4874
	private float _initBGHeight = 60f;

	// Token: 0x0400130B RID: 4875
	private float _initBorderHeight = 80f;

	// Token: 0x0400130C RID: 4876
	private float _onScreenYPos = 220f;

	// Token: 0x0400130D RID: 4877
	private float _offScreenYPos = 280f;

	// Token: 0x0400130E RID: 4878
	private bool _deliveryInProgress;
}
