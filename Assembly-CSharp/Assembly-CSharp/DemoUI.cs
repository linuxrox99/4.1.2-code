using System;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200027E RID: 638
public class DemoUI : MonoBehaviour
{
	// Token: 0x06001166 RID: 4454 RVA: 0x000688E8 File Offset: 0x00066AE8
	public void OnTutorialOn()
	{
		if (!this.ignoreInput)
		{
			DebugMenu.DeletePlayerPrefs();
			string[] files = Directory.GetFiles(Application.persistentDataPath, "CarThumb_*");
			foreach (string text in files)
			{
				global::EB.Debug.Log("Deleting " + text, new object[0]);
				File.Delete(text);
			}
			DebugSettings.SkipTutorials = false;
			Device.NewUniqueIdentifier();
			PlayerPrefs.Save();
			Setup.Instance.Logout();
			Setup.Instance.Login(false);
			this.ignoreInput = true;
		}
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x00068978 File Offset: 0x00066B78
	private void OnLoggedIn()
	{
		Setup.Instance.LoadMainScene();
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x00068990 File Offset: 0x00066B90
	public void OnTutorialOff()
	{
		if (!this.ignoreInput)
		{
			Profile.Instance.LastCompletedTutorialId = 17;
			Setup.Instance.LoadMainScene();
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x000689C8 File Offset: 0x00066BC8
	public void OnUnlockAll()
	{
		if (!this.ignoreInput)
		{
			List<CarDB.CarMetaData> cars = CarDB.GetCars();
			foreach (CarDB.CarMetaData carMetaData in cars)
			{
				UnlocksManager.Instance.Unlock(carMetaData.name);
			}
			UnlocksManager.UnlockAll();
			Profile.Instance.AddRaceWon("e_story_09");
			Profile.Instance.AddRaceWon("d_story_09");
			Profile.Instance.AddRaceWon("c_story_09");
			Profile.Instance.AddRaceWon("b_story_09");
			Profile.Instance.AddRaceWon("a_story_09");
			Hub.Instance.WalletManager.Credit(50000, "debug");
			Profile.Instance.AddSoftCurrency(1000000);
			Profile.Instance.Save();
			Profile.Instance.LastCompletedTutorialId = 17;
			if (CarManager.Instance.OwnedCars.Count == 0)
			{
				CarManager.CarRecord record = new CarManager.CarRecord();
				CarDB.Recipe newRecipe = CarDB.GetRecipe("car_attribute_honda_civic_euro2012");
				newRecipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData("car_attribute_honda_civic_euro2012", CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
				record.recipe = newRecipe;
				CarManager.Instance.SaveCar(record, SafeAction.Wrap<bool>(this, delegate(bool success)
				{
					Profile.Instance.SetActiveRecipe(newRecipe.hash, record.carId);
				}));
				Profile.Instance.CurrentRaceId = "e_drag_ladder_01";
			}
			else
			{
				Setup.Instance.LoadMainScene();
				ScreenManager.Instance.ClosePopup();
			}
		}
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x00068B84 File Offset: 0x00066D84
	public void OnRecipeChange(CarDB.Recipe recipe)
	{
		Setup.Instance.LoadMainScene();
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x00068B9C File Offset: 0x00066D9C
	public void OnDrag()
	{
		if (!this.ignoreInput)
		{
			this.StartRace(RaceDB.RACE_TYPE.DRAG);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x00068BBC File Offset: 0x00066DBC
	public void OnDrift()
	{
		if (!this.ignoreInput)
		{
			this.StartRace(RaceDB.RACE_TYPE.DRIFT);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x00068BDC File Offset: 0x00066DDC
	public void OnHeist1()
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoHeistId = 1;
			this.StartRace(RaceDB.RACE_TYPE.HEIST);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x00068C0C File Offset: 0x00066E0C
	public void OnHeist2()
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoHeistId = 2;
			this.StartRace(RaceDB.RACE_TYPE.HEIST);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x0600116F RID: 4463 RVA: 0x00068C3C File Offset: 0x00066E3C
	public void OnHeist3()
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoHeistId = 3;
			this.StartRace(RaceDB.RACE_TYPE.HEIST);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x06001170 RID: 4464 RVA: 0x00068C6C File Offset: 0x00066E6C
	public void OnExit()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x06001171 RID: 4465 RVA: 0x00068C78 File Offset: 0x00066E78
	private void StartRace(RaceDB.RACE_TYPE raceType)
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoRaceType = (int)raceType;
			Setup.Instance.introDone = true;
			Setup.Instance.LoadMainScene();
		}
	}

	// Token: 0x04001141 RID: 4417
	private bool ignoreInput;
}
