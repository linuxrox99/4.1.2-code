using System;
using UnityEngine;

// Token: 0x02000316 RID: 790
public class TournamentUI : MonoBehaviour
{
	// Token: 0x0600185C RID: 6236 RVA: 0x000A7674 File Offset: 0x000A5874
	private void Start()
	{
	}

	// Token: 0x0600185D RID: 6237 RVA: 0x000A7678 File Offset: 0x000A5878
	private void OnOpenPopup()
	{
	}

	// Token: 0x0600185E RID: 6238 RVA: 0x000A767C File Offset: 0x000A587C
	private void OnClose()
	{
		ScreenManager.Instance.CloseSocial();
	}
}
