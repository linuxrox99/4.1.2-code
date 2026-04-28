using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Collections;
using UnityEngine;

// Token: 0x02000091 RID: 145
public class TexturePoolManager : MonoBehaviour
{
	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060004BD RID: 1213 RVA: 0x000180C4 File Offset: 0x000162C4
	public static TexturePoolManager Instance
	{
		get
		{
			return TexturePoolManager._this;
		}
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x000180CC File Offset: 0x000162CC
	private void Awake()
	{
		TexturePoolManager._this = this;
	}

	// Token: 0x060004BF RID: 1215 RVA: 0x000180D4 File Offset: 0x000162D4
	private void Start()
	{
		base.StartCoroutine(this.UpdateTexturePoolManager());
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x000180E4 File Offset: 0x000162E4
	private IEnumerator UpdateTexturePoolManager()
	{
		for (;;)
		{
			if (this._loads.Count > 0 && this._concurrentRequests < 4)
			{
				string textureName = this._loads.Dequeue();
				TexturePoolManager.TextureInfo info = this.GetTextureInfo(textureName);
				if (info != null && info.texture == null)
				{
					this._concurrentRequests++;
					base.StartCoroutine(this.ProcessNextTexture(info));
				}
			}
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x00018100 File Offset: 0x00016300
	private TexturePoolManager.TextureInfo GetTextureInfo(string textureName)
	{
		foreach (TexturePoolManager.TextureInfo textureInfo in this._all)
		{
			if (textureInfo.textureName == textureName)
			{
				return textureInfo;
			}
		}
		return null;
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x0001817C File Offset: 0x0001637C
	private void Print()
	{
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x00018180 File Offset: 0x00016380
	private void Evict(string nextTextureToLoad = "")
	{
		List<TexturePoolManager.TextureInfo> list = new List<TexturePoolManager.TextureInfo>();
		foreach (TexturePoolManager.TextureInfo textureInfo in this._all)
		{
			if (textureInfo.refCount <= 0 && textureInfo.textureName != nextTextureToLoad)
			{
				list.Add(textureInfo);
			}
		}
		if (list.Count > 48)
		{
			list.Sort(delegate(TexturePoolManager.TextureInfo ti1, TexturePoolManager.TextureInfo ti2)
			{
				if (ti1.size != ti2.size)
				{
					return ti2.size - ti1.size;
				}
				if (ti1.time > ti2.time)
				{
					return 1;
				}
				if (ti1.time < ti2.time)
				{
					return -1;
				}
				return 0;
			});
			this.Print();
			int num = list.Count - 48;
			int num2 = 0;
			while (num2 < list.Count && num2 < num)
			{
				TexturePoolManager.TextureInfo textureInfo2 = list[num2];
				global::UnityEngine.Object.Destroy(textureInfo2.texture);
				this._all.Remove(textureInfo2);
				this._evictions++;
				num2++;
			}
		}
		if (this._evictions >= 16)
		{
			this._evictions = 0;
		}
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x000182B4 File Offset: 0x000164B4
	public static string GetUrl(string texture)
	{
		if (texture.StartsWith("http://") || texture.StartsWith("https://") || texture.StartsWith("file://"))
		{
			return texture;
		}
		return Assets.FindDiskAsset(texture);
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x000182FC File Offset: 0x000164FC
	private IEnumerator ProcessNextTexture(TexturePoolManager.TextureInfo info)
	{
		string url = TexturePoolManager.GetUrl(info.textureName);
		this.Evict(url);
		WWW textureLoader = null;
		bool disposable = true;
		for (int i = 0; i < 5; i++)
		{
			textureLoader = Cache.LoadFromCacheOrDownload(url, out disposable);
			if (textureLoader == null)
			{
				break;
			}
			yield return textureLoader;
			if (string.IsNullOrEmpty(textureLoader.error))
			{
				break;
			}
			if (url.StartsWith("file://"))
			{
				break;
			}
			global::EB.Debug.LogWarning("COULD NOT FIND TEXTURE: " + url, new object[0]);
			yield return new WaitForSeconds(0.5f * (float)i);
		}
		if (Application.isEditor)
		{
			yield return new WaitForSeconds(0.15f);
		}
		if (textureLoader != null && string.IsNullOrEmpty(textureLoader.error))
		{
			info.texture = textureLoader.textureNonReadable;
			info.texture.wrapMode = TextureWrapMode.Clamp;
			info.texture.name = info.textureName;
			info.DoCallbacks();
		}
		else
		{
			info.DoCallbacks();
		}
		if (textureLoader != null)
		{
			if (disposable)
			{
				textureLoader.Dispose();
			}
			else
			{
				Cache.DisposeOnComplete(textureLoader);
			}
		}
		this._concurrentRequests--;
		yield break;
	}

	// Token: 0x060004C6 RID: 1222 RVA: 0x00018328 File Offset: 0x00016528
	public void ClearPool(bool forceGarbageCollect = false)
	{
		foreach (TexturePoolManager.TextureInfo textureInfo in this._all)
		{
			global::UnityEngine.Object.Destroy(textureInfo.texture);
		}
		this._all.Clear();
		this._evictions = 0;
		if (forceGarbageCollect && Assets.RequiresUnloadAssets())
		{
			Assets.UnloadUnusedAssets();
		}
	}

	// Token: 0x060004C7 RID: 1223 RVA: 0x000183BC File Offset: 0x000165BC
	public void ReleaseTexture(string textureName)
	{
		if (string.IsNullOrEmpty(textureName))
		{
			return;
		}
		TexturePoolManager.TextureInfo textureInfo = this.GetTextureInfo(textureName);
		if (textureInfo != null)
		{
			textureInfo.refCount--;
		}
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x000183F4 File Offset: 0x000165F4
	public void LoadTexture(string textureName, MonoBehaviour obj, global::EB.Action<Texture2D> cb)
	{
		this.LoadTexture(textureName, SafeAction.Wrap<Texture2D>(obj, cb));
	}

	// Token: 0x060004C9 RID: 1225 RVA: 0x00018404 File Offset: 0x00016604
	private void LoadTexture(string textureName, global::EB.Action<Texture2D> cb)
	{
		if (string.IsNullOrEmpty(textureName))
		{
			global::EB.Debug.LogWarning("Attempt to load empty texture.", new object[0]);
			return;
		}
		TexturePoolManager.TextureInfo textureInfo = this.GetTextureInfo(textureName);
		if (textureInfo != null)
		{
			textureInfo.refCount++;
			textureInfo.time = global::UnityEngine.Time.realtimeSinceStartup;
			if (textureInfo.texture != null)
			{
				if (cb != null)
				{
					cb(textureInfo.texture);
				}
			}
			else
			{
				textureInfo.callbacks.Add(cb);
				this._loads.Add(textureName);
			}
			return;
		}
		textureInfo = new TexturePoolManager.TextureInfo();
		textureInfo.textureName = textureName;
		textureInfo.refCount = 1;
		textureInfo.time = global::UnityEngine.Time.realtimeSinceStartup;
		textureInfo.callbacks.Add(cb);
		this._all.Add(textureInfo);
		this._loads.Add(textureName);
	}

	// Token: 0x040002AC RID: 684
	private const int kMaxConcurrentRequests = 4;

	// Token: 0x040002AD RID: 685
	private const int kPoolSize = 48;

	// Token: 0x040002AE RID: 686
	private const int kGCAfterEvictions = 16;

	// Token: 0x040002AF RID: 687
	private static TexturePoolManager _this;

	// Token: 0x040002B0 RID: 688
	private int _concurrentRequests;

	// Token: 0x040002B1 RID: 689
	private int _evictions;

	// Token: 0x040002B2 RID: 690
	private List<TexturePoolManager.TextureInfo> _all = new List<TexturePoolManager.TextureInfo>();

	// Token: 0x040002B3 RID: 691
	private global::EB.Collections.Queue<string> _loads = new global::EB.Collections.Queue<string>();

	// Token: 0x02000092 RID: 146
	private class TextureInfo
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00018540 File Offset: 0x00016740
		public int size
		{
			get
			{
				if (this.texture != null)
				{
					return this.texture.width * this.texture.height;
				}
				return 0;
			}
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00018578 File Offset: 0x00016778
		public void DoCallbacks()
		{
			while (this.callbacks.Count > 0)
			{
				global::EB.Action<Texture2D> action = this.callbacks[this.callbacks.Count - 1];
				this.callbacks.RemoveAt(this.callbacks.Count - 1);
				if (action != null)
				{
					action(this.texture);
				}
			}
		}

		// Token: 0x040002B5 RID: 693
		public string textureName;

		// Token: 0x040002B6 RID: 694
		public Texture2D texture;

		// Token: 0x040002B7 RID: 695
		public float time;

		// Token: 0x040002B8 RID: 696
		public List<global::EB.Action<Texture2D>> callbacks = new List<global::EB.Action<Texture2D>>();

		// Token: 0x040002B9 RID: 697
		public int refCount;
	}
}
