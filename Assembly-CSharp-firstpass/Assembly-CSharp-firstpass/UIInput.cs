using System;
using UnityEngine;

// Token: 0x020002A2 RID: 674
[AddComponentMenu("NGUI/UI/Input (Basic)")]
public class UIInput : MonoBehaviour
{
	// Token: 0x1700034C RID: 844
	// (get) Token: 0x060013FE RID: 5118 RVA: 0x0005BE50 File Offset: 0x0005A050
	// (set) Token: 0x060013FF RID: 5119 RVA: 0x0005BE6C File Offset: 0x0005A06C
	public string text
	{
		get
		{
			if (this.mDoInit)
			{
				this.Init();
			}
			return this.mText;
		}
		set
		{
			if (this.mDoInit)
			{
				this.Init();
			}
			this.mText = value;
			if (this.label != null)
			{
				if (string.IsNullOrEmpty(value))
				{
					value = this.mDefaultText;
				}
				this.label.supportEncoding = false;
				this.label.text = ((!this.selected) ? value : (value + this.caratChar));
				this.label.showLastPasswordChar = this.selected;
				this.label.color = ((!this.selected && !(value != this.mDefaultText)) ? this.mDefaultColor : this.activeColor);
			}
		}
	}

	// Token: 0x1700034D RID: 845
	// (get) Token: 0x06001400 RID: 5120 RVA: 0x0005BF34 File Offset: 0x0005A134
	// (set) Token: 0x06001401 RID: 5121 RVA: 0x0005BF48 File Offset: 0x0005A148
	public bool selected
	{
		get
		{
			return UICamera.selectedObject == base.gameObject;
		}
		set
		{
			if (!value && UICamera.selectedObject == base.gameObject)
			{
				UICamera.selectedObject = null;
			}
			else if (value)
			{
				UICamera.selectedObject = base.gameObject;
			}
		}
	}

	// Token: 0x1700034E RID: 846
	// (get) Token: 0x06001402 RID: 5122 RVA: 0x0005BF8C File Offset: 0x0005A18C
	// (set) Token: 0x06001403 RID: 5123 RVA: 0x0005BF94 File Offset: 0x0005A194
	public string defaultText
	{
		get
		{
			return this.mDefaultText;
		}
		set
		{
			if (this.label.text == this.mDefaultText)
			{
				this.label.text = value;
			}
			this.mDefaultText = value;
		}
	}

	// Token: 0x06001404 RID: 5124 RVA: 0x0005BFD0 File Offset: 0x0005A1D0
	protected void Init()
	{
		if (this.mDoInit)
		{
			this.mDoInit = false;
			if (this.label == null)
			{
				this.label = base.GetComponentInChildren<UILabel>();
			}
			if (this.label != null)
			{
				if (this.useLabelTextAtStart)
				{
					this.mText = this.label.text;
				}
				this.mDefaultText = this.label.text;
				this.mDefaultColor = this.label.color;
				this.label.supportEncoding = false;
				this.mPivot = this.label.pivot;
				this.mPosition = this.label.cachedTransform.localPosition.x;
			}
			else
			{
				base.enabled = false;
			}
		}
	}

	// Token: 0x06001405 RID: 5125 RVA: 0x0005C0A4 File Offset: 0x0005A2A4
	private void OnEnable()
	{
		if (UICamera.IsHighlighted(base.gameObject))
		{
			this.OnSelect(true);
		}
	}

	// Token: 0x06001406 RID: 5126 RVA: 0x0005C0C0 File Offset: 0x0005A2C0
	private void OnDisable()
	{
		if (UICamera.IsHighlighted(base.gameObject))
		{
			this.OnSelect(false);
		}
	}

	// Token: 0x06001407 RID: 5127 RVA: 0x0005C0DC File Offset: 0x0005A2DC
	private void OnSelect(bool isSelected)
	{
		if (this.mDoInit)
		{
			this.Init();
		}
		if (this.label != null && base.enabled && NGUITools.GetActive(base.gameObject))
		{
			if (isSelected)
			{
				this.mText = ((!(this.label.text == this.mDefaultText)) ? this.label.text : string.Empty);
				this.label.color = this.activeColor;
				if (this.isPassword)
				{
					this.label.password = true;
				}
				if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
				{
					if (this.isPassword)
					{
						this.mKeyboard = TouchScreenKeyboard.Open(this.mText, TouchScreenKeyboardType.Default, false, false, true);
					}
					else
					{
						this.mKeyboard = TouchScreenKeyboard.Open(this.mText, (TouchScreenKeyboardType)this.type, this.autoCorrect);
					}
					if (this.onKeyboardDisplay != null)
					{
						this.onKeyboardDisplay(isSelected);
					}
				}
				else
				{
					Input.imeCompositionMode = IMECompositionMode.On;
					Transform cachedTransform = this.label.cachedTransform;
					Vector3 vector = this.label.pivotOffset;
					vector.y += this.label.relativeSize.y;
					vector = cachedTransform.TransformPoint(vector);
					Input.compositionCursorPos = UICamera.currentCamera.WorldToScreenPoint(vector);
				}
				this.UpdateLabel();
			}
			else
			{
				if (this.mKeyboard != null)
				{
					this.mKeyboard.active = false;
					if (this.onKeyboardDisplay != null)
					{
						this.onKeyboardDisplay(isSelected);
					}
				}
				if (string.IsNullOrEmpty(this.mText))
				{
					this.label.text = this.mDefaultText;
					this.label.color = this.mDefaultColor;
					if (this.isPassword)
					{
						this.label.password = false;
					}
				}
				else
				{
					this.label.text = this.mText;
				}
				this.label.showLastPasswordChar = false;
				Input.imeCompositionMode = IMECompositionMode.Off;
				this.RestoreLabel();
			}
		}
	}

	// Token: 0x06001408 RID: 5128 RVA: 0x0005C310 File Offset: 0x0005A510
	private void Update()
	{
		if (this.mKeyboard != null)
		{
			string text = this.mKeyboard.text;
			if (this.mText != text)
			{
				this.mText = string.Empty;
				foreach (char c in text)
				{
					if (this.validator != null)
					{
						c = this.validator(this.mText, c);
					}
					if (c != '\0')
					{
						this.mText += c;
					}
				}
				if (this.mText != text)
				{
					this.mKeyboard.text = this.mText;
				}
				if (this.maxChars > 0 && this.mKeyboard.text.Length > this.maxChars)
				{
					this.mKeyboard.text = this.mKeyboard.text.Substring(0, this.maxChars);
				}
				this.UpdateLabel();
				if (this.onChanged != null)
				{
					this.onChanged(this.mKeyboard.text);
				}
			}
			if (this.mKeyboard.done || !this.mKeyboard.active)
			{
				this.mKeyboard = null;
				UIInput.current = this;
				if (this.onSubmit != null)
				{
					this.onSubmit(this.mText);
				}
				if (this.eventReceiver == null)
				{
					this.eventReceiver = base.gameObject;
				}
				this.eventReceiver.SendMessage(this.functionName, this.mText, SendMessageOptions.DontRequireReceiver);
				UIInput.current = null;
				this.selected = false;
				if (this.onKeyboardDisplay != null)
				{
					this.onKeyboardDisplay(false);
				}
			}
		}
	}

	// Token: 0x06001409 RID: 5129 RVA: 0x0005C4E0 File Offset: 0x0005A6E0
	private void OnInput(string input)
	{
		if (this.mDoInit)
		{
			this.Init();
		}
		if (this.selected && base.enabled && NGUITools.GetActive(base.gameObject))
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				return;
			}
			int i = 0;
			int length = input.Length;
			while (i < length)
			{
				char c = input[i];
				if (c == '\b')
				{
					if (this.mText.Length > 0)
					{
						this.mText = this.mText.Substring(0, this.mText.Length - 1);
						base.SendMessage("OnInputChanged", this, SendMessageOptions.DontRequireReceiver);
					}
					goto IL_0256;
				}
				if (c == '\r' || c == '\n')
				{
					if ((UICamera.current.submitKey0 == KeyCode.Return || UICamera.current.submitKey1 == KeyCode.Return) && (!this.label.multiLine || (!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))))
					{
						UIInput.current = this;
						if (this.onSubmit != null)
						{
							this.onSubmit(this.mText);
						}
						if (this.eventReceiver == null)
						{
							this.eventReceiver = base.gameObject;
						}
						this.eventReceiver.SendMessage(this.functionName, this.mText, SendMessageOptions.DontRequireReceiver);
						UIInput.current = null;
						this.selected = false;
						return;
					}
					if (this.validator != null)
					{
						c = this.validator(this.mText, c);
					}
					if (c != '\0')
					{
						if (c == '\n' || c == '\r')
						{
							if (this.label.multiLine)
							{
								this.mText += "\n";
							}
						}
						else
						{
							this.mText += c;
						}
						base.SendMessage("OnInputChanged", this, SendMessageOptions.DontRequireReceiver);
						goto IL_0256;
					}
				}
				else
				{
					if (c < ' ')
					{
						goto IL_0256;
					}
					if (this.validator != null)
					{
						c = this.validator(this.mText, c);
					}
					if (c != '\0')
					{
						this.mText += c;
						base.SendMessage("OnInputChanged", this, SendMessageOptions.DontRequireReceiver);
						goto IL_0256;
					}
				}
				IL_0272:
				i++;
				continue;
				IL_0256:
				if (this.onChanged != null)
				{
					this.onChanged(this.mText);
					goto IL_0272;
				}
				goto IL_0272;
			}
			this.UpdateLabel();
		}
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x0005C770 File Offset: 0x0005A970
	private void UpdateLabel()
	{
		if (this.mDoInit)
		{
			this.Init();
		}
		if (this.maxChars > 0 && this.mText.Length > this.maxChars)
		{
			this.mText = this.mText.Substring(0, this.maxChars);
		}
		if (this.label.font != null)
		{
			string text;
			if (this.isPassword && this.selected)
			{
				text = string.Empty;
				int i = 0;
				int length = this.mText.Length;
				while (i < length)
				{
					text += "*";
					i++;
				}
				text = text + Input.compositionString + this.caratChar;
			}
			else
			{
				text = ((!this.selected) ? this.mText : (this.mText + Input.compositionString + this.caratChar));
			}
			this.label.supportEncoding = false;
			if (this.label.multiLine)
			{
				text = this.label.font.WrapText(text, (float)this.label.lineWidth / this.label.cachedTransform.localScale.x, 0, false, UIFontBase.SymbolStyle.None);
			}
			else
			{
				string endOfLineThatFits = this.label.font.GetEndOfLineThatFits(text, (float)this.label.lineWidth / this.label.cachedTransform.localScale.x, false, UIFontBase.SymbolStyle.None);
				if (endOfLineThatFits != text)
				{
					text = endOfLineThatFits;
					Vector3 localPosition = this.label.cachedTransform.localPosition;
					localPosition.x = this.mPosition + (float)this.label.lineWidth;
					this.label.cachedTransform.localPosition = localPosition;
					if (this.mPivot == UIWidget.Pivot.Left)
					{
						this.label.pivot = UIWidget.Pivot.Right;
					}
					else if (this.mPivot == UIWidget.Pivot.TopLeft)
					{
						this.label.pivot = UIWidget.Pivot.TopRight;
					}
					else if (this.mPivot == UIWidget.Pivot.BottomLeft)
					{
						this.label.pivot = UIWidget.Pivot.BottomRight;
					}
				}
				else
				{
					this.RestoreLabel();
				}
			}
			this.label.text = text;
			this.label.showLastPasswordChar = this.selected;
		}
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x0005C9C4 File Offset: 0x0005ABC4
	private void RestoreLabel()
	{
		if (this.label != null)
		{
			this.label.pivot = this.mPivot;
			Vector3 localPosition = this.label.cachedTransform.localPosition;
			localPosition.x = this.mPosition;
			this.label.cachedTransform.localPosition = localPosition;
		}
	}

	// Token: 0x04000C30 RID: 3120
	public static UIInput current;

	// Token: 0x04000C31 RID: 3121
	public UILabel label;

	// Token: 0x04000C32 RID: 3122
	public int maxChars;

	// Token: 0x04000C33 RID: 3123
	public string caratChar = "|";

	// Token: 0x04000C34 RID: 3124
	public UIInput.Validator validator;

	// Token: 0x04000C35 RID: 3125
	public UIInput.KeyboardType type;

	// Token: 0x04000C36 RID: 3126
	public bool isPassword;

	// Token: 0x04000C37 RID: 3127
	public bool autoCorrect;

	// Token: 0x04000C38 RID: 3128
	public bool useLabelTextAtStart;

	// Token: 0x04000C39 RID: 3129
	public Color activeColor = Color.white;

	// Token: 0x04000C3A RID: 3130
	public GameObject eventReceiver;

	// Token: 0x04000C3B RID: 3131
	public string functionName = "OnSubmit";

	// Token: 0x04000C3C RID: 3132
	public UIInput.OnSubmit onSubmit;

	// Token: 0x04000C3D RID: 3133
	public UIInput.OnChanged onChanged;

	// Token: 0x04000C3E RID: 3134
	public UIInput.OnKeyboardDisplay onKeyboardDisplay;

	// Token: 0x04000C3F RID: 3135
	private string mText = string.Empty;

	// Token: 0x04000C40 RID: 3136
	private string mDefaultText = string.Empty;

	// Token: 0x04000C41 RID: 3137
	private Color mDefaultColor = Color.white;

	// Token: 0x04000C42 RID: 3138
	private UIWidget.Pivot mPivot = UIWidget.Pivot.Left;

	// Token: 0x04000C43 RID: 3139
	private float mPosition;

	// Token: 0x04000C44 RID: 3140
	private TouchScreenKeyboard mKeyboard;

	// Token: 0x04000C45 RID: 3141
	private bool mDoInit = true;

	// Token: 0x020002A3 RID: 675
	public enum KeyboardType
	{
		// Token: 0x04000C47 RID: 3143
		Default,
		// Token: 0x04000C48 RID: 3144
		ASCIICapable,
		// Token: 0x04000C49 RID: 3145
		NumbersAndPunctuation,
		// Token: 0x04000C4A RID: 3146
		URL,
		// Token: 0x04000C4B RID: 3147
		NumberPad,
		// Token: 0x04000C4C RID: 3148
		PhonePad,
		// Token: 0x04000C4D RID: 3149
		NamePhonePad,
		// Token: 0x04000C4E RID: 3150
		EmailAddress
	}

	// Token: 0x0200034C RID: 844
	// (Invoke) Token: 0x06001846 RID: 6214
	public delegate char Validator(string currentText, char nextChar);

	// Token: 0x0200034D RID: 845
	// (Invoke) Token: 0x0600184A RID: 6218
	public delegate void OnSubmit(string inputString);

	// Token: 0x0200034E RID: 846
	// (Invoke) Token: 0x0600184E RID: 6222
	public delegate void OnChanged(string inputString);

	// Token: 0x0200034F RID: 847
	// (Invoke) Token: 0x06001852 RID: 6226
	public delegate void OnKeyboardDisplay(bool shown);
}
