using System;
using UnityEngine;

// Token: 0x0200003E RID: 62
public class Persistent : MonoBehaviour
{
	// Token: 0x0600024A RID: 586 RVA: 0x0000D024 File Offset: 0x0000B224
	public void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}
}
