using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000236 RID: 566
public class CarManager : SubSystem
{
	// Token: 0x1700026F RID: 623
	// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x00057DE8 File Offset: 0x00055FE8
	public List<CarManager.CarRecord> OwnedCars
	{
		get
		{
			return this._cars;
		}
	}

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x00057DF0 File Offset: 0x00055FF0
	// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x00057EA0 File Offset: 0x000560A0
	public CarManager.CarRecord OnlinePlayerRecord
	{
		get
		{
			if (this._onlinePlayerRecord.recipe.quartermile <= 0f)
			{
				float num = 0f;
				string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(this._onlinePlayerRecord.recipe._engineUpgradeList);
				this._onlinePlayerRecord.recipe.quartermile = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(this._onlinePlayerRecord.recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num);
				global::EB.Debug.LogError("Online Player record has quartermile of 0 in getter for recipie hash {0}, user id {1}", new object[]
				{
					this._onlinePlayerRecord.recipe.hash.ToString(),
					this._onlinePlayerRecord.userId.ToString()
				});
			}
			return this._onlinePlayerRecord;
		}
		set
		{
			if (value.recipe.quartermile <= 0f)
			{
				float num = 0f;
				string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(value.recipe._engineUpgradeList);
				value.recipe.quartermile = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(value.recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num);
			}
			this._onlinePlayerRecord = value;
		}
	}

	// Token: 0x17000271 RID: 625
	// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x00057F00 File Offset: 0x00056100
	// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x00057F08 File Offset: 0x00056108
	public static CarManager Instance { get; private set; }

	// Token: 0x06000ED6 RID: 3798 RVA: 0x00057F10 File Offset: 0x00056110
	public override void Connect()
	{
		this.OnLoadCars(string.Empty, Dot.Array("cars", base.Hub.LoginManager.LoginData, null));
		base.State = SubSystemState.Connected;
	}

	// Token: 0x06000ED7 RID: 3799 RVA: 0x00057F4C File Offset: 0x0005614C
	public override void Disconnect(bool isLogout)
	{
		this._cars.Clear();
	}

	// Token: 0x06000ED8 RID: 3800 RVA: 0x00057F5C File Offset: 0x0005615C
	public override void Initialize(Config config)
	{
		CarManager.Instance = this;
	}

	// Token: 0x06000ED9 RID: 3801 RVA: 0x00057F64 File Offset: 0x00056164
	private void OnLoadCars(string err, ArrayList cars)
	{
		if (cars != null)
		{
			this._cars.Clear();
			List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
			foreach (object obj in cars)
			{
				CarManager.CarRecord carRecord = new CarManager.CarRecord(obj);
				this._cars.Add(carRecord);
				if (carRecord.recipe.IsFullyUpgraded())
				{
					string text = carRecord.recipe.Name;
					if (!string.IsNullOrEmpty(carRecord.recipe.PrestigeCar))
					{
						text = carRecord.recipe.PrestigeCar;
					}
					float quarterMile = EngineUpgradeDB.GetEngineUpgradeMetaData(text, CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(carRecord.recipe._engineUpgradeList)).quarterMile;
					if (carRecord.recipe.quartermile != quarterMile)
					{
						global::EB.Debug.Log(string.Concat(new object[]
						{
							"Quarter miles do not match: saved QM = ",
							carRecord.recipe.quartermile,
							"; new QM = ",
							quarterMile
						}), new object[0]);
						carRecord.recipe.quartermile = quarterMile;
						this.SaveCar(carRecord, null);
					}
				}
			}
			this.UpdateEliteTuningData();
			Profile.Instance.FixupDefaultCar();
		}
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x000580C8 File Offset: 0x000562C8
	public Coroutine SaveCar(CarManager.CarRecord record, global::EB.Action<bool> onComplete)
	{
		global::EB.Debug.LogWarning("SaveCar " + record.recipe.Name, new object[0]);
		record.userId = base.Hub.LoginManager.LocalUserId;
		Request request = base.Hub.ApiEndPoint.Post("/cars/save");
		request.AddData("car", record.ToHashtable());
		request.AddData("nonce", Nonce.Generate());
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response resp)
		{
			if (resp.sucessful)
			{
				record.carId = Dot.String("_id", resp.hashtable, record.carId);
				this.AddOrUpdateCarInternal(record);
				AchievementManager.AddPurchasedCar(record);
				ScreenManager.Instance.BroadcastMessage("OnRecipeChange", record.recipe, SendMessageOptions.DontRequireReceiver);
				if (onComplete != null)
				{
					onComplete(true);
				}
			}
			else
			{
				if (onComplete != null)
				{
					onComplete(false);
				}
				this.FatalError(resp.localizedError);
			}
		});
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x0005818C File Offset: 0x0005638C
	public Coroutine FindCars(float minQMile, float maxQMile, CarClass.CAR_CLASS carClass, int number, Action<CarClass.CAR_CLASS, float, float, List<CarManager.CarRecord>, List<User>> callback)
	{
		Request request = base.Hub.ApiEndPoint.Get("/cars/find");
		request.AddData("min", minQMile);
		request.AddData("max", maxQMile);
		request.AddData("num", number);
		request.AddData("class", (int)carClass);
		request.AddData("nonce", Nonce.Generate());
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hashtable hashtable = res.hashtable;
				List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
				foreach (object obj in (hashtable["cars"] as ArrayList))
				{
					list.Add(new CarManager.CarRecord(obj));
				}
				List<User> list2 = new List<User>();
				foreach (object obj2 in (hashtable["users"] as ArrayList))
				{
					Hashtable hashtable2 = obj2 as Hashtable;
					list2.Add(Hub.Instance.UserManager.GetUser(hashtable2));
				}
				callback(carClass, minQMile, maxQMile, list, list2);
			}
			else
			{
				this.FatalError(res.localizedError);
			}
		});
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x0005825C File Offset: 0x0005645C
	public Coroutine FindOpponents(RaceWarsManager.ChallengeInfo challengeInfo, int number, Action<RaceWarsManager.ChallengeInfo, List<CarManager.CarRecord>, List<User>> callback)
	{
		Request request = base.Hub.ApiEndPoint.Get("/racewars/getOpponent");
		int num = Convert.ToInt32(challengeInfo.carClass);
		request.AddData("class", num);
		request.AddData("id", RaceWarsManager.Instance.EventID);
		request.AddData("nonce", Nonce.Generate());
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				ArrayList arrayList = Dot.Array("opponents", res.hashtable, new ArrayList());
				List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
				List<User> list2 = new List<User>();
				challengeInfo.currOpponents = new List<RaceWarsManager.RaceWarsOpponent>();
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = Dot.Object("car", obj, new Hashtable());
						CarManager.CarRecord carRecord = new CarManager.CarRecord(hashtable);
						if (!carRecord.recipe.ValidateRecipe())
						{
							global::EB.Debug.LogError("Invalid recipe! Creating a random one. Bad recipe is:  " + carRecord.recipe.ToJson(), new object[0]);
							carRecord.recipe = CarDB.GetRandomRecipeForQuarterMile(challengeInfo.carClass, (challengeInfo.minQMileTime + challengeInfo.maxQMileTime) / 2f, challengeInfo.minQMileTime, challengeInfo.maxQMileTime, true);
						}
						RaceWarsManager.RaceWarsOpponent raceWarsOpponent = new RaceWarsManager.RaceWarsOpponent(hashtable);
						challengeInfo.currOpponents.Add(raceWarsOpponent);
						RaceWarsManager.Instance.CurrentOpponent = raceWarsOpponent;
						list.Add(carRecord);
						Hashtable hashtable2 = Dot.Object("user", obj, new Hashtable());
						list2.Add(Hub.Instance.UserManager.GetUser(hashtable2));
					}
				}
				callback(challengeInfo, list, list2);
			}
			else
			{
				this.FatalError(res.localizedError);
			}
		});
	}

	// Token: 0x06000EDD RID: 3805 RVA: 0x00058304 File Offset: 0x00056504
	public Coroutine RefreshCars()
	{
		Request request = base.Hub.ApiEndPoint.Get("/cars");
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.OnLoadCars(string.Empty, res.arrayList);
				CarManager.CarRecord carRecord = this.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
				if (carRecord != null)
				{
					ScreenManager.Instance.BroadcastMessage("OnRecipeChange", carRecord.recipe, SendMessageOptions.DontRequireReceiver);
				}
				else
				{
					carRecord = this.GetFirstCar();
					if (carRecord != null)
					{
						Profile.Instance.SetActiveRecipe(carRecord.recipe.hash, carRecord.carId);
					}
				}
			}
			else
			{
				base.FatalError(res.localizedError);
			}
		});
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x00058344 File Offset: 0x00056544
	public Coroutine VisualUpgrade(string upgradeString, int price, string desc, int xp, global::EB.Action<bool> onComplete)
	{
		Request request = base.Hub.ApiEndPoint.Post("/carupgrades/visualUpgrade");
		request.AddData("price", price);
		request.AddData("payment", "hc");
		request.AddData("desc", desc);
		request.AddData("xp", xp);
		request.AddData("item", upgradeString);
		request.AddData("nonce", Nonce.Generate());
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hashtable hashtable = Dot.Object("xp", res.hashtable, null);
				if (hashtable != null)
				{
					int num = Dot.Integer("oldXp", hashtable, 0);
					int num2 = Dot.Integer("newXp", hashtable, 0);
					global::EB.Debug.Log("original xp is " + num, new object[0]);
					global::EB.Debug.Log("new xp is " + num2, new object[0]);
					Profile.Instance.UpdateXP(num, num2);
				}
			}
			onComplete(res.sucessful);
		});
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x000583F0 File Offset: 0x000565F0
	public Coroutine PartUpgrade(CarManager.CarRecord record, int category, int index, int price, string desc, int xp, global::EB.Action<bool> onComplete)
	{
		Request request = base.Hub.ApiEndPoint.Post("/carupgrades/partUpgrade");
		request.AddData("price", price);
		request.AddData("payment", "hc");
		request.AddData("id", record.carId);
		request.AddData("desc", desc);
		request.AddData("uc", category);
		request.AddData("ui", index);
		request.AddData("xp", xp);
		request.AddData("nonce", Nonce.Generate());
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hashtable hashtable = Dot.Object("car", res.hashtable, new Hashtable());
				CarManager.CarRecord carRecord = new CarManager.CarRecord(hashtable);
				Hashtable hashtable2 = Dot.Object("xp", res.hashtable, null);
				if (hashtable2 != null)
				{
					int num = Dot.Integer("oldXp", hashtable2, 0);
					int num2 = Dot.Integer("newXp", hashtable2, 0);
					global::EB.Debug.Log("original xp is " + num, new object[0]);
					global::EB.Debug.Log("new xp is " + num2, new object[0]);
					Profile.Instance.UpdateXP(num, num2);
				}
				CarDB.Recipe recipe = carRecord.recipe;
				string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(recipe._engineUpgradeList);
				float num3 = 0f;
				recipe.quartermile = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num3);
				CarManager.CarRecord car = this.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
				if (car == null)
				{
					global::EB.Debug.LogError("No car record! Did you buy this car?!?", new object[0]);
					if (onComplete != null)
					{
						onComplete(false);
					}
					return;
				}
				car.recipe = recipe;
				car.quartermile = recipe.quartermile;
				car.eBrakeMultiplier = num3;
				this.SaveCar(car, delegate(bool success)
				{
					if (onComplete != null)
					{
						onComplete(success);
					}
				});
			}
			else
			{
				global::EB.Debug.Log("error upgrading part!", new object[0]);
				if (onComplete != null)
				{
					onComplete(false);
				}
			}
		});
	}

	// Token: 0x06000EE0 RID: 3808 RVA: 0x000584CC File Offset: 0x000566CC
	public Coroutine PrestigeCar(CarManager.CarRecord record, string prestigePrefabName, int carClass, Profile.CURRENCY_TYPE payment, int price, int xp, global::EB.Action<bool> onComplete)
	{
		string text = ((payment != Profile.CURRENCY_TYPE.SOFT) ? "hc" : "sc");
		Request request = base.Hub.ApiEndPoint.Post("/carupgrades/prestigeCar");
		request.AddData("price", price);
		request.AddData("payment", text);
		request.AddData("id", record.carId);
		request.AddData("pc", prestigePrefabName);
		request.AddData("c", carClass);
		request.AddData("xp", xp);
		request.AddData("nonce", Nonce.Generate());
		return base.Hub.ApiEndPoint.ServiceCoroutine(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				Hashtable hashtable = Dot.Object("car", res.hashtable, new Hashtable());
				CarManager.CarRecord carRecord = new CarManager.CarRecord(hashtable);
				Hashtable hashtable2 = Dot.Object("xp", res.hashtable, null);
				GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
				if (gameObject != null)
				{
					CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
					componentInChildren.PrestigeUpgradedCar(componentInChildren.gameObject, prestigePrefabName, (CarClass.CAR_CLASS)carClass);
				}
				if (hashtable2 != null)
				{
					int num = Dot.Integer("oldXp", hashtable2, 0);
					int num2 = Dot.Integer("newXp", hashtable2, 0);
					global::EB.Debug.Log("original xp is " + num, new object[0]);
					global::EB.Debug.Log("new xp is " + num2, new object[0]);
					Profile.Instance.UpdateXP(num, num2);
				}
				CarDB.Recipe recipe = carRecord.recipe;
				string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(recipe._engineUpgradeList);
				float num3 = 0f;
				recipe.quartermile = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num3);
				CarManager.CarRecord car = this.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
				if (car == null)
				{
					global::EB.Debug.LogError("No car record! Did you buy this car?!?", new object[0]);
					if (onComplete != null)
					{
						onComplete(false);
					}
					return;
				}
				car.recipe = recipe;
				car.quartermile = recipe.quartermile;
				car.eBrakeMultiplier = num3;
				this.SaveCar(car, delegate(bool success)
				{
					if (onComplete != null)
					{
						onComplete(success);
					}
				});
			}
			else
			{
				global::EB.Debug.Log("error promoting car!", new object[0]);
				onComplete(false);
			}
		});
	}

	// Token: 0x06000EE1 RID: 3809 RVA: 0x000585C0 File Offset: 0x000567C0
	public override void Async(string message, object payload)
	{
		string text = message.ToLower();
		if (text != null)
		{
			if (CarManager.<>f__switch$mapB == null)
			{
				CarManager.<>f__switch$mapB = new Dictionary<string, int>(2)
				{
					{ "refresh", 0 },
					{ "add", 1 }
				};
			}
			int num;
			if (CarManager.<>f__switch$mapB.TryGetValue(text, out num))
			{
				if (num != 0)
				{
					if (num == 1)
					{
						this._cars.Add(new CarManager.CarRecord(payload));
					}
				}
				else
				{
					this.RefreshCars();
				}
			}
		}
	}

	// Token: 0x06000EE2 RID: 3810 RVA: 0x00058650 File Offset: 0x00056850
	private void AddOrUpdateCarInternal(CarManager.CarRecord record)
	{
		for (int i = 0; i < this._cars.Count; i++)
		{
			CarManager.CarRecord carRecord = this._cars[i];
			if (carRecord.carId == record.carId)
			{
				this._cars[i] = record;
				return;
			}
		}
		this._cars.Add(record);
	}

	// Token: 0x06000EE3 RID: 3811 RVA: 0x000586B8 File Offset: 0x000568B8
	private void DebugPrintCarRecords()
	{
		global::EB.Debug.Log("DebugPrint car records:", new object[0]);
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			global::EB.Debug.Log(carRecord.ToJson(), new object[0]);
		}
	}

	// Token: 0x06000EE4 RID: 3812 RVA: 0x00058738 File Offset: 0x00056938
	public CarManager.CarRecord GetCar(string carId, int carHash = 0)
	{
		if (!string.IsNullOrEmpty(carId))
		{
			foreach (CarManager.CarRecord carRecord in this._cars)
			{
				if ((carRecord.recipe.hash == carHash || carHash == 0) && carRecord.carId.Equals(carId))
				{
					return carRecord;
				}
			}
		}
		return null;
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x000587D4 File Offset: 0x000569D4
	public CarManager.CarRecord GetFirstCar()
	{
		CarManager.CarRecord carRecord = null;
		if (this._cars != null && this._cars.Count > 0)
		{
			carRecord = this._cars[0];
		}
		return carRecord;
	}

	// Token: 0x06000EE6 RID: 3814 RVA: 0x00058810 File Offset: 0x00056A10
	public List<CarManager.CarRecord> GetCars(int hash)
	{
		List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			if (carRecord.recipe.hash == hash)
			{
				list.Add(carRecord);
			}
		}
		return list;
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x00058890 File Offset: 0x00056A90
	public List<CarManager.CarRecord> GetCars(int hash, CarClass.CAR_CLASS carClass)
	{
		List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
		List<CarManager.CarRecord> cars = this.GetCars(hash);
		foreach (CarManager.CarRecord carRecord in cars)
		{
			if (carRecord.recipe.CarClass == carClass)
			{
				list.Add(carRecord);
			}
		}
		return list;
	}

	// Token: 0x06000EE8 RID: 3816 RVA: 0x00058914 File Offset: 0x00056B14
	public void UpdateTuningData()
	{
	}

	// Token: 0x06000EE9 RID: 3817 RVA: 0x00058918 File Offset: 0x00056B18
	public void UpdateEliteTuningData()
	{
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			if (carRecord.recipe.IsCurrentlyElite())
			{
				CarClass.CAR_CLASS carClass = carRecord.recipe.CarClass;
				float num = Tuning.Instance.EliteCarTransmissionUpgradePct[(int)carClass];
				if (carRecord.recipe.EliteTransmissionApplied != num)
				{
					this.SaveCarData(carRecord);
				}
			}
			else if (carRecord.recipe.IsEliteCar() && !carRecord.recipe.IsCurrentlyElite() && carRecord.recipe.EliteTransmissionApplied != 1f)
			{
				this.SaveCarData(carRecord);
			}
		}
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x000589FC File Offset: 0x00056BFC
	private void SaveCarData(CarManager.CarRecord record)
	{
		string engineUpgradeStringFromUpgradeList = CarEngineUpgrade.GetEngineUpgradeStringFromUpgradeList(record.recipe._engineUpgradeList);
		float num = 0f;
		float num2 = EngineUpgradeDB.SimulateQuarterMileForEngineUpgradeString(record.recipe, engineUpgradeStringFromUpgradeList, 0.01f, out num);
		if (Mathf.Abs(num2 - record.recipe.quartermile) > 1E-05f || num != record.eBrakeMultiplier)
		{
			record.eBrakeMultiplier = num;
			record.recipe.quartermile = num2;
			CarManager.Instance.SaveCar(record, null);
		}
	}

	// Token: 0x06000EEB RID: 3819 RVA: 0x00058A84 File Offset: 0x00056C84
	private void DowngradeCarToPlayerClass(CarManager.CarRecord record, int overrideClass = -1)
	{
		int num = (int)((overrideClass <= -1) ? Profile.Instance.GetHighestUnlockedClass() : ((MapManager.Class)overrideClass));
		if (num < (int)record.recipe.CarClass)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(record.recipe.hash);
			if (carMetaData.prestigeUpgradeList.Count >= num && carMetaData.prestigeUpgradeList[num] != null && !carMetaData.prestigeUpgradeList[num].EndsWith("_"))
			{
				if (CarDB.GetPrefabPath(carMetaData.prestigeUpgradeList[num]) == null)
				{
					global::EB.Debug.LogError("Attempt to load prefab " + carMetaData.prestigeUpgradeList[num] + " which does not currently exist", new object[0]);
					return;
				}
				if (Enum.IsDefined(typeof(CarClass.CAR_CLASS), num))
				{
					record.recipe.DemotedCarClass = (CarClass.CAR_CLASS)num;
				}
				else
				{
					record.recipe.DemotedCarClass = CarClass.CAR_CLASS.ONE;
				}
				record.recipe.PrestigeCar = carMetaData.prestigeUpgradeList[num];
				CarClass.CAR_CLASS demotedCarClass = record.recipe.DemotedCarClass;
				GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
				if (gameObject != null)
				{
					CarEngineUpgrade componentInChildren = gameObject.GetComponentInChildren<CarEngineUpgrade>();
					componentInChildren.PrestigeUpgradeCar(carMetaData.prestigeUpgradeList[(int)demotedCarClass], demotedCarClass, delegate(bool success)
					{
					});
					record.recipe.DemotedCarClass = demotedCarClass;
				}
			}
			else
			{
				global::EB.Debug.LogError("Attempt to downgrade car to class " + (CarClass.CAR_CLASS)num + " which does not have a prefab assigned", new object[0]);
			}
		}
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x00058C24 File Offset: 0x00056E24
	public void TestDowngradeCar(CarManager.CarRecord record)
	{
		int highestUnlockedClass = (int)Profile.Instance.GetHighestUnlockedClass();
		this.DowngradeCarToPlayerClass(record, record.recipe.CarClass - CarClass.CAR_CLASS.TWO);
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x00058C50 File Offset: 0x00056E50
	public void SanitizeRecipes()
	{
		foreach (CarManager.CarRecord carRecord in this._cars)
		{
			carRecord.recipe.SanitizeRecipe();
		}
	}

	// Token: 0x06000EEE RID: 3822 RVA: 0x00058CBC File Offset: 0x00056EBC
	public List<CarManager.CarRecord> OwnedCarsInClass(CarClass.CAR_CLASS targetClass)
	{
		if (!Enum.IsDefined(typeof(CarClass.CAR_CLASS), targetClass))
		{
			global::EB.Debug.Log("Requested car class : " + targetClass + "does not exist.", new object[0]);
			return null;
		}
		List<CarManager.CarRecord> list = new List<CarManager.CarRecord>();
		foreach (CarManager.CarRecord carRecord in this.OwnedCars)
		{
			if (carRecord.recipe.CarClass == targetClass)
			{
				list.Add(carRecord);
			}
		}
		return list;
	}

	// Token: 0x04000DE2 RID: 3554
	private List<CarManager.CarRecord> _cars = new List<CarManager.CarRecord>();

	// Token: 0x04000DE3 RID: 3555
	private CarManager.CarRecord _onlinePlayerRecord;

	// Token: 0x02000237 RID: 567
	public class CarRecord
	{
		// Token: 0x06000EF1 RID: 3825 RVA: 0x00058E1C File Offset: 0x0005701C
		public CarRecord()
		{
			this.userId = Hub.Instance.LoginManager.LocalUserId;
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x00058E68 File Offset: 0x00057068
		public CarRecord(object obj)
		{
			this.userId = new Id(Dot.Find("uid", obj));
			this.recipe = new CarDB.Recipe(Dot.Object("r", obj, new Hashtable()));
			this.quartermile = Dot.Single("q", obj, 0f);
			this.eBrakeMultiplier = Dot.Single("e", obj, 0f);
			this.carId = Dot.String("_id", obj, string.Empty);
			global::EB.Debug.LogWarning(string.Concat(new object[]
			{
				"Deserializing CarRecord: userId = ",
				this.userId.ToString(),
				", recipe = ",
				this.recipe.ToJson(),
				", quartermile = ",
				this.quartermile,
				", carId = ",
				this.carId
			}), new object[0]);
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x00058F78 File Offset: 0x00057178
		public CarRecord(CarManager.CarRecord rec)
		{
			this.userId = rec.userId;
			this.recipe = rec.recipe.Clone();
			this.quartermile = rec.quartermile;
			this.eBrakeMultiplier = rec.eBrakeMultiplier;
			this.carId = rec.carId;
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x00058FF0 File Offset: 0x000571F0
		public object ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = this.userId.ToString();
			hashtable["r"] = this.recipe.ToHashtable();
			hashtable["q"] = this.quartermile;
			hashtable["e"] = this.eBrakeMultiplier;
			if (!string.IsNullOrEmpty(this.carId))
			{
				hashtable["_id"] = this.carId;
			}
			return hashtable;
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x00059080 File Offset: 0x00057280
		public string ToJson()
		{
			return JSON.Stringify(this.ToHashtable());
		}

		// Token: 0x04000DE7 RID: 3559
		public Id userId = Id.Null;

		// Token: 0x04000DE8 RID: 3560
		public CarDB.Recipe recipe = new CarDB.Recipe();

		// Token: 0x04000DE9 RID: 3561
		public float quartermile;

		// Token: 0x04000DEA RID: 3562
		public float eBrakeMultiplier;

		// Token: 0x04000DEB RID: 3563
		public string carId = string.Empty;
	}
}
