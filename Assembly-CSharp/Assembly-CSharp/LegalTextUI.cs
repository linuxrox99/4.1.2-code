using System;
using EB;
using UnityEngine;

// Token: 0x020002AD RID: 685
public class LegalTextUI : MonoBehaviour
{
	// Token: 0x06001364 RID: 4964 RVA: 0x0007782C File Offset: 0x00075A2C
	private void Awake()
	{
		this._scrollBar = Util.GetObjectExactMatch(base.gameObject, "ScrollBar");
		this._panel = Util.GetObjectExactMatch(base.gameObject, "Panel");
		this._draggablePanel = this._panel.GetComponent<UIDraggablePanel>();
		if (this._draggablePanel != null)
		{
			this._draggablePanel.scrollWheelFactor = this._dragPanelScrollWheelFactor;
		}
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x00077898 File Offset: 0x00075A98
	private void Start()
	{
		Vector3 vector = this.labelReciever.transform.localPosition - new Vector3(0f, 50f, 0f);
		foreach (object obj in Enum.GetValues(typeof(LegalTextUI.LEGAL_TYPE)))
		{
			LegalTextUI.LEGAL_TYPE legal_TYPE = (LegalTextUI.LEGAL_TYPE)((int)obj);
			GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(this.labelReciever);
			gameObject.transform.parent = this.labelReciever.transform.parent;
			gameObject.transform.localScale = this.labelReciever.transform.localScale;
			UILabel uilabel = Util.FindComponent<UILabel>(gameObject);
			uilabel.text = ((!global::EB.Version.IsCountryUS()) ? ("ID_UI_LEGAL_" + legal_TYPE) : ("ID_UI_LEGAL_US_" + legal_TYPE));
			switch (legal_TYPE)
			{
			case LegalTextUI.LEGAL_TYPE.BMW:
				gameObject.transform.localPosition = vector;
				this.BMW.transform.localPosition = vector - new Vector3(0f, uilabel.relativeSize.y + this.BMW.transform.localScale.y * 0.5f + 30f - 20f, 0f);
				vector = this.BMW.transform.localPosition - new Vector3(0f, this.BMW.transform.localScale.y + 35f - 30f, 0f);
				break;
			case LegalTextUI.LEGAL_TYPE.FORD:
				gameObject.transform.localPosition = vector;
				this.ford.transform.localPosition = vector - new Vector3(0f, uilabel.relativeSize.y + this.ford.transform.localScale.y * 0.5f + 30f, 0f);
				vector = this.ford.transform.localPosition - new Vector3(0f, this.ford.transform.localScale.y + 35f, 0f);
				break;
			case LegalTextUI.LEGAL_TYPE.DODGE:
			{
				float num = this.innerBG.transform.localScale.x / 4f;
				gameObject.transform.localPosition = vector;
				this.Dodge.transform.localPosition = vector - new Vector3(-num, uilabel.relativeSize.y + this.Dodge.transform.localScale.y * 0.5f + 30f, 0f);
				this.Srt_Dodge.transform.localPosition = vector - new Vector3(num, uilabel.relativeSize.y + this.Dodge.transform.localScale.y * 0.5f + 30f, 0f);
				vector = this.Dodge.transform.localPosition - new Vector3(num, this.Dodge.transform.localScale.y + 35f, 0f);
				break;
			}
			case LegalTextUI.LEGAL_TYPE.HONDA:
				gameObject.transform.localPosition = vector;
				this.Honda.transform.localPosition = vector - new Vector3(0f, uilabel.relativeSize.y + this.Honda.transform.localScale.y * 0.5f + 30f + 50f, 0f);
				vector = this.Honda.transform.localPosition - new Vector3(0f, this.Honda.transform.localScale.y + 35f, 0f);
				break;
			case LegalTextUI.LEGAL_TYPE.NISSAN:
				gameObject.transform.localPosition = vector;
				this.Nissan.transform.localPosition = vector - new Vector3(0f, this.Nissan.transform.localScale.y + this.Nissan.transform.localScale.y * 0.5f + 30f - 100f, 0f);
				vector = this.Nissan.transform.localPosition - new Vector3(0f, this.Nissan.transform.localScale.y + 35f - 30f, 0f);
				break;
			case LegalTextUI.LEGAL_TYPE.SUBARU:
				gameObject.transform.localPosition = vector;
				this.Subaru.transform.localPosition = vector - new Vector3(0f, this.Subaru.transform.localScale.y + this.Subaru.transform.localScale.y * 0.5f + 30f - 100f, 0f);
				vector = this.Subaru.transform.localPosition - new Vector3(0f, this.Subaru.transform.localScale.y + 35f - 30f, 0f);
				break;
			default:
				gameObject.transform.localPosition = vector;
				vector -= new Vector3(0f, uilabel.relativeSize.y + 35f + 30f + 20f, 0f);
				break;
			}
			this.SetBounds(gameObject);
		}
		this.ShowOptionsUI(false);
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x00077F0C File Offset: 0x0007610C
	private void ShowOptionsUI(bool active)
	{
		if (this.Options == null)
		{
			this.Options = Util.GetObjectExactMatch(base.transform.parent.gameObject, "OptionsUI");
			this.children = this.Options.GetComponentsInChildren<Transform>();
		}
		foreach (Transform transform in this.children)
		{
			if (!transform.name.Contains("Clone") && transform.name != "OptionsUI" && !transform.name.Contains("BG"))
			{
				transform.gameObject.SetActive(active);
			}
		}
	}

	// Token: 0x06001367 RID: 4967 RVA: 0x00077FC8 File Offset: 0x000761C8
	private void Update()
	{
		if (this.TouchEnded())
		{
			this._scrollDelta = 0f;
		}
		this.DoScroll(this._scrollDelta);
		this.UpdateScrollBarPos();
	}

	// Token: 0x06001368 RID: 4968 RVA: 0x00078000 File Offset: 0x00076200
	private bool TouchEnded()
	{
		return Input.touchCount == 1 && (Input.GetTouch(0).phase == TouchPhase.Ended || Input.GetTouch(0).phase == TouchPhase.Canceled);
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x00078044 File Offset: 0x00076244
	private void DoScroll(float delta)
	{
		if (this._draggablePanel != null)
		{
			this._draggablePanel.Scroll(delta);
		}
	}

	// Token: 0x0600136A RID: 4970 RVA: 0x00078064 File Offset: 0x00076264
	private void OnScrollUpPressed()
	{
		this._scrollDelta = 0.1f;
	}

	// Token: 0x0600136B RID: 4971 RVA: 0x00078074 File Offset: 0x00076274
	private void OnScrollDownPressed()
	{
		this._scrollDelta = -0.1f;
	}

	// Token: 0x0600136C RID: 4972 RVA: 0x00078084 File Offset: 0x00076284
	private void UpdateScrollBarPos()
	{
		if (this._scrollBar != null)
		{
			float num = this.innerBG.transform.localScale.y - this._scrollBar.transform.localScale.y;
			float num2 = this._panel.transform.localPosition.y * 0.5f;
			num2 = Mathf.Clamp(num2, 0f, num);
			this._scrollBar.transform.localPosition = new Vector3(this._scrollBar.transform.localPosition.x, -num2, this._scrollBar.transform.localPosition.z);
			if (num2 == 0f)
			{
				this._scrollUpBtn.isEnabled = false;
				this._scrollDownBtn.isEnabled = true;
			}
			else if (num2 == num)
			{
				this._scrollUpBtn.isEnabled = true;
				this._scrollDownBtn.isEnabled = false;
			}
			else
			{
				this._scrollDownBtn.isEnabled = true;
				this._scrollUpBtn.isEnabled = true;
			}
		}
	}

	// Token: 0x0600136D RID: 4973 RVA: 0x000781B4 File Offset: 0x000763B4
	private void SetBounds(GameObject obj)
	{
		BoxCollider component = obj.GetComponent<BoxCollider>();
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(obj.transform);
		component.center = new Vector3(bounds.center.x, bounds.center.y, 0f);
		component.size = new Vector3(bounds.size.x, bounds.size.y, 0f);
	}

	// Token: 0x0600136E RID: 4974 RVA: 0x00078234 File Offset: 0x00076434
	private void OnBackClicked()
	{
		this.ShowOptionsUI(true);
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x0400136C RID: 4972
	private const float LEGAL_ITEM_SPACING = 35f;

	// Token: 0x0400136D RID: 4973
	private const float TEXT_ICON_SPACING = 30f;

	// Token: 0x0400136E RID: 4974
	public GameObject labelReciever;

	// Token: 0x0400136F RID: 4975
	public UITexture ford;

	// Token: 0x04001370 RID: 4976
	public UITexture BMW;

	// Token: 0x04001371 RID: 4977
	public UITexture Honda;

	// Token: 0x04001372 RID: 4978
	public UITexture Dodge;

	// Token: 0x04001373 RID: 4979
	public UITexture Srt_Dodge;

	// Token: 0x04001374 RID: 4980
	public UITexture Nissan;

	// Token: 0x04001375 RID: 4981
	public UITexture Subaru;

	// Token: 0x04001376 RID: 4982
	public GameObject innerBG;

	// Token: 0x04001377 RID: 4983
	public float _dragPanelScrollWheelFactor = 1f;

	// Token: 0x04001378 RID: 4984
	public UIButton _scrollUpBtn;

	// Token: 0x04001379 RID: 4985
	public UIButton _scrollDownBtn;

	// Token: 0x0400137A RID: 4986
	private GameObject Options;

	// Token: 0x0400137B RID: 4987
	private Transform[] children;

	// Token: 0x0400137C RID: 4988
	private GameObject _scrollBar;

	// Token: 0x0400137D RID: 4989
	private GameObject _panel;

	// Token: 0x0400137E RID: 4990
	private float _scrollDelta;

	// Token: 0x0400137F RID: 4991
	public float _scrollWheelDamp = 0.001f;

	// Token: 0x04001380 RID: 4992
	private UIDraggablePanel _draggablePanel;

	// Token: 0x020002AE RID: 686
	private enum LEGAL_TYPE
	{
		// Token: 0x04001382 RID: 4994
		BMW,
		// Token: 0x04001383 RID: 4995
		FORD,
		// Token: 0x04001384 RID: 4996
		DODGE,
		// Token: 0x04001385 RID: 4997
		HONDA,
		// Token: 0x04001386 RID: 4998
		NISSAN,
		// Token: 0x04001387 RID: 4999
		SUBARU,
		// Token: 0x04001388 RID: 5000
		FF6,
		// Token: 0x04001389 RID: 5001
		REV
	}
}
