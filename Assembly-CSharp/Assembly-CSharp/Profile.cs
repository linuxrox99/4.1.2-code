using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000204 RID: 516
public class Profile : MonoBehaviour, ISaveLoadInterface, WalletConfig.ReceiptPersistanceInterface, IRaceReporingClient
{
	// Token: 0x06000CDC RID: 3292 RVA: 0x0004D198 File Offset: 0x0004B398
	void IRaceReporingClient.OnReportingData(string error, Hashtable data)
	{
		this.WaitingForSaveLoad = false;
		if (data != null)
		{
			bool flag = Dot.Bool("refresh", data, false);
			int num = Dot.Integer("ticks", data, 0);
			int num2 = Dot.Integer("maxTicks", data, num);
			if (flag)
			{
				if (num > 0)
				{
					this.WaitingForSaveLoad = true;
					this.WatingForSaveLoadTicks = num;
					this.WatingForSaveLoadMaxTicks = num2 - num;
				}
				Hub.Instance.SaveLoadManager.Load(Hub.Instance.LoginManager.LocalUserId, true);
			}
		}
	}

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x06000CDD RID: 3293 RVA: 0x0004D21C File Offset: 0x0004B41C
	bool IRaceReporingClient.IsReportingComplete
	{
		get
		{
			if (this.WaitingForSaveLoad)
			{
				if (this.WatingForSaveLoadTicks > 0)
				{
					this.WatingForSaveLoadTicks--;
				}
				else
				{
					if (this.WatingForSaveLoadMaxTicks > 0)
					{
						this.WatingForSaveLoadMaxTicks--;
					}
					if (this.WatingForSaveLoadMaxTicks > 0)
					{
						if (!Hub.Instance.SaveLoadManager.IsSaving && !Hub.Instance.SaveLoadManager.IsLoading)
						{
							this.WaitingForSaveLoad = false;
						}
					}
					else
					{
						this.WaitingForSaveLoad = false;
					}
				}
			}
			return !this.WaitingForSaveLoad;
		}
	}

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x06000CDE RID: 3294 RVA: 0x0004D2C0 File Offset: 0x0004B4C0
	string IRaceReporingClient.DataLookup
	{
		get
		{
			return "saveload";
		}
	}

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x06000CDF RID: 3295 RVA: 0x0004D2C8 File Offset: 0x0004B4C8
	// (set) Token: 0x06000CE0 RID: 3296 RVA: 0x0004D2D0 File Offset: 0x0004B4D0
	public static Profile Instance { get; private set; }

	// Token: 0x1700021A RID: 538
	// (get) Token: 0x06000CE1 RID: 3297 RVA: 0x0004D2D8 File Offset: 0x0004B4D8
	public int SoftCurrency
	{
		get
		{
			return CurrencyManager.Instance.SoftCurrency;
		}
	}

	// Token: 0x1700021B RID: 539
	// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x0004D2E4 File Offset: 0x0004B4E4
	public int HardCurrency
	{
		get
		{
			return Hub.Instance.WalletManager.Balance;
		}
	}

	// Token: 0x1700021C RID: 540
	// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x0004D2F8 File Offset: 0x0004B4F8
	public int NumOfLevelUpPopups
	{
		get
		{
			return this._numOfLevelUpPopups;
		}
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x0004D308 File Offset: 0x0004B508
	private void Awake()
	{
		Profile.Instance = this;
		this._level = -1;
		this._cachedRewards = new RewardCache(this);
	}

	// Token: 0x06000CE5 RID: 3301 RVA: 0x0004D328 File Offset: 0x0004B528
	public void UpdateTuningData()
	{
		this._lastLevel = -1;
		this.UpdateLevel();
	}

	// Token: 0x06000CE6 RID: 3302 RVA: 0x0004D33C File Offset: 0x0004B53C
	private void Start()
	{
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000CE7 RID: 3303 RVA: 0x0004D350 File Offset: 0x0004B550
	public Coroutine Save()
	{
		return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x0004D36C File Offset: 0x0004B56C
	public CarDB.Recipe Recipe
	{
		get
		{
			CarManager.CarRecord car = CarManager.Instance.GetCar(this._activeCarId, this._activeRecipeHash);
			if (car != null)
			{
				return car.recipe;
			}
			return CarDB.GetDefaultRecipe();
		}
	}

	// Token: 0x06000CE9 RID: 3305 RVA: 0x0004D3A4 File Offset: 0x0004B5A4
	public void SaveActiveRecipe(CarDB.Recipe recipe, global::EB.Action<bool> cb)
	{
		string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(recipe._engineUpgradeList);
		float num = 0f;
		recipe.quartermile = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num);
		CarManager.CarRecord car = CarManager.Instance.GetCar(this._activeCarId, this._activeRecipeHash);
		if (car == null)
		{
			global::EB.Debug.LogError("No car record! Did you buy this car?!?", new object[0]);
			if (cb != null)
			{
				cb(false);
			}
			return;
		}
		car.recipe = recipe;
		car.quartermile = recipe.quartermile;
		car.eBrakeMultiplier = num;
		CarManager.Instance.SaveCar(car, delegate(bool success)
		{
			if (cb != null)
			{
				cb(success);
			}
		});
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x06000CEA RID: 3306 RVA: 0x0004D45C File Offset: 0x0004B65C
	public int ActiveRecipeHash
	{
		get
		{
			return this._activeRecipeHash;
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06000CEB RID: 3307 RVA: 0x0004D464 File Offset: 0x0004B664
	public string ActiveCarId
	{
		get
		{
			return this._activeCarId;
		}
	}

	// Token: 0x06000CEC RID: 3308 RVA: 0x0004D46C File Offset: 0x0004B66C
	public void SetActiveRecipe(int recipeHash, string carId)
	{
		this._activeRecipeHash = recipeHash;
		this._activeCarId = carId;
		ScreenManager.Instance.BroadcastMessage("OnRecipeChange", this.Recipe, SendMessageOptions.DontRequireReceiver);
		this.Save();
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x0004D49C File Offset: 0x0004B69C
	public List<CarDB.Recipe> GetRecipes(int hash)
	{
		List<CarManager.CarRecord> cars = CarManager.Instance.GetCars(hash);
		List<CarDB.Recipe> list = new List<CarDB.Recipe>();
		foreach (CarManager.CarRecord carRecord in cars)
		{
			list.Add(carRecord.recipe);
		}
		return list;
	}

	// Token: 0x06000CEE RID: 3310 RVA: 0x0004D518 File Offset: 0x0004B718
	public CarDB.Recipe GetRecipe(string carId, int carHash)
	{
		CarManager.CarRecord car = CarManager.Instance.GetCar(carId, carHash);
		if (car != null)
		{
			return car.recipe;
		}
		return null;
	}

	// Token: 0x06000CEF RID: 3311 RVA: 0x0004D540 File Offset: 0x0004B740
	public bool IsMinOneRecipeOwned(int carHash)
	{
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(carHash);
		return this.GetRecipes(carHash).Count > 0 || (carMetaData != null && carMetaData.isDefault);
	}

	// Token: 0x06000CF0 RID: 3312 RVA: 0x0004D578 File Offset: 0x0004B778
	public bool IsRecipeOwned(string carId, int carHash)
	{
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(carHash);
		return this.GetRecipe(carId, carHash) != null || (carMetaData != null && carMetaData.isDefault);
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x0004D5AC File Offset: 0x0004B7AC
	// (set) Token: 0x06000CF2 RID: 3314 RVA: 0x0004D5B4 File Offset: 0x0004B7B4
	public string CurrentRaceId
	{
		get
		{
			return this._currentRaceId;
		}
		set
		{
			this._currentRaceId = RaceDB.SanitizeRaceId(value);
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x0004D5C4 File Offset: 0x0004B7C4
	// (set) Token: 0x06000CF4 RID: 3316 RVA: 0x0004D5D4 File Offset: 0x0004B7D4
	public int LastCompletedTutorialId
	{
		get
		{
			return this._lastCompletedTutorialId;
		}
		set
		{
			int num = value;
			if (num > 17)
			{
				num = 17;
			}
			bool flag = this._lastCompletedTutorialId != num;
			if (flag)
			{
				this._lastCompletedTutorialId = num;
				this.Save();
			}
		}
	}

	// Token: 0x06000CF5 RID: 3317 RVA: 0x0004D61C File Offset: 0x0004B81C
	public int GetNextTutorialId()
	{
		int num = Profile.Instance.LastCompletedTutorialId + 1;
		for (int i = 0; i < TutorialManager.TutorialIdsToSkip.Length; i++)
		{
			if (TutorialManager.TutorialIdsToSkip[i] == num)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x0004D660 File Offset: 0x0004B860
	public int LastLogoutTime
	{
		get
		{
			return this._lastLogoutTime;
		}
	}

	// Token: 0x17000223 RID: 547
	// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x0004D668 File Offset: 0x0004B868
	public int TotalAwayTimeSinceLastLogout
	{
		get
		{
			return global::EB.Time.Now - this._lastLogoutTime;
		}
	}

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x0004D678 File Offset: 0x0004B878
	public int LastPrizeCheckTime
	{
		get
		{
			return this._lastPrizeCheckTime;
		}
	}

	// Token: 0x06000CF9 RID: 3321 RVA: 0x0004D680 File Offset: 0x0004B880
	public void SetLastPrizeCheckTimeNow()
	{
		this._lastPrizeCheckTime = global::EB.Time.Now;
		this.Save();
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x06000CFA RID: 3322 RVA: 0x0004D694 File Offset: 0x0004B894
	// (set) Token: 0x06000CFB RID: 3323 RVA: 0x0004D69C File Offset: 0x0004B89C
	public Language Language
	{
		get
		{
			return this._language;
		}
		set
		{
			bool flag = this._language != value;
			this._language = value;
			Setup.Locale = value;
			if (flag)
			{
				this.Save();
			}
		}
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x06000CFC RID: 3324 RVA: 0x0004D6D0 File Offset: 0x0004B8D0
	// (set) Token: 0x06000CFD RID: 3325 RVA: 0x0004D6E0 File Offset: 0x0004B8E0
	public bool SamsungRewarded
	{
		get
		{
			return this._samsungRewarded;
		}
		set
		{
			this._samsungRewarded = value;
			this.Save();
		}
	}

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0004D6F8 File Offset: 0x0004B8F8
	// (set) Token: 0x06000CFF RID: 3327 RVA: 0x0004D708 File Offset: 0x0004B908
	public bool SonyRewarded
	{
		get
		{
			return this._sonyRewarded;
		}
		set
		{
			this._sonyRewarded = value;
			this.Save();
		}
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x06000D00 RID: 3328 RVA: 0x0004D720 File Offset: 0x0004B920
	// (set) Token: 0x06000D01 RID: 3329 RVA: 0x0004D730 File Offset: 0x0004B930
	public bool ShowedControlsUI
	{
		get
		{
			return this._showedControlsUI;
		}
		set
		{
			this._showedControlsUI = value;
			this.Save();
		}
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x06000D02 RID: 3330 RVA: 0x0004D748 File Offset: 0x0004B948
	// (set) Token: 0x06000D03 RID: 3331 RVA: 0x0004D758 File Offset: 0x0004B958
	public bool ShowedGachaInfoUI
	{
		get
		{
			return this._showedGachaInfoUI;
		}
		set
		{
			this._showedGachaInfoUI = value;
			this.Save();
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x06000D04 RID: 3332 RVA: 0x0004D770 File Offset: 0x0004B970
	public float QuarterMileTime
	{
		get
		{
			EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(CarDB.GetCarMetaData(this._activeRecipeHash).name, CarEngineUpgrade.StockEngineUpgradeIndexString);
			CarDB.Recipe recipe = this.GetRecipe(this._activeCarId, this._activeRecipeHash);
			if (recipe != null)
			{
				return recipe.quartermile;
			}
			return engineUpgradeMetaData.quarterMile;
		}
	}

	// Token: 0x1700022B RID: 555
	// (get) Token: 0x06000D05 RID: 3333 RVA: 0x0004D7C0 File Offset: 0x0004B9C0
	// (set) Token: 0x06000D06 RID: 3334 RVA: 0x0004D7D0 File Offset: 0x0004B9D0
	public int NewGoalsCompleted
	{
		get
		{
			return this._newGoalsCompleted;
		}
		set
		{
			this._newGoalsCompleted = value;
			this.Save();
		}
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x06000D07 RID: 3335 RVA: 0x0004D7E8 File Offset: 0x0004B9E8
	public int Energy
	{
		get
		{
			int num = Mathf.Max(0, global::EB.Time.Now - this._energyTime);
			int num2 = num / this.EnergyRegenTime;
			return Mathf.Clamp(this._energy + num2, 0, this.EnergyMax);
		}
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x06000D08 RID: 3336 RVA: 0x0004D844 File Offset: 0x0004BA44
	public int TimeToFullEnergy
	{
		get
		{
			int num = this.EnergyMax - this.Energy;
			int num2 = this.TimeToNextEnergy + (num - 1) * this.EnergyRegenTime;
			return Mathf.Max(0, num2);
		}
	}

	// Token: 0x1700022E RID: 558
	// (get) Token: 0x06000D09 RID: 3337 RVA: 0x0004D878 File Offset: 0x0004BA78
	public int EnergyTime
	{
		get
		{
			return this._energyTime;
		}
	}

	// Token: 0x1700022F RID: 559
	// (get) Token: 0x06000D0A RID: 3338 RVA: 0x0004D888 File Offset: 0x0004BA88
	public int EnergyMax
	{
		get
		{
			int energyMax = Tuning.Instance.EnergyMax;
			return (!this._energyUpgrade) ? energyMax : (energyMax + Tuning.Instance.EnergyUpgrade);
		}
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x06000D0B RID: 3339 RVA: 0x0004D8C4 File Offset: 0x0004BAC4
	public bool IsEnergyUpgraded
	{
		get
		{
			return this._energyUpgrade;
		}
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x06000D0C RID: 3340 RVA: 0x0004D8D4 File Offset: 0x0004BAD4
	public bool IsEnergyFull
	{
		get
		{
			return this.Energy == this.EnergyMax;
		}
	}

	// Token: 0x17000232 RID: 562
	// (get) Token: 0x06000D0D RID: 3341 RVA: 0x0004D8E4 File Offset: 0x0004BAE4
	public int EnergyRegenTime
	{
		get
		{
			if (Tuning.Instance != null)
			{
				return Tuning.Instance.EnergyRegenTime;
			}
			return 1;
		}
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x06000D0E RID: 3342 RVA: 0x0004D904 File Offset: 0x0004BB04
	public int TimeToNextEnergy
	{
		get
		{
			int energyRegenTime = this.EnergyRegenTime;
			int num = Mathf.Max(0, global::EB.Time.Now - this._energyTime);
			return energyRegenTime - num % energyRegenTime;
		}
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x06000D0F RID: 3343 RVA: 0x0004D940 File Offset: 0x0004BB40
	public int OnlineFuel
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				int num = Mathf.Max(0, global::EB.Time.Now - this._onlineFuelTime);
				int num2 = num / this.OnlineFuelRegenTime;
				return Mathf.Clamp(this._onlineFuel + num2, 0, this.OnlineFuelMax);
			}
			return this.Energy;
		}
	}

	// Token: 0x17000235 RID: 565
	// (get) Token: 0x06000D10 RID: 3344 RVA: 0x0004D9B0 File Offset: 0x0004BBB0
	public int TimeToFullOnlineFuel
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				int num = this.OnlineFuelMax - this.OnlineFuel;
				int num2 = this.TimeToNextOnlineFuel + (num - 1) * this.OnlineFuelRegenTime;
				return Mathf.Max(0, num2);
			}
			return this.TimeToFullEnergy;
		}
	}

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x06000D11 RID: 3345 RVA: 0x0004D9FC File Offset: 0x0004BBFC
	public int OnlineFuelTime
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				return this._onlineFuelTime;
			}
			return this.EnergyTime;
		}
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x06000D12 RID: 3346 RVA: 0x0004DA20 File Offset: 0x0004BC20
	public int OnlineFuelMax
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				int onlineFuelMax = Tuning.Instance.OnlineFuelMax;
				return (!this._onlineFuelUpgrade) ? onlineFuelMax : (onlineFuelMax + Tuning.Instance.OnlineFuelUpgrade);
			}
			return this.EnergyMax;
		}
	}

	// Token: 0x17000238 RID: 568
	// (get) Token: 0x06000D13 RID: 3347 RVA: 0x0004DA70 File Offset: 0x0004BC70
	public bool IsOnlineFuelUpgraded
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				return this._onlineFuelUpgrade;
			}
			return this.IsEnergyUpgraded;
		}
	}

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x06000D14 RID: 3348 RVA: 0x0004DA94 File Offset: 0x0004BC94
	public bool IsOnlineFuelFull
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				return this.OnlineFuel == this.OnlineFuelMax;
			}
			return this.IsEnergyFull;
		}
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x06000D15 RID: 3349 RVA: 0x0004DAC8 File Offset: 0x0004BCC8
	public int OnlineFuelRegenTime
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				return Tuning.Instance.OnlineFuelRegenTime;
			}
			return this.EnergyRegenTime;
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x06000D16 RID: 3350 RVA: 0x0004DAF8 File Offset: 0x0004BCF8
	public int TimeToNextOnlineFuel
	{
		get
		{
			if (Tuning.Instance.UseOnlineFuel)
			{
				int onlineFuelRegenTime = this.OnlineFuelRegenTime;
				int num = Mathf.Max(0, global::EB.Time.Now - this._onlineFuelTime);
				return onlineFuelRegenTime - num % onlineFuelRegenTime;
			}
			return this.TimeToNextEnergy;
		}
	}

	// Token: 0x06000D17 RID: 3351 RVA: 0x0004DB48 File Offset: 0x0004BD48
	public int TimeToDelivery(int DeliverTime)
	{
		return DeliverTime - global::EB.Time.Now;
	}

	// Token: 0x06000D18 RID: 3352 RVA: 0x0004DB60 File Offset: 0x0004BD60
	public void UpgradeEnergyCap()
	{
		this._energyUpgrade = true;
		ScreenManager.Instance.BroadcastMessage("UpdateEnergy", SendMessageOptions.DontRequireReceiver);
		this.Save();
	}

	// Token: 0x06000D19 RID: 3353 RVA: 0x0004DB88 File Offset: 0x0004BD88
	public void DowngradeEnergyCap()
	{
		this._energyUpgrade = false;
		ScreenManager.Instance.BroadcastMessage("UpdateEnergy");
		this.Save();
	}

	// Token: 0x06000D1A RID: 3354 RVA: 0x0004DBB8 File Offset: 0x0004BDB8
	public void AddEnergy(int value)
	{
		AudioControl.PlayEnergyUp();
		this._energy = Mathf.Min(this._energy + value, this.EnergyMax);
		this._postLoadSaveRequired = true;
		this.Save();
		this.UpdateFullEnergyLocalNotification();
	}

	// Token: 0x06000D1B RID: 3355 RVA: 0x0004DC0C File Offset: 0x0004BE0C
	public void RefillEnergy()
	{
		this._energy = this.EnergyMax;
		this._energyTime = global::EB.Time.Now;
		this.Save();
	}

	// Token: 0x06000D1C RID: 3356 RVA: 0x0004DC44 File Offset: 0x0004BE44
	public bool UseEnergy(int value, string source, bool disableBackButtonOnStoreClose, bool showStoreCloseButton = false)
	{
		if (value <= 0)
		{
			return true;
		}
		if (!UnlocksManager.Instance.IsUnlocked("fuel"))
		{
			return true;
		}
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountIgnoresFuel)
		{
			return true;
		}
		if (this.Energy >= value)
		{
			this._energy = this.Energy - value;
			this._energyTime = global::EB.Time.Now - (this.EnergyRegenTime - this.TimeToNextEnergy);
			this.Save();
			this.UpdateFullEnergyLocalNotification();
			return true;
		}
		AudioControl.PlayOutOfFuel();
		GameObject gameObject = ScreenManager.Instance.GetScreen("FuelInventoryUI");
		if (gameObject == null)
		{
			gameObject = ScreenManager.Instance.OpenScreen("FuelInventoryUI", false);
		}
		if (gameObject != null)
		{
			FuelInventoryUI component = gameObject.GetComponent<FuelInventoryUI>();
			if (component != null)
			{
				component.SetDisableBackButtonOnClose(disableBackButtonOnStoreClose);
				component.SetTab(FuelInventoryTab.FuelType.PVE);
				component.SetSource(source);
				if (showStoreCloseButton)
				{
					component.EnableCloseButton();
				}
			}
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true, SendMessageOptions.DontRequireReceiver);
		}
		return false;
	}

	// Token: 0x06000D1D RID: 3357 RVA: 0x0004DD68 File Offset: 0x0004BF68
	public void RemoveEnergyDebug(int value)
	{
		this._energy = Mathf.Max(0, this.Energy - value);
		this._energyTime = global::EB.Time.Now;
		this.Save();
		this.UpdateFullEnergyLocalNotification();
	}

	// Token: 0x06000D1E RID: 3358 RVA: 0x0004DDAC File Offset: 0x0004BFAC
	public void UpgradeOnlineFuelCap()
	{
		if (Tuning.Instance.UseOnlineFuel)
		{
			this._onlineFuelUpgrade = true;
			ScreenManager.Instance.BroadcastMessage("UpdateOnlineFuel", SendMessageOptions.DontRequireReceiver);
			this.Save();
		}
		else
		{
			this.UpgradeEnergyCap();
		}
	}

	// Token: 0x06000D1F RID: 3359 RVA: 0x0004DDF8 File Offset: 0x0004BFF8
	public void DowngradeOnlineFuelCap()
	{
		if (Tuning.Instance.UseOnlineFuel)
		{
			this._onlineFuelUpgrade = false;
			ScreenManager.Instance.BroadcastMessage("UpdateOnlineFuel");
			this.Save();
		}
		else
		{
			this.DowngradeEnergyCap();
		}
	}

	// Token: 0x06000D20 RID: 3360 RVA: 0x0004DE44 File Offset: 0x0004C044
	public void AddOnlineFuel(int value)
	{
		if (Tuning.Instance.UseOnlineFuel)
		{
			AudioControl.PlayEnergyUp();
			this._onlineFuel = Mathf.Min(this._onlineFuel + value, this.OnlineFuelMax);
			this._postLoadSaveRequired = true;
			this.Save();
		}
		else
		{
			this.AddEnergy(value);
		}
	}

	// Token: 0x06000D21 RID: 3361 RVA: 0x0004DEAC File Offset: 0x0004C0AC
	public void RefillOnlineFuel()
	{
		if (Tuning.Instance.UseOnlineFuel)
		{
			this._onlineFuel = this.OnlineFuelMax;
			this._onlineFuelTime = global::EB.Time.Now;
			this.Save();
		}
		else
		{
			this.RefillEnergy();
		}
	}

	// Token: 0x06000D22 RID: 3362 RVA: 0x0004DEFC File Offset: 0x0004C0FC
	public bool UseOnlineFuel(int value, string source, bool disableBackButtonOnStoreClose)
	{
		if (!Tuning.Instance.UseOnlineFuel)
		{
			return this.UseEnergy(value, source, disableBackButtonOnStoreClose, false);
		}
		if (value <= 0)
		{
			return true;
		}
		if (this.OnlineFuel >= value)
		{
			this._onlineFuel = this.OnlineFuel - value;
			this._onlineFuelTime = global::EB.Time.Now - (this.OnlineFuelRegenTime - this.TimeToNextOnlineFuel);
			this.Save();
			return true;
		}
		AudioControl.PlayOutOfFuel();
		GameObject gameObject = ScreenManager.Instance.GetScreen("FuelInventoryUI");
		if (gameObject == null)
		{
			gameObject = ScreenManager.Instance.OpenScreen("FuelInventoryUI", false);
		}
		if (gameObject != null)
		{
			FuelInventoryUI component = gameObject.GetComponent<FuelInventoryUI>();
			if (component != null)
			{
				component.SetDisableBackButtonOnClose(disableBackButtonOnStoreClose);
				component.SetTab(FuelInventoryTab.FuelType.PVP);
				component.SetSource(source);
			}
			ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		}
		return false;
	}

	// Token: 0x06000D23 RID: 3363 RVA: 0x0004DFF0 File Offset: 0x0004C1F0
	public void RemoveOnlineFuelDebug(int value)
	{
		if (Tuning.Instance.UseOnlineFuel)
		{
			this._onlineFuel = Mathf.Max(0, this.OnlineFuel - value);
			this._onlineFuelTime = global::EB.Time.Now;
			this.Save();
			this.UpdateFullEnergyLocalNotification();
		}
		else
		{
			this.RemoveEnergyDebug(value);
		}
	}

	// Token: 0x06000D24 RID: 3364 RVA: 0x0004E050 File Offset: 0x0004C250
	public void ResetPinkSlipRaceCounter()
	{
		this._pinkSlipRaceCounter = 0;
		this.Save();
	}

	// Token: 0x06000D25 RID: 3365 RVA: 0x0004E068 File Offset: 0x0004C268
	public int GetPinkSlipRaceCounter()
	{
		return this._pinkSlipRaceCounter;
	}

	// Token: 0x06000D26 RID: 3366 RVA: 0x0004E078 File Offset: 0x0004C278
	public void IncrementPinkSlipRaceCounter()
	{
		this._pinkSlipRaceCounter = SafeInt.op_Increment(this._pinkSlipRaceCounter);
		this.Save();
	}

	// Token: 0x06000D27 RID: 3367 RVA: 0x0004E094 File Offset: 0x0004C294
	public float GetCurrency(Profile.CURRENCY_TYPE currencyType)
	{
		if (currencyType == Profile.CURRENCY_TYPE.SOFT)
		{
			return (float)this.SoftCurrency;
		}
		return (float)this.HardCurrency;
	}

	// Token: 0x06000D28 RID: 3368 RVA: 0x0004E0AC File Offset: 0x0004C2AC
	public void HardCurrencySpent(int amount, string item, int xpAward)
	{
		int num = ((xpAward < 0) ? Economy.CalculateXPForHardSpent(amount, true) : xpAward);
		this.AddXP(num);
		TournamentManager.Instance.ReportXPFromSpend(num, amount, true, item);
	}

	// Token: 0x06000D29 RID: 3369 RVA: 0x0004E0E4 File Offset: 0x0004C2E4
	public void CacheXp(string key, int value)
	{
		this._cachedRewards.AddRewardItem(key, RewardCache.RewardType.Xp, value);
		this.Save();
	}

	// Token: 0x06000D2A RID: 3370 RVA: 0x0004E0FC File Offset: 0x0004C2FC
	public void CacheSoftCurrency(string key, int value)
	{
		this._cachedRewards.AddRewardItem(key, RewardCache.RewardType.SoftCurrency, value);
		this.Save();
	}

	// Token: 0x06000D2B RID: 3371 RVA: 0x0004E114 File Offset: 0x0004C314
	public void CacheHardCurrency(string key, int value)
	{
		this._cachedRewards.AddRewardItem(key, RewardCache.RewardType.HardCurrency, value);
		this.Save();
	}

	// Token: 0x06000D2C RID: 3372 RVA: 0x0004E12C File Offset: 0x0004C32C
	public void CacheRespect(string key, int value)
	{
		this._cachedRewards.AddRewardItem(key, RewardCache.RewardType.Respect, value);
		this.Save();
	}

	// Token: 0x06000D2D RID: 3373 RVA: 0x0004E144 File Offset: 0x0004C344
	public void GrantCachedRewards(string key)
	{
		this._cachedRewards.GrantRewards(key);
	}

	// Token: 0x06000D2E RID: 3374 RVA: 0x0004E154 File Offset: 0x0004C354
	public void GrantAllCachedRewards()
	{
		this._cachedRewards.GrantAllRewards();
	}

	// Token: 0x06000D2F RID: 3375 RVA: 0x0004E164 File Offset: 0x0004C364
	public void AddFailsafeRespect(int value)
	{
		this._cachedRewards.AddRewardItem(this.failsafeString, RewardCache.RewardType.Respect, value);
	}

	// Token: 0x06000D30 RID: 3376 RVA: 0x0004E17C File Offset: 0x0004C37C
	public void RemoveFailsafe()
	{
		this._cachedRewards.RemoveRewards(this.failsafeString);
	}

	// Token: 0x06000D31 RID: 3377 RVA: 0x0004E190 File Offset: 0x0004C390
	public void AdjustSoftCurrency(int value)
	{
		if (value != 0)
		{
			global::EB.Debug.LogError("Not implemented", new object[0]);
		}
	}

	// Token: 0x06000D32 RID: 3378 RVA: 0x0004E1A8 File Offset: 0x0004C3A8
	public void AddSoftCurrency(int value)
	{
		if (value > 0)
		{
			AudioControl.PlaySoftCurrencyUp();
			CurrencyManager.Instance.CreditSoftCurrency(value);
		}
	}

	// Token: 0x06000D33 RID: 3379 RVA: 0x0004E1C4 File Offset: 0x0004C3C4
	public IEnumerator DebitSoftCurrency(int value, string item, int xpAward, global::EB.Action<bool> cb)
	{
		global::EB.Debug.Log("DebitSoftCurrency: " + value, new object[0]);
		if (value < 0)
		{
			if (cb != null)
			{
				cb(false);
			}
			yield break;
		}
		if (this.SoftCurrency >= value)
		{
			int xp = ((xpAward < 0) ? Economy.CalculateXPForSoftSpent(value, PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountDiscount > 0f) : xpAward);
			global::EB.Debug.Log(string.Concat(new object[] { "DebitSoftCurrency value = ", value, " xp = ", xp }), new object[0]);
			CurrencyManager.Instance.DebitSoftCurrency(value, xpAward, item, SafeAction.Wrap<bool>(this, delegate(bool success)
			{
				if (success)
				{
					this.UpdateAchievementSpentSoft();
				}
				if (cb != null)
				{
					cb(success);
				}
			}));
			yield break;
		}
		if (cb != null)
		{
			cb(false);
		}
		yield break;
	}

	// Token: 0x06000D34 RID: 3380 RVA: 0x0004E21C File Offset: 0x0004C41C
	private void UpdateAchievementSpentSoft()
	{
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x06000D35 RID: 3381 RVA: 0x0004E220 File Offset: 0x0004C420
	// (set) Token: 0x06000D36 RID: 3382 RVA: 0x0004E228 File Offset: 0x0004C428
	public string CurrentMapId
	{
		get
		{
			return this._currentMapId;
		}
		set
		{
			this._currentMapId = value;
		}
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x06000D37 RID: 3383 RVA: 0x0004E234 File Offset: 0x0004C434
	// (set) Token: 0x06000D38 RID: 3384 RVA: 0x0004E23C File Offset: 0x0004C43C
	public string JustFinishedRaceId
	{
		get
		{
			return this._justfinishedRaceId;
		}
		set
		{
			this._justfinishedRaceId = value;
			this._justfinishedRaceIdInGame = value;
			this.Save();
		}
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x06000D39 RID: 3385 RVA: 0x0004E254 File Offset: 0x0004C454
	public string JustfinishedRaceIdInGame
	{
		get
		{
			return this._justfinishedRaceIdInGame;
		}
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x06000D3A RID: 3386 RVA: 0x0004E25C File Offset: 0x0004C45C
	// (set) Token: 0x06000D3B RID: 3387 RVA: 0x0004E264 File Offset: 0x0004C464
	public UserSettings UserSettings
	{
		get
		{
			return this._userSettings;
		}
		set
		{
			this._userSettings = value;
			this.Save();
		}
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x0004E274 File Offset: 0x0004C474
	public void AddBossPinkSlipExpiryTime(MapManager.Class raceClass, int expirationTime)
	{
		this._bossPinkSlipExpiryTime[raceClass.ToString()] = expirationTime;
		this.Save();
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x0004E29C File Offset: 0x0004C49C
	public int GetBossPinkSlipExpiryTime(MapManager.Class raceClass)
	{
		if (this._bossPinkSlipExpiryTime.Contains(raceClass.ToString()))
		{
			return (int)this._bossPinkSlipExpiryTime[raceClass.ToString()];
		}
		return Profile.BOSS_PINK_SLIP_DISABLED;
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x0004E2E8 File Offset: 0x0004C4E8
	public bool IsBossPinkSlipRaceExpired(MapManager.Class raceClass)
	{
		int bossPinkSlipExpiryTime = this.GetBossPinkSlipExpiryTime(raceClass);
		return bossPinkSlipExpiryTime != Profile.BOSS_PINK_SLIP_DISABLED && bossPinkSlipExpiryTime != Profile.BOSS_PINK_SLIP_ENABLED && bossPinkSlipExpiryTime <= global::EB.Time.Now;
	}

	// Token: 0x06000D3F RID: 3391 RVA: 0x0004E324 File Offset: 0x0004C524
	public void AddRaceWon(string raceID)
	{
		global::EB.Debug.Log("AddRaceWon: " + raceID, new object[0]);
		raceID = RaceDB.SanitizeRaceId(raceID);
		if (!this._wonRaces.Contains(raceID))
		{
			StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.UNIQUE_WINS);
			this._wonRaces[raceID] = 1;
		}
		else
		{
			this._wonRaces[raceID] = 1 + (int)this._wonRaces[raceID];
		}
		StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.WINS);
		StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.WIN_STREAK);
		StatManager.Instance.SetStat(StatManager.STAT_TYPE.LOSS_STREAK, 0f);
		this.Save();
		AchievementManager.AddRaceWon(raceID);
		global::EB.Sequence.Component.Activate(base.gameObject, raceID, typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000D40 RID: 3392 RVA: 0x0004E3F0 File Offset: 0x0004C5F0
	public void AddRaceLost(string raceID)
	{
		global::EB.Debug.Log("AddRaceLost: " + raceID, new object[0]);
		raceID = RaceDB.SanitizeRaceId(raceID);
		if (!this._lostRaces.Contains(raceID))
		{
			StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.UNIQUE_LOSSES);
			this._lostRaces[raceID] = 1;
		}
		else
		{
			this._lostRaces[raceID] = 1 + (int)this._lostRaces[raceID];
		}
		StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.LOSSES);
		StatManager.Instance.IncrementStat(StatManager.STAT_TYPE.LOSS_STREAK);
		StatManager.Instance.SetStat(StatManager.STAT_TYPE.WIN_STREAK, 0f);
		this.Save();
	}

	// Token: 0x06000D41 RID: 3393 RVA: 0x0004E4A0 File Offset: 0x0004C6A0
	public bool IsRaceWon(string raceID)
	{
		if (!string.IsNullOrEmpty(raceID))
		{
			raceID = RaceDB.SanitizeRaceId(raceID);
		}
		return this._wonRaces.Contains(raceID) && (int)this._wonRaces[raceID] >= 1;
	}

	// Token: 0x06000D42 RID: 3394 RVA: 0x0004E4F0 File Offset: 0x0004C6F0
	public int TotalWon(string raceID)
	{
		if (!string.IsNullOrEmpty(raceID))
		{
			raceID = RaceDB.SanitizeRaceId(raceID);
		}
		if (this._wonRaces.Contains(raceID))
		{
			return (int)this._wonRaces[raceID];
		}
		return 0;
	}

	// Token: 0x06000D43 RID: 3395 RVA: 0x0004E52C File Offset: 0x0004C72C
	public bool IsRaceLost(string raceID)
	{
		if (!string.IsNullOrEmpty(raceID))
		{
			raceID = RaceDB.SanitizeRaceId(raceID);
		}
		return this._lostRaces.Contains(raceID) && (int)this._lostRaces[raceID] >= 1;
	}

	// Token: 0x06000D44 RID: 3396 RVA: 0x0004E57C File Offset: 0x0004C77C
	public bool IsRacePlayed(string raceID)
	{
		return this.TotalWon(raceID) > 0 || this.TotalLost(raceID) > 0;
	}

	// Token: 0x06000D45 RID: 3397 RVA: 0x0004E598 File Offset: 0x0004C798
	public float GetRacesPlayedByClass(MapManager.Class mapClass)
	{
		switch (mapClass)
		{
		case MapManager.Class.ONE:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_ONE);
		case MapManager.Class.TWO:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_TWO);
		case MapManager.Class.THREE:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_THREE);
		case MapManager.Class.FOUR:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FOUR);
		case MapManager.Class.FIVE:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FIVE);
		case MapManager.Class.SIX:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_SIX);
		default:
			return 0f;
		}
	}

	// Token: 0x06000D46 RID: 3398 RVA: 0x0004E620 File Offset: 0x0004C820
	public float GetRaceWarsPlayedByClass(MapManager.Class mapClass)
	{
		switch (mapClass)
		{
		case MapManager.Class.ONE:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_ONE_RW);
		case MapManager.Class.TWO:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_TWO_RW);
		case MapManager.Class.THREE:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_THREE_RW);
		case MapManager.Class.FOUR:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FOUR_RW);
		case MapManager.Class.FIVE:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_FIVE_RW);
		case MapManager.Class.SIX:
			return StatManager.Instance.GetStat(StatManager.STAT_TYPE.GAMES_PLAYED_CLASS_SIX_RW);
		default:
			return 0f;
		}
	}

	// Token: 0x06000D47 RID: 3399 RVA: 0x0004E6A8 File Offset: 0x0004C8A8
	public bool IsRaceClassCompleted(MapManager.Class raceClass, RaceDB.RACE_MODE raceMode)
	{
		List<string> raceIds = RaceDB.GetRaceIds(raceClass, raceMode);
		if (raceIds == null)
		{
			return false;
		}
		foreach (string text in raceIds)
		{
			if (!this.IsRaceWon(text))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000D48 RID: 3400 RVA: 0x0004E728 File Offset: 0x0004C928
	public MapManager.Class GetLastCompletedStoryClass()
	{
		MapManager.Class @class = MapManager.Class.ZERO;
		int maxClass = (int)Tuning.Instance.MaxClass;
		for (int i = 1; i < maxClass; i++)
		{
			if (!this.IsRaceClassCompleted((MapManager.Class)i, RaceDB.RACE_MODE.STORY))
			{
				break;
			}
			@class = (MapManager.Class)i;
		}
		return @class;
	}

	// Token: 0x06000D49 RID: 3401 RVA: 0x0004E770 File Offset: 0x0004C970
	public MapManager.Class GetHighestUnlockedClass()
	{
		MapManager.Class lastCompletedStoryClass = this.GetLastCompletedStoryClass();
		return (MapManager.Class)Mathf.Min((int)(lastCompletedStoryClass + 1), (int)Tuning.Instance.MaxClass);
	}

	// Token: 0x06000D4A RID: 3402 RVA: 0x0004E798 File Offset: 0x0004C998
	public int TotalLost(string raceID)
	{
		if (this._lostRaces.Contains(raceID))
		{
			return (int)this._lostRaces[raceID];
		}
		return 0;
	}

	// Token: 0x06000D4B RID: 3403 RVA: 0x0004E7CC File Offset: 0x0004C9CC
	public void AiCarRewarded(string raceID)
	{
		if (!this.IsAiCarRewarded(raceID))
		{
			this._aiCarRewardedRaces.Add(raceID);
			this.Save();
		}
	}

	// Token: 0x06000D4C RID: 3404 RVA: 0x0004E7F0 File Offset: 0x0004C9F0
	public bool IsAiCarRewarded(string raceID)
	{
		return this._aiCarRewardedRaces.Contains(raceID);
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0004E800 File Offset: 0x0004CA00
	public int XP
	{
		get
		{
			return this._xp;
		}
	}

	// Token: 0x06000D4E RID: 3406 RVA: 0x0004E810 File Offset: 0x0004CA10
	public void AddXP(int val)
	{
		int level = this.Level;
		this._xp += Mathf.Max(0, val);
		this.UpdateLevel();
		int level2 = this.Level;
		this.Save();
		this.DisplayLevelUp(level, level2);
	}

	// Token: 0x06000D4F RID: 3407 RVA: 0x0004E860 File Offset: 0x0004CA60
	public void UpdateXP(int oldXp, int newXp)
	{
		int level = this.Level;
		this._xp = newXp;
		this.UpdateLevel();
		int level2 = this.Level;
		this.DisplayLevelUp(level, level2);
	}

	// Token: 0x06000D50 RID: 3408 RVA: 0x0004E898 File Offset: 0x0004CA98
	private void DisplayLevelUp(int oldLevel, int newLevel)
	{
		List<string> list = new List<string>();
		if (global::UnityEngine.Time.timeScale == 0f)
		{
			list.Add("ResultsUI");
			list.Add("GarageUI");
		}
		if (newLevel == oldLevel + 1)
		{
			ScreenManager.Instance.QueuePopup("LevelUpUI", true, list);
			this._numOfLevelUpPopups = 1;
			Hub.Instance.InventoryManager.Async("sync", null);
		}
		else if (newLevel > oldLevel + 1)
		{
			this._numOfLevelUpPopups = newLevel - oldLevel;
			global::EB.Debug.Log("leveled up more than once num of levels leveled up = " + this._numOfLevelUpPopups, new object[0]);
			ScreenManager.Instance.QueuePopup("LevelUpUI", true, list);
		}
		int num = 2;
		string text = string.Empty;
		text = Leaderboards.xp;
		Hub.Instance.LeaderboardManager.ReportScore(num, text, string.Empty, global::EB.Sparx.LeaderboardManager.UpdateType.Set, this.XP, new string[0]);
	}

	// Token: 0x06000D51 RID: 3409 RVA: 0x0004E98C File Offset: 0x0004CB8C
	public IEnumerator TimesLeveledUp()
	{
		if (this._numOfLevelUpPopups > 1)
		{
			ScreenManager.Instance.ClosePopup();
			this._numOfLevelUpPopups = SafeInt.op_Decrement(this._numOfLevelUpPopups);
			yield return new WaitForEndOfFrame();
			ScreenManager.Instance.OpenPopup("LevelUpUI", true);
		}
		else
		{
			this._numOfLevelUpPopups = 0;
			ScreenManager.Instance.ClosePopup();
		}
		this.Save();
		yield return null;
		yield break;
	}

	// Token: 0x06000D52 RID: 3410 RVA: 0x0004E9A8 File Offset: 0x0004CBA8
	public void ClearXP()
	{
		this._xp = 0;
		this.UpdateLevel();
		this.Save();
	}

	// Token: 0x06000D53 RID: 3411 RVA: 0x0004E9C4 File Offset: 0x0004CBC4
	public void AddRespectPoints(int val)
	{
		this._respectPoints += val;
		this.Save();
	}

	// Token: 0x06000D54 RID: 3412 RVA: 0x0004E9E4 File Offset: 0x0004CBE4
	public void ClearRespectPoints()
	{
		this._respectPoints = 0;
		this.Save();
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0004E9FC File Offset: 0x0004CBFC
	public int RespectPoints
	{
		get
		{
			return this._respectPoints;
		}
	}

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x06000D56 RID: 3414 RVA: 0x0004EA0C File Offset: 0x0004CC0C
	public int Level
	{
		get
		{
			return this._level;
		}
	}

	// Token: 0x06000D57 RID: 3415 RVA: 0x0004EA1C File Offset: 0x0004CC1C
	private void UpdateLevel()
	{
		int num = this._lastLevel;
		this._level = 0;
		Tuning.LevelInfo[] levels = Tuning.Instance.Levels;
		foreach (Tuning.LevelInfo levelInfo in levels)
		{
			if (levelInfo.XP > this.XP)
			{
				break;
			}
			this._level = levelInfo.Level;
			if (this._level > num && num >= 0 && Tuning.Instance.GrantFuelOnLevelup)
			{
				this.RefillEnergy();
			}
		}
		this._lastLevel = this.Level;
		Telemetry.UserLevel = this.Level;
	}

	// Token: 0x06000D58 RID: 3416 RVA: 0x0004EAE0 File Offset: 0x0004CCE0
	public bool GetXPRangeForLevel(int level, out int startXP, out int endXP)
	{
		Tuning.LevelInfo[] levels = Tuning.Instance.Levels;
		int num = level + 1;
		int num2 = 0;
		startXP = 0;
		endXP = 0;
		foreach (Tuning.LevelInfo levelInfo in levels)
		{
			if (levelInfo.Level == level)
			{
				startXP = levelInfo.XP;
				num2++;
				if (num2 == 2)
				{
					return true;
				}
			}
			if (levelInfo.Level == level + 1)
			{
				endXP = levelInfo.XP;
				num2++;
				if (num2 == 2)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x0004EB6C File Offset: 0x0004CD6C
	public static void AddItemToInventory(string carPrefabName, CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		Hub.Instance.InventoryManager.AddItem(CarDB.TrimCarNamePrefix(carPrefabName) + "_" + visualUpgradeMetadata.Hash.ToString(), 1);
	}

	// Token: 0x06000D5A RID: 3418 RVA: 0x0004EBA8 File Offset: 0x0004CDA8
	public static void AddRimToInventory(string carPrefabName, CarDB.VisualUpgradeMetaData rimVUMetadata, CarDB.VisualUpgradeMetaData rimPaintVUMetadata)
	{
		Hub.Instance.InventoryManager.AddItem(string.Concat(new string[]
		{
			CarDB.TrimCarNamePrefix(carPrefabName),
			"_",
			rimVUMetadata.Hash.ToString(),
			"_",
			rimPaintVUMetadata.Hash.ToString()
		}), 1);
	}

	// Token: 0x06000D5B RID: 3419 RVA: 0x0004EC0C File Offset: 0x0004CE0C
	public static bool RimOwned(string carPrefabName, CarDB.VisualUpgradeMetaData rimVUMetadata, CarDB.VisualUpgradeMetaData rimPaintVUMetadata)
	{
		return Hub.Instance.InventoryManager.GetCount(string.Concat(new string[]
		{
			CarDB.TrimCarNamePrefix(carPrefabName),
			"_",
			rimVUMetadata.Hash.ToString(),
			"_",
			rimPaintVUMetadata.Hash.ToString()
		})) > 0;
	}

	// Token: 0x06000D5C RID: 3420 RVA: 0x0004EC78 File Offset: 0x0004CE78
	public static bool ItemOwned(string carPrefabName, CarDB.VisualUpgradeMetaData visualUpgradeMetadata)
	{
		return Hub.Instance.InventoryManager.GetCount(CarDB.TrimCarNamePrefix(carPrefabName) + "_" + visualUpgradeMetadata.Hash.ToString()) > 0 || Hub.Instance.InventoryManager.GetCount("all_" + visualUpgradeMetadata.Hash.ToString()) > 0;
	}

	// Token: 0x06000D5D RID: 3421 RVA: 0x0004ECEC File Offset: 0x0004CEEC
	private void ResetProfileData(Id userId)
	{
		global::EB.Debug.Log("DEFAULT DATA!!!!!!!!", new object[0]);
		this._currentRaceId = string.Empty;
		this._currentMapId = "e_story_01";
		this._justfinishedRaceId = string.Empty;
		this._justfinishedRaceIdInGame = string.Empty;
		this._userSettings = new UserSettings();
		this._soft = Tuning.Instance.DefaultSoftCurrency;
		this._energy = 0;
		this._energyTime = 0;
		this._onlineFuel = 0;
		this._onlineFuelTime = 0;
		this._activeRecipeHash = CarDB.GetDefaultCarRecipeHash();
		this._activeCarId = string.Empty;
		this._lastCompletedTutorialId = 0;
		this._xp = 0;
		this._respectPoints = 0;
		this._lastLogoutTime = 0;
		this._energyUpgrade = false;
		this._onlineFuelUpgrade = false;
		this._samsungRewarded = false;
		this._showedControlsUI = false;
		this._showedGachaInfoUI = false;
		this._wonRaces.Clear();
		this._lostRaces.Clear();
		this._bossPinkSlipExpiryTime.Clear();
		this._aiCarRewardedRaces.Clear();
		this._promotedStoryCar = string.Empty;
		this._numOfLevelUpPopups = 0;
		this._pinkSlipRaceCounter = 0;
		this._pendingConsumableTransactions.Clear();
		this._cachedRewards = new RewardCache(this);
		foreach (IProfileListenerInterface profileListenerInterface in this._listeners)
		{
			profileListenerInterface.Reset();
		}
	}

	// Token: 0x06000D5E RID: 3422 RVA: 0x0004EEC0 File Offset: 0x0004D0C0
	public IEnumerator Save(Id userId, Hashtable data)
	{
		Serialization.Serialize("crid", this._currentRaceId, data);
		Serialization.Serialize("cmid", this._currentMapId, data);
		Serialization.Serialize("jfrid", this._justfinishedRaceId, data);
		Serialization.Serialize("settings", this._userSettings.ToJson(), data);
		Serialization.Serialize("active_carid", this._activeCarId, data);
		Serialization.Serialize("promo_story_car", CarDB.TrimCarNamePrefix(this._promotedStoryCar), data);
		Serialization.Serialize("coins", this._soft, data);
		Serialization.Serialize("energy", this._energy, data);
		Serialization.Serialize("time", this._energyTime, data);
		Serialization.Serialize("battery", this._onlineFuel, data);
		Serialization.Serialize("bat_time", this._onlineFuelTime, data);
		Serialization.Serialize("active_recipe", this._activeRecipeHash, data);
		Serialization.Serialize("tut_id", this._lastCompletedTutorialId, data);
		Serialization.Serialize("xp", this._xp, data);
		Serialization.Serialize("rp", this._respectPoints, data);
		Serialization.Serialize("lan", (int)this._language, data);
		Serialization.Serialize("ll_time", global::EB.Time.Now, data);
		Serialization.Serialize("numLevelups", this._numOfLevelUpPopups, data);
		Serialization.Serialize("ps_count", this._pinkSlipRaceCounter, data);
		Serialization.Serialize("goal_comp", this._newGoalsCompleted, data);
		Serialization.Serialize("prize_check", this._lastPrizeCheckTime, data);
		Serialization.Serialize("nrg_up", this._energyUpgrade, data);
		Serialization.Serialize("bat_up", this._onlineFuelUpgrade, data);
		Serialization.Serialize("so", this._sonyRewarded, data);
		Serialization.Serialize("sa", this._samsungRewarded, data);
		Serialization.Serialize("controlsui", this._showedControlsUI, data);
		Serialization.Serialize("gchanfoui", this._showedGachaInfoUI, data);
		global::EB.Debug.Log("++++++ saving pending purchases " + JSON.Stringify(this._pendingConsumableTransactions), new object[0]);
		Serialization.Serialize("pending_consumable_transactions", JSON.Stringify(this._pendingConsumableTransactions), data);
		data["won_races"] = this._wonRaces;
		data["lost_races"] = this._lostRaces;
		data["ai_car_rewarded_races"] = this._aiCarRewardedRaces.ToArray();
		data["bps_expiry_time"] = this._bossPinkSlipExpiryTime;
		global::EB.Debug.Log("Cached Rewards save", new object[0]);
		this._cachedRewards.Save(ref data);
		yield break;
	}

	// Token: 0x06000D5F RID: 3423 RVA: 0x0004EEEC File Offset: 0x0004D0EC
	public IEnumerator Load(Id userId, Hashtable data)
	{
		this.ResetProfileData(userId);
		string stringVal = string.Empty;
		if (Serialization.Deserialize<string>("crid", data, ref stringVal))
		{
			this._currentRaceId = RaceDB.SanitizeRaceId(stringVal);
		}
		if (Serialization.Deserialize<string>("cmid", data, ref stringVal))
		{
			this._currentMapId = RaceDB.SanitizeRaceId(stringVal);
		}
		if (Serialization.Deserialize<string>("jfrid", data, ref stringVal))
		{
			this._justfinishedRaceId = RaceDB.SanitizeRaceId(stringVal);
		}
		if (Serialization.Deserialize<string>("settings", data, ref stringVal))
		{
			this._userSettings = new UserSettings(stringVal);
		}
		if (Serialization.Deserialize<string>("active_carid", data, ref stringVal))
		{
			this._activeCarId = stringVal;
		}
		if (Serialization.Deserialize<string>("promo_story_car", data, ref stringVal))
		{
			this._promotedStoryCar = CarDB.AddCarNamePrefix(stringVal);
		}
		int value = 0;
		if (Serialization.Deserialize<int>("coins", data, ref value))
		{
			this._soft = value;
		}
		if (Serialization.Deserialize<int>("energy", data, ref value))
		{
			this._energy = value;
		}
		if (Serialization.Deserialize<int>("time", data, ref value))
		{
			this._energyTime = value;
		}
		if (Serialization.Deserialize<int>("battery", data, ref value))
		{
			this._onlineFuel = value;
		}
		if (Serialization.Deserialize<int>("bat_time", data, ref value))
		{
			this._onlineFuelTime = value;
		}
		if (Serialization.Deserialize<int>("active_recipe", data, ref value))
		{
			this._activeRecipeHash = value;
		}
		if (Serialization.Deserialize<int>("tut_id", data, ref value))
		{
			this._lastCompletedTutorialId = value;
		}
		if (Serialization.Deserialize<int>("ll_time", data, ref value))
		{
			this._lastLogoutTime = value;
		}
		if (Serialization.Deserialize<int>("numLevelups", data, ref value))
		{
			this._numOfLevelUpPopups = value;
		}
		if (Serialization.Deserialize<int>("ps_count", data, ref value))
		{
			this._pinkSlipRaceCounter = value;
		}
		if (Serialization.Deserialize<int>("goal_comp", data, ref value))
		{
			this._newGoalsCompleted = value;
		}
		if (Serialization.Deserialize<int>("prize_check", data, ref value))
		{
			this._lastPrizeCheckTime = value;
		}
		global::EB.Debug.Log("LAST COMPLETED TUTORIAL ID: " + this._lastCompletedTutorialId, new object[0]);
		this._lastCompletedTutorialId = TutorialManager.GetCorrectedLastCompletedTutorialID(this._lastCompletedTutorialId);
		if (DebugSettings.SkipTutorials)
		{
			this._lastCompletedTutorialId = 17;
			this._postLoadSaveRequired = true;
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
		}
		if (Serialization.Deserialize<int>("xp", data, ref value))
		{
			this._xp = value;
		}
		if (Serialization.Deserialize<int>("rp", data, ref value))
		{
			this._respectPoints = value;
		}
		if (Serialization.Deserialize<int>("lan", data, ref value))
		{
			this._language = (Language)value;
		}
		bool boolVal = false;
		if (Serialization.Deserialize<bool>("nrg_up", data, ref boolVal))
		{
			this._energyUpgrade = boolVal;
		}
		if (Serialization.Deserialize<bool>("bat_up", data, ref boolVal))
		{
			this._onlineFuelUpgrade = boolVal;
		}
		if (Serialization.Deserialize<bool>("so", data, ref boolVal))
		{
			this._samsungRewarded = boolVal;
		}
		if (Serialization.Deserialize<bool>("sa", data, ref boolVal))
		{
			this._samsungRewarded = boolVal;
		}
		if (Serialization.Deserialize<bool>("controlsui", data, ref boolVal))
		{
			this._showedControlsUI = boolVal;
		}
		if (Serialization.Deserialize<bool>("gchanfoui", data, ref boolVal))
		{
			this._showedGachaInfoUI = boolVal;
		}
		string stringHashtableVal = string.Empty;
		try
		{
			if (Serialization.Deserialize<string>("pending_consumable_transactions", data, ref stringHashtableVal))
			{
				global::EB.Debug.Log("+++++++ saved consumables: " + stringHashtableVal, new object[0]);
				this._pendingConsumableTransactions = (Hashtable)JSON.Parse(stringHashtableVal);
			}
		}
		catch (Exception ex)
		{
			Exception e = ex;
			global::EB.Debug.Log("Failed to deserialize _pendingConsumableTransactions hashtable! parsing:" + stringHashtableVal, new object[0]);
			global::EB.Debug.Log(e.ToString(), new object[0]);
			this._pendingConsumableTransactions = new Hashtable();
		}
		Hashtable tmp = Dot.Object("won_races", data, new Hashtable());
		foreach (object obj in tmp)
		{
			DictionaryEntry pair = (DictionaryEntry)obj;
			string key = (string)pair.Key;
			this._wonRaces[RaceDB.SanitizeRaceId(key)] = Convert.ToInt32(pair.Value);
		}
		tmp = Dot.Object("lost_races", data, new Hashtable());
		foreach (object obj2 in tmp)
		{
			DictionaryEntry pair2 = (DictionaryEntry)obj2;
			string key2 = (string)pair2.Key;
			this._lostRaces[RaceDB.SanitizeRaceId(key2)] = Convert.ToInt32(pair2.Value);
		}
		ArrayList tmpArray = Dot.Array("ai_car_rewarded_races", data, new ArrayList());
		foreach (object item in tmpArray)
		{
			this._aiCarRewardedRaces.Add(item.ToString());
		}
		tmp = Dot.Object("bps_expiry_time", data, new Hashtable());
		foreach (object obj3 in tmp)
		{
			DictionaryEntry pair3 = (DictionaryEntry)obj3;
			this._bossPinkSlipExpiryTime[pair3.Key] = Convert.ToInt32(pair3.Value);
		}
		this._cachedRewards.Load(ref data);
		this.ValidateData();
		this.UpdateLevel();
		this.FixupDefaultCar();
		yield break;
	}

	// Token: 0x06000D60 RID: 3424 RVA: 0x0004EF24 File Offset: 0x0004D124
	private void ValidateData()
	{
		Mathf.Clamp(this._energy, 0, this.EnergyMax);
		Mathf.Clamp(this._onlineFuel, 0, this.OnlineFuelMax);
	}

	// Token: 0x06000D61 RID: 3425 RVA: 0x0004EF64 File Offset: 0x0004D164
	public void FixupDefaultCar()
	{
		if (this._activeRecipeHash == CarDB.GetDefaultCarRecipeHash() && CarManager.Instance.OwnedCars.Count > 0)
		{
			this._activeRecipeHash = CarManager.Instance.OwnedCars[0].recipe.hash;
			this._activeCarId = CarManager.Instance.OwnedCars[0].carId;
		}
		if (CarManager.Instance.OwnedCars.Count > 0 && string.IsNullOrEmpty(this._activeCarId))
		{
			List<CarManager.CarRecord> cars = CarManager.Instance.GetCars(this._activeRecipeHash);
			if (cars.Count > 0)
			{
				this._activeCarId = CarManager.Instance.GetCars(this._activeRecipeHash)[0].carId;
			}
		}
	}

	// Token: 0x06000D62 RID: 3426 RVA: 0x0004F034 File Offset: 0x0004D234
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0004F048 File Offset: 0x0004D248
	public string Key
	{
		get
		{
			return "profile";
		}
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x06000D64 RID: 3428 RVA: 0x0004F050 File Offset: 0x0004D250
	public bool PostLoadSaveRequired
	{
		get
		{
			return this._postLoadSaveRequired;
		}
	}

	// Token: 0x06000D65 RID: 3429 RVA: 0x0004F058 File Offset: 0x0004D258
	public static bool DlcItemOwned(Profile.DLC_TYPE dlcType)
	{
		if (dlcType != Profile.DLC_TYPE.SUPER_NOS)
		{
			return dlcType == Profile.DLC_TYPE.VIP && Hub.Instance.InventoryManager.GetCount("vipclub") > 0;
		}
		return Hub.Instance.InventoryManager.GetCount("supernos") > 0;
	}

	// Token: 0x06000D66 RID: 3430 RVA: 0x0004F0AC File Offset: 0x0004D2AC
	public static void AddDlcItem(Profile.DLC_TYPE dlcType)
	{
		if (dlcType == Profile.DLC_TYPE.SUPER_NOS)
		{
			Hub.Instance.InventoryManager.AddItem("supernos", 1);
			return;
		}
		if (dlcType != Profile.DLC_TYPE.VIP)
		{
			return;
		}
		Hub.Instance.InventoryManager.AddItem("vipclub", 1);
	}

	// Token: 0x06000D67 RID: 3431 RVA: 0x0004F0FC File Offset: 0x0004D2FC
	public static void UseDlcItem(Profile.DLC_TYPE dlcType)
	{
		if (dlcType != Profile.DLC_TYPE.SUPER_NOS)
		{
			return;
		}
		Hub.Instance.InventoryManager.UseItem("supernos", 1);
	}

	// Token: 0x06000D68 RID: 3432 RVA: 0x0004F130 File Offset: 0x0004D330
	public void AddPendingPurchaseReceipt(string receipt, string sku)
	{
		this._pendingConsumableTransactions[receipt] = sku;
		this.Save();
	}

	// Token: 0x06000D69 RID: 3433 RVA: 0x0004F148 File Offset: 0x0004D348
	public bool RemovePendingPurchaseReceipt(string receipt)
	{
		this._pendingConsumableTransactions.Remove(receipt);
		return true;
	}

	// Token: 0x06000D6A RID: 3434 RVA: 0x0004F158 File Offset: 0x0004D358
	public Hashtable GetPendingPurchaseReceipts()
	{
		return this._pendingConsumableTransactions;
	}

	// Token: 0x06000D6B RID: 3435 RVA: 0x0004F160 File Offset: 0x0004D360
	private void UpdateFullEnergyLocalNotification()
	{
		string @string = Localizer.GetString("ID_UI_NOTIFICATION_FULL_FUEL");
		DateTime dateTime = DateTime.Now.AddSeconds((double)this.TimeToFullEnergy);
		LocalNotificationManager.Instance.AddUniqueNotification(@string, dateTime, LocalNotificationManager.NotificationType.FullEnergy);
	}

	// Token: 0x06000D6C RID: 3436 RVA: 0x0004F19C File Offset: 0x0004D39C
	public void UpdateRaceLeaderboard(string raceID, float finishTime)
	{
		global::EB.Debug.Log(string.Concat(new object[] { "UpdateRaceLeaderboard: ", raceID, " with finishTime ", finishTime }), new object[0]);
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(raceID);
		string text = string.Empty;
		if (raceDB.RaceType == RaceDB.RACE_TYPE.DRAG)
		{
			if (raceDB.raceMode == RaceDB.RACE_MODE.CHALLENGE)
			{
				switch (raceDB.raceClass)
				{
				case MapManager.Class.ONE:
				{
					int num = 3;
					text = Leaderboards.drag1;
					this.UpdateRaceLeaderboard(StatManager.STAT_TYPE.LB_DRAG_CHALLENGE_1, num, text, finishTime);
					break;
				}
				case MapManager.Class.TWO:
				{
					int num2 = 4;
					text = Leaderboards.drag2;
					this.UpdateRaceLeaderboard(StatManager.STAT_TYPE.LB_DRAG_CHALLENGE_2, num2, text, finishTime);
					break;
				}
				case MapManager.Class.THREE:
				{
					int num3 = 5;
					text = Leaderboards.drag3;
					this.UpdateRaceLeaderboard(StatManager.STAT_TYPE.LB_DRAG_CHALLENGE_3, num3, text, finishTime);
					break;
				}
				case MapManager.Class.FOUR:
				{
					int num4 = 6;
					text = Leaderboards.drag4;
					this.UpdateRaceLeaderboard(StatManager.STAT_TYPE.LB_DRAG_CHALLENGE_4, num4, text, finishTime);
					break;
				}
				case MapManager.Class.FIVE:
				{
					int num5 = 7;
					text = Leaderboards.drag5;
					this.UpdateRaceLeaderboard(StatManager.STAT_TYPE.LB_DRAG_CHALLENGE_5, num5, text, finishTime);
					break;
				}
				case MapManager.Class.SIX:
				{
					int num6 = 8;
					text = Leaderboards.drag6;
					this.UpdateRaceLeaderboard(StatManager.STAT_TYPE.LB_DRAG_CHALLENGE_6, num6, text, finishTime);
					break;
				}
				}
			}
		}
		else if (raceDB.RaceType == RaceDB.RACE_TYPE.DRIFT && raceDB.raceMode == RaceDB.RACE_MODE.CHALLENGE)
		{
			if (raceID.Trim().Equals("e_drift_challenge_05"))
			{
				int num7 = 9;
				text = Leaderboards.drift1;
				this.UpdateRaceLeaderboard(StatManager.STAT_TYPE.LB_DRIFT_CHALLENGE_1_5, num7, text, finishTime);
			}
			else if (raceID.Trim().Equals("d_drift_challenge_05"))
			{
				int num8 = 10;
				text = Leaderboards.drift2;
				this.UpdateRaceLeaderboard(StatManager.STAT_TYPE.LB_DRIFT_CHALLENGE_2_5, num8, text, finishTime);
			}
			else if (raceID.Trim().Equals("c_drift_challenge_05"))
			{
				int num9 = 11;
				text = Leaderboards.drift3;
				this.UpdateRaceLeaderboard(StatManager.STAT_TYPE.LB_DRIFT_CHALLENGE_3_5, num9, text, finishTime);
			}
			else if (raceID.Trim().Equals("b_drift_challenge_05"))
			{
				int num10 = 12;
				text = Leaderboards.drift4;
				this.UpdateRaceLeaderboard(StatManager.STAT_TYPE.LB_DRIFT_CHALLENGE_4_5, num10, text, finishTime);
			}
			else if (raceID.Trim().Equals("a_drift_challenge_05"))
			{
				int num11 = 13;
				text = Leaderboards.drift5;
				this.UpdateRaceLeaderboard(StatManager.STAT_TYPE.LB_DRIFT_CHALLENGE_5_5, num11, text, finishTime);
			}
		}
	}

	// Token: 0x06000D6D RID: 3437 RVA: 0x0004F3D4 File Offset: 0x0004D5D4
	private void UpdateRaceLeaderboard(StatManager.STAT_TYPE stat, int leaderboardId, string platformLeaderboardId, float finishTime)
	{
		global::EB.Debug.Log("UpdateRaceLeaderboard for " + stat.ToString(), new object[0]);
		if (finishTime <= StatManager.Instance.GetStat(stat) || StatManager.Instance.GetStat(stat) == 0f)
		{
			global::EB.Debug.Log("better finish time for " + stat.ToString(), new object[0]);
			int num = Mathf.RoundToInt(finishTime * 100f);
			StatManager.Instance.SetStat(stat, finishTime);
			Hub.Instance.LeaderboardManager.ReportScore(leaderboardId, platformLeaderboardId, string.Empty, global::EB.Sparx.LeaderboardManager.UpdateType.Set, num, new string[0]);
			GameCenterChallengeManager.Instance.OnScoreReported(leaderboardId, num);
		}
	}

	// Token: 0x06000D6E RID: 3438 RVA: 0x0004F490 File Offset: 0x0004D690
	public List<string> GetRacesWon()
	{
		List<string> list = new List<string>();
		foreach (object obj in this._wonRaces.Keys)
		{
			string text = (string)obj;
			list.Add(RaceDB.SanitizeRaceId(text));
		}
		return list;
	}

	// Token: 0x06000D6F RID: 3439 RVA: 0x0004F510 File Offset: 0x0004D710
	public string GetLastStoryWon()
	{
		MapManager.Class highestUnlockedClass = this.GetHighestUnlockedClass();
		if (highestUnlockedClass == MapManager.Class.ZERO)
		{
			return string.Empty;
		}
		string text = MapManager.GetClassPrefix(highestUnlockedClass);
		string text2 = text + "_story_00";
		foreach (string text3 in this.GetRacesWon())
		{
			if (text3.StartsWith(text + "_story"))
			{
				if (string.Compare(text3, text2) == 1)
				{
					text2 = text3;
				}
			}
		}
		if (!(text2 == text + "_story_00"))
		{
			return text2;
		}
		MapManager.Class @class = highestUnlockedClass - 1;
		if (@class != MapManager.Class.ZERO)
		{
			text = MapManager.GetClassPrefix(@class);
			text2 = text + "_story_09";
			return text2;
		}
		return string.Empty;
	}

	// Token: 0x06000D70 RID: 3440 RVA: 0x0004F600 File Offset: 0x0004D800
	public string GetCurrentStoryRace()
	{
		MapManager.Class highestUnlockedClass = this.GetHighestUnlockedClass();
		if (highestUnlockedClass == MapManager.Class.SIX)
		{
			return string.Empty;
		}
		string classPrefix = MapManager.GetClassPrefix(highestUnlockedClass);
		int i = 1;
		string text = classPrefix + "_story_0" + i;
		while (i <= 9)
		{
			text = classPrefix + "_story_0" + i;
			if (!this.IsRaceWon(text))
			{
				return text;
			}
			i++;
		}
		global::EB.Debug.LogError("Something strange happened - highest unlocked class is " + highestUnlockedClass + " but all the story races are completed????", new object[0]);
		return string.Empty;
	}

	// Token: 0x06000D71 RID: 3441 RVA: 0x0004F69C File Offset: 0x0004D89C
	public void DebugClearStoryCar()
	{
		this._promotedStoryCar = string.Empty;
		this.Save();
	}

	// Token: 0x06000D72 RID: 3442 RVA: 0x0004F6B0 File Offset: 0x0004D8B0
	public CarDB.CarMetaData GetStoryCar(string raceId)
	{
		string[] array = Tuning.Instance.StoryRacesWithCarReq.Split(new char[] { '&' });
		CarDB.CarMetaData carMetaData = null;
		bool flag = false;
		foreach (string text in array)
		{
			if (text.Equals(raceId))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			carMetaData = this.GetSavedPromoCar();
			if (carMetaData == null)
			{
				carMetaData = this.GetUnownedCarForPromo();
				if (carMetaData == null)
				{
					carMetaData = this.GetUnpromotedCarForPromo();
					if (carMetaData == null)
					{
						carMetaData = this.GetLowestPromotedCarForPromo();
					}
				}
			}
		}
		if (carMetaData != null)
		{
			this._promotedStoryCar = carMetaData.name;
		}
		return carMetaData;
	}

	// Token: 0x06000D73 RID: 3443 RVA: 0x0004F758 File Offset: 0x0004D958
	private CarDB.CarMetaData GetSavedPromoCar()
	{
		CarDB.CarMetaData carMetaData = null;
		if (!string.IsNullOrEmpty(this._promotedStoryCar))
		{
			carMetaData = CarDB.GetCarMetaData(this._promotedStoryCar);
		}
		return carMetaData;
	}

	// Token: 0x06000D74 RID: 3444 RVA: 0x0004F784 File Offset: 0x0004D984
	private CarDB.CarMetaData GetUnownedCarForPromo()
	{
		CarDB.CarMetaData carMetaData = null;
		string[] array = Tuning.Instance.StoryRacesCarReq.Split(new char[] { '&' });
		List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
		foreach (string text in array)
		{
			string text2 = CarDB.AddCarNamePrefix(text);
			bool flag = false;
			foreach (CarManager.CarRecord carRecord in ownedCars)
			{
				if (carRecord.recipe.Name.Equals(text2))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				carMetaData = CarDB.GetCarMetaData(text2);
				break;
			}
		}
		return carMetaData;
	}

	// Token: 0x06000D75 RID: 3445 RVA: 0x0004F86C File Offset: 0x0004DA6C
	private CarDB.CarMetaData GetUnpromotedCarForPromo()
	{
		CarDB.CarMetaData carMetaData = null;
		string[] array = Tuning.Instance.StoryRacesCarReq.Split(new char[] { '&' });
		List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
		foreach (string text in array)
		{
			string text2 = CarDB.AddCarNamePrefix(text);
			foreach (CarManager.CarRecord carRecord in ownedCars)
			{
				if (carRecord.recipe.Name.Equals(text2) && string.IsNullOrEmpty(carRecord.recipe.PrestigeCar))
				{
					carMetaData = CarDB.GetCarMetaData(carRecord.recipe.hash);
					break;
				}
			}
			if (carMetaData != null)
			{
				break;
			}
		}
		return carMetaData;
	}

	// Token: 0x06000D76 RID: 3446 RVA: 0x0004F96C File Offset: 0x0004DB6C
	private CarDB.CarMetaData GetLowestPromotedCarForPromo()
	{
		CarDB.CarMetaData carMetaData = null;
		string[] array = Tuning.Instance.StoryRacesCarReq.Split(new char[] { '&' });
		List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
		CarClass.CAR_CLASS car_CLASS = CarClass.CAR_CLASS.SIX;
		foreach (string text in array)
		{
			string text2 = CarDB.AddCarNamePrefix(text);
			foreach (CarManager.CarRecord carRecord in ownedCars)
			{
				if (carRecord.recipe.Name.Equals(text2))
				{
					if (carMetaData != null)
					{
						if (carRecord.recipe.CarClass < car_CLASS)
						{
							carMetaData = CarDB.GetCarMetaData(carRecord.recipe.hash);
							car_CLASS = carRecord.recipe.CarClass;
						}
					}
					else
					{
						carMetaData = CarDB.GetCarMetaData(carRecord.recipe.hash);
						car_CLASS = carRecord.recipe.CarClass;
					}
				}
			}
		}
		return carMetaData;
	}

	// Token: 0x06000D77 RID: 3447 RVA: 0x0004FA98 File Offset: 0x0004DC98
	public IEnumerator UpdateOwnedCarScreenShots()
	{
		ScreenManager.Instance.DisplayLoadingScreen(true, "Loading_Cars");
		GameObject playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		GameObject playerCar = playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		CarCreator carCreator = playerCar.GetComponent<CarCreator>();
		string fileName = string.Empty;
		CarManager.Instance.SanitizeRecipes();
		yield return new WaitForEndOfFrame();
		CarManager.CarRecord activeCar = CarManager.Instance.GetCar(this._activeCarId, this._activeRecipeHash);
		List<CarManager.CarRecord> playerOwnedCars = CarManager.Instance.OwnedCars;
		for (int i = 0; i < playerOwnedCars.Count; i++)
		{
			if (playerOwnedCars[i].carId != this._activeCarId && !this.ScreenShotFileExists(playerOwnedCars[i]))
			{
				playerCar.SetActive(false);
				GameObject tempCar = new GameObject();
				global::UnityEngine.Object car = Assets.Load(CarDB.GetPrefabPath(playerOwnedCars[i].recipe.Name));
				tempCar = global::UnityEngine.Object.Instantiate(car, playerCarLocator.transform.position, playerCarLocator.transform.rotation) as GameObject;
				tempCar.transform.parent = playerCarLocator.transform;
				yield return carCreator.BuildVisualUpgrade(playerOwnedCars[i].recipe, tempCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
				yield return new WaitForEndOfFrame();
				this.PrepareCarForScreenShot(tempCar);
				fileName = string.Concat(new string[]
				{
					"CarThumb_",
					Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
					"_",
					playerOwnedCars[i].carId,
					"_",
					playerOwnedCars[i].recipe.GetVisualUpgradeString(),
					".jpg"
				});
				yield return base.StartCoroutine(this.TakeScreenShot(fileName));
				global::UnityEngine.Object.Destroy(tempCar);
			}
			if (i == playerOwnedCars.Count - 1)
			{
				playerCar.SetActive(true);
				if (!this.ScreenShotFileExists(activeCar))
				{
					yield return carCreator.BuildVisualUpgrade(activeCar.recipe, playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
					yield return new WaitForEndOfFrame();
					fileName = string.Concat(new string[]
					{
						"CarThumb_",
						Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
						"_",
						activeCar.carId,
						"_",
						activeCar.recipe.GetVisualUpgradeString(),
						".jpg"
					});
					yield return base.StartCoroutine(this.TakeScreenShot(fileName));
				}
			}
			yield return null;
		}
		ScreenManager.Instance.DisplayLoadingScreen(false, "Loading_Cars");
		yield return null;
		yield break;
	}

	// Token: 0x06000D78 RID: 3448 RVA: 0x0004FAB4 File Offset: 0x0004DCB4
	public IEnumerator TakeScreenShot(string fileName)
	{
		yield return new WaitForFixedUpdate();
		this.DoTakeScreenShot(fileName);
		yield break;
	}

	// Token: 0x06000D79 RID: 3449 RVA: 0x0004FAE0 File Offset: 0x0004DCE0
	private void DoTakeScreenShot(string fileName)
	{
		Camera camera = GameObject.Find("UICarScreenShotCam").camera;
		if (!global::TextureUtils.SavePictureToFile(camera, 300, 152, fileName, null))
		{
			global::EB.Debug.LogWarning("Screenshot failed!", new object[0]);
		}
	}

	// Token: 0x06000D7A RID: 3450 RVA: 0x0004FB24 File Offset: 0x0004DD24
	public void PrepareCarForScreenShot(GameObject car)
	{
		foreach (MonoBehaviour monoBehaviour in car.GetComponents<MonoBehaviour>())
		{
			monoBehaviour.enabled = false;
		}
		foreach (MonoBehaviour monoBehaviour2 in car.GetComponentsInChildren<MonoBehaviour>())
		{
			monoBehaviour2.enabled = false;
		}
		foreach (Renderer renderer in car.GetComponentsInChildren<Renderer>())
		{
			if (renderer.name.Contains("blur"))
			{
				renderer.enabled = false;
			}
		}
		car.GetComponent<CarEngine>().TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
	}

	// Token: 0x06000D7B RID: 3451 RVA: 0x0004FBE0 File Offset: 0x0004DDE0
	private bool ScreenShotFileExists(CarManager.CarRecord record)
	{
		string text = string.Concat(new string[]
		{
			Application.persistentDataPath,
			"/CarThumb_",
			Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
			"_",
			record.carId,
			"_",
			record.recipe.GetVisualUpgradeString(),
			".jpg"
		});
		return File.Exists(text);
	}

	// Token: 0x06000D7C RID: 3452 RVA: 0x0004FC68 File Offset: 0x0004DE68
	public void RegisterListener(IProfileListenerInterface listener)
	{
		this.UnregisterListener(listener);
		this._listeners.Add(listener);
	}

	// Token: 0x06000D7D RID: 3453 RVA: 0x0004FC80 File Offset: 0x0004DE80
	public void UnregisterListener(IProfileListenerInterface listener)
	{
		this._listeners.Remove(listener);
	}

	// Token: 0x06000D7E RID: 3454 RVA: 0x0004FC90 File Offset: 0x0004DE90
	private void OnApplicationPause(bool pause)
	{
		if (pause)
		{
			this.ReportFuelTelemetry();
		}
	}

	// Token: 0x06000D7F RID: 3455 RVA: 0x0004FCA0 File Offset: 0x0004DEA0
	private void OnEnteredBackground(bool willPause)
	{
		if (willPause)
		{
			this.ReportFuelTelemetry();
		}
	}

	// Token: 0x06000D80 RID: 3456 RVA: 0x0004FCB0 File Offset: 0x0004DEB0
	private void ReportFuelTelemetry()
	{
		if (Tuning.Instance != null)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["pveFuelBalance"] = this.Energy;
			hashtable["pvpFuelBalance"] = this.OnlineFuel;
			string text = "game/minimize";
			Telemetry.Event(text, 1, hashtable);
			Telemetry.Flush();
		}
	}

	// Token: 0x04000BE2 RID: 3042
	public static readonly int BOSS_PINK_SLIP_DISABLED = -2;

	// Token: 0x04000BE3 RID: 3043
	public static readonly int BOSS_PINK_SLIP_ENABLED = -1;

	// Token: 0x04000BE4 RID: 3044
	private SafeInt _soft = 0;

	// Token: 0x04000BE5 RID: 3045
	private string _justfinishedRaceId;

	// Token: 0x04000BE6 RID: 3046
	private string _justfinishedRaceIdInGame;

	// Token: 0x04000BE7 RID: 3047
	private string _currentRaceId;

	// Token: 0x04000BE8 RID: 3048
	private SafeInt _lastCompletedTutorialId = -1;

	// Token: 0x04000BE9 RID: 3049
	private string _currentMapId;

	// Token: 0x04000BEA RID: 3050
	private bool _postLoadSaveRequired;

	// Token: 0x04000BEB RID: 3051
	private SafeInt _xp;

	// Token: 0x04000BEC RID: 3052
	private SafeInt _level;

	// Token: 0x04000BED RID: 3053
	private SafeInt _lastLevel = -1;

	// Token: 0x04000BEE RID: 3054
	private SafeInt _respectPoints;

	// Token: 0x04000BEF RID: 3055
	private Language _language;

	// Token: 0x04000BF0 RID: 3056
	private SafeInt _newGoalsCompleted = 0;

	// Token: 0x04000BF1 RID: 3057
	private SafeInt _energy = 0;

	// Token: 0x04000BF2 RID: 3058
	private SafeInt _energyTime = 0;

	// Token: 0x04000BF3 RID: 3059
	private SafeBool _energyUpgrade = false;

	// Token: 0x04000BF4 RID: 3060
	private SafeInt _onlineFuel = 0;

	// Token: 0x04000BF5 RID: 3061
	private SafeInt _onlineFuelTime = 0;

	// Token: 0x04000BF6 RID: 3062
	private SafeBool _onlineFuelUpgrade = false;

	// Token: 0x04000BF7 RID: 3063
	private SafeBool _sonyRewarded = false;

	// Token: 0x04000BF8 RID: 3064
	private SafeBool _samsungRewarded = false;

	// Token: 0x04000BF9 RID: 3065
	private SafeBool _showedControlsUI = false;

	// Token: 0x04000BFA RID: 3066
	private SafeBool _showedGachaInfoUI = false;

	// Token: 0x04000BFB RID: 3067
	private SafeInt _numOfLevelUpPopups = 0;

	// Token: 0x04000BFC RID: 3068
	private UserSettings _userSettings;

	// Token: 0x04000BFD RID: 3069
	private int _activeRecipeHash;

	// Token: 0x04000BFE RID: 3070
	private string _activeCarId;

	// Token: 0x04000BFF RID: 3071
	private List<string> _aiCarRewardedRaces = new List<string>();

	// Token: 0x04000C00 RID: 3072
	private Hashtable _wonRaces = new Hashtable();

	// Token: 0x04000C01 RID: 3073
	private Hashtable _lostRaces = new Hashtable();

	// Token: 0x04000C02 RID: 3074
	private Hashtable _bossPinkSlipExpiryTime = new Hashtable();

	// Token: 0x04000C03 RID: 3075
	private int _lastLogoutTime;

	// Token: 0x04000C04 RID: 3076
	private int _lastPrizeCheckTime;

	// Token: 0x04000C05 RID: 3077
	private RewardCache _cachedRewards;

	// Token: 0x04000C06 RID: 3078
	private string _promotedStoryCar;

	// Token: 0x04000C07 RID: 3079
	public SafeInt _pinkSlipRaceCounter = 0;

	// Token: 0x04000C08 RID: 3080
	public List<IProfileListenerInterface> _listeners = new List<IProfileListenerInterface>();

	// Token: 0x04000C09 RID: 3081
	private Hashtable _pendingConsumableTransactions = new Hashtable();

	// Token: 0x04000C0A RID: 3082
	private bool WaitingForSaveLoad;

	// Token: 0x04000C0B RID: 3083
	private int WatingForSaveLoadTicks;

	// Token: 0x04000C0C RID: 3084
	private int WatingForSaveLoadMaxTicks;

	// Token: 0x04000C0D RID: 3085
	private string failsafeString = "failsafe";

	// Token: 0x02000205 RID: 517
	public enum CURRENCY_TYPE
	{
		// Token: 0x04000C10 RID: 3088
		SOFT,
		// Token: 0x04000C11 RID: 3089
		HARD
	}

	// Token: 0x02000206 RID: 518
	public enum DLC_TYPE
	{
		// Token: 0x04000C13 RID: 3091
		SUPER_NOS,
		// Token: 0x04000C14 RID: 3092
		VIP
	}
}
