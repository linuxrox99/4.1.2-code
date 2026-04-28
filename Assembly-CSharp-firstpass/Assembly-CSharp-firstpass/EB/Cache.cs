using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace EB
{
	// Token: 0x02000050 RID: 80
	public static class Cache
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000337 RID: 823 RVA: 0x00010848 File Offset: 0x0000EA48
		private static string CacheFolder
		{
			get
			{
				return Path.Combine(Application.temporaryCachePath, "asset_cache");
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0001085C File Offset: 0x0000EA5C
		private static IEnumerator SaveToCache(string url, WWW www)
		{
			while (!www.isDone)
			{
				yield return 1;
			}
			byte[] bytes = null;
			try
			{
				if (string.IsNullOrEmpty(www.error))
				{
					bytes = www.bytes;
				}
			}
			catch
			{
			}
			if (bytes != null)
			{
				Cache.SaveToCache(url, bytes);
			}
			Cache._ActivelyLoading.Remove(www);
			bool dispose = Cache._DisposeOnRelease.Remove(www);
			if (dispose)
			{
				www.Dispose();
			}
			yield break;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0001088C File Offset: 0x0000EA8C
		private static void SaveToCache(string url, byte[] bytes)
		{
			try
			{
				if (!Directory.Exists(Cache.CacheFolder))
				{
					Directory.CreateDirectory(Cache.CacheFolder);
				}
				string cacheFile = Cache.GetCacheFile(url);
				File.WriteAllBytes(cacheFile, bytes);
				Debug.Log("Cached asset: {0}->{1}", new object[] { url, cacheFile });
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to write to cache folder! url:{0}, ex:{1}", new object[] { url, ex });
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00010918 File Offset: 0x0000EB18
		private static string GetCacheFile(string url)
		{
			string extension = Path.GetExtension(url);
			int num = Hash.StringHash(url);
			return Path.Combine(Cache.CacheFolder, num + extension);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0001094C File Offset: 0x0000EB4C
		public static WWW LoadFromCacheOrDownload(string url, out bool disposable)
		{
			disposable = true;
			if (url.StartsWith("jar:"))
			{
				return new WWW(url);
			}
			Uri uri = new Uri();
			if (!uri.Parse(url))
			{
				Debug.LogError("LoadFromCacheOrDownload Parse Failed {0}", new object[] { url });
				return null;
			}
			if (uri.Scheme == "file")
			{
				return new WWW(url);
			}
			string cacheFile = Cache.GetCacheFile(url);
			if (File.Exists(cacheFile))
			{
				Debug.Log("Loading {0} from Cache {1}", new object[] { url, cacheFile });
				string text = "file://" + cacheFile;
				return new WWW(text);
			}
			WWW www = new WWW(url);
			disposable = false;
			Debug.Log("Loading to Cache {0}", new object[] { url });
			Cache._ActivelyLoading.Add(www);
			Coroutines.Run(Cache.SaveToCache(url, www));
			return www;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00010A2C File Offset: 0x0000EC2C
		public static void DisposeOnComplete(WWW www)
		{
			if (www != null)
			{
				if (!Cache._ActivelyLoading.Contains(www))
				{
					Debug.Log("Cache Not Using Dispose", new object[0]);
					www.Dispose();
				}
				else
				{
					Debug.Log("Cache Is Loading Defer Dispose", new object[0]);
					Cache._DisposeOnRelease.Add(www);
				}
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00010A88 File Offset: 0x0000EC88
		public static void Precache(string url)
		{
			bool flag = false;
			Debug.Log("Precaching {0}", new object[] { url });
			Cache.LoadFromCacheOrDownload(url, out flag);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00010AB4 File Offset: 0x0000ECB4
		private static IEnumerator DoPreCache(string url, Action<string> cb)
		{
			bool disposable = false;
			WWW www = Cache.LoadFromCacheOrDownload(url, out disposable);
			yield return www;
			yield return 1;
			string fileName = Cache.GetCacheFile(url);
			if (File.Exists(fileName))
			{
				string cachedPath = "file://" + fileName;
				cb(cachedPath);
			}
			else
			{
				cb(url);
			}
			yield break;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00010AE4 File Offset: 0x0000ECE4
		public static Coroutine Precache(string url, Action<string> cb)
		{
			return Coroutines.Run(Cache.DoPreCache(url, cb));
		}

		// Token: 0x040001E0 RID: 480
		private static List<WWW> _ActivelyLoading = new List<WWW>();

		// Token: 0x040001E1 RID: 481
		private static List<WWW> _DisposeOnRelease = new List<WWW>();
	}
}
