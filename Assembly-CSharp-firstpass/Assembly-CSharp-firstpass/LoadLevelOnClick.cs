using System;
using UnityEngine;

// Token: 0x02000232 RID: 562
[AddComponentMenu("NGUI/Examples/Load Level On Click")]
public class LoadLevelOnClick : MonoBehaviour
{
	// Token: 0x06001112 RID: 4370 RVA: 0x00047964 File Offset: 0x00045B64
	private void OnClick()
	{
		if (!string.IsNullOrEmpty(this.levelName))
		{
			Application.LoadLevel(this.levelName);
		}
	}

	// Token: 0x0400094C RID: 2380
	public string levelName;
}
