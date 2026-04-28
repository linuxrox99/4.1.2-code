using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002BF RID: 703
public class MotdPopupItem : MonoBehaviour
{
	// Token: 0x06001461 RID: 5217 RVA: 0x00081840 File Offset: 0x0007FA40
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "MOTD_Texture");
		if (objectExactMatch != null)
		{
			UITexture component = objectExactMatch.GetComponent<UITexture>();
			if (component != null)
			{
				this._texture = component;
			}
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Action_Texture");
		if (objectExactMatch2 != null)
		{
			UITexture component2 = objectExactMatch2.GetComponent<UITexture>();
			if (component2 != null)
			{
				this._actionTexture = component2;
			}
		}
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x000818BC File Offset: 0x0007FABC
	public virtual void Init(MOTDTemplate template, MotdPopupUI parent)
	{
		this._template = template;
		this._parent = parent;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOK");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			if (string.IsNullOrEmpty(template.CallToAction))
			{
				string text = ((!string.IsNullOrEmpty(template.ActionButton)) ? template.ActionButton : "ID_UI_COMMON_OK");
				UIUtils.SetLabelContents(objectExactMatch, "Label", text);
				buttonScript.onButtonClick += this.OnClose;
			}
			else
			{
				string text2 = ((!string.IsNullOrEmpty(template.ActionButton)) ? template.ActionButton : "ID_UI_MAP_GO");
				UIUtils.SetLabelContents(objectExactMatch, "Label", text2);
				buttonScript.onButtonClick += this.OnAction;
			}
			if (this._template.ActionColour != Color.white)
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "Background");
				UISlicedSprite component = objectExactMatch2.GetComponent<UISlicedSprite>();
				if (component != null)
				{
					component.spriteName = "Button_Grey";
					component.color = this._template.ActionColour;
				}
				UIButton component2 = objectExactMatch2.GetComponent<UIButton>();
				if (component2 != null)
				{
					component2.pressed = this._template.ActionColour;
					component2.hover = this._template.ActionColour;
				}
			}
			if (!string.IsNullOrEmpty(this._template.ActionImage) && this._actionTexture != null)
			{
				this._actionUrl = template.ActionImage;
				if (!string.IsNullOrEmpty(this._actionUrl))
				{
					TexturePoolManager.Instance.LoadTexture(this._actionUrl, this, new global::EB.Action<Texture2D>(this.OnActionTextureLoaded));
				}
			}
			this.SetColourFromParam("subject_bg_colour", "bg_strip");
			this.SetColourFromParam("subject_colour", "LabelSubtitle");
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle");
		if (objectExactMatch3 != null)
		{
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch3);
			uilabel.text = template.Title.ToUpper();
			uilabel.enabled = true;
		}
	}

	// Token: 0x06001463 RID: 5219 RVA: 0x00081AE8 File Offset: 0x0007FCE8
	private void SetColourFromParam(string key, string gameObjectName)
	{
		if (this._template.Params.ContainsKey(key))
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, gameObjectName);
			if (objectExactMatch != null)
			{
				UIWidget component = objectExactMatch.GetComponent<UIWidget>();
				if (component != null)
				{
					Color color = component.color;
					Color color2 = Util.ColourFromString(this._template.Params[key], color);
					if (color2 != color)
					{
						component.color = color2;
					}
				}
			}
		}
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x00081B6C File Offset: 0x0007FD6C
	protected void InitLabel(string labelName, string param, bool toUpper)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, labelName);
		if (objectExactMatch != null)
		{
			UILabel component = objectExactMatch.GetComponent<UILabel>();
			if (component != null)
			{
				if (this._template.Params.ContainsKey(param))
				{
					string text = this._template.Params[param];
					text = text.Replace("<br>", "\n");
					text = text.Replace("<BR>", "\n");
					component.text = ((!toUpper) ? text : text.ToUpper());
				}
				else
				{
					component.text = string.Empty;
				}
			}
		}
	}

	// Token: 0x06001465 RID: 5221 RVA: 0x00081C18 File Offset: 0x0007FE18
	public void OnDisplay()
	{
		WebViewCallbacks.ExecuteOnURL = new global::EB.Action<string>(this.OnCallToAction);
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x00081C2C File Offset: 0x0007FE2C
	private void OnCallToAction(string url)
	{
		this._parent.ClosePopup();
		string text = url;
		if (url.IndexOf("/", 1) != -1)
		{
			text = url.Substring(0, url.IndexOf("/", 1));
		}
		string text2 = text;
		switch (text2)
		{
		case "/store":
			ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			break;
		case "/gacha":
			ScreenManager.Instance.OpenScreen("NewGachaUI", false);
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
			break;
		case "/pu":
			ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
			UICameraController.Instance.SelectionMade("PERFORMANCE");
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
			break;
		case "/vu":
			ScreenManager.Instance.OpenScreen("VisualUpgradeUI", false);
			UICameraController.Instance.SelectionMade("VISUAL");
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
			break;
		case "/car":
		{
			GameObject gameObject = ScreenManager.Instance.OpenScreen("MyCarsUI", false);
			if (gameObject != null)
			{
				MyCarsUI component = gameObject.GetComponent<MyCarsUI>();
				if (component != null)
				{
					string text3 = url.Substring(url.Length - 1, 1);
					int num2 = 0;
					global::EB.Debug.LogWarning("carString is " + text3, new object[0]);
					if (int.TryParse(text3, out num2))
					{
						num2--;
						if (num2 < 0)
						{
							num2 = 0;
						}
						else if (num2 >= Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length)
						{
							num2 = Enum.GetValues(typeof(CarClass.CAR_CLASS)).Length - 1;
						}
						component.SetInitialCarTier((CarClass.CAR_CLASS)num2);
					}
					UICameraController.Instance.SelectionMade("MY_CARS");
					ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
				}
			}
			break;
		}
		case "/facebook":
			Hub.Instance.LoginManager.LoginFacebook();
			break;
		case "/map":
			if (MapManager.Instance.IsUnlocked(Profile.Instance.Recipe.CarClass))
			{
				ScreenManager.Instance.OpenScreen("MapUI", false);
				UICameraController.Instance.SendMessage("NextSelected");
				ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
			}
			break;
		}
	}

	// Token: 0x06001467 RID: 5223 RVA: 0x00081F2C File Offset: 0x0008012C
	protected virtual void OnAction(GameObject caller)
	{
		global::EB.Debug.LogWarning("OnAction!", new object[0]);
		if (!string.IsNullOrEmpty(this._template.CallToAction))
		{
			WebViewCallbacks.ForceExecuteOnUrl(this._template.CallToAction);
		}
	}

	// Token: 0x06001468 RID: 5224 RVA: 0x00081F64 File Offset: 0x00080164
	protected virtual void OnClose(GameObject caller)
	{
		this._parent.ClosePopup();
	}

	// Token: 0x06001469 RID: 5225 RVA: 0x00081F74 File Offset: 0x00080174
	protected virtual void OnTextureLoaded(Texture2D texture)
	{
		global::EB.Debug.LogWarning("OnTextureLoaded", new object[0]);
		NGUITools.SetActive(this._texture.gameObject, true);
		this._texture.mainTexture = texture;
		this._texture.GetComponent<TextureFade>().SetTexture(this._texture);
	}

	// Token: 0x0600146A RID: 5226 RVA: 0x00081FC4 File Offset: 0x000801C4
	private void OnActionTextureLoaded(Texture2D texture)
	{
		global::EB.Debug.LogWarning("OnActionTextureLoaded", new object[0]);
		NGUITools.SetActive(this._actionTexture.gameObject, true);
		this._actionTexture.mainTexture = texture;
		this._actionTexture.GetComponent<TextureFade>().SetTexture(this._actionTexture);
	}

	// Token: 0x0600146B RID: 5227 RVA: 0x00082014 File Offset: 0x00080214
	protected virtual void OnDestroy()
	{
		if (!string.IsNullOrEmpty(this._imageUrl))
		{
			TexturePoolManager.Instance.ReleaseTexture(this._imageUrl);
		}
		if (!string.IsNullOrEmpty(this._actionUrl))
		{
			TexturePoolManager.Instance.ReleaseTexture(this._actionUrl);
		}
	}

	// Token: 0x04001490 RID: 5264
	private MOTDTemplate _template;

	// Token: 0x04001491 RID: 5265
	protected UITexture _texture;

	// Token: 0x04001492 RID: 5266
	public string _imageUrl = string.Empty;

	// Token: 0x04001493 RID: 5267
	private MotdPopupUI _parent;

	// Token: 0x04001494 RID: 5268
	public string _actionUrl = string.Empty;

	// Token: 0x04001495 RID: 5269
	private UITexture _actionTexture;
}
