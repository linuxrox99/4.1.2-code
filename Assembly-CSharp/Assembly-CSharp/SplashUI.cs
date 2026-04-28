using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000306 RID: 774
public class SplashUI : MonoBehaviour
{
	// Token: 0x06001798 RID: 6040 RVA: 0x000A093C File Offset: 0x0009EB3C
	private void Awake()
	{
		this._continueBtn = Util.GetObjectExactMatch(base.gameObject, "Continue_btn");
		this._loginBtn = Util.GetObjectExactMatch(base.gameObject, "Login_btn");
		this._bgTexture = Util.GetObjectExactMatch(base.gameObject, "Logo_Fast").GetComponent<UITexture>();
		TexturePoolManager.Instance.LoadTexture("ui_splashscreen/" + this.GetScreenBGName(), this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		this._tapLabel = Util.GetObjectExactMatch(base.gameObject, "Label_Tap");
		UILabel component = this._tapLabel.GetComponent<UILabel>();
		component.text = "ID_UI_TAP_TO_CONTINUE";
		if (TutorialManager.Instance.IsTutorialCompleted())
		{
			this._allowContinue = false;
		}
		else
		{
			this._allowContinue = true;
		}
		if (!Hub.Instance.LoginManager.IsGuestAccount)
		{
			NGUITools.SetActive(this._loginBtn, false);
		}
		this._continuePressed = false;
	}

	// Token: 0x06001799 RID: 6041 RVA: 0x000A0A30 File Offset: 0x0009EC30
	private void OnCarLoaded()
	{
		this._allowContinue = true;
	}

	// Token: 0x0600179A RID: 6042 RVA: 0x000A0A3C File Offset: 0x0009EC3C
	private void Update()
	{
		if (ScreenManager.Instance.GetActivePopup() != base.gameObject)
		{
			return;
		}
		if (this._continuePressed || FastGamepad.ActivateButtonPressed())
		{
			if (this._allowContinue)
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
				ScreenManager.Instance.CloseScreen();
			}
			else if (this._tapLabel != null)
			{
				UILabel component = this._tapLabel.GetComponent<UILabel>();
				if (component != null)
				{
					component.text = "ID_UI_PLEASE_WAIT";
				}
			}
		}
	}

	// Token: 0x0600179B RID: 6043 RVA: 0x000A0AE4 File Offset: 0x0009ECE4
	private void OnContinue()
	{
		this._continuePressed = true;
	}

	// Token: 0x0600179C RID: 6044 RVA: 0x000A0AF0 File Offset: 0x0009ECF0
	private void OnLoggedIn()
	{
		Setup.Instance.introDone = true;
		if (ScreenManager.Instance.PopupOpen)
		{
			ScreenManager.Instance.ClosePopup("SplashUI");
		}
		Setup.Instance.CarLoadComplete();
		Setup.Instance.LoadMainScene();
	}

	// Token: 0x0600179D RID: 6045 RVA: 0x000A0B3C File Offset: 0x0009ED3C
	private void OnLoginClicked()
	{
		global::LoginListener loginListener = Setup.Instance.loginListener;
		loginListener.LoginType = global::LoginListener.LoginSelect.Existing;
		Setup.Instance.LoadMainSceneOnLogin = false;
		Hub.Instance.LoginManager.UpgradeWithGuestBtn();
		GameObject popup = ScreenManager.Instance.GetPopup("LoginExistingUI");
		if (popup != null)
		{
			popup.GetComponent<LoginExistingUI>().PlayAsGuestCallback = SafeAction.Wrap(this, delegate
			{
				ScreenManager.Instance.ClosePopup("SplashUI");
			});
		}
	}

	// Token: 0x0600179E RID: 6046 RVA: 0x000A0BC0 File Offset: 0x0009EDC0
	private void OnBackClicked()
	{
		ScreenManager.Instance.OpenPopup("BackConfirmationUI", true);
	}

	// Token: 0x0600179F RID: 6047 RVA: 0x000A0BD4 File Offset: 0x0009EDD4
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._bgTexture.mainTexture = texture;
			this._bgTexture.MakePixelPerfect();
			this._bgTexture.GetComponent<TextureFade>().SetTexture(this._bgTexture);
		}
	}

	// Token: 0x060017A0 RID: 6048 RVA: 0x000A0C1C File Offset: 0x0009EE1C
	private string GetScreenBGName()
	{
		switch (global::EB.Version.GetCountry())
		{
		case Country.Argentina:
		case Country.Bolivia:
		case Country.Chile:
		case Country.Colombia:
		case Country.CostaRica:
		case Country.DominicanRepublic:
		case Country.Ecuador:
		case Country.ElSalvador:
		case Country.Guatemala:
		case Country.Honduras:
		case Country.Mexico:
		case Country.Nicaragua:
		case Country.Panama:
		case Country.Paraguay:
		case Country.Peru:
		case Country.Uruguay:
		case Country.Venezuela:
			return "SplashLogo_SP_LATAM";
		case Country.Brazil:
			return "SplashLogo_BRZ";
		case Country.China:
			return "SplashLogo_SIM_CHN";
		case Country.France:
			return "SplashLogo_FR";
		case Country.Germany:
			return "SplashLogo_GER";
		case Country.HongKong:
			return "SplashLogo_HK";
		case Country.Italy:
			return "SplashLogo_ITY";
		case Country.Japon:
			return "SplashLogo_JAP";
		case Country.Korea:
			return "SplashLogo_KOR";
		case Country.Portugal:
			return "SplashLogo_POR";
		case Country.Russia:
			return "SplashLogo_RUS";
		case Country.Spain:
			return "SplashLogo_SP_SPAIN";
		case Country.Taiwan:
			return "SplashLogo_TRAD_CHN";
		case Country.Turkey:
			return "SplashLogo_TR";
		}
		return "SplashLogo_ENG";
	}

	// Token: 0x040017EC RID: 6124
	private UITexture _bgTexture;

	// Token: 0x040017ED RID: 6125
	private GameObject _tapLabel;

	// Token: 0x040017EE RID: 6126
	private GameObject _continueBtn;

	// Token: 0x040017EF RID: 6127
	private GameObject _loginBtn;

	// Token: 0x040017F0 RID: 6128
	private bool _allowContinue;

	// Token: 0x040017F1 RID: 6129
	private bool _continuePressed;
}
