using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x0200032B RID: 811
public class ButtonScript : MonoBehaviour
{
	// Token: 0x14000002 RID: 2
	// (add) Token: 0x0600192A RID: 6442 RVA: 0x000AD644 File Offset: 0x000AB844
	// (remove) Token: 0x0600192B RID: 6443 RVA: 0x000AD668 File Offset: 0x000AB868
	public event ButtonScript.buttonEventHandler onButtonClick
	{
		add
		{
			if (this._onButtonClick.IndexOf(value) < 0)
			{
				this._onButtonClick.Add(value);
			}
		}
		remove
		{
			this._onButtonClick.Remove(value);
		}
	}

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x0600192C RID: 6444 RVA: 0x000AD678 File Offset: 0x000AB878
	// (remove) Token: 0x0600192D RID: 6445 RVA: 0x000AD69C File Offset: 0x000AB89C
	public event ButtonScript.buttonPressHandler onButtonPress
	{
		add
		{
			if (this._onButtonPress.IndexOf(value) < 0)
			{
				this._onButtonPress.Add(value);
			}
		}
		remove
		{
			this._onButtonPress.Remove(value);
		}
	}

	// Token: 0x0600192E RID: 6446 RVA: 0x000AD6AC File Offset: 0x000AB8AC
	private void Awake()
	{
		this._isEnabled = true;
		this.background = Util.GetObjectExactMatch(base.gameObject, "Background");
		if (this.background != null && this.background.GetComponent<UISlicedSprite>())
		{
			this.enabledColor = this.background.GetComponent<UISlicedSprite>().color;
		}
		this.outline = Util.GetObjectExactMatch(base.gameObject, "Outline");
		if (this.outline != null)
		{
			this.originalOutlinePosition = this.outline.transform.localPosition;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Label");
		if (objectExactMatch != null)
		{
			this.label = objectExactMatch.GetComponent<UILabel>();
			this.originalLabelPosition = this.label.transform.localPosition;
			this.originalLabelScale = this.label.transform.localScale;
			this.SetText(this.label.text);
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Glow");
		if (objectExactMatch2 != null)
		{
			this.glow = objectExactMatch2.GetComponent<UISlicedSprite>();
		}
		if (this.glow != null)
		{
			this.glow.alpha = 0f;
		}
		this.icon = Util.GetObjectExactMatch(base.gameObject, "Icon");
		if (!string.IsNullOrEmpty(this.FXPrefab))
		{
			this.glare = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("NewUI/" + this.FXPrefab, typeof(GameObject)));
			this.glare.transform.parent = base.gameObject.transform;
			this.glare.transform.localPosition = new Vector3(0f, 0f, this.background.transform.localPosition.z - 2f);
			this.glare.transform.localRotation = Quaternion.identity;
			this.glare.transform.localScale = new Vector3(1f, 1f, 1f);
		}
	}

	// Token: 0x0600192F RID: 6447 RVA: 0x000AD8E8 File Offset: 0x000ABAE8
	public void SetEnabled(bool isEnabled)
	{
		this._isEnabled = isEnabled;
		Color color = ((!isEnabled) ? this.disabledColor : this.enabledColor);
		if (this.background != null)
		{
			this.background.GetComponent<UISlicedSprite>().color = color;
			this.background.GetComponent<UISprite>().alpha = 1f;
		}
		if (this.glow != null)
		{
			this.glow.color = color;
			this.glow.alpha = 0f;
		}
		if (this.label != null)
		{
			this.label.color = ((!isEnabled) ? this.disabledLabelColor : this.enabledLabelColor);
		}
	}

	// Token: 0x06001930 RID: 6448 RVA: 0x000AD9AC File Offset: 0x000ABBAC
	public void SetText(string s)
	{
		if (this.label != null)
		{
			UIUtils.AssignTextAndResize(this.label, s, this.originalLabelScale);
		}
	}

	// Token: 0x06001931 RID: 6449 RVA: 0x000AD9D4 File Offset: 0x000ABBD4
	private void OnDestroy()
	{
		global::UnityEngine.Object.Destroy(this.glare);
	}

	// Token: 0x06001932 RID: 6450 RVA: 0x000AD9E4 File Offset: 0x000ABBE4
	private void Start()
	{
		if (this.background != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.background);
			uieventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener.onPress, new UIEventListener.BoolDelegate(this.ButtonPress));
			UIEventListener uieventListener2 = UIEventListener.Get(this.background);
			uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.ButtonClick));
		}
		else if (this.icon != null)
		{
			UIEventListener uieventListener3 = UIEventListener.Get(this.icon);
			uieventListener3.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener3.onPress, new UIEventListener.BoolDelegate(this.ButtonPress));
			UIEventListener uieventListener4 = UIEventListener.Get(this.icon);
			uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.ButtonClick));
		}
		else
		{
			global::EB.Debug.LogError("Unable to add UIEventListener to ButtonScript " + base.name, new object[] { this });
		}
	}

	// Token: 0x06001933 RID: 6451 RVA: 0x000ADAEC File Offset: 0x000ABCEC
	private void ButtonPress(GameObject go, bool isPressed)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (isPressed)
		{
			num = this.xFlipOnClick;
			num2 = this.yFlipOnClick;
			num3 = -1f;
			num4 = 1f;
			this.glowActive = true;
			if (this.background != null && this._isEnabled && this.enableColorSwapOnClick)
			{
				UISlicedSprite component = this.background.GetComponent<UISlicedSprite>();
				if (component)
				{
					this.cachedUnClickColor = component.color;
					this.background.GetComponent<UISlicedSprite>().color = this.clickColor;
				}
			}
		}
		else
		{
			this.glowActive = false;
			if (this.background != null && this._isEnabled && this.enableColorSwapOnClick)
			{
				UISlicedSprite component2 = this.background.GetComponent<UISlicedSprite>();
				if (component2)
				{
					component2.color = this.cachedUnClickColor;
				}
			}
		}
		Quaternion quaternion = Quaternion.Euler(new Vector3(num, num2, 0f));
		if (this.background != null)
		{
			this.background.transform.localRotation = quaternion;
		}
		if (this.label != null)
		{
			this.label.gameObject.transform.localPosition = this.originalLabelPosition + new Vector3(num3, num4, 0f);
		}
		if (this.outline != null)
		{
			this.outline.gameObject.transform.localPosition = this.originalOutlinePosition + new Vector3(num3, num4, 0f);
		}
		if (this.icon != null)
		{
			this.icon.gameObject.transform.localPosition = this.originalIconPosition + new Vector3(num3, num4, 0f);
		}
		ArrayList arrayList = new ArrayList();
		foreach (object obj in this._onButtonPress)
		{
			arrayList.Add(obj);
		}
		foreach (object obj2 in arrayList)
		{
			ButtonScript.buttonPressHandler buttonPressHandler = (ButtonScript.buttonPressHandler)obj2;
			buttonPressHandler(base.gameObject, isPressed);
		}
	}

	// Token: 0x06001934 RID: 6452 RVA: 0x000ADDBC File Offset: 0x000ABFBC
	private void ButtonClick(GameObject go)
	{
		AudioEmitter component = base.GetComponent<AudioEmitter>();
		if (component != null)
		{
			component.Play();
		}
		ArrayList arrayList = new ArrayList();
		foreach (object obj in this._onButtonClick)
		{
			arrayList.Add(obj);
		}
		foreach (object obj2 in arrayList)
		{
			ButtonScript.buttonEventHandler buttonEventHandler = (ButtonScript.buttonEventHandler)obj2;
			buttonEventHandler(base.gameObject);
		}
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x000ADEB4 File Offset: 0x000AC0B4
	private void Update()
	{
		if (this.glowActive)
		{
			this.glowAlpha += global::UnityEngine.Time.deltaTime * this.glowSpeed;
		}
		else
		{
			this.glowAlpha -= global::UnityEngine.Time.deltaTime * this.glowSpeed;
		}
		this.glowAlpha = Mathf.Clamp(this.glowAlpha, 0f, 1f);
		if (this.glow != null)
		{
			this.glow.alpha = this.glowAlpha;
		}
	}

	// Token: 0x040019C6 RID: 6598
	private GameObject background;

	// Token: 0x040019C7 RID: 6599
	private GameObject outline;

	// Token: 0x040019C8 RID: 6600
	private UILabel label;

	// Token: 0x040019C9 RID: 6601
	private UISlicedSprite glow;

	// Token: 0x040019CA RID: 6602
	private GameObject icon;

	// Token: 0x040019CB RID: 6603
	public string FXPrefab;

	// Token: 0x040019CC RID: 6604
	private Color enabledColor = new Color(0f, 0.996078432f, 0.854901969f);

	// Token: 0x040019CD RID: 6605
	private Color disabledColor = new Color(0.784313738f, 0.784313738f, 0.784313738f);

	// Token: 0x040019CE RID: 6606
	private Color enabledLabelColor = new Color(1f, 1f, 1f);

	// Token: 0x040019CF RID: 6607
	private Color disabledLabelColor = new Color(0.784313738f, 0.784313738f, 0.784313738f);

	// Token: 0x040019D0 RID: 6608
	private ArrayList _onButtonClick = new ArrayList();

	// Token: 0x040019D1 RID: 6609
	private ArrayList _onButtonPress = new ArrayList();

	// Token: 0x040019D2 RID: 6610
	private Vector3 originalLabelPosition;

	// Token: 0x040019D3 RID: 6611
	private Vector3 originalLabelScale;

	// Token: 0x040019D4 RID: 6612
	private Vector3 originalOutlinePosition;

	// Token: 0x040019D5 RID: 6613
	private Vector3 originalIconPosition;

	// Token: 0x040019D6 RID: 6614
	private GameObject glare;

	// Token: 0x040019D7 RID: 6615
	private float glowAlpha;

	// Token: 0x040019D8 RID: 6616
	private float glowSpeed = 4f;

	// Token: 0x040019D9 RID: 6617
	private bool glowActive;

	// Token: 0x040019DA RID: 6618
	private bool assigned;

	// Token: 0x040019DB RID: 6619
	public float xFlipOnClick = 180f;

	// Token: 0x040019DC RID: 6620
	public float yFlipOnClick = 180f;

	// Token: 0x040019DD RID: 6621
	public Color clickColor = new Color(1f, 1f, 1f);

	// Token: 0x040019DE RID: 6622
	private Color cachedUnClickColor;

	// Token: 0x040019DF RID: 6623
	public bool enableColorSwapOnClick;

	// Token: 0x040019E0 RID: 6624
	private bool _isEnabled;

	// Token: 0x02000365 RID: 869
	// (Invoke) Token: 0x06001AB8 RID: 6840
	public delegate void buttonEventHandler(GameObject go);

	// Token: 0x02000366 RID: 870
	// (Invoke) Token: 0x06001ABC RID: 6844
	public delegate void buttonPressHandler(GameObject go, bool isPressed);
}
