using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002DE RID: 734
public class PauseButton : MonoBehaviour
{
	// Token: 0x060015B4 RID: 5556 RVA: 0x0008C704 File Offset: 0x0008A904
	private void Update()
	{
		if (FastGamepad.Instance.Paused() && base.collider.enabled)
		{
			this.ButtonHit();
		}
	}

	// Token: 0x060015B5 RID: 5557 RVA: 0x0008C738 File Offset: 0x0008A938
	public void ButtonHit()
	{
		global::EB.Debug.Log("PAUSED HIT", new object[0]);
		this.isPaused = !this.isPaused;
		if (this.isPaused && RaceManager.Instance.LocalPlayerController.FinishTime == 0f && RaceManager.Instance.AllowPause)
		{
			this.DoPause();
		}
		else
		{
			if (RaceManager.Instance.LocalPlayerController.TotalRaceTime == 0f || this._lastTimeScale < 1f)
			{
				global::UnityEngine.Time.timeScale = 1f;
				foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("Director"))
				{
					gameObject.GetComponent<Director>().Resume();
				}
				RaceManager.EnablePlayerEngine(true);
				RaceManager.EnableAIEngine(true);
				AudioControl.Mute(false);
				PauseManager.ResumeAll();
				FPSHUD.Instance.ToggleCaptureAverageRaceFps(true);
			}
			else
			{
				global::EB.Sequence.Component.Activate(null, "OnGamePlayResume", typeof(SequenceEvent_GameEvent));
			}
			ScreenManager.Instance.CloseAllPopups();
			ScreenManager.Instance.CloseScreen("PauseUI");
		}
	}

	// Token: 0x060015B6 RID: 5558 RVA: 0x0008C858 File Offset: 0x0008AA58
	private void OnApplicationPause(bool paused)
	{
		if (!paused && !this.isPaused && !RaceManager.Instance.RaceEnded && RaceManager.Instance.HUDManager != null)
		{
			if (RaceManager.Instance.HUDManager.CountdownStarted() && global::UnityEngine.Time.timeScale > 0f && RaceManager.Instance.LocalPlayerCarEngine.EngineOn)
			{
				this.DoPause();
			}
			else if (RaceManager.Instance.HUDManager._gameHud.Resuming)
			{
				this.DoPause();
			}
		}
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x0008C8F8 File Offset: 0x0008AAF8
	private void DoPause()
	{
		this.isPaused = true;
		this._lastTimeScale = global::UnityEngine.Time.timeScale;
		global::UnityEngine.Time.timeScale = 0f;
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("Director"))
		{
			gameObject.GetComponent<Director>().Pause();
		}
		RaceManager.EnablePlayerEngine(false);
		RaceManager.EnableAIEngine(false);
		PauseManager.PauseAll();
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(false);
		ScreenManager.Instance.OpenScreen("PauseUI", true);
	}

	// Token: 0x040015B2 RID: 5554
	internal bool isPaused;

	// Token: 0x040015B3 RID: 5555
	private float _lastTimeScale = 1f;
}
