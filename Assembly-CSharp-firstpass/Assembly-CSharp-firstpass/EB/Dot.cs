using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB
{
	// Token: 0x02000065 RID: 101
	public static class Dot
	{
		// Token: 0x0600039F RID: 927 RVA: 0x000118CC File Offset: 0x0000FACC
		public static object Find(string name, object obj)
		{
			if (string.IsNullOrEmpty(name) || obj == null)
			{
				return obj;
			}
			string text = name;
			string text2 = string.Empty;
			int num = name.IndexOf('.');
			if (num != -1)
			{
				text = name.Substring(0, num);
				text2 = name.Substring(num + 1);
			}
			int num2 = -1;
			int num3 = text.IndexOf('[');
			if (num3 != -1)
			{
				int num4 = text.IndexOf(']', num3 + 1);
				if (num4 != -1)
				{
					string text3 = text.Substring(num3 + 1, num4 - num3 - 1);
					if (!int.TryParse(text3, out num2))
					{
						num2 = -1;
						Debug.LogError("invalid index: " + text3, new object[0]);
						return null;
					}
					text = text.Substring(0, num3);
				}
				if (!string.IsNullOrEmpty(text) && obj is Hashtable)
				{
					Hashtable hashtable = (Hashtable)obj;
					obj = hashtable[text];
				}
				if (num2 >= 0 && obj is ArrayList)
				{
					ArrayList arrayList = (ArrayList)obj;
					if (num2 < arrayList.Count)
					{
						obj = arrayList[num2];
					}
					else
					{
						obj = null;
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (obj is Hashtable)
				{
					Hashtable hashtable2 = (Hashtable)obj;
					obj = hashtable2[text];
				}
				else if (obj is ArrayList && int.TryParse(text, out num2))
				{
					ArrayList arrayList2 = (ArrayList)obj;
					if (num2 < 0 || num2 >= arrayList2.Count)
					{
						Debug.LogWarning(string.Concat(new object[] { "EB.Dot.Find > out of array bounds [index ", num2, " vs. arr size ", arrayList2.Count, "], stopping" }), new object[0]);
						return null;
					}
					obj = arrayList2[num2];
				}
			}
			return Dot.Find(text2, obj);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00011AA8 File Offset: 0x0000FCA8
		public static object DeepCopy(object source, object dest)
		{
			if (source is Hashtable)
			{
				Hashtable hashtable = (Hashtable)source;
				Hashtable hashtable2 = (Hashtable)dest;
				foreach (object obj in hashtable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					object value = dictionaryEntry.Value;
					if (hashtable2.ContainsKey(dictionaryEntry.Key))
					{
						hashtable2[dictionaryEntry.Key] = Dot.DeepCopy(value, hashtable2[dictionaryEntry.Key]);
					}
					else
					{
						hashtable2.Add(dictionaryEntry.Key, dictionaryEntry.Value);
					}
				}
			}
			else
			{
				dest = source;
			}
			return dest;
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00011B88 File Offset: 0x0000FD88
		public static ArrayList Array(string name, object obj, ArrayList defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null && obj2 is ArrayList)
			{
				return (ArrayList)obj2;
			}
			return defaultValue;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00011BB8 File Offset: 0x0000FDB8
		public static List<T> List<T>(string name, object obj, List<T> defaultValue) where T : Dot.IDotListItem
		{
			ArrayList arrayList = Dot.Array(name, obj, null);
			if (arrayList != null)
			{
				List<T> list = new List<T>();
				foreach (object obj2 in arrayList)
				{
					Hashtable hashtable = (Hashtable)obj2;
					T t = (T)((object)Activator.CreateInstance(typeof(T), new object[] { hashtable }));
					if (t.IsValid)
					{
						list.Add(t);
					}
				}
				return list;
			}
			return defaultValue;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00011C70 File Offset: 0x0000FE70
		public static Hashtable Object(string name, object obj, Hashtable defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null && obj2 is Hashtable)
			{
				return (Hashtable)obj2;
			}
			return defaultValue;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00011CA0 File Offset: 0x0000FEA0
		public static string String(string name, object obj, string defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				return obj2.ToString();
			}
			return defaultValue;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00011CC4 File Offset: 0x0000FEC4
		public static T Enum<T>(string name, object obj, T defaultValue) where T : struct, IConvertible
		{
			if (!typeof(T).IsEnum)
			{
				throw new ArgumentException("T must be an enumerated type");
			}
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				try
				{
					return (T)((object)global::System.Enum.Parse(typeof(T), obj2.ToString(), true));
				}
				catch
				{
					return defaultValue;
				}
				return defaultValue;
			}
			return defaultValue;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00011D50 File Offset: 0x0000FF50
		public static int Integer(string name, object obj, int defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				int num = 0;
				if (int.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00011D84 File Offset: 0x0000FF84
		public static uint UInteger(string name, object obj, uint defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				uint num = 0U;
				if (uint.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00011DB8 File Offset: 0x0000FFB8
		public static long Long(string name, object obj, long defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				long num = 0L;
				if (long.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00011DEC File Offset: 0x0000FFEC
		public static float Single(string name, object obj, float defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				float num = 0f;
				if (float.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00011E24 File Offset: 0x00010024
		public static double Double(string name, object obj, float defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				double num = 0.0;
				if (double.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return (double)defaultValue;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00011E60 File Offset: 0x00010060
		public static bool Bool(string name, object obj, bool defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				bool flag = false;
				if (bool.TryParse(obj2.ToString(), out flag))
				{
					return flag;
				}
			}
			return defaultValue;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00011E94 File Offset: 0x00010094
		public static Color Colour(string name, object obj, Color defaultValue)
		{
			Hashtable hashtable = Dot.Object(name, obj, null);
			if (hashtable != null)
			{
				Color white = Color.white;
				white.r = (float)Dot.Integer("r", hashtable, 255) / 255f;
				white.g = (float)Dot.Integer("g", hashtable, 255) / 255f;
				white.b = (float)Dot.Integer("b", hashtable, 255) / 255f;
				white.a = Dot.Single("a", hashtable, 1f);
				return white;
			}
			string text = Dot.String(name, obj, null);
			if (text != null && text.StartsWith("rgba(") && text.EndsWith(")"))
			{
				string text2 = text.Substring(5, text.Length - 6);
				string[] array = text2.Split(new char[] { ',' });
				int num;
				int num2;
				int num3;
				float num4;
				if (array.Length == 4 && int.TryParse(array[0], out num) && int.TryParse(array[1], out num2) && int.TryParse(array[2], out num3) && float.TryParse(array[3], out num4))
				{
					Color white2 = Color.white;
					white2.r = (float)num / 255f;
					white2.g = (float)num2 / 255f;
					white2.b = (float)num3 / 255f;
					white2.a = num4;
					return white2;
				}
			}
			return defaultValue;
		}

		// Token: 0x02000066 RID: 102
		public interface IDotListItem
		{
			// Token: 0x17000047 RID: 71
			// (get) Token: 0x060003AD RID: 941
			bool IsValid { get; }
		}
	}
}
