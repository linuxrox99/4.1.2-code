using System;
using UnityEngine;

// Token: 0x020002CE RID: 718
public class MyCrewUI : MonoBehaviour
{
	// Token: 0x06001520 RID: 5408 RVA: 0x00087518 File Offset: 0x00085718
	private void Start()
	{
	}

	// Token: 0x06001521 RID: 5409 RVA: 0x0008751C File Offset: 0x0008571C
	private void OnBackClicked()
	{
		ScreenManager.Instance.CloseScreen();
		UICameraController.Instance.SendMessage("BackSelected");
	}
}
