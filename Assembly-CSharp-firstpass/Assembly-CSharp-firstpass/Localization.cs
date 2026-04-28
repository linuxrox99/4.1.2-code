using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000275 RID: 629
[AddComponentMenu("NGUI/Internal/Localization")]
public class Localization : MonoBehaviour
{
	// Token: 0x170002FB RID: 763
	// (get) Token: 0x06001276 RID: 4726 RVA: 0x00050DB8 File Offset: 0x0004EFB8
	public static Localization instance
	{
		get
		{
			if (Localization.mInstance == null)
			{
				Localization.mInstance = global::UnityEngine.Object.FindObjectOfType(typeof(Localization)) as Localization;
				if (Localization.mInstance == null)
				{
					GameObject gameObject = new GameObject("_Localization");
					global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
					Localization.mInstance = gameObject.AddComponent<Localization>();
				}
			}
			return Localization.mInstance;
		}
	}

	// Token: 0x170002FC RID: 764
	// (get) Token: 0x06001277 RID: 4727 RVA: 0x00050E20 File Offset: 0x0004F020
	// (set) Token: 0x06001278 RID: 4728 RVA: 0x00050E28 File Offset: 0x0004F028
	public string currentLanguage
	{
		get
		{
			return this.mLanguage;
		}
		set
		{
			if (this.mLanguage != value)
			{
				this.startingLanguage = value;
				if (!string.IsNullOrEmpty(value))
				{
					if (this.languages != null)
					{
						int i = 0;
						int num = this.languages.Length;
						while (i < num)
						{
							TextAsset textAsset = this.languages[i];
							if (textAsset != null && textAsset.name == value)
							{
								this.Load(textAsset);
								return;
							}
							i++;
						}
					}
					TextAsset textAsset2 = Resources.Load(value, typeof(TextAsset)) as TextAsset;
					if (textAsset2 != null)
					{
						this.Load(textAsset2);
						return;
					}
				}
				this.mDictionary.Clear();
				PlayerPrefs.DeleteKey("Language");
			}
		}
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x00050EEC File Offset: 0x0004F0EC
	private void Awake()
	{
		if (Localization.mInstance == null)
		{
			Localization.mInstance = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			this.currentLanguage = PlayerPrefs.GetString("Language", this.startingLanguage);
			if (string.IsNullOrEmpty(this.mLanguage) && this.languages != null && this.languages.Length > 0)
			{
				this.currentLanguage = this.languages[0].name;
			}
		}
		else
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x00050F7C File Offset: 0x0004F17C
	private void OnEnable()
	{
		if (Localization.mInstance == null)
		{
			Localization.mInstance = this;
		}
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x00050F94 File Offset: 0x0004F194
	private void OnDestroy()
	{
		if (Localization.mInstance == this)
		{
			Localization.mInstance = null;
		}
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x00050FAC File Offset: 0x0004F1AC
	private void Load(TextAsset asset)
	{
		this.mLanguage = asset.name;
		PlayerPrefs.SetString("Language", this.mLanguage);
		ByteReader byteReader = new ByteReader(asset);
		this.mDictionary = byteReader.ReadDictionary();
		UIRoot.Broadcast("OnLocalize", this);
	}

	// Token: 0x0600127D RID: 4733 RVA: 0x00050FF4 File Offset: 0x0004F1F4
	public string Get(string key)
	{
		string text;
		if (this.mDictionary.TryGetValue(key + " Mobile", out text))
		{
			return text;
		}
		return (!this.mDictionary.TryGetValue(key, out text)) ? key : text;
	}

	// Token: 0x0600127E RID: 4734 RVA: 0x0005103C File Offset: 0x0004F23C
	public static string Localize(string key)
	{
		return (!(Localization.instance != null)) ? key : Localization.instance.Get(key);
	}

	// Token: 0x04000AEC RID: 2796
	private static Localization mInstance;

	// Token: 0x04000AED RID: 2797
	public string startingLanguage = "English";

	// Token: 0x04000AEE RID: 2798
	public TextAsset[] languages;

	// Token: 0x04000AEF RID: 2799
	private Dictionary<string, string> mDictionary = new Dictionary<string, string>();

	// Token: 0x04000AF0 RID: 2800
	private string mLanguage;
}
