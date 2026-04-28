using System;
using UnityEngine;

// Token: 0x02000050 RID: 80
public class BillboardTarget : MonoBehaviour
{
	// Token: 0x0600025C RID: 604 RVA: 0x0000E2EC File Offset: 0x0000C4EC
	private void Awake()
	{
		BillboardTarget.Target = base.transform;
	}

	// Token: 0x1700004A RID: 74
	// (get) Token: 0x0600025D RID: 605 RVA: 0x0000E2FC File Offset: 0x0000C4FC
	// (set) Token: 0x0600025E RID: 606 RVA: 0x0000E304 File Offset: 0x0000C504
	public static Transform Target { get; private set; }
}
