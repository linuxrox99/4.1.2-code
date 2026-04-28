using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002A4 RID: 676
public class HomeUI : MonoBehaviour
{
	// Token: 0x0600130C RID: 4876 RVA: 0x000747B4 File Offset: 0x000729B4
	private void Start()
	{
		if (Hub.Instance.State == HubState.Idle)
		{
			Setup.Instance.Login(false);
		}
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x000747D0 File Offset: 0x000729D0
	private void OnNextClicked()
	{
		ScreenManager.Instance.OpenScreen("GarageUI", false);
		UICameraController.Instance.SelectionMade("HOME");
	}
}
