using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using EB.TestFlight;
using UnityEngine;

namespace EB
{
	// Token: 0x02000045 RID: 69
	public static class Assets
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000D8C8 File Offset: 0x0000BAC8
		public static bool BundleCacheServerEnabled
		{
			get
			{
				return Assets.CurrentBundleMode == Assets.DevBundleType.BundleServer && !string.IsNullOrEmpty(Assets.BundleCacheServerAddress);
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000D8E4 File Offset: 0x0000BAE4
		private static void ReadBuildConfig()
		{
			if (!Debug.isDebugBuild)
			{
				Assets._currentBundleMode = Assets.DevBundleType.StandardBundles;
				Assets._bundleCacheServerAddress = string.Empty;
			}
			else
			{
				TextAsset textAsset = Assets.Load<TextAsset>("BuildConfig");
				if (textAsset != null && textAsset.text != null)
				{
					Hashtable hashtable = (Hashtable)JSON.Parse(textAsset.text);
					Assets._currentBundleMode = (Assets.DevBundleType)Dot.Integer("BundleMode", hashtable, 1);
					if (Debug.isDebugBuild && Assets._currentBundleMode == Assets.DevBundleType.BundleServer)
					{
						Assets._bundleCacheServerAddress = Dot.String("BundleServerAddress", hashtable, string.Empty);
					}
					else
					{
						Assets._bundleCacheServerAddress = string.Empty;
					}
				}
				else
				{
					Debug.LogWarning("Wasn't able to read bundle mode. Defaulting to NoBundles, No BundleServerAddress", new object[0]);
					Assets._currentBundleMode = Assets.DevBundleType.NoBundles;
					Assets._bundleCacheServerAddress = string.Empty;
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600027B RID: 635 RVA: 0x0000D9B4 File Offset: 0x0000BBB4
		public static Assets.DevBundleType CurrentBundleMode
		{
			get
			{
				if (Assets._currentBundleMode == Assets.DevBundleType.Unset)
				{
					Assets.ReadBuildConfig();
				}
				return Assets._currentBundleMode;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000D9CC File Offset: 0x0000BBCC
		public static string BundleCacheServerAddress
		{
			get
			{
				if (Assets._bundleCacheServerAddress == null)
				{
					Assets.ReadBuildConfig();
				}
				return Assets._bundleCacheServerAddress;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000D9E4 File Offset: 0x0000BBE4
		public static string ContentVersion
		{
			get
			{
				string text = string.Empty;
				List<string> list = new List<string>();
				foreach (string text2 in Assets._packs.Keys)
				{
					list.Add(text2);
				}
				list.Sort();
				foreach (string text3 in list)
				{
					Assets.AssetPack assetPack = Assets._packs[text3];
					text += string.Format("/{0}:{1}", assetPack.id, assetPack.version);
				}
				return text;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000DADC File Offset: 0x0000BCDC
		public static string[] Scenes
		{
			get
			{
				string[] array = new string[Assets._scenes.Count];
				Assets._scenes.Keys.CopyTo(array, 0);
				Array.Sort<string>(array);
				return array;
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000DB14 File Offset: 0x0000BD14
		public static string FindDiskAsset(string path)
		{
			int num = path.IndexOfAny(new char[] { '/', '\\' });
			string text = path;
			if (num >= 0)
			{
				text = path.Substring(0, num);
			}
			foreach (KeyValuePair<string, Assets.AssetPack> keyValuePair in Assets._packs)
			{
				ArrayList arrayList = Dot.Array(text, keyValuePair.Value.folders, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						string text2 = (string)obj;
						if (text2.StartsWith(path))
						{
							return Loader.GetBaseURL(keyValuePair.Key) + text2;
						}
					}
				}
			}
			Debug.LogWarning("Failed to find asset for path " + path, new object[0]);
			return string.Empty;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000DC58 File Offset: 0x0000BE58
		public static string AssetName(string path)
		{
			path = path.Replace('\\', '/').ToLower();
			return Hash.StringHash(path).ToString();
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000DC84 File Offset: 0x0000BE84
		public static void AddDlcPacks(string[] packs)
		{
			foreach (string text in packs)
			{
				Assets._dlcPacks.Add(text);
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000DCB8 File Offset: 0x0000BEB8
		public static bool HasDLCPack(string packName)
		{
			return Assets._dlcPacks.Contains(packName);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000DCC8 File Offset: 0x0000BEC8
		public static bool HasPack(string packName)
		{
			return Assets._packs.ContainsKey(packName);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000DCD8 File Offset: 0x0000BED8
		public static Coroutine LoadPacks(bool mount, Action<bool> cb)
		{
			return Assets.StartCoroutine(Assets.DoLoadPacks(mount, cb));
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000DCE8 File Offset: 0x0000BEE8
		private static IEnumerator DoLoadPacks(bool mount, Action<bool> cb)
		{
			string dataPath = Loader.DataPath;
			string text = string.Empty;
			while (string.IsNullOrEmpty(text))
			{
				string tocPath = dataPath + "packs.txt";
				WWW www = new WWW(tocPath);
				yield return www;
				if (www.error == null)
				{
					text = www.text;
				}
				else
				{
					Debug.LogError(string.Concat(new string[] { "Failed to load pack at path ", tocPath, " DID YOU BUNDLE? (", www.error, ")" }), new object[0]);
				}
			}
			ArrayList packs = (ArrayList)JSON.Parse(text);
			if (packs == null)
			{
				Debug.LogError("FATAL: Failed to decode packs toc!: " + text, new object[0]);
				yield break;
			}
			foreach (string pack in Assets._dlcPacks)
			{
				yield return Assets.LoadPack(pack.ToString());
			}
			foreach (object pack2 in packs)
			{
				yield return Assets.LoadPack(pack2.ToString());
			}
			if (mount)
			{
				Dictionary<string, int> hashes = new Dictionary<string, int>();
				foreach (Assets.AssetPack pack3 in Assets._packs.Values)
				{
					foreach (Assets.AssetBundleInfo bundle in pack3.bundles)
					{
						string id = Path.GetFileNameWithoutExtension(Loader.GetBundlePath(bundle.id));
						hashes[id] = bundle.hash;
					}
				}
				if (dataPath.StartsWith("jar:"))
				{
					bool done = false;
					bool success = false;
					string filename = dataPath.Split(new char[] { '!' })[0].Replace("jar:file://", string.Empty);
					JarExtractor.ExtractAssetBundles(filename, hashes, delegate(bool s)
					{
						done = true;
						success = s;
					});
					while (!done)
					{
						Thread.Sleep(TimeSpan.FromMilliseconds(50.0));
						yield return 1;
					}
					if (!success)
					{
						cb(false);
						yield break;
					}
				}
				foreach (Assets.AssetPack pack4 in Assets._packs.Values)
				{
					yield return Assets.StartCoroutine(Assets.DoLoadBundles(pack4.bundles, true));
				}
			}
			cb(true);
			yield break;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000DD18 File Offset: 0x0000BF18
		public static Coroutine LoadPack(string name)
		{
			return Assets.StartCoroutine(Assets.DoLoadPack(name));
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000DD28 File Offset: 0x0000BF28
		private static IEnumerator DoLoadPack(string name)
		{
			Assets.AssetPack pack = null;
			if (Assets._packs.TryGetValue(name, out pack))
			{
				Debug.Log("pack already loaded skipping " + name, new object[0]);
				yield break;
			}
			pack = new Assets.AssetPack();
			pack.id = name;
			pack.folder = Loader.GetBaseURL(name);
			string text = string.Empty;
			while (string.IsNullOrEmpty(text))
			{
				string tocPath = pack.folder + "toc.txt";
				WWW www = new WWW(tocPath);
				yield return www;
				if (www.error == null)
				{
					text = www.text;
				}
				else
				{
					Debug.LogError("Failed to load toc at path " + tocPath, new object[0]);
				}
			}
			Assets._packs[name] = pack;
			Hashtable toc = (Hashtable)JSON.Parse(text);
			if (toc == null)
			{
				Debug.LogError("FATAL: Failed to decode asset toc!: " + text, new object[0]);
				yield break;
			}
			Hashtable scenes = Dot.Object("scenes", toc, new Hashtable());
			foreach (object obj in scenes)
			{
				DictionaryEntry entry = (DictionaryEntry)obj;
				string id = entry.Key.ToString();
				ArrayList list = (ArrayList)entry.Value;
				foreach (object obj2 in list)
				{
					string scene = (string)obj2;
					Assets.AssetSceneInfo sceneInfo = new Assets.AssetSceneInfo();
					sceneInfo.pack = pack;
					sceneInfo.id = id;
					Assets._scenes.Add(scene, sceneInfo);
				}
			}
			pack.folders = Dot.Object("folders", toc, new Hashtable());
			Hashtable bundles = Dot.Object("bundles", toc, new Hashtable());
			pack.version = Dot.String("version", toc, string.Empty);
			pack.bundles = new List<Assets.AssetBundleInfo>();
			Assets._uncompressed = Dot.Bool("uncompressed", toc, false);
			ArrayList defaultPaths = new ArrayList();
			foreach (object obj3 in bundles)
			{
				DictionaryEntry entry2 = (DictionaryEntry)obj3;
				Hashtable bundle = (Hashtable)entry2.Value;
				Assets.AssetBundleInfo info = new Assets.AssetBundleInfo();
				info.pack = pack;
				info.id = entry2.Key.ToString();
				info.parent = Dot.String("parent", bundle, string.Empty);
				info.paths = (string[])Dot.Array("paths", bundle, defaultPaths).ToArray(typeof(string));
				info.size = Dot.Long("size", bundle, 0L);
				info.hash = Dot.Integer("hash", bundle, 0);
				info.onDemand = Dot.Bool("onDemand", bundle, false);
				Assets._bundles.Add(info.id, info);
				foreach (string path in info.paths)
				{
					if (Assets._pathToBundle.ContainsKey(path))
					{
						Debug.LogError(string.Format("Path collision: {0} is in {1} and in {2} ", path, info.id, Assets._pathToBundle[path].id), new object[0]);
					}
					Assets._pathToBundle[path] = info;
				}
				pack.bundles.Add(info);
			}
			Debug.Log("Loaded " + Assets._bundles.Count + " bundles", new object[0]);
			Debug.Log("Loaded " + Assets._pathToBundle.Count + " assets", new object[0]);
			Debug.Log(name + " Version: " + pack.version, new object[0]);
			yield break;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000DD4C File Offset: 0x0000BF4C
		public static AsyncOperation ProcessDeferedUnloads(bool runCleanup = true)
		{
			if (Assets._unloads.Count == 0)
			{
				return Assets._cleanupTask;
			}
			bool flag = false;
			int i = 0;
			while (i < Assets._unloads.Count)
			{
				Assets.AssetBundleInfo assetBundleInfo = Assets._unloads[i];
				if (!assetBundleInfo.isLoaded || !assetBundleInfo.unload)
				{
					Assets._unloads.RemoveAt(i);
				}
				else if (assetBundleInfo.asyncLoadingCount == 0)
				{
					Debug.Log("***** UNLOADING BUNDLE: " + assetBundleInfo.id, new object[0]);
					assetBundleInfo.bundle.Unload(false);
					global::UnityEngine.Object.DestroyImmediate(assetBundleInfo.bundle, true);
					assetBundleInfo.bundle = null;
					Assets._unloads.RemoveAt(i);
					flag = true;
				}
				else
				{
					Debug.LogWarning(string.Concat(new object[] { "Waiting for bundle to stop loading: ", assetBundleInfo.id, " count:", assetBundleInfo.asyncLoadingCount }), new object[0]);
					i++;
				}
			}
			if (flag && runCleanup)
			{
				Assets.UnloadUnusedAssets();
			}
			return Assets._cleanupTask;
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000DE68 File Offset: 0x0000C068
		public static AsyncOperation FlushAllAndUnload()
		{
			CoreAssets.Instance.Loaded.Clear();
			return Assets.UnloadUnusedAssets();
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000DE80 File Offset: 0x0000C080
		public static AsyncOperation UnloadUnusedAssets()
		{
			if (Assets._cleanupTask == null || Assets._cleanupTask.isDone)
			{
				Debug.Log("Running cleanup task", new object[0]);
				Assets._cleanupTask = Resources.UnloadUnusedAssets();
			}
			return Assets._cleanupTask;
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000DEC8 File Offset: 0x0000C0C8
		private static Assets.AssetBundleInfo GetBundleInfo(string id)
		{
			Assets.AssetBundleInfo assetBundleInfo = null;
			if (Assets._bundles.TryGetValue(id.ToLower(), out assetBundleInfo))
			{
				return assetBundleInfo;
			}
			return null;
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000DEF4 File Offset: 0x0000C0F4
		private static Coroutine StartCoroutine(IEnumerator co)
		{
			return Coroutines.Run(co);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000DEFC File Offset: 0x0000C0FC
		private static void GatherBundleLoadList(Assets.AssetBundleInfo info, List<Assets.AssetBundleInfo> loadList)
		{
			if (!info.isLoaded)
			{
				if (!string.IsNullOrEmpty(info.parent))
				{
					Assets.AssetBundleInfo bundleInfo = Assets.GetBundleInfo(info.parent);
					Assets.GatherBundleLoadList(bundleInfo, loadList);
				}
				if (!loadList.Contains(info))
				{
					Debug.Log("Need to load: " + info.id, new object[0]);
					loadList.Add(info);
				}
			}
			else if (info.unload)
			{
				Debug.LogError("********************** WARNING: skipping unload of " + info.id + " because it was requested to load again", new object[0]);
				info.unload = false;
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000DF9C File Offset: 0x0000C19C
		private static void PrintBundleLoadList(List<Assets.AssetBundleInfo> loadList)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("Dumping bundle load list... {0}", loadList.Count);
			foreach (Assets.AssetBundleInfo assetBundleInfo in loadList)
			{
				stringBuilder.AppendFormat("\tloaded bundleInfo : {0}, {1}", assetBundleInfo.id, assetBundleInfo.isLoaded);
			}
			Debug.Log(stringBuilder.ToString(), new object[0]);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000E044 File Offset: 0x0000C244
		private static void PrintBundleList()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("DUMPING BUNDLE LIST...{0}\n", Assets._bundles.Count);
			int num = 0;
			foreach (KeyValuePair<string, Assets.AssetBundleInfo> keyValuePair in Assets._bundles)
			{
				stringBuilder.AppendFormat("\tbundle [{1}] : {0}\n", keyValuePair.Key, ++num);
			}
			Debug.Log(stringBuilder.ToString(), new object[0]);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000E0F4 File Offset: 0x0000C2F4
		private static IEnumerator DoLoadBundle(string id)
		{
			Assets.AssetBundleInfo info = Assets.GetBundleInfo(id);
			if (info == null)
			{
				Debug.LogError("ERROR: Bundle \"" + id + "\" does not exist! ", new object[0]);
				yield break;
			}
			info.unload = false;
			if (info.isLoaded)
			{
				yield break;
			}
			List<Assets.AssetBundleInfo> loadList = new List<Assets.AssetBundleInfo>();
			Assets.GatherBundleLoadList(info, loadList);
			yield return Assets.StartCoroutine(Assets.DoLoadBundles(loadList, false));
			yield break;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000E118 File Offset: 0x0000C318
		private static WWW GetWWW(Assets.AssetBundleInfo info)
		{
			WWW www = null;
			if (Assets._www.TryGetValue(info.id, out www) && www.isDone && www.error != null)
			{
				Debug.LogError("WWW error: " + www.error, new object[0]);
				info.retry++;
				www.Dispose();
				www = null;
				if (info.retry == 5)
				{
					Assets.FatalLoadError(info);
				}
			}
			if (www == null)
			{
				if (Assets._www.Count >= 2)
				{
					return null;
				}
				www = Loader.LoadBundle(info.pack.id, info.id);
				Assets._www[info.id] = www;
			}
			return www;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000E1D8 File Offset: 0x0000C3D8
		private static void FatalLoadError(Assets.AssetBundleInfo info)
		{
			Debug.LogError("Something went VERY WRONG loading bundle: " + info.id, new object[0]);
			Assets._fatalLoadError = true;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000E1FC File Offset: 0x0000C3FC
		private static IEnumerator DoLoadBundles(List<Assets.AssetBundleInfo> loadList, bool canOnDemand = false)
		{
			bool done = false;
			do
			{
				done = true;
				foreach (Assets.AssetBundleInfo info in loadList)
				{
					info.unload = false;
					if (!info.isLoaded)
					{
						done = false;
						if (string.IsNullOrEmpty(info.parent) || Assets.IsBundleLoaded(info.parent))
						{
							if (Assets._uncompressed)
							{
								string path = Loader.GetBaseURL(info.pack.id) + Loader.GetBundlePath(info.id);
								if (path.StartsWith("file://"))
								{
									path = path.Replace("file://", string.Empty);
									Debug.Log("Loading uncompressed bundle at: " + path, new object[0]);
									info.bundle = AssetBundle.CreateFromFile(path);
									if (!info.isLoaded)
									{
										Assets.FatalLoadError(info);
										break;
									}
									info.bundle.name = info.id;
									global::UnityEngine.Object.DontDestroyOnLoad(info.bundle);
									continue;
								}
								else if (path.StartsWith("jar:"))
								{
									Debug.Log("Trying to load from Jar: " + path, new object[0]);
									path = path.Replace("jar:file://", string.Empty);
									string[] parts = path.Split(new char[] { '!' });
									if (parts.Length == 2)
									{
										string jarPath = parts[0];
										string filePath = parts[1];
										if (filePath.StartsWith("/"))
										{
											filePath = filePath.Substring(1);
										}
										string outputPath = Path.Combine(Application.persistentDataPath, Path.GetFileName(filePath));
										bool success = false;
										yield return Assets.StartCoroutine(JarExtractor.SyncLoadFromJar(jarPath, filePath, info.size, outputPath, info.hash, delegate(bool s)
										{
											success = s;
										}));
										if (success)
										{
											info.bundle = AssetBundle.CreateFromFile(outputPath);
										}
										if (!info.isLoaded)
										{
											Assets.FatalLoadError(info);
											break;
										}
										Debug.Log("Successfully Loaded from " + outputPath, new object[0]);
										info.bundle.name = info.id;
										global::UnityEngine.Object.DontDestroyOnLoad(info.bundle);
										continue;
									}
								}
							}
							WWW www = Assets.GetWWW(info);
							if (www != null && www.isDone)
							{
								info.bundle = www.assetBundle;
								www.Dispose();
								Assets._www.Remove(info.id);
								if (!info.isLoaded)
								{
									Assets.FatalLoadError(info);
									break;
								}
								info.bundle.name = info.id;
								global::UnityEngine.Object.DontDestroyOnLoad(info.bundle);
								Debug.Log("***** BUNDLE LOADED : '{0}', size: {1}", new object[] { info.id, info.size });
							}
						}
					}
				}
				yield return new WaitForFixedUpdate();
			}
			while (!done && !Assets._fatalLoadError);
			while (Assets._fatalLoadError)
			{
				yield return new WaitForFixedUpdate();
			}
			yield break;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000E220 File Offset: 0x0000C420
		public static Coroutine WaitForIdle()
		{
			return Assets.StartCoroutine(Assets.DoWaitForIdle());
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000E22C File Offset: 0x0000C42C
		private static IEnumerator DoWaitForIdle()
		{
			while (Assets._www.Count > 0)
			{
				yield return new WaitForFixedUpdate();
			}
			yield break;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000E240 File Offset: 0x0000C440
		public static bool IsBundleLoaded(string id)
		{
			Assets.AssetBundleInfo bundleInfo = Assets.GetBundleInfo(id);
			return bundleInfo != null && bundleInfo.isLoaded;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000E264 File Offset: 0x0000C464
		public static Coroutine LoadBundle(string id)
		{
			return Assets.StartCoroutine(Assets.DoLoadBundle(id));
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000E274 File Offset: 0x0000C474
		public static void UnloadBundle(string id)
		{
			Assets.AssetBundleInfo bundleInfo = Assets.GetBundleInfo(id);
			Assets.UnloadBundle(bundleInfo);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000E290 File Offset: 0x0000C490
		private static void UnloadBundle(Assets.AssetBundleInfo info)
		{
			if (info != null && info.isLoaded)
			{
				info.unload = true;
				Assets._unloads.Remove(info);
				Assets._unloads.Add(info);
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000E2D4 File Offset: 0x0000C4D4
		public static Coroutine LoadBundleFromResourcePath(string path)
		{
			Assets.AssetBundleInfo assetBundleInfo = null;
			string text = path.ToLower();
			if (Assets._pathToBundle.TryGetValue(text, out assetBundleInfo))
			{
				return Assets.LoadBundle(assetBundleInfo.id);
			}
			return null;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000E30C File Offset: 0x0000C50C
		public static void UnloadBundleFromResourcePath(string path)
		{
			Assets.AssetBundleInfo assetBundleInfo = null;
			string text = path.ToLower();
			if (Assets._pathToBundle.TryGetValue(text, out assetBundleInfo))
			{
				Assets.UnloadBundle(assetBundleInfo);
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000E33C File Offset: 0x0000C53C
		public static Coroutine ForceLoadLevel(string sceneName)
		{
			return Assets.StartCoroutine(Assets._LoadScene(sceneName, false, true));
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000E34C File Offset: 0x0000C54C
		public static Coroutine LoadLevel(string sceneName)
		{
			return Assets.StartCoroutine(Assets._LoadScene(sceneName, false, false));
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000E35C File Offset: 0x0000C55C
		public static Coroutine ForceLoadLevelAdditive(string sceneName)
		{
			return Assets.StartCoroutine(Assets._LoadScene(sceneName, true, true));
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000E36C File Offset: 0x0000C56C
		public static Coroutine LoadLevelAdditive(string sceneName)
		{
			return Assets.StartCoroutine(Assets._LoadScene(sceneName, true, false));
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000E37C File Offset: 0x0000C57C
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000E384 File Offset: 0x0000C584
		public static string CurrentScene { get; private set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000E38C File Offset: 0x0000C58C
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000E394 File Offset: 0x0000C594
		public static bool IsLoadingScene { get; private set; }

		// Token: 0x060002A4 RID: 676 RVA: 0x0000E39C File Offset: 0x0000C59C
		private static IEnumerator _LoadScene(string sceneName, bool additive, bool forceLoad)
		{
			Plugin.Checkpoint("Loading scene : " + sceneName);
			while (Assets.IsLoadingScene)
			{
				yield return 1;
			}
			if (Assets.CurrentScene == sceneName && !forceLoad)
			{
				yield break;
			}
			Assets.IsLoadingScene = true;
			AssetBundle bundle = null;
			Assets.AssetSceneInfo sceneInfo = null;
			if (Assets._scenes.TryGetValue(sceneName, out sceneInfo))
			{
				int retry = 0;
				while (bundle == null)
				{
					WWW www = Loader.LoadScene(sceneInfo.pack.id, sceneInfo.id);
					yield return www;
					if (!string.IsNullOrEmpty(www.error))
					{
						Debug.LogError("Failed to load bundle " + sceneName + " " + www.error, new object[0]);
						int num;
						retry = (num = retry) + 1;
						if (num == 5)
						{
							Debug.LogError("FATAL: can't load bundle for scene " + sceneName, new object[0]);
							Assets._fatalLoadError = true;
							while (Assets._fatalLoadError)
							{
								yield return new WaitForFixedUpdate();
							}
						}
					}
					else
					{
						bundle = www.assetBundle;
						Debug.Log("***** SCENE LOADED : '{0}', size: {1}", new object[] { sceneName, www.size });
					}
				}
			}
			if (additive)
			{
				AsyncOperation async = Application.LoadLevelAdditiveAsync(sceneName);
				while (!async.isDone)
				{
					yield return async;
				}
			}
			else
			{
				AsyncOperation async2 = Application.LoadLevelAsync(sceneName);
				while (!async2.isDone)
				{
					yield return async2;
				}
			}
			Assets.CurrentScene = sceneName;
			if (bundle != null)
			{
				bundle.Unload(false);
				global::UnityEngine.Object.DestroyImmediate(bundle, true);
				Assets.FixupEditorMaterials();
			}
			if (Assets.RequiresUnloadAssets())
			{
				yield return Assets.UnloadUnusedAssets();
			}
			Assets.IsLoadingScene = false;
			yield break;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000E3DC File Offset: 0x0000C5DC
		public static void FixupEditorMaterials(GameObject obj)
		{
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000E3E0 File Offset: 0x0000C5E0
		public static void FixupEditorMaterials()
		{
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000E3E4 File Offset: 0x0000C5E4
		public static bool RequiresUnloadAssets()
		{
			return true;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000E3E8 File Offset: 0x0000C5E8
		private static Texture MissingTexture
		{
			get
			{
				if (Assets._missingTexture == null)
				{
					Assets._missingTexture = new Texture2D(2, 2);
					Assets._missingTexture.wrapMode = TextureWrapMode.Repeat;
					Assets._missingTexture.filterMode = FilterMode.Point;
					Assets._missingTexture.SetPixel(0, 0, Color.green);
					Assets._missingTexture.SetPixel(1, 1, Color.green);
					Assets._missingTexture.SetPixel(1, 0, Color.magenta);
					Assets._missingTexture.SetPixel(0, 1, Color.magenta);
					Assets._missingTexture.Apply();
				}
				return Assets._missingTexture;
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000E47C File Offset: 0x0000C67C
		public static List<string> GetLoadedAssets()
		{
			List<string> list = new List<string>();
			for (int i = 0; i < CoreAssets.Instance.Loaded.Count; i++)
			{
				list.Add(CoreAssets.Instance.Loaded[i].path);
			}
			return list;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000E4CC File Offset: 0x0000C6CC
		public static bool Unload(string path)
		{
			return CoreAssets.Instance.Unload(path.ToLower());
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000E4E0 File Offset: 0x0000C6E0
		public static bool Unload(global::UnityEngine.Object asset)
		{
			return CoreAssets.Instance.Unload(asset);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000E4F0 File Offset: 0x0000C6F0
		private static void Track(string path, global::UnityEngine.Object obj, AssetSource src)
		{
			if (obj != null)
			{
				CoreAssets.Instance.Add(path, obj, src);
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000E50C File Offset: 0x0000C70C
		private static global::UnityEngine.Object Find(string path)
		{
			return CoreAssets.Instance.Find(path);
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000E51C File Offset: 0x0000C71C
		private static GameObject MissingObject
		{
			get
			{
				if (Assets._missingObject == null)
				{
					Assets._missingObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					Assets._missingObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
					Assets._missingObject.renderer.material.shader = Shader.Find("Diffuse");
					Assets._missingObject.renderer.material.mainTexture = Assets.MissingTexture;
					global::UnityEngine.Object.Destroy(Assets._missingObject.GetComponent<BoxCollider>());
				}
				return Assets._missingObject;
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000E5B4 File Offset: 0x0000C7B4
		public static global::UnityEngine.Object ReturnType(global::UnityEngine.Object asset, Type type)
		{
			if (asset == null)
			{
				return null;
			}
			if (type.IsInstanceOfType(asset))
			{
				return asset;
			}
			if (asset is GameObject)
			{
				GameObject gameObject = (GameObject)asset;
				if (type.IsSubclassOf(typeof(Component)))
				{
					return gameObject.GetComponent(type);
				}
			}
			return null;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000E610 File Offset: 0x0000C810
		public static T Load<T>(string path) where T : global::UnityEngine.Object
		{
			return Assets.Load(path, typeof(T), false) as T;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000E630 File Offset: 0x0000C830
		public static T Load<T>(string path, bool bReturnSurrogate) where T : global::UnityEngine.Object
		{
			return Assets.Load(path, typeof(T), bReturnSurrogate) as T;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000E650 File Offset: 0x0000C850
		public static global::UnityEngine.Object Load(string path)
		{
			return Assets.Load<global::UnityEngine.Object>(path, false);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000E65C File Offset: 0x0000C85C
		public static global::UnityEngine.Object Load(string path, bool bReturnSurrogate)
		{
			return Assets.Load<global::UnityEngine.Object>(path, bReturnSurrogate);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000E668 File Offset: 0x0000C868
		public static global::UnityEngine.Object Load(string path, Type type)
		{
			return Assets.Load(path, type, false);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000E674 File Offset: 0x0000C874
		public static global::UnityEngine.Object Load(string path, Type type, bool bReturnSurrogate)
		{
			string text = path.ToLower();
			global::UnityEngine.Object @object = Assets.Find(text);
			if (@object != null)
			{
				return Assets.ReturnType(@object, type);
			}
			Assets.AssetBundleInfo assetBundleInfo = null;
			if (!Assets._pathToBundle.TryGetValue(text, out assetBundleInfo))
			{
				@object = Resources.Load(path, type);
				if (@object == null)
				{
					if (bReturnSurrogate)
					{
						@object = Assets.ReturnType(Assets.MissingObject, type);
					}
					if (@object == null)
					{
					}
				}
				else
				{
					Assets.Track(text, @object, AssetSource.Resources);
				}
				if (@object == null)
				{
					Debug.LogError("Can not find bundle or asset at requested path: {0}", new object[] { path });
				}
				return @object;
			}
			if (!assetBundleInfo.isLoaded)
			{
				Debug.LogError(string.Concat(new string[] { "ERROR: object at path ", path, " exists in bundle ", assetBundleInfo.id, " but the bundle isn't loaded" }), new object[0]);
				return null;
			}
			string text2 = Assets.AssetName(text);
			global::UnityEngine.Object object2 = assetBundleInfo.bundle.Load(text2, type);
			if (object2 != null)
			{
				Assets.Track(text, object2, AssetSource.Bundle);
				return Assets.ReturnType(object2, type);
			}
			Debug.LogError("Failed to load " + text + " from bundle " + assetBundleInfo.id, new object[0]);
			return null;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000E7B8 File Offset: 0x0000C9B8
		public static global::UnityEngine.Object[] LoadAllBundle(string id)
		{
			Assets.AssetBundleInfo bundleInfo = Assets.GetBundleInfo(id);
			if (bundleInfo != null && bundleInfo.isLoaded)
			{
				return bundleInfo.bundle.LoadAll();
			}
			Debug.LogError("Failed to load all bundle : " + bundleInfo, new object[0]);
			return new global::UnityEngine.Object[0];
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000E808 File Offset: 0x0000CA08
		public static Coroutine LoadBundleAssetsAndUnload(string id)
		{
			return Assets.StartCoroutine(Assets.DoLoadBundleAssetsAndUnload(id));
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000E818 File Offset: 0x0000CA18
		private static IEnumerator DoLoadBundleAssetsAndUnload(string id)
		{
			yield return Assets.LoadBundle(id);
			foreach (KeyValuePair<string, Assets.AssetBundleInfo> kvp in Assets._pathToBundle)
			{
				if (kvp.Value.id == id)
				{
					Assets.Load(kvp.Key);
				}
			}
			Assets.UnloadBundle(id);
			yield return Assets.ProcessDeferedUnloads(true);
			yield break;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000E83C File Offset: 0x0000CA3C
		public static global::UnityEngine.Object[] LoadAll(string path, Type type)
		{
			List<global::UnityEngine.Object> list = new List<global::UnityEngine.Object>();
			foreach (global::UnityEngine.Object @object in Resources.LoadAll(path, type))
			{
				string text = (path + "/" + @object.name).ToLower();
				global::UnityEngine.Object object2 = Assets.Find(text);
				if (object2 != null)
				{
					list.Add(object2);
				}
				else
				{
					Assets.Track(text, @object, AssetSource.Resources);
					list.Add(@object);
				}
			}
			string text2 = path.ToLower();
			foreach (KeyValuePair<string, Assets.AssetBundleInfo> keyValuePair in Assets._pathToBundle)
			{
				if (keyValuePair.Value.isLoaded && keyValuePair.Key.StartsWith(text2))
				{
					global::UnityEngine.Object object3 = Assets.Load(keyValuePair.Key, type, false);
					if (object3 != null)
					{
						list.Add(object3);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000E968 File Offset: 0x0000CB68
		public static Coroutine LoadMultiAsync(string[] paths, Type type, Action<global::UnityEngine.Object[]> callback)
		{
			return Assets.StartCoroutine(Assets.DoLoadMultiAsync(paths, type, callback));
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000E978 File Offset: 0x0000CB78
		private static IEnumerator DoLoadMultiAsync(string[] paths, Type type, Action<global::UnityEngine.Object[]> callback)
		{
			List<Assets.AssetBundleInfo> loadList = new List<Assets.AssetBundleInfo>();
			foreach (string path in paths)
			{
				string path_lower = path.ToLower();
				Assets.AssetBundleInfo info = null;
				if (Assets._pathToBundle.TryGetValue(path_lower, out info))
				{
					Assets.GatherBundleLoadList(info, loadList);
				}
			}
			if (loadList.Count > 0)
			{
				yield return Assets.StartCoroutine(Assets.DoLoadBundles(loadList, false));
			}
			global::UnityEngine.Object[] objectList = new global::UnityEngine.Object[paths.Length];
			for (int i = 0; i < paths.Length; i++)
			{
				yield return Assets.LoadAsync(paths[i], type, delegate(global::UnityEngine.Object asset)
				{
					objectList[i] = asset;
				});
			}
			if (callback != null)
			{
				callback(objectList);
			}
			yield break;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000E9B8 File Offset: 0x0000CBB8
		public static Coroutine LoadAsync(string path, Type type, Action<global::UnityEngine.Object> callback)
		{
			return Assets.StartCoroutine(Assets.DoLoadAsync(path, type, callback));
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000E9C8 File Offset: 0x0000CBC8
		private static IEnumerator DoLoadAsync(string path, Type type, Action<global::UnityEngine.Object> callback)
		{
			global::UnityEngine.Object asset = null;
			Assets.AssetBundleInfo info = null;
			string path_lower = path.ToLower();
			asset = Assets.Find(path_lower);
			if (asset != null)
			{
				asset = Assets.ReturnType(asset, type);
			}
			else if (Assets._pathToBundle.TryGetValue(path_lower, out info))
			{
				Debug.Log("loading asset sync from '" + path + "' exists in bundle " + info.id, new object[0]);
				info.asyncLoadingCount++;
				info.unload = false;
				if (!info.isLoaded)
				{
					Debug.Log(path_lower + " requires bundle " + info.id + " to be loaded", new object[0]);
					yield return Assets.LoadBundle(info.id);
				}
				string assetName = Assets.AssetName(path_lower);
				AssetBundleRequest async = info.bundle.LoadAsync(assetName, type);
				yield return async;
				if (info.isLoaded)
				{
					asset = async.asset;
					if (asset == null)
					{
						Debug.LogError("Failed to load " + path_lower + " from bundle " + info.id, new object[0]);
					}
					else
					{
						Assets.Track(path_lower, asset, AssetSource.Bundle);
					}
				}
				info.asyncLoadingCount--;
			}
			else
			{
				asset = Resources.Load(path, type);
				if (asset != null)
				{
					Assets.Track(path_lower, asset, AssetSource.Resources);
				}
			}
			if (callback != null)
			{
				callback(asset);
			}
			yield break;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000EA08 File Offset: 0x0000CC08
		public static bool Exists(string path)
		{
			string text = path.ToLower();
			Assets.AssetBundleInfo assetBundleInfo = null;
			return Assets._pathToBundle.TryGetValue(text, out assetBundleInfo) || Resources.Load(path) != null;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000EA40 File Offset: 0x0000CC40
		public static void PrintLoadedBundles()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("Bundles Loaded List Total : {0}\n", Assets._bundles.Values.Count);
			int num = 0;
			List<string> list = new List<string>();
			foreach (Assets.AssetBundleInfo assetBundleInfo in Assets._bundles.Values)
			{
				if (assetBundleInfo.isLoaded)
				{
					stringBuilder.AppendFormat("\tloaded bundle [{0}]: {1} - {2}\n", ++num, assetBundleInfo.id, assetBundleInfo.hash);
				}
			}
			num = 0;
			foreach (Assets.AssetBundleInfo assetBundleInfo2 in Assets._bundles.Values)
			{
				if (!assetBundleInfo2.isLoaded)
				{
					stringBuilder.AppendFormat("\tNOT loaded bundle [{0}]: {1} - {2}\n", ++num, assetBundleInfo2.id, assetBundleInfo2.hash);
				}
			}
			Debug.Log(stringBuilder.ToString(), new object[0]);
		}

		// Token: 0x040001A1 RID: 417
		private const int kMaxWWW = 2;

		// Token: 0x040001A2 RID: 418
		private const bool DefaultSurrogate = false;

		// Token: 0x040001A3 RID: 419
		private static string _bundleCacheServerAddress = null;

		// Token: 0x040001A4 RID: 420
		private static Assets.DevBundleType _currentBundleMode = Assets.DevBundleType.Unset;

		// Token: 0x040001A5 RID: 421
		private static Dictionary<string, Assets.AssetBundleInfo> _bundles = new Dictionary<string, Assets.AssetBundleInfo>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040001A6 RID: 422
		private static Dictionary<string, Assets.AssetBundleInfo> _pathToBundle = new Dictionary<string, Assets.AssetBundleInfo>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040001A7 RID: 423
		private static Dictionary<string, WWW> _www = new Dictionary<string, WWW>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040001A8 RID: 424
		private static Dictionary<string, Assets.AssetPack> _packs = new Dictionary<string, Assets.AssetPack>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040001A9 RID: 425
		private static Dictionary<string, Assets.AssetSceneInfo> _scenes = new Dictionary<string, Assets.AssetSceneInfo>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x040001AA RID: 426
		private static List<Assets.AssetBundleInfo> _unloads = new List<Assets.AssetBundleInfo>();

		// Token: 0x040001AB RID: 427
		private static AsyncOperation _cleanupTask = null;

		// Token: 0x040001AC RID: 428
		private static bool _uncompressed = false;

		// Token: 0x040001AD RID: 429
		private static GameObject _missingObject;

		// Token: 0x040001AE RID: 430
		private static Texture2D _missingTexture;

		// Token: 0x040001AF RID: 431
		private static List<string> _dlcPacks = new List<string>();

		// Token: 0x040001B0 RID: 432
		private static bool _fatalLoadError = false;

		// Token: 0x02000046 RID: 70
		public enum DevBundleType
		{
			// Token: 0x040001B4 RID: 436
			Unset = -1,
			// Token: 0x040001B5 RID: 437
			BundleServer,
			// Token: 0x040001B6 RID: 438
			NoBundles,
			// Token: 0x040001B7 RID: 439
			StandardBundles
		}

		// Token: 0x02000047 RID: 71
		private class AssetPack
		{
			// Token: 0x040001B8 RID: 440
			public string id;

			// Token: 0x040001B9 RID: 441
			public string folder;

			// Token: 0x040001BA RID: 442
			public string version;

			// Token: 0x040001BB RID: 443
			public List<Assets.AssetBundleInfo> bundles;

			// Token: 0x040001BC RID: 444
			public Hashtable folders;
		}

		// Token: 0x02000048 RID: 72
		private class AssetBundleInfo
		{
			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000EBB4 File Offset: 0x0000CDB4
			public bool isLoaded
			{
				get
				{
					return this.bundle != null;
				}
			}

			// Token: 0x040001BD RID: 445
			public Assets.AssetPack pack;

			// Token: 0x040001BE RID: 446
			public AssetBundle bundle;

			// Token: 0x040001BF RID: 447
			public string id;

			// Token: 0x040001C0 RID: 448
			public int retry;

			// Token: 0x040001C1 RID: 449
			public bool onDemand;

			// Token: 0x040001C2 RID: 450
			public string[] paths;

			// Token: 0x040001C3 RID: 451
			public string parent;

			// Token: 0x040001C4 RID: 452
			public long size;

			// Token: 0x040001C5 RID: 453
			public int asyncLoadingCount;

			// Token: 0x040001C6 RID: 454
			public bool unload;

			// Token: 0x040001C7 RID: 455
			public int hash;
		}

		// Token: 0x02000049 RID: 73
		private class AssetSceneInfo
		{
			// Token: 0x040001C8 RID: 456
			public Assets.AssetPack pack;

			// Token: 0x040001C9 RID: 457
			public string id;
		}
	}
}
