using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000303 RID: 771
public class SelectLanguageUI : MonoBehaviour
{
	// Token: 0x0600177B RID: 6011 RVA: 0x000A00DC File Offset: 0x0009E2DC
	private void Start()
	{
		LanguageItem[] componentsInChildren = base.gameObject.GetComponentsInChildren<LanguageItem>();
		foreach (LanguageItem languageItem in componentsInChildren)
		{
			this._languageItemList[languageItem._language] = languageItem;
		}
		Language language = ((Profile.Instance.Language != Language.Unknown) ? Profile.Instance.Language : global::EB.Version.GetDefaultLanguageFromLanguageCode());
		this._languageItemList[language].Select();
	}

	// Token: 0x0600177C RID: 6012 RVA: 0x000A0158 File Offset: 0x0009E358
	private void OnContinue()
	{
		if (Profile.Instance.Language != this._curSelectedLanguage)
		{
			Language language = Profile.Instance.Language;
			Profile.Instance.Language = this._curSelectedLanguage;
			Localizer.Clear();
			Localizer.LoadAllFromResources(this._curSelectedLanguage, true);
			NameDB.Initialize();
			if (language == Language.Unknown)
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "OnLanguageSelected", typeof(SequenceEvent_GameEvent));
			}
			else
			{
				ScreenManager.Instance.CloseAllScreens();
				Setup.Instance.LoadMainScene();
			}
		}
		else
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLanguageSelected", typeof(SequenceEvent_GameEvent));
			if (ScreenManager.Instance.GetScreen("OptionsUI") != null)
			{
				ScreenManager.Instance.CloseScreen();
			}
		}
	}

	// Token: 0x0600177D RID: 6013 RVA: 0x000A0228 File Offset: 0x0009E428
	private void OnBackClicked()
	{
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x0600177E RID: 6014 RVA: 0x000A0234 File Offset: 0x0009E434
	private void OnLanguageItemClicked(Language selectedLanguage)
	{
		global::EB.Debug.Log("New Language Selected: " + selectedLanguage, new object[0]);
		this._curSelectedLanguage = selectedLanguage;
	}

	// Token: 0x040017DC RID: 6108
	private Language _curSelectedLanguage = Language.English;

	// Token: 0x040017DD RID: 6109
	private Dictionary<Language, LanguageItem> _languageItemList = new Dictionary<Language, LanguageItem>();
}
