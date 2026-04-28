using System;
using EB;
using UnityEngine;

// Token: 0x020002C4 RID: 708
public class CarStatsDisplayHelper : MonoBehaviour
{
	// Token: 0x170002DE RID: 734
	// (get) Token: 0x060014AD RID: 5293 RVA: 0x00083E34 File Offset: 0x00082034
	// (set) Token: 0x060014AE RID: 5294 RVA: 0x00083E3C File Offset: 0x0008203C
	public static CarStatsDisplayHelper Instance { get; private set; }

	// Token: 0x060014AF RID: 5295 RVA: 0x00083E44 File Offset: 0x00082044
	private void Awake()
	{
		CarStatsDisplayHelper.Instance = this;
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x00083E4C File Offset: 0x0008204C
	public void Init()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this.carEngine = gameObject.GetComponentInChildren<CarEngine>();
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x00083E70 File Offset: 0x00082070
	public void Deinit()
	{
		this.carEngine = null;
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x00083E7C File Offset: 0x0008207C
	public int GetPI(string carName, string carId, int carHash)
	{
		CarDB.Recipe recipe = Profile.Instance.GetRecipe(carId, carHash);
		if (recipe != null && recipe.quartermile > 0f)
		{
			return this.GetPIFromRecipe(recipe);
		}
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(carName, CarEngineUpgrade.StockEngineUpgradeIndexString);
		if (engineUpgradeMetaData == null)
		{
			global::EB.Debug.LogError("No engine upgrade metadata. Did you build the 1/4 mile db for the " + carName + "???", new object[0]);
			return 0;
		}
		return this.GetPI(engineUpgradeMetaData.quarterMile, (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION, engineUpgradeMetaData.engineUpgradeString), (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES, engineUpgradeMetaData.engineUpgradeString));
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x00083F0C File Offset: 0x0008210C
	public int GetStockPI(string carName)
	{
		EngineUpgradeDB.EngineUpgradeMetaData engineUpgradeMetaData = EngineUpgradeDB.GetEngineUpgradeMetaData(carName, CarEngineUpgrade.StockEngineUpgradeIndexString);
		if (engineUpgradeMetaData == null)
		{
			global::EB.Debug.LogError("No engine upgrade metadata. Did you build the 1/4 mile db for the " + carName + "???", new object[0]);
			return 0;
		}
		return this.GetPI(engineUpgradeMetaData.quarterMile, (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION, engineUpgradeMetaData.engineUpgradeString), (float)CarEngineUpgrade.GetEngineUpgradeIndexFromUpgradeString(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES, engineUpgradeMetaData.engineUpgradeString));
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x00083F70 File Offset: 0x00082170
	public int GetMaxPI(CarDB.CarMetaData carMd)
	{
		string text = ((carMd.carClass != 5) ? carMd.prestigeUpgradeList[carMd.prestigeUpgradeList.Count - 1] : carMd.name);
		string maxEngineUpgradeIndexString = CarEngineUpgrade.MaxEngineUpgradeIndexString;
		float quarterMile = EngineUpgradeDB.GetEngineUpgradeMetaData(text, maxEngineUpgradeIndexString).quarterMile;
		return CarStatsDisplayHelper.Instance.GetPI(quarterMile, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL);
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x00083FDC File Offset: 0x000821DC
	public int GetMaxPiForDefaultClass(CarDB.CarMetaData carMd)
	{
		string maxEngineUpgradeIndexString = CarEngineUpgrade.MaxEngineUpgradeIndexString;
		float quarterMile = EngineUpgradeDB.GetEngineUpgradeMetaData(carMd.name, maxEngineUpgradeIndexString).quarterMile;
		return CarStatsDisplayHelper.Instance.GetPI(quarterMile, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL);
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x0008401C File Offset: 0x0008221C
	public int GetMaxPIForPrestigeCar(CarManager.CarRecord record)
	{
		string maxEngineUpgradeIndexString = CarEngineUpgrade.MaxEngineUpgradeIndexString;
		float quarterMile = EngineUpgradeDB.GetEngineUpgradeMetaData(record.recipe.PrestigeCar, maxEngineUpgradeIndexString).quarterMile;
		return CarStatsDisplayHelper.Instance.GetPI(quarterMile, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL, (float)CarEngineUpgrade.MAXIMUM_UPGRADE_LEVEL);
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x00084060 File Offset: 0x00082260
	public int GetPIAfterUpgrade(CarDB.Recipe recipe)
	{
		string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(recipe._engineUpgradeList);
		float num = 0f;
		float num2 = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num);
		return this.GetPI(num2, (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION), (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES));
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x000840A8 File Offset: 0x000822A8
	public float GetAdjustedQuarterMileTime(CarDB.Recipe recipe, RaceDB.RaceData raceData)
	{
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		switch (raceData.LaunchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num = 1.04f;
			break;
		}
		switch (raceData.ShiftDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num2 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num2 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num2 = 1.04f;
			break;
		}
		switch (raceData.DriftDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num3 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num3 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num3 = 1.04f;
			break;
		}
		float num4 = 0.3333f * num + 0.3333f * num2 + 0.3333f * num3;
		if (recipe != null)
		{
			return recipe.quartermile;
		}
		return raceData.aiTargetTime;
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x000841D4 File Offset: 0x000823D4
	public int GetPIFromRecipe(CarDB.Recipe recipe)
	{
		return this.GetPI(recipe.quartermile, (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION), (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES));
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x00084200 File Offset: 0x00082400
	public int GetAdjustedPIFromRecipe(CarDB.Recipe recipe, RaceDB.RaceData raceData)
	{
		return this.GetAdjustedPIFromRecipe(recipe, raceData.LaunchDifficulty, raceData.ShiftDifficulty, raceData.DriftDifficulty);
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x00084228 File Offset: 0x00082428
	public int GetAdjustedPIFromRecipe(CarDB.Recipe recipe, UserSettings.DIFFICULTY difficulty)
	{
		return this.GetAdjustedPIFromRecipe(recipe, difficulty, difficulty, difficulty);
	}

	// Token: 0x060014BC RID: 5308 RVA: 0x00084234 File Offset: 0x00082434
	public int GetAdjustedPIFromRecipe(CarDB.Recipe recipe, UserSettings.DIFFICULTY launchDifficulty, UserSettings.DIFFICULTY shiftDifficulty, UserSettings.DIFFICULTY driftDifficulty)
	{
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		switch (launchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num = 1.04f;
			break;
		}
		switch (launchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num2 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num2 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num2 = 1.04f;
			break;
		}
		switch (launchDifficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			num3 = 1f;
			break;
		case UserSettings.DIFFICULTY.EASY:
			num3 = 1.0875f;
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			num3 = 1.04f;
			break;
		}
		float num4 = 0.3333f * num + 0.3333f * num2 + 0.3333f * num3;
		return this.GetPI(recipe.quartermile, (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.SUSPENSION), (float)recipe.GetUpgrade(CarDB.ENGINE_UPGRADE_CATEGORY.TIRES));
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x0008435C File Offset: 0x0008255C
	public int GetPI(float quartermile, float suspensionUpgradeIndex, float tireUpgradeIndex)
	{
		int num = 1800 - (int)(quartermile * 100f) + (int)(suspensionUpgradeIndex * Tuning.Instance.PiSuspensionUpgradeMultiplier + tireUpgradeIndex * Tuning.Instance.PiTireUpgradeMultiplier);
		return Mathf.Max(num, 100);
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x0008439C File Offset: 0x0008259C
	public int GetGrip()
	{
		if (this.carEngine == null)
		{
			global::EB.Debug.LogError("CarStatsDisplayHelper not initialized!", new object[0]);
			return 0;
		}
		float stockWeightInKg = this.carEngine.CarWeight.StockWeightInKg;
		float num = 4000f / stockWeightInKg;
		float launchBrakingForceDecPercentage = this.carEngine.CarBrake.LaunchBrakingForceDecPercentage;
		float driftEBrakeDecPercentage = this.carEngine.CarBrake.DriftEBrakeDecPercentage;
		float perfectLaunchBoostIncPercentage = this.carEngine.CarNOS.PerfectLaunchBoostIncPercentage;
		float num2 = this.carEngine.CarWheels.FrictionCoefficient * 33.3333f * (num + launchBrakingForceDecPercentage + driftEBrakeDecPercentage + perfectLaunchBoostIncPercentage);
		return (int)num2;
	}

	// Token: 0x060014BF RID: 5311 RVA: 0x00084440 File Offset: 0x00082640
	public int GetHP(float quarterMileTime)
	{
		if (this.carEngine == null)
		{
			global::EB.Debug.LogError("CarStatsDisplayHelper not initialized!", new object[0]);
			return 0;
		}
		CarTorque carTorque = this.carEngine.CarTorque;
		CarNOS carNOS = this.carEngine.CarNOS;
		float totalTorqueIncrease = carNOS.GetTotalTorqueIncrease();
		float totalDurationIncrease = carNOS.GetTotalDurationIncrease();
		float num = totalTorqueIncrease * totalDurationIncrease / quarterMileTime * 0.5f;
		float stockTorqueInLbFt = carTorque.GetStockTorqueInLbFt(5252f);
		float torqueUpgradeIncrease = carTorque.GetTorqueUpgradeIncrease();
		return Mathf.FloorToInt(stockTorqueInLbFt + (torqueUpgradeIncrease + num) * Tuning.Instance.EnginePowerMagicMultiplier);
	}

	// Token: 0x060014C0 RID: 5312 RVA: 0x000844D0 File Offset: 0x000826D0
	public int GetWeight()
	{
		if (this.carEngine == null)
		{
			global::EB.Debug.LogError("CarStatsDisplayHelper not initialized!", new object[0]);
			return 0;
		}
		CarWeight carWeight = this.carEngine.CarWeight;
		float totalWeightInKg = carWeight.TotalWeightInKg;
		return (int)totalWeightInKg;
	}

	// Token: 0x060014C1 RID: 5313 RVA: 0x00084518 File Offset: 0x00082718
	public int GetGearBox()
	{
		if (this.carEngine == null)
		{
			global::EB.Debug.LogError("CarStatsDisplayHelper not initialized!", new object[0]);
			return 0;
		}
		CarGear carGear = this.carEngine.CarGear;
		CarDifferential carDifferential = this.carEngine.CarDifferential;
		float flywheelShiftDelay = carGear.FlywheelShiftDelay;
		float differentialRatioStock = carDifferential.DifferentialRatioStock;
		float num = Mathf.Abs(carDifferential.DifferentialRatioIncrease);
		float num2 = differentialRatioStock + num + Tuning.Instance.MaxFlywheelShiftDelay / flywheelShiftDelay;
		return (int)(num2 * 100f);
	}

	// Token: 0x060014C2 RID: 5314 RVA: 0x00084598 File Offset: 0x00082798
	public int GetSuspension(int upgradeLevel)
	{
		if (this.carEngine == null)
		{
			global::EB.Debug.LogError("CarStatsDisplayHelper not initialized!", new object[0]);
			return 0;
		}
		float stockWeightInKg = this.carEngine.CarWeight.StockWeightInKg;
		float num = Tuning.Instance.MinWeightStatValue * (float)Tuning.Instance.SuspensionUIUpgradeMultiplier / stockWeightInKg;
		float ebrakeMultiplierPercentageDecrease = this.carEngine.CarBrake.EBrakeMultiplierPercentageDecrease;
		return (int)((float)Tuning.Instance.SuspensionUIUpgradeMultiplier * ebrakeMultiplierPercentageDecrease + num);
	}

	// Token: 0x060014C3 RID: 5315 RVA: 0x00084618 File Offset: 0x00082818
	public int GetPerformanceStat(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE cat, float quarterMileTime, int suspensionUpgradeLevel)
	{
		switch (cat)
		{
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GRIP:
			return this.GetGrip();
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.POWER:
			return this.GetHP(quarterMileTime);
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.WEIGHT:
			return this.GetWeight();
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GEARBOX:
			return this.GetGearBox();
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.SUSPENSION:
			return this.GetSuspension(suspensionUpgradeLevel);
		default:
			global::EB.Debug.LogError("Unknown performance upgrade type", new object[0]);
			return 0;
		}
	}

	// Token: 0x060014C4 RID: 5316 RVA: 0x0008467C File Offset: 0x0008287C
	public float GetFillAmount(PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE cat, int val)
	{
		float num = 0f;
		switch (cat)
		{
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GRIP:
			num = (float)val / Tuning.Instance.MaxGripStatValue;
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.POWER:
			num = (float)val / Tuning.Instance.MaxPowerStatValue;
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.WEIGHT:
			num = (Tuning.Instance.MaxWeightStatValue - (float)val) / (Tuning.Instance.MaxWeightStatValue - Tuning.Instance.MinWeightStatValue);
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.GEARBOX:
			num = (float)val / Tuning.Instance.MaxGearBoxStatValue;
			break;
		case PerformanceUpgradeUI.PERFORMANCE_BAR_TYPE.SUSPENSION:
			num = (float)val / Tuning.Instance.MaxSuspensionStatValue;
			break;
		default:
			global::EB.Debug.LogError("Unknown performance bar type!!!", new object[0]);
			break;
		}
		return Mathf.Clamp01(num);
	}

	// Token: 0x040014C0 RID: 5312
	private CarEngine carEngine;
}
