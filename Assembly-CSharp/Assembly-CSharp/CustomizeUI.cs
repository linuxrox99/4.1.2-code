using System;
using UnityEngine;

// Token: 0x02000274 RID: 628
public class CustomizeUI : MonoBehaviour
{
	// Token: 0x06001104 RID: 4356 RVA: 0x00065814 File Offset: 0x00063A14
	private void Start()
	{
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x00065818 File Offset: 0x00063A18
	private void OnBackClicked()
	{
		ScreenManager.Instance.CloseScreen();
		UICameraController.Instance.SendMessage("BackSelected");
	}
}
