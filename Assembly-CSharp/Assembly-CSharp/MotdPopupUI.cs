using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002C1 RID: 705
public class MotdPopupUI : PopupScript
{
	// Token: 0x06001471 RID: 5233 RVA: 0x000820EC File Offset: 0x000802EC
	private void Start()
	{
		base.OnStart();
		this._messages = new List<GameObject>();
		this._tabs = new List<MotdPopupTab>();
		this.InitButtons();
		this._messageContainer = Util.GetObjectExactMatch(base.gameObject, "Messages");
		this.InitMessages();
		this._tabContainer = Util.GetObjectExactMatch(base.gameObject, "Tabs");
		this.InitTabs();
		this._animatingOut = false;
		this._animatingIn = false;
		this._lastScrollTime = global::UnityEngine.Time.time;
	}

	// Token: 0x06001472 RID: 5234 RVA: 0x0008216C File Offset: 0x0008036C
	private void InitMessages()
	{
		List<MOTDTemplate> templates = Hub.Instance.MOTDManager.Templates;
		int num = 0;
		foreach (MOTDTemplate motdtemplate in templates)
		{
			GameObject gameObject = null;
			foreach (GameObject gameObject2 in this._motdItemPrefabs)
			{
				if (gameObject2.name.ToLower() == motdtemplate.Name.ToLower())
				{
					gameObject = gameObject2;
					break;
				}
			}
			if (gameObject != null)
			{
				GameObject gameObject3 = NGUITools.AddChild(this._messageContainer, gameObject);
				gameObject3.name = string.Format("motd_item_[{0}]", num++);
				gameObject3.transform.localPosition = Vector3.back * 5f + Vector3.right * 2000f;
				MotdPopupItem component = gameObject3.GetComponent<MotdPopupItem>();
				if (component != null)
				{
					component.Init(motdtemplate, this);
				}
				this._messages.Add(gameObject3);
			}
		}
		if (this._messages.Count > 0)
		{
			this._messages[0].transform.localPosition = Vector3.back * 5f;
			MotdPopupItem component2 = this._messages[0].GetComponent<MotdPopupItem>();
			if (component2 != null)
			{
				component2.OnDisplay();
			}
		}
		this._messageIndex = 0;
	}

	// Token: 0x06001473 RID: 5235 RVA: 0x00082324 File Offset: 0x00080524
	private void InitTabs()
	{
		if (this._messages.Count > 1)
		{
			int num = 0;
			float num2 = -1f * this._tabSpace * (float)(this._messages.Count - 1) / 2f;
			foreach (GameObject gameObject in this._messages)
			{
				GameObject gameObject2 = NGUITools.AddChild(this._tabContainer, this._tabPrefab);
				gameObject2.name = string.Format("motd_tab_[{0}]", num);
				gameObject2.transform.localPosition = new Vector3(num2 + (float)num * this._tabSpace, 0f, 0f);
				MotdPopupTab component = gameObject2.GetComponent<MotdPopupTab>();
				component.Disable();
				this._tabs.Add(component);
				num++;
			}
			this._tabs[0].Enable();
		}
	}

	// Token: 0x06001474 RID: 5236 RVA: 0x0008243C File Offset: 0x0008063C
	private void InitButtons()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnButtonPress;
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch);
			uilabel.text = "ID_UI_COMMON_OK";
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnButtonPress;
			UILabel uilabel2 = Util.FindComponent<UILabel>(objectExactMatch2);
			uilabel2.text = "ID_UI_CONFIRMATION_CANCEL";
		}
	}

	// Token: 0x06001475 RID: 5237 RVA: 0x000824E0 File Offset: 0x000806E0
	private string GetCurrentTitle()
	{
		List<MOTDTemplate> templates = Hub.Instance.MOTDManager.Templates;
		if (this._messageIndex < templates.Count)
		{
			return templates[this._messageIndex].Title;
		}
		return string.Empty;
	}

	// Token: 0x06001476 RID: 5238 RVA: 0x00082528 File Offset: 0x00080728
	protected override void OnClose()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["title"] = this.GetCurrentTitle();
		Telemetry.Event("custom/motd_dismiss", 1, hashtable);
		base.OnClose();
	}

	// Token: 0x06001477 RID: 5239 RVA: 0x00082560 File Offset: 0x00080760
	private void OnButtonPress(GameObject caller)
	{
		Hashtable hashtable = new Hashtable();
		hashtable["title"] = this.GetCurrentTitle();
		Telemetry.Event("custom/motd_action", 1, hashtable);
		base.ClosePopup();
	}

	// Token: 0x06001478 RID: 5240 RVA: 0x00082598 File Offset: 0x00080798
	private void OnDrag(Vector2 delta)
	{
		if (delta.x > this._deadzone)
		{
			if (this.CanAnimate())
			{
				this.AnimateRight();
			}
		}
		else if (delta.x < -this._deadzone && this.CanAnimate())
		{
			this.AnimateLeft();
		}
	}

	// Token: 0x06001479 RID: 5241 RVA: 0x000825F4 File Offset: 0x000807F4
	private bool CanAnimate()
	{
		bool flag = this._animatingIn || this._animatingOut;
		return this._messages.Count > 1 && !flag;
	}

	// Token: 0x0600147A RID: 5242 RVA: 0x00082630 File Offset: 0x00080830
	private void AnimateLeft()
	{
		int messageIndex = this._messageIndex;
		this._messageIndex = ((this._messageIndex != this._messages.Count - 1) ? (this._messageIndex + 1) : 0);
		Vector3 vector = new Vector3(-2000f, 0f, 0f);
		Vector3 zero = Vector3.zero;
		Vector3 vector2 = new Vector3(2000f, 0f, 0f);
		this.Animate(messageIndex, this._messageIndex, vector, zero, vector2);
	}

	// Token: 0x0600147B RID: 5243 RVA: 0x000826B4 File Offset: 0x000808B4
	private void AnimateRight()
	{
		int messageIndex = this._messageIndex;
		this._messageIndex = ((this._messageIndex != 0) ? (this._messageIndex - 1) : (this._messages.Count - 1));
		Vector3 vector = new Vector3(2000f, 0f, 0f);
		Vector3 zero = Vector3.zero;
		Vector3 vector2 = new Vector3(-2000f, 0f, 0f);
		this.Animate(messageIndex, this._messageIndex, vector, zero, vector2);
	}

	// Token: 0x0600147C RID: 5244 RVA: 0x00082738 File Offset: 0x00080938
	private void Animate(int currentIndex, int newIndex, Vector3 scrollOffLoc, Vector3 visibleLoc, Vector3 scrollOnLoc)
	{
		this._lastScrollTime = global::UnityEngine.Time.time;
		this._animatingOut = true;
		AnimatePosition.Do(this._messages[currentIndex], EZAnimation.ANIM_MODE.FromTo, visibleLoc, scrollOffLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation animation)
		{
			this._animatingOut = false;
			this._lastScrollTime = global::UnityEngine.Time.time;
		}));
		this._animatingIn = true;
		AnimatePosition.Do(this._messages[newIndex], EZAnimation.ANIM_MODE.FromTo, scrollOnLoc, visibleLoc, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation animation)
		{
			this._animatingIn = false;
			this._lastScrollTime = global::UnityEngine.Time.time;
			this._tabs[currentIndex].Disable();
			this._tabs[newIndex].Enable();
			MotdPopupItem component = this._messages[newIndex].GetComponent<MotdPopupItem>();
			if (component != null)
			{
				component.OnDisplay();
			}
		}));
	}

	// Token: 0x0600147D RID: 5245 RVA: 0x00082804 File Offset: 0x00080A04
	private void Update()
	{
		if (this.CanAnimate() && global::UnityEngine.Time.time - this._lastScrollTime > this._autoScrollInterval)
		{
			this.AnimateLeft();
		}
	}

	// Token: 0x0600147E RID: 5246 RVA: 0x0008283C File Offset: 0x00080A3C
	protected override void OnDestroy()
	{
		WebViewCallbacks.ExecuteOnURL = null;
	}

	// Token: 0x04001499 RID: 5273
	private GameObject _messageContainer;

	// Token: 0x0400149A RID: 5274
	private GameObject _tabContainer;

	// Token: 0x0400149B RID: 5275
	public GameObject[] _motdItemPrefabs;

	// Token: 0x0400149C RID: 5276
	public GameObject _tabPrefab;

	// Token: 0x0400149D RID: 5277
	public float _deadzone = 10f;

	// Token: 0x0400149E RID: 5278
	public float _tabSpace = 30f;

	// Token: 0x0400149F RID: 5279
	private List<GameObject> _messages;

	// Token: 0x040014A0 RID: 5280
	private List<MotdPopupTab> _tabs;

	// Token: 0x040014A1 RID: 5281
	private int _messageIndex;

	// Token: 0x040014A2 RID: 5282
	private bool _animatingOut;

	// Token: 0x040014A3 RID: 5283
	private bool _animatingIn;

	// Token: 0x040014A4 RID: 5284
	public float _autoScrollInterval = 5f;

	// Token: 0x040014A5 RID: 5285
	private float _lastScrollTime;
}
