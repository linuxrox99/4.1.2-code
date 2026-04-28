using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002E8 RID: 744
public class QuitConfirmationUI : MonoBehaviour
{
	// Token: 0x06001649 RID: 5705 RVA: 0x0009212C File Offset: 0x0009032C
	private void Start()
	{
	}

	// Token: 0x0600164A RID: 5706 RVA: 0x00092130 File Offset: 0x00090330
	private void OnYes()
	{
		if (!this._closing)
		{
			this._closing = true;
			this.StopDirectorCamera();
			DebugSettings.DemoRaceType = DebugSettings.DEBUG_SETTING_NONE;
			global::UnityEngine.Time.timeScale = 1f;
			Profile.Instance.AddRaceLost(Profile.Instance.CurrentRaceId);
			Profile.Instance.JustFinishedRaceId = Profile.Instance.CurrentRaceId;
			ScreenManager.Instance.ClosePopup();
			Setup.Instance.LoadMainScene();
			if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS)
			{
				RaceWarsManager.Instance.ReportResult(false);
			}
			else
			{
				RaceReportingManager.Instance.ReportRaceComplete(Profile.Instance.CurrentRaceId, false, true, SafeAction.Wrap<string, Hashtable>(this, delegate(string error, Hashtable data)
				{
				}));
			}
		}
	}

	// Token: 0x0600164B RID: 5707 RVA: 0x00092204 File Offset: 0x00090404
	private void OnCancel()
	{
		if (!this._closing)
		{
			this._closing = true;
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x0600164C RID: 5708 RVA: 0x00092224 File Offset: 0x00090424
	private void StopDirectorCamera()
	{
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject != null)
		{
			Camera camera = gameObject.camera;
			if (camera != null)
			{
				camera.enabled = false;
			}
		}
	}

	// Token: 0x0400162D RID: 5677
	private bool _closing;
}
