using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000089 RID: 137
	public static class SecurePrefs
	{
		// Token: 0x06000492 RID: 1170 RVA: 0x000170C8 File Offset: 0x000152C8
		private static string GetKey(string key)
		{
			return key;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x000170CC File Offset: 0x000152CC
		private static byte[] Get(string key)
		{
			string @string = PlayerPrefs.GetString(SecurePrefs.GetKey(key), string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				return SignedRequest.Parse(@string, SecurePrefs.Key);
			}
			return null;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00017104 File Offset: 0x00015304
		private static void Set(string key, byte[] data)
		{
			if (data != null)
			{
				PlayerPrefs.SetString(SecurePrefs.GetKey(key), SignedRequest.Stringify(data, SecurePrefs.Key));
			}
			else
			{
				PlayerPrefs.DeleteKey(SecurePrefs.GetKey(key));
			}
			SecurePrefs.Save();
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00017138 File Offset: 0x00015338
		public static void Save()
		{
			PlayerPrefs.Save();
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00017140 File Offset: 0x00015340
		public static void DeleteKey(params string[] keys)
		{
			foreach (string text in keys)
			{
				PlayerPrefs.DeleteKey(SecurePrefs.GetKey(text));
			}
			SecurePrefs.Save();
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00017178 File Offset: 0x00015378
		public static int GetInt(string key, int defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return BitConverter.ToInt32(array, 0);
			}
			return defaultValue;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001719C File Offset: 0x0001539C
		public static void SetInt(string key, int value)
		{
			SecurePrefs.Set(key, BitConverter.GetBytes(value));
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000171AC File Offset: 0x000153AC
		public static float GetFloat(string key, float defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return BitConverter.ToSingle(array, 0);
			}
			return defaultValue;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000171D0 File Offset: 0x000153D0
		public static void SetFloat(string key, float value)
		{
			SecurePrefs.Set(key, BitConverter.GetBytes(value));
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x000171E0 File Offset: 0x000153E0
		public static string GetString(string key, string defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return Encoding.GetString(array);
			}
			return defaultValue;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00017204 File Offset: 0x00015404
		public static void SetString(string key, string value)
		{
			SecurePrefs.Set(key, Encoding.GetBytes(value));
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00017214 File Offset: 0x00015414
		public static object GetJSON(string key)
		{
			string @string = SecurePrefs.GetString(key, string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				return JSON.Parse(@string);
			}
			return null;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00017240 File Offset: 0x00015440
		public static string SetJSON(string key, object json)
		{
			string text = JSON.Stringify(json);
			SecurePrefs.SetString(key, text);
			return text;
		}

		// Token: 0x0400029F RID: 671
		public static Hmac Key = Hmac.Sha1(Crypto.CreateKey("3498=32wcqeDS#!wfad93r2/3tf"));
	}
}
