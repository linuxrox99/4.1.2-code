using System;
using UnityEngine;

// Token: 0x0200022E RID: 558
[AddComponentMenu("NGUI/Examples/Drag & Drop Root")]
public class DragDropRoot : MonoBehaviour
{
	// Token: 0x06001107 RID: 4359 RVA: 0x00047620 File Offset: 0x00045820
	private void Awake()
	{
		DragDropRoot.root = base.transform;
	}

	// Token: 0x0400093E RID: 2366
	public static Transform root;
}
