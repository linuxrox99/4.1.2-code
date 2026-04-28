using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200004B RID: 75
internal class CoreAssets : MonoBehaviour
{
	// Token: 0x17000036 RID: 54
	// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000EBE4 File Offset: 0x0000CDE4
	public static CoreAssets Instance
	{
		get
		{
			if (CoreAssets._this == null)
			{
				GameObject gameObject = new GameObject("_Assets");
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				CoreAssets._this = gameObject.AddComponent<CoreAssets>();
			}
			return CoreAssets._this;
		}
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x0000EC2C File Offset: 0x0000CE2C
	private int IndexOf(string path)
	{
		for (int i = 0; i < this.Loaded.Count; i++)
		{
			if (this.Loaded[i].path == path)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x0000EC74 File Offset: 0x0000CE74
	private int IndexOf(global::UnityEngine.Object asset)
	{
		for (int i = 0; i < this.Loaded.Count; i++)
		{
			if (this.Loaded[i].asset == asset)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x0000ECBC File Offset: 0x0000CEBC
	public global::UnityEngine.Object Find(string path)
	{
		int num = this.IndexOf(path);
		if (num >= 0)
		{
			CoreAssets.Info info = this.Loaded[num];
			info.refCount++;
			return info.asset;
		}
		return null;
	}

	// Token: 0x060002CA RID: 714 RVA: 0x0000ECFC File Offset: 0x0000CEFC
	private void OnDestroy()
	{
		this.Loaded.Clear();
	}

	// Token: 0x060002CB RID: 715 RVA: 0x0000ED0C File Offset: 0x0000CF0C
	public void Add(string path, global::UnityEngine.Object asset, AssetSource source)
	{
		int num = this.IndexOf(path);
		if (num == -1)
		{
			num = this.Loaded.Count;
			this.Loaded.Add(new CoreAssets.Info
			{
				path = path,
				asset = asset,
				source = source
			});
		}
		else
		{
			global::EB.Debug.LogError("Error: loaded asset more than once for path " + path, new object[0]);
		}
		this.Loaded[num].refCount++;
	}

	// Token: 0x060002CC RID: 716 RVA: 0x0000ED90 File Offset: 0x0000CF90
	public bool Unload(global::UnityEngine.Object asset)
	{
		int num = this.IndexOf(asset);
		if (num >= 0)
		{
			CoreAssets.Info info = this.Loaded[num];
			info.refCount--;
			if (info.refCount == 0)
			{
				this.Unload(num);
				return true;
			}
		}
		return false;
	}

	// Token: 0x060002CD RID: 717 RVA: 0x0000EDDC File Offset: 0x0000CFDC
	public bool Unload(string name)
	{
		int num = this.IndexOf(name);
		if (num >= 0)
		{
			CoreAssets.Info info = this.Loaded[num];
			info.refCount--;
			if (info.refCount == 0)
			{
				this.Unload(num);
				return true;
			}
		}
		return false;
	}

	// Token: 0x060002CE RID: 718 RVA: 0x0000EE28 File Offset: 0x0000D028
	private void Unload(int index)
	{
		CoreAssets.Info info = this.Loaded[index];
		if (info.asset != null)
		{
			AssetSource source = info.source;
			if (source != AssetSource.Resources)
			{
				if (source != AssetSource.Bundle)
				{
				}
			}
			else if (!(info.asset is GameObject))
			{
				Resources.UnloadAsset(info.asset);
			}
			info.asset = null;
		}
		this.Loaded[index] = this.Loaded[this.Loaded.Count - 1];
		this.Loaded.RemoveAt(this.Loaded.Count - 1);
	}

	// Token: 0x040001CD RID: 461
	public List<CoreAssets.Info> Loaded = new List<CoreAssets.Info>();

	// Token: 0x040001CE RID: 462
	private static CoreAssets _this;

	// Token: 0x0200004C RID: 76
	[global::System.Serializable]
	public class Info
	{
		// Token: 0x040001CF RID: 463
		public string path;

		// Token: 0x040001D0 RID: 464
		public global::UnityEngine.Object asset;

		// Token: 0x040001D1 RID: 465
		public int refCount;

		// Token: 0x040001D2 RID: 466
		public AssetSource source;
	}
}
