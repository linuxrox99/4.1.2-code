using System;
using UnityEngine;

// Token: 0x02000282 RID: 642
public class FriendsUI : MonoBehaviour
{
	// Token: 0x06001196 RID: 4502 RVA: 0x00069BD0 File Offset: 0x00067DD0
	private void Start()
	{
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x00069BD4 File Offset: 0x00067DD4
	private void OnOpenPopup()
	{
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x00069BD8 File Offset: 0x00067DD8
	private void OnClose()
	{
		ScreenManager.Instance.CloseSocial();
	}
}
