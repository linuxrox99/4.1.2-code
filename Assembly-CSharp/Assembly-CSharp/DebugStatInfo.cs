using System;
using UnityEngine;

// Token: 0x020000A0 RID: 160
public class DebugStatInfo : MonoBehaviour
{
	// Token: 0x170000ED RID: 237
	// (get) Token: 0x0600051B RID: 1307 RVA: 0x00020818 File Offset: 0x0001EA18
	// (set) Token: 0x0600051A RID: 1306 RVA: 0x00020810 File Offset: 0x0001EA10
	public static bool Show { get; set; }

	// Token: 0x0600051C RID: 1308 RVA: 0x00020820 File Offset: 0x0001EA20
	private void Start()
	{
		base.useGUILayout = false;
	}
}
