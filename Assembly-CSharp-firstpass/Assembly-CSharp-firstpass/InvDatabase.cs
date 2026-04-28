using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000222 RID: 546
[AddComponentMenu("NGUI/Examples/Item Database")]
[ExecuteInEditMode]
public class InvDatabase : MonoBehaviour
{
	// Token: 0x170002CD RID: 717
	// (get) Token: 0x060010DA RID: 4314 RVA: 0x00046788 File Offset: 0x00044988
	public static InvDatabase[] list
	{
		get
		{
			if (InvDatabase.mIsDirty)
			{
				InvDatabase.mIsDirty = false;
				InvDatabase.mList = global::UnityEngine.Object.FindSceneObjectsOfType(typeof(InvDatabase)) as InvDatabase[];
			}
			return InvDatabase.mList;
		}
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x000467C4 File Offset: 0x000449C4
	private void OnEnable()
	{
		InvDatabase.mIsDirty = true;
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x000467CC File Offset: 0x000449CC
	private void OnDisable()
	{
		InvDatabase.mIsDirty = true;
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x000467D4 File Offset: 0x000449D4
	private InvBaseItem GetItem(int id16)
	{
		int i = 0;
		int count = this.items.Count;
		while (i < count)
		{
			InvBaseItem invBaseItem = this.items[i];
			if (invBaseItem.id16 == id16)
			{
				return invBaseItem;
			}
			i++;
		}
		return null;
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x0004681C File Offset: 0x00044A1C
	private static InvDatabase GetDatabase(int dbID)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			if (invDatabase.databaseID == dbID)
			{
				return invDatabase;
			}
			i++;
		}
		return null;
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x0004685C File Offset: 0x00044A5C
	public static InvBaseItem FindByID(int id32)
	{
		InvDatabase database = InvDatabase.GetDatabase(id32 >> 16);
		return (!(database != null)) ? null : database.GetItem(id32 & 65535);
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x00046894 File Offset: 0x00044A94
	public static InvBaseItem FindByName(string exact)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			int j = 0;
			int count = invDatabase.items.Count;
			while (j < count)
			{
				InvBaseItem invBaseItem = invDatabase.items[j];
				if (invBaseItem.name == exact)
				{
					return invBaseItem;
				}
				j++;
			}
			i++;
		}
		return null;
	}

	// Token: 0x060010E1 RID: 4321 RVA: 0x00046908 File Offset: 0x00044B08
	public static int FindItemID(InvBaseItem item)
	{
		int i = 0;
		int num = InvDatabase.list.Length;
		while (i < num)
		{
			InvDatabase invDatabase = InvDatabase.list[i];
			if (invDatabase.items.Contains(item))
			{
				return (invDatabase.databaseID << 16) | item.id16;
			}
			i++;
		}
		return -1;
	}

	// Token: 0x04000909 RID: 2313
	private static InvDatabase[] mList;

	// Token: 0x0400090A RID: 2314
	private static bool mIsDirty = true;

	// Token: 0x0400090B RID: 2315
	public int databaseID;

	// Token: 0x0400090C RID: 2316
	public List<InvBaseItem> items = new List<InvBaseItem>();

	// Token: 0x0400090D RID: 2317
	public UIAtlas iconAtlas;
}
