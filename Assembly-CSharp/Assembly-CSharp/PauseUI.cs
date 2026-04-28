using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002DF RID: 735
public class PauseUI : MonoBehaviour
{
	// Token: 0x060015B9 RID: 5561 RVA: 0x0008C984 File Offset: 0x0008AB84
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonControls");
		NGUITools.SetActive(objectExactMatch, EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.NONE);
	}

	// Token: 0x060015BA RID: 5562 RVA: 0x0008C9B8 File Offset: 0x0008ABB8
	private void Start()
	{
		GameHud gameHud = Util.FindComponent<GameHud>(Util.GetObjectExactMatch(base.transform.parent.gameObject, "HudUI"));
		if (!gameHud._hasCompletedIntroAnim)
		{
			Util.GetObjectExactMatch(base.gameObject, "fader").transform.localPosition = new Vector3(0f, 0f, 0f);
		}
		this.musicSlider = Util.GetObjectExactMatch(base.gameObject, "MusicSlider");
		this.ms = Util.FindComponent<UISlider>(this.musicSlider);
		this.SFXSlider = Util.GetObjectExactMatch(base.gameObject, "SFXSlider");
		this.ss = Util.FindComponent<UISlider>(this.SFXSlider);
		this.ms.sliderValue = AudioControl.MusicLevel;
		this.ss.sliderValue = AudioControl.SFXLevel;
		global::EB.Sequence.Component.Activate(base.gameObject, "OnPauseMenuOpened", typeof(SequenceEvent_GameEvent));
		AudioControl.Mute(true);
		RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId);
		this.ToggleRestartButton(raceMode != RaceDB.RACE_MODE.RACE_WARS && raceMode != RaceDB.RACE_MODE.DAILY && raceMode != RaceDB.RACE_MODE.ONLINE && Profile.Instance.LastCompletedTutorialId >= 17);
		if (Profile.Instance.LastCompletedTutorialId < 17)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "DisableForTutorials");
			objectExactMatch.GetComponent<UIPanel>().alpha = Tuning.Instance.ButtonDisableAlpha;
			BoxCollider[] componentsInChildren = objectExactMatch.GetComponentsInChildren<BoxCollider>();
			foreach (BoxCollider boxCollider in componentsInChildren)
			{
				boxCollider.enabled = false;
			}
		}
	}

	// Token: 0x060015BB RID: 5563 RVA: 0x0008CB54 File Offset: 0x0008AD54
	private void OnResume()
	{
		if (this.button == null)
		{
			GameObject[] objects = Util.GetObjects(base.transform.parent.gameObject, "PauseButton");
			foreach (GameObject gameObject in objects)
			{
				this.button = gameObject;
				PauseButton pauseButton = Util.FindComponent<PauseButton>(this.button);
				if (pauseButton.isPaused)
				{
					pauseButton.ButtonHit();
					return;
				}
			}
		}
		else
		{
			global::EB.Debug.LogWarning("button is not null! not doing anything here!!!", new object[0]);
		}
	}

	// Token: 0x060015BC RID: 5564 RVA: 0x0008CBE4 File Offset: 0x0008ADE4
	private void OnPicture()
	{
		ScreenManager.Instance.ShowComingSoon(true, null);
	}

	// Token: 0x060015BD RID: 5565 RVA: 0x0008CBF4 File Offset: 0x0008ADF4
	private void ToggleRestartButton(bool enable)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "RestartButton");
		if (enable)
		{
			objectExactMatch.GetComponent<UIPanel>().alpha = 1f;
		}
		else
		{
			objectExactMatch.GetComponent<UIPanel>().alpha = Tuning.Instance.ButtonDisableAlpha;
		}
		BoxCollider[] componentsInChildren = objectExactMatch.GetComponentsInChildren<BoxCollider>();
		foreach (BoxCollider boxCollider in componentsInChildren)
		{
			boxCollider.enabled = enable;
		}
	}

	// Token: 0x060015BE RID: 5566 RVA: 0x0008CC70 File Offset: 0x0008AE70
	private void OnBackClicked()
	{
		this.OnResume();
	}

	// Token: 0x060015BF RID: 5567 RVA: 0x0008CC78 File Offset: 0x0008AE78
	private void OnQuit()
	{
		DirectorInformation.Paused = false;
		ScreenManager.Instance.OpenPopup("QuitConfirmationUI", true);
		RaceManager.Instance.EnableDoubleNOS = false;
		RaceManager.Instance.EnableAiDoubleNOS = false;
		RaceManager.Instance.EnableSuperNOS = false;
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x0008CCC0 File Offset: 0x0008AEC0
	private void OnRestart()
	{
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountIgnoresFuel)
		{
			this.DoRestart();
		}
		else
		{
			ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_PAUSE_CONFIRM_RESTART_TITLE", "ID_UI_PAUSE_CONFIRM_RESTART_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					this.DoRestart();
				}
			});
		}
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x0008CD18 File Offset: 0x0008AF18
	private void DoRestart()
	{
		if (Profile.Instance.UseEnergy(1, Profile.Instance.CurrentRaceId, false, true))
		{
			this.StopDirectorCamera();
			DirectorInformation.Paused = false;
			ScreenManager.Instance.CloseScreen("HudUI");
			Setup.Instance.Restart();
		}
	}

	// Token: 0x060015C2 RID: 5570 RVA: 0x0008CD68 File Offset: 0x0008AF68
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

	// Token: 0x060015C3 RID: 5571 RVA: 0x0008CDA8 File Offset: 0x0008AFA8
	private void OnMusicSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.musicSlider, "NoSoundIcon");
		if (this.ms.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		AudioControl.MusicLevel = this.ms.sliderValue;
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x0008CE0C File Offset: 0x0008B00C
	private void OnSFXSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.SFXSlider, "NoSoundIcon");
		if (this.ss.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		AudioControl.SFXLevel = this.ss.sliderValue;
	}

	// Token: 0x060015C5 RID: 5573 RVA: 0x0008CE70 File Offset: 0x0008B070
	private void OnControlsClicked()
	{
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD)
		{
			ScreenManager.Instance.OpenPopup("KeyboardControlsUI", true);
		}
		else
		{
			ScreenManager.Instance.OpenPopup("ControlsUI", true);
		}
	}

	// Token: 0x040015B4 RID: 5556
	private GameObject musicSlider;

	// Token: 0x040015B5 RID: 5557
	private UISlider ms;

	// Token: 0x040015B6 RID: 5558
	private GameObject SFXSlider;

	// Token: 0x040015B7 RID: 5559
	private UISlider ss;

	// Token: 0x040015B8 RID: 5560
	private GameObject button;
}
