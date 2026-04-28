using System;
using System.Collections;
using System.Diagnostics;
using EB;
using UnityEngine;

// Token: 0x0200025B RID: 603
public class BackConfirmationUI : MonoBehaviour
{
	// Token: 0x06001026 RID: 4134 RVA: 0x00060508 File Offset: 0x0005E708
	private void Start()
	{
		this._quitting = false;
	}

	// Token: 0x06001027 RID: 4135 RVA: 0x00060514 File Offset: 0x0005E714
	private void OnYes()
	{
		if (!this._quitting)
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("DownloadingUI", true);
			DownloadingUI component = gameObject.GetComponent<DownloadingUI>();
			if (component != null)
			{
				component.DisableSetAlphaBackOnDisable = true;
			}
			UIUtils.SetLabelContents(gameObject, "Label", string.Empty);
			Hashtable hashtable = new Hashtable();
			hashtable["pveFuelBalance"] = Profile.Instance.Energy;
			hashtable["pvpFuelBalance"] = Profile.Instance.OnlineFuel;
			string text = "game/quit";
			Telemetry.Event(text, 1, hashtable);
			Telemetry.Flush();
			Coroutines.SetTimeout(delegate
			{
				Process.GetCurrentProcess().Kill();
			}, 1000);
			this._quitting = true;
		}
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x000605E4 File Offset: 0x0005E7E4
	private void OnCancel()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x04001030 RID: 4144
	private bool _quitting;
}
