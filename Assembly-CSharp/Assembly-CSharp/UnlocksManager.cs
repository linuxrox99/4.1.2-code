using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200035C RID: 860
public class UnlocksManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x1700031E RID: 798
	// (get) Token: 0x06001A78 RID: 6776 RVA: 0x000B5664 File Offset: 0x000B3864
	// (set) Token: 0x06001A79 RID: 6777 RVA: 0x000B566C File Offset: 0x000B386C
	public static UnlocksManager Instance { get; private set; }

	// Token: 0x06001A7A RID: 6778 RVA: 0x000B5674 File Offset: 0x000B3874
	private void Awake()
	{
		UnlocksManager.Instance = this;
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06001A7B RID: 6779 RVA: 0x000B568C File Offset: 0x000B388C
	public static void UnlockAll()
	{
		if (UnlocksManager.Instance != null)
		{
			UnlocksManager.Instance._unlockAll = true;
			UnlocksManager instance = UnlocksManager.Instance;
			instance._unlockVersion = SafeInt.op_Increment(instance._unlockVersion);
		}
	}

	// Token: 0x1700031F RID: 799
	// (get) Token: 0x06001A7C RID: 6780 RVA: 0x000B56C4 File Offset: 0x000B38C4
	public int Version
	{
		get
		{
			return this._unlockVersion;
		}
	}

	// Token: 0x06001A7D RID: 6781 RVA: 0x000B56D4 File Offset: 0x000B38D4
	public bool IsUnlocked(string id)
	{
		return this._unlockAll || this._unlocks.Contains(id) || this._defaults.Contains(id);
	}

	// Token: 0x06001A7E RID: 6782 RVA: 0x000B5714 File Offset: 0x000B3914
	public List<string> GetUnlocks()
	{
		return this._unlocks;
	}

	// Token: 0x06001A7F RID: 6783 RVA: 0x000B571C File Offset: 0x000B391C
	public bool AreAnyUnlocked(params string[] ids)
	{
		foreach (string text in ids)
		{
			if (this.IsUnlocked(text))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001A80 RID: 6784 RVA: 0x000B5754 File Offset: 0x000B3954
	public bool AreAllUnlocked(params string[] ids)
	{
		foreach (string text in ids)
		{
			if (!this.IsUnlocked(text))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001A81 RID: 6785 RVA: 0x000B578C File Offset: 0x000B398C
	public void UnlockDefault(string id)
	{
		if (!this._defaults.Contains(id))
		{
			this._defaults.Add(id);
		}
	}

	// Token: 0x06001A82 RID: 6786 RVA: 0x000B57AC File Offset: 0x000B39AC
	public Coroutine Unlock(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		if (!this.IsUnlocked(id))
		{
			this._unlocks.Add(id);
			this._unlockVersion = SafeInt.op_Increment(this._unlockVersion);
			if (this._canSave)
			{
				return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
			}
			global::EB.Debug.LogError("Can't save until we have loaded!", new object[0]);
		}
		return null;
	}

	// Token: 0x06001A83 RID: 6787 RVA: 0x000B5828 File Offset: 0x000B3A28
	public IEnumerator Save(Id userId, Hashtable data)
	{
		data["values"] = this._unlocks.ToArray();
		yield break;
	}

	// Token: 0x06001A84 RID: 6788 RVA: 0x000B5854 File Offset: 0x000B3A54
	public IEnumerator Load(Id userId, Hashtable data)
	{
		ArrayList tmp = Dot.Array("values", data, new ArrayList());
		this._unlocks.Clear();
		foreach (object item in tmp)
		{
			string str = item.ToString();
			if (!string.IsNullOrEmpty(str) && !this.IsUnlocked(str))
			{
				global::EB.Debug.LogWarning("adding unlock " + str, new object[0]);
				this._unlocks.Add(str);
			}
		}
		this._unlockVersion = SafeInt.op_Increment(this._unlockVersion);
		this._canSave = true;
		if (DebugSettings.UnlockAll)
		{
			UnlocksManager.UnlockAll();
		}
		yield break;
	}

	// Token: 0x06001A85 RID: 6789 RVA: 0x000B5880 File Offset: 0x000B3A80
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x17000320 RID: 800
	// (get) Token: 0x06001A86 RID: 6790 RVA: 0x000B5894 File Offset: 0x000B3A94
	public string Key
	{
		get
		{
			return "unlocks";
		}
	}

	// Token: 0x17000321 RID: 801
	// (get) Token: 0x06001A87 RID: 6791 RVA: 0x000B589C File Offset: 0x000B3A9C
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04001B55 RID: 6997
	private List<string> _unlocks = new List<string>();

	// Token: 0x04001B56 RID: 6998
	private List<string> _defaults = new List<string>();

	// Token: 0x04001B57 RID: 6999
	private SafeInt _unlockVersion = 1;

	// Token: 0x04001B58 RID: 7000
	private bool _canSave;

	// Token: 0x04001B59 RID: 7001
	private SafeBool _unlockAll = false;
}
