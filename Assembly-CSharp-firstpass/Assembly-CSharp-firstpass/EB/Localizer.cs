using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace EB
{
	// Token: 0x0200007B RID: 123
	public static class Localizer
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00015278 File Offset: 0x00013478
		public static Dictionary<string, string> Strings
		{
			get
			{
				return Localizer._strings;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00015280 File Offset: 0x00013480
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x00015288 File Offset: 0x00013488
		public static Language Current { get; private set; }

		// Token: 0x0600042C RID: 1068 RVA: 0x00015290 File Offset: 0x00013490
		public static void Clear()
		{
			Localizer._status.Clear();
			Localizer._strings.Clear();
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000152A8 File Offset: 0x000134A8
		public static IDictionary LoadAllFromResources(Language locale, bool loadCommon)
		{
			if (Localizer.ShowLongestStrings)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, LocStatus> dictionary2 = new Dictionary<string, LocStatus>();
				foreach (Language language in Symbols.LanguageCode.Values)
				{
					Localizer.InternalLoadAllFromResources(language, false);
					foreach (string text in Localizer._strings.Keys)
					{
						string text2 = Localizer._strings[text];
						if (Localizer._status[text] == LocStatus.Translated || Localizer._status[text] == LocStatus.Source || Localizer._status[text] == LocStatus.Placeholder)
						{
							if (!dictionary.ContainsKey(text))
							{
								dictionary.Add(text, text2);
								dictionary2.Add(text, Localizer._status[text]);
							}
							else if (dictionary[text].Length < text2.Length)
							{
								dictionary[text] = text2;
								dictionary2[text] = Localizer._status[text];
							}
						}
					}
					Localizer.Clear();
				}
				Localizer._strings = dictionary;
				Localizer._status = dictionary2;
				return Localizer._strings;
			}
			return Localizer.InternalLoadAllFromResources(locale, loadCommon);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00015448 File Offset: 0x00013648
		private static IDictionary InternalLoadAllFromResources(Language locale, bool loadCommon)
		{
			string oldLanguageCode = Localizer.GetOldLanguageCode(locale);
			Localizer.Current = locale;
			if (loadCommon)
			{
				foreach (TextAsset textAsset in Assets.LoadAll("Languages/common", typeof(TextAsset)))
				{
					string @string = Encoding.GetString(textAsset.bytes);
					Localizer.LoadStringsInternal(@string);
					Assets.Unload(textAsset);
				}
			}
			foreach (TextAsset textAsset2 in Assets.LoadAll("Languages/" + oldLanguageCode, typeof(TextAsset)))
			{
				string string2 = Encoding.GetString(textAsset2.bytes);
				Localizer.LoadStringsInternal(string2);
				Assets.Unload(textAsset2);
			}
			return Localizer._strings;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001551C File Offset: 0x0001371C
		public static void Dump()
		{
			foreach (string text in Localizer._strings.Keys)
			{
				Debug.Log(string.Concat(new string[]
				{
					"String (",
					text,
					") ",
					Encoding.ToHexString(Encoding.GetBytes(text), 0),
					" ",
					Localizer._strings[text]
				}), new object[0]);
			}
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x000155D0 File Offset: 0x000137D0
		public static string GetLanguageCode(Language locale)
		{
			foreach (KeyValuePair<string, Language> keyValuePair in Symbols.LanguageCode)
			{
				if (keyValuePair.Value == locale)
				{
					return keyValuePair.Key;
				}
			}
			return locale.ToString().ToLower();
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001565C File Offset: 0x0001385C
		public static string GetSparxLanguageCode(Language locale)
		{
			return Localizer.GetOldLanguageCode(locale);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00015664 File Offset: 0x00013864
		public static string GetOldLanguageCode(Language locale)
		{
			foreach (KeyValuePair<string, Language> keyValuePair in Symbols.OldLanguageCode)
			{
				if (keyValuePair.Value == locale)
				{
					return keyValuePair.Key;
				}
			}
			return locale.ToString().ToLower();
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x000156F0 File Offset: 0x000138F0
		public static Language GetLanguageFromFBLocale(string fbLocale)
		{
			Language language = Language.English;
			if (!Symbols.FacebookLocaleCode.TryGetValue(fbLocale, out language))
			{
				return Language.English;
			}
			return language;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00015714 File Offset: 0x00013914
		public static Country GetCountryFromFBLocale(string fbLocale)
		{
			Country country = Country.USA;
			if (!Symbols.CountryCode.TryGetValue(fbLocale, out country))
			{
				return Country.USA;
			}
			return country;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0001573C File Offset: 0x0001393C
		public static Hashtable LoadStrings(Language locale, string database)
		{
			Localizer.Current = locale;
			string oldLanguageCode = Localizer.GetOldLanguageCode(locale);
			string text = "Languages/" + oldLanguageCode + "/" + database;
			TextAsset textAsset = (TextAsset)Assets.Load(text, typeof(TextAsset));
			if (textAsset != null)
			{
				string @string = Encoding.GetString(textAsset.bytes);
				Hashtable hashtable = Localizer.LoadStringsInternal(@string);
				Debug.Log(string.Concat(new object[] { "Localizer loaded ", hashtable.Count, " strings for database ", database }), new object[0]);
				Assets.Unload(textAsset);
				return hashtable;
			}
			Debug.LogWarning(string.Concat(new object[] { "Failed to load local: ", locale, " for database ", database }), new object[0]);
			return null;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00015818 File Offset: 0x00013A18
		public static bool HasString(string id)
		{
			Dictionary<string, string> strings = Localizer._strings;
			bool flag;
			lock (strings)
			{
				flag = Localizer._strings.ContainsKey(id);
			}
			return flag;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0001586C File Offset: 0x00013A6C
		public static bool GetString(string id, out string value)
		{
			if (string.IsNullOrEmpty(id))
			{
				Debug.LogError("empty or null string id", new object[0]);
				value = "MS_NULL";
				return false;
			}
			if (Localizer.ShowStringIds)
			{
				value = id;
				return true;
			}
			Dictionary<string, string> strings = Localizer._strings;
			lock (strings)
			{
				if (Localizer._strings.TryGetValue(id, out value))
				{
					return true;
				}
			}
			Debug.LogWarning("Missing String (" + id + ") ", new object[0]);
			value = "MS_" + id;
			return false;
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00015924 File Offset: 0x00013B24
		public static string GetString(string id)
		{
			string text;
			Localizer.GetString(id, out text);
			return text;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0001593C File Offset: 0x00013B3C
		public static LocStatus GetStatus(string id)
		{
			Dictionary<string, string> strings = Localizer._strings;
			lock (strings)
			{
				LocStatus locStatus;
				if (Localizer._status.TryGetValue(id, out locStatus))
				{
					return locStatus;
				}
			}
			return LocStatus.Missing;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001599C File Offset: 0x00013B9C
		public static Color GetColor(string id)
		{
			switch (Localizer.GetStatus(id))
			{
			case LocStatus.Missing:
				return Color.red;
			case LocStatus.Placeholder:
				return Color.yellow;
			case LocStatus.For_Translation:
				return Color.yellow;
			case LocStatus.Translated:
				return Color.blue;
			}
			return Color.white;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000159F0 File Offset: 0x00013BF0
		public static string Format(string id, params object[] args)
		{
			if (Localizer.ShowStringIds)
			{
				return Localizer.GetString(id);
			}
			return string.Format(Localizer._provider, Localizer.GetString(id), args);
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00015A20 File Offset: 0x00013C20
		private static Hashtable LoadStringsInternal(string data)
		{
			LocFile locFile = new LocFile(Localizer._strings, Localizer._status);
			return locFile.Read(data);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00015A44 File Offset: 0x00013C44
		public static string FormatTimeHundredthsSeconds(int totalHundredthsSeconds)
		{
			int num = Mathf.FloorToInt((float)(totalHundredthsSeconds / 100));
			int num2 = totalHundredthsSeconds - totalHundredthsSeconds * 100;
			int num3 = Mathf.FloorToInt((float)(num / 60));
			return string.Concat(new string[]
			{
				(num3 >= 10 || num3 < 0) ? string.Empty : "0",
				(num3 <= 0) ? string.Empty : (num3.ToString() + "+"),
				(num >= 10 || num < 0 || num3 <= 0) ? string.Empty : "0",
				num.ToString(),
				":",
				((totalHundredthsSeconds % 100 >= 10) ? (string.Empty + totalHundredthsSeconds % 100) : "0").ToString()
			});
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00015B30 File Offset: 0x00013D30
		public static string FormatTime(int totalSeconds, bool showSeconds)
		{
			int num = Mathf.FloorToInt((float)(totalSeconds / 3600));
			int num2 = totalSeconds - num * 3600;
			int num3 = Mathf.FloorToInt((float)(num2 / 60));
			string text = ((num <= 0) ? string.Empty : (num.ToString() + ":")) + ((num3 >= 10 || num3 < 0 || num <= 0) ? string.Empty : "0") + num3.ToString();
			if (showSeconds)
			{
				text = text + ":" + ((totalSeconds % 60 >= 10) ? string.Empty : "0") + (totalSeconds % 60).ToString();
			}
			return text;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00015BF0 File Offset: 0x00013DF0
		public static string FormatNumber(float value, bool removeDecimal)
		{
			if (Localizer._culture == null)
			{
				Localizer._culture = new CultureInfo("en-US");
			}
			string text = string.Format(Localizer._culture, "{0:N}", new object[] { value });
			if (removeDecimal)
			{
				int num = text.IndexOf('.');
				if (num >= 0)
				{
					return text.Substring(0, num);
				}
			}
			return text;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00015C58 File Offset: 0x00013E58
		public static string FormatDuration(int seconds, bool showSeconds)
		{
			string text = string.Empty;
			showSeconds = showSeconds || seconds < 60;
			if (seconds >= 86400)
			{
				int num = seconds / 86400;
				if (num > 1)
				{
					text += string.Format("{0} days ", num);
				}
				else
				{
					text += "1 day ";
				}
				seconds %= 86400;
			}
			if (seconds >= 3600)
			{
				int num2 = seconds / 3600;
				if (num2 > 1)
				{
					text += string.Format("{0} hours ", num2);
				}
				else
				{
					text += "1 hour ";
				}
				seconds %= 3600;
			}
			if (seconds >= 60)
			{
				int num3 = seconds / 60;
				if (num3 > 1)
				{
					text += string.Format("{0} minutes ", num3);
				}
				else
				{
					text += "1 minute ";
				}
				seconds %= 60;
			}
			if (seconds > 0 && showSeconds)
			{
				if (seconds > 1)
				{
					text += string.Format("{0} seconds ", seconds);
				}
				else
				{
					text += "1 second";
				}
			}
			return text.Trim();
		}

		// Token: 0x04000280 RID: 640
		private const int SecondsInMin = 60;

		// Token: 0x04000281 RID: 641
		private const int SecondsInHour = 3600;

		// Token: 0x04000282 RID: 642
		private const int SecondsInDay = 86400;

		// Token: 0x04000283 RID: 643
		public static bool ShowStatuses = false;

		// Token: 0x04000284 RID: 644
		public static bool ShowStringIds = false;

		// Token: 0x04000285 RID: 645
		public static bool ShowLongestStrings = false;

		// Token: 0x04000286 RID: 646
		private static Dictionary<string, string> _strings = new Dictionary<string, string>();

		// Token: 0x04000287 RID: 647
		public static Dictionary<string, LocStatus> _status = new Dictionary<string, LocStatus>();

		// Token: 0x04000288 RID: 648
		private static Localizer.FormatProvider _provider = new Localizer.FormatProvider();

		// Token: 0x04000289 RID: 649
		private static CultureInfo _culture = null;

		// Token: 0x0200007C RID: 124
		private class FormatProvider : IFormatProvider, ICustomFormatter
		{
			// Token: 0x06000442 RID: 1090 RVA: 0x00015DA0 File Offset: 0x00013FA0
			public object GetFormat(Type formatType)
			{
				return this;
			}

			// Token: 0x06000443 RID: 1091 RVA: 0x00015DA4 File Offset: 0x00013FA4
			public string Format(string format, object arg, IFormatProvider formatProvider)
			{
				string text = string.Empty;
				if (arg != null)
				{
					text = arg.ToString();
				}
				else
				{
					text = "null";
				}
				if (text.StartsWith("ID_"))
				{
					text = Localizer.GetString(text);
				}
				return text;
			}
		}
	}
}
