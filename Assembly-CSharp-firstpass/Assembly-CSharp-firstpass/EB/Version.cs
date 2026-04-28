using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

namespace EB
{
	// Token: 0x0200009C RID: 156
	public static class Version
	{
		// Token: 0x06000522 RID: 1314 RVA: 0x00019E0C File Offset: 0x0001800C
		public static string GetUDID()
		{
			return SystemInfo.deviceUniqueIdentifier;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00019E14 File Offset: 0x00018014
		public static Hashtable GetDeviceInfo()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["os"] = SystemInfo.operatingSystem;
			hashtable["mac"] = Version.GetMACAddress();
			hashtable["device_id"] = Version.GetAndroidDeviceID();
			hashtable["model"] = SystemInfo.deviceModel;
			return hashtable;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00019E68 File Offset: 0x00018068
		public static string GetVersion()
		{
			if (string.IsNullOrEmpty(Version._version))
			{
				TextAsset textAsset = Assets.Load<TextAsset>("version");
				if (textAsset != null && textAsset.text.Length > 0)
				{
					Version._version = textAsset.text.Replace("\n", string.Empty);
				}
				else
				{
					Version._version = "0.0.0.0";
					Debug.LogError("Could not load version text file. Defaulting to 0.0.0.0", new object[0]);
				}
			}
			return Version._version;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00019EEC File Offset: 0x000180EC
		public static string GetBuildInfo()
		{
			if (string.IsNullOrEmpty(Version._buildInfo))
			{
				Version._buildInfo = Assets.Load<TextAsset>("BuildInfos").text;
			}
			return Version._buildInfo;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00019F24 File Offset: 0x00018124
		public static string GetLocale()
		{
			return Version.GetLanguageCode() + "_" + Version.GetCountryCode();
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00019F3C File Offset: 0x0001813C
		public static Language GetDefaultLanguageFromLanguageCode()
		{
			string preferredLanguageCode = Version.GetPreferredLanguageCode();
			Debug.Log("----------Language: " + preferredLanguageCode, new object[0]);
			if (Symbols.LanguageCode.ContainsKey(preferredLanguageCode))
			{
				return Symbols.LanguageCode[preferredLanguageCode];
			}
			return Symbols.LanguageCode["en"];
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00019F90 File Offset: 0x00018190
		public static bool IsNorthAmerica()
		{
			return Version.IsCountryUS() || Version.GetCountry() == Country.Canada;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00019FA8 File Offset: 0x000181A8
		public static bool IsCountryUS()
		{
			string countryCode = Version.GetCountryCode();
			return Symbols.CountryCode.ContainsKey(countryCode) && Symbols.CountryCode[countryCode] == Country.USA;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00019FE0 File Offset: 0x000181E0
		public static Country GetCountryFromCountryCode(string country)
		{
			Debug.Log("----------Country: " + country, new object[0]);
			if (Symbols.CountryCode.ContainsKey(country))
			{
				return Symbols.CountryCode[country];
			}
			return Symbols.CountryCode["US"];
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0001A030 File Offset: 0x00018230
		public static string GetPreferredLanguageCode()
		{
			return Version.GetLanguageCode();
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001A038 File Offset: 0x00018238
		public static string ConvertLanguageCodeFromUnity(SystemLanguage lang)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getResources", new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getConfiguration", new object[0]);
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Get<AndroidJavaObject>("locale");
			string text = androidJavaObject3.Call<string>("toString", new object[0]);
			string text2 = text.Substring(0, 2);
			string text3;
			if (text2.StartsWith("zh"))
			{
				text3 = text;
				if (text3 != null)
				{
					if (Version.<>f__switch$map2 == null)
					{
						Version.<>f__switch$map2 = new Dictionary<string, int>(17)
						{
							{ "zh", 0 },
							{ "zh_CN", 0 },
							{ "zh_rCN", 0 },
							{ "zh_Hans", 0 },
							{ "zh_Hans_CN", 0 },
							{ "zh_Hans_HK", 0 },
							{ "zh_Hans_MO", 0 },
							{ "zh_Hans_SG", 0 },
							{ "zh_SG", 0 },
							{ "zh_TW", 1 },
							{ "zh_rTW", 1 },
							{ "zh_Hant", 1 },
							{ "zh_Hant_HK", 1 },
							{ "zh_HK", 1 },
							{ "zh_Hant_MO", 1 },
							{ "zh_MO", 1 },
							{ "zh_Hant_TW", 1 }
						};
					}
					int num;
					if (Version.<>f__switch$map2.TryGetValue(text3, out num))
					{
						if (num == 0)
						{
							return Localizer.GetLanguageCode(Language.ChineseSimplified);
						}
						if (num == 1)
						{
							return Localizer.GetLanguageCode(Language.ChineseTraditional);
						}
					}
				}
				return Localizer.GetLanguageCode(Language.ChineseSimplified);
			}
			text3 = text2;
			if (text3 != null)
			{
				if (Version.<>f__switch$map3 == null)
				{
					Version.<>f__switch$map3 = new Dictionary<string, int>(10)
					{
						{ "en", 0 },
						{ "fr", 0 },
						{ "it", 0 },
						{ "de", 0 },
						{ "es", 0 },
						{ "pt", 0 },
						{ "ru", 0 },
						{ "ko", 0 },
						{ "ja", 0 },
						{ "tr", 0 }
					};
				}
				int num;
				if (Version.<>f__switch$map3.TryGetValue(text3, out num))
				{
					if (num == 0)
					{
						return text2;
					}
				}
			}
			return "en";
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001A2CC File Offset: 0x000184CC
		public static string GetLanguageCode()
		{
			return Version.ConvertLanguageCodeFromUnity(Application.systemLanguage);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001A2D8 File Offset: 0x000184D8
		public static Country GetCountry()
		{
			string text = Version.GetCountryCode();
			string country = (Hub.Instance.LoginManager as LoginManagerKabam).Country;
			if (!string.IsNullOrEmpty(country))
			{
				text = country;
			}
			return Version.GetCountryFromCountryCode(text);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001A314 File Offset: 0x00018514
		public static string GetCountryCode()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getResources", new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getConfiguration", new object[0]);
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Get<AndroidJavaObject>("locale");
			return androidJavaObject3.Call<string>("getCountry", new object[0]);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001A37C File Offset: 0x0001857C
		public static int GetChangeList()
		{
			string version = Version.GetVersion();
			int num;
			try
			{
				string[] array = version.Split(new char[] { '.' });
				num = int.Parse(array[array.Length - 1]);
			}
			catch
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001A3E4 File Offset: 0x000185E4
		public static string GetAndroidDeviceID()
		{
			string text = string.Empty;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.explodingbarrel.android.UnityAndroidDeviceInfo");
			if (androidJavaClass != null)
			{
				text = androidJavaClass.CallStatic<string>("GetDeviceID", new object[0]);
			}
			return text;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0001A41C File Offset: 0x0001861C
		public static string GetMACAddress()
		{
			string text = string.Empty;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.explodingbarrel.android.UnityAndroidDeviceInfo");
			if (androidJavaClass != null)
			{
				text = androidJavaClass.CallStatic<string>("WifiMacAddress", new object[0]);
				text = text.Replace(":", string.Empty);
			}
			return text;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001A464 File Offset: 0x00018664
		public static int GetTimeZoneOffset()
		{
			if (Version._TimeZoneOffset == -1)
			{
				Version._TimeZoneOffset = (int)TimeZone.CurrentTimeZone.GetUtcOffset(DateTime.Now).TotalSeconds;
			}
			return Version._TimeZoneOffset;
		}

		// Token: 0x040002D1 RID: 721
		public const string DefaultCountryCode = "US";

		// Token: 0x040002D2 RID: 722
		public const Country DefaultCountry = Country.USA;

		// Token: 0x040002D3 RID: 723
		public const string DefaultLocaleCode = "en";

		// Token: 0x040002D4 RID: 724
		public const Language DefaultLanguage = Language.English;

		// Token: 0x040002D5 RID: 725
		private const string _defaultVersionString = "0.0.0.0";

		// Token: 0x040002D6 RID: 726
		public static string BrowserAgent = string.Empty;

		// Token: 0x040002D7 RID: 727
		private static string _version = string.Empty;

		// Token: 0x040002D8 RID: 728
		private static string _buildInfo = string.Empty;

		// Token: 0x040002D9 RID: 729
		private static int _TimeZoneOffset = -1;
	}
}
