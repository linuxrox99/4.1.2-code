using System;
using UnityEngine;

// Token: 0x020002A7 RID: 679
[AddComponentMenu("NGUI/UI/Localize")]
[RequireComponent(typeof(UIWidget))]
public class UILocalize : MonoBehaviour
{
	// Token: 0x06001436 RID: 5174 RVA: 0x0005DAF0 File Offset: 0x0005BCF0
	private void OnLocalize(Localization loc)
	{
		if (this.mLanguage != loc.currentLanguage)
		{
			this.Localize();
		}
	}

	// Token: 0x06001437 RID: 5175 RVA: 0x0005DB10 File Offset: 0x0005BD10
	private void OnEnable()
	{
		if (this.mStarted && Localization.instance != null)
		{
			this.Localize();
		}
	}

	// Token: 0x06001438 RID: 5176 RVA: 0x0005DB34 File Offset: 0x0005BD34
	private void Start()
	{
		this.mStarted = true;
		if (Localization.instance != null)
		{
			this.Localize();
		}
	}

	// Token: 0x06001439 RID: 5177 RVA: 0x0005DB54 File Offset: 0x0005BD54
	public void Localize()
	{
		Localization instance = Localization.instance;
		UIWidget component = base.GetComponent<UIWidget>();
		UILabel uilabel = component as UILabel;
		UISprite uisprite = component as UISprite;
		if (string.IsNullOrEmpty(this.mLanguage) && string.IsNullOrEmpty(this.key) && uilabel != null)
		{
			this.key = uilabel.text;
		}
		string text = ((!string.IsNullOrEmpty(this.key)) ? instance.Get(this.key) : instance.Get(component.name));
		if (uilabel != null)
		{
			UIInput uiinput = NGUITools.FindInParents<UIInput>(uilabel.gameObject);
			if (uiinput != null && uiinput.label == uilabel)
			{
				uiinput.defaultText = text;
			}
			else
			{
				uilabel.text = text;
			}
		}
		else if (uisprite != null)
		{
			uisprite.spriteName = text;
			uisprite.MakePixelPerfect();
		}
		this.mLanguage = instance.currentLanguage;
	}

	// Token: 0x04000C6E RID: 3182
	public string key;

	// Token: 0x04000C6F RID: 3183
	private string mLanguage;

	// Token: 0x04000C70 RID: 3184
	private bool mStarted;
}
