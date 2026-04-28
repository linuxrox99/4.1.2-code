using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB
{
	// Token: 0x02000075 RID: 117
	public static class Loader
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x000148A4 File Offset: 0x00012AA4
		public static string Folder
		{
			get
			{
				return "android/";
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x000148AC File Offset: 0x00012AAC
		public static string DataPath
		{
			get
			{
				if (string.IsNullOrEmpty(Loader._dataPath))
				{
					if (Application.isWebPlayer)
					{
						Hashtable hashtable = QueryString.Parse(Application.srcValue);
						if (hashtable.ContainsKey("datapath"))
						{
							Loader._dataPath = string.Concat(new object[]
							{
								hashtable["datapath"].ToString(),
								Version.GetChangeList(),
								"/",
								Loader.Folder
							});
							Debug.Log("Datapath New: " + Loader._dataPath, new object[0]);
						}
						else
						{
							Loader._dataPath = Application.dataPath + "/" + Loader.Folder;
							Debug.Log("Datapath Old: " + Loader._dataPath, new object[0]);
						}
					}
					else if (Application.platform == RuntimePlatform.Android)
					{
						Loader._dataPath = "jar:file://" + Application.dataPath + "!/assets/";
					}
					else if (Application.platform == RuntimePlatform.IPhonePlayer)
					{
						Loader._dataPath = "file://" + Application.dataPath + "/" + Loader.Folder;
					}
					else if (Application.platform == RuntimePlatform.OSXPlayer)
					{
						Loader._dataPath = "file://" + Application.dataPath + "/../../" + Loader.Folder;
					}
					else
					{
						Loader._dataPath = "file://" + Application.dataPath + "/../" + Loader.Folder;
					}
				}
				return Loader._dataPath;
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00014A30 File Offset: 0x00012C30
		public static void OverridePath(string dp)
		{
			Loader._dataPath = dp;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00014A38 File Offset: 0x00012C38
		public static void OverridePath(string pack, string path)
		{
			Loader._packs[pack] = path;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00014A48 File Offset: 0x00012C48
		public static string GetBaseURL(string pack)
		{
			string empty = string.Empty;
			if (Loader._packs.TryGetValue(pack, out empty))
			{
				return empty;
			}
			return Loader.DataPath + pack + "/";
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00014A80 File Offset: 0x00012C80
		public static WWW Load(string pack, string path)
		{
			string text = Loader.GetBaseURL(pack) + path;
			if (Loader.CanUseCache)
			{
				Debug.Log("Loading " + text + " from cache", new object[0]);
				return WWW.LoadFromCacheOrDownload(text, 1);
			}
			Debug.Log("Loading " + text, new object[0]);
			return new WWW(text);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00014AE4 File Offset: 0x00012CE4
		public static string GetBundlePath(string bundleId)
		{
			string text = string.Empty;
			string text2 = bundleId;
			int num = bundleId.LastIndexOf('/');
			if (num >= 0)
			{
				text = bundleId.Substring(0, num + 1);
				text2 = bundleId.Substring(num + 1);
			}
			return string.Format("{0}bundle_{1}.assetbundle", text, text2);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00014B2C File Offset: 0x00012D2C
		public static WWW LoadBundle(string pack, string bundleId)
		{
			string bundlePath = Loader.GetBundlePath(bundleId);
			return Loader.Load(pack, bundlePath);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00014B48 File Offset: 0x00012D48
		public static WWW LoadScene(string pack, string name)
		{
			string text = string.Format("scene_{0}.assetbundle", name);
			return Loader.Load(pack, text);
		}

		// Token: 0x0400023E RID: 574
		public static bool CanUseCache = false;

		// Token: 0x0400023F RID: 575
		private static string _dataPath = string.Empty;

		// Token: 0x04000240 RID: 576
		private static Dictionary<string, string> _packs = new Dictionary<string, string>();
	}
}
