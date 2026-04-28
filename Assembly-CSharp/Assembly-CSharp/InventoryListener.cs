using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000239 RID: 569
public class InventoryListener : MonoBehaviour, global::EB.Sparx.InventoryListener
{
	// Token: 0x17000274 RID: 628
	// (get) Token: 0x06000F02 RID: 3842 RVA: 0x000592E4 File Offset: 0x000574E4
	// (set) Token: 0x06000F03 RID: 3843 RVA: 0x000592EC File Offset: 0x000574EC
	public static global::InventoryListener Instance { get; set; }

	// Token: 0x17000275 RID: 629
	// (get) Token: 0x06000F04 RID: 3844 RVA: 0x000592F4 File Offset: 0x000574F4
	public int NumCarTokens
	{
		get
		{
			return this._numCarTokens;
		}
	}

	// Token: 0x17000276 RID: 630
	// (get) Token: 0x06000F05 RID: 3845 RVA: 0x00059304 File Offset: 0x00057504
	public int NumFreePerformanceUpgrades
	{
		get
		{
			return this._numFreePerformanceUpgrades;
		}
	}

	// Token: 0x17000277 RID: 631
	// (get) Token: 0x06000F06 RID: 3846 RVA: 0x00059314 File Offset: 0x00057514
	public int NumFreeVisualUpgrades
	{
		get
		{
			return this._numFreeVisualUpgrades;
		}
	}

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x06000F07 RID: 3847 RVA: 0x00059324 File Offset: 0x00057524
	public int NumFuelTokens
	{
		get
		{
			return this._numFuelTokens;
		}
	}

	// Token: 0x17000279 RID: 633
	// (get) Token: 0x06000F08 RID: 3848 RVA: 0x00059334 File Offset: 0x00057534
	public static string EliteCarLicenseName
	{
		get
		{
			if (RaceWarsManager.Instance != null && RaceWarsManager.Instance.RaceWarsOn)
			{
				return "ecl_" + RaceWarsManager.Instance.EventID;
			}
			return "ecl";
		}
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x0005937C File Offset: 0x0005757C
	private void Awake()
	{
		global::InventoryListener.Instance = this;
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x00059384 File Offset: 0x00057584
	private void SendInventoryUpdated(int requestId)
	{
		PremiumAccountManager.Instance.OnInventoryUpdated();
		ScreenManager.Instance.BroadcastMessage("OnInventoryUpdated", requestId, SendMessageOptions.DontRequireReceiver);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnInventoryUpdated", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x000593CC File Offset: 0x000575CC
	public void OnInventorySynced(int requestId)
	{
		this.CheckInventory();
		global::EB.Action<global::InventoryListener.PurchaseResult> action;
		if (this._callbacks.TryGetValue(requestId, out action))
		{
			this._callbacks.Remove(requestId);
			action(global::InventoryListener.PurchaseResult.Ok);
		}
		this.SendInventoryUpdated(requestId);
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x00059410 File Offset: 0x00057610
	public void OnInventoryItemsAdded(int requestId, Hashtable items)
	{
		this.UpdateGachaCounts();
		global::EB.Action<global::InventoryListener.PurchaseResult> action;
		if (this._callbacks.TryGetValue(requestId, out action))
		{
			this._callbacks.Remove(requestId);
			action(global::InventoryListener.PurchaseResult.Ok);
		}
		this.SendInventoryUpdated(requestId);
	}

	// Token: 0x06000F0D RID: 3853 RVA: 0x00059454 File Offset: 0x00057654
	public void OnInventoryPurchaseFailed(int requestId)
	{
		global::EB.Action<global::InventoryListener.PurchaseResult> action;
		if (this._callbacks.TryGetValue(requestId, out action))
		{
			this._callbacks.Remove(requestId);
			action(global::InventoryListener.PurchaseResult.Failed);
		}
	}

	// Token: 0x06000F0E RID: 3854 RVA: 0x00059488 File Offset: 0x00057688
	public static Coroutine PurchaseHard(Hashtable items, string src, int cost, int xp, global::EB.Action<global::InventoryListener.PurchaseResult> callback)
	{
		return Coroutines.Run(global::InventoryListener.Instance._PurchaseHard(items, src, cost, xp, callback));
	}

	// Token: 0x06000F0F RID: 3855 RVA: 0x000594A0 File Offset: 0x000576A0
	private IEnumerator _PurchaseHard(Hashtable items, string src, int cost, int xp, global::EB.Action<global::InventoryListener.PurchaseResult> callback)
	{
		InventoryManager manager = Hub.Instance.InventoryManager;
		float wait = global::UnityEngine.Time.realtimeSinceStartup + 0.6f;
		global::InventoryListener.PurchaseResult result = global::InventoryListener.PurchaseResult.Failed;
		int transId = manager.PurchaseItems(items, cost);
		bool done = false;
		this._callbacks[transId] = delegate(global::InventoryListener.PurchaseResult r)
		{
			result = r;
			done = true;
		};
		while (!done)
		{
			yield return 1;
		}
		if (result == global::InventoryListener.PurchaseResult.Ok)
		{
			Profile.Instance.HardCurrencySpent(cost, src, xp);
		}
		while (global::UnityEngine.Time.realtimeSinceStartup < wait)
		{
			yield return 1;
		}
		callback(result);
		yield break;
	}

	// Token: 0x06000F10 RID: 3856 RVA: 0x00059508 File Offset: 0x00057708
	public void CheckInventory()
	{
		if (Hub.Instance.SaveLoadManager.State == SubSystemState.Connected)
		{
			this._carGranted = false;
			string[] array = Tuning.Instance.BeginnerSaleFreeCarName.Split(new char[] { '&' });
			foreach (string text in array)
			{
				if (Hub.Instance.InventoryManager.GetCount(text) > 0 && !this._consuming.Contains(text))
				{
					global::EB.Debug.Log("InventoryListener > OnInventorySynced > CAR TOKEN for " + text + " FOUND!", new object[0]);
					this.GiveFreeCar(text);
				}
			}
			int count = Hub.Instance.InventoryManager.GetCount("coins");
			if (count > 0)
			{
				global::EB.Debug.Log("Adding Coins from the inventory " + count, new object[0]);
				Hub.Instance.InventoryManager.UseItem("coins", count);
				Profile.Instance.AddSoftCurrency(count);
			}
			this.UpdateGachaCounts();
		}
	}

	// Token: 0x06000F11 RID: 3857 RVA: 0x00059614 File Offset: 0x00057814
	private void UpdateGachaCounts()
	{
		this._numCarTokens = Hub.Instance.InventoryManager.GetCount("ct");
		this._numFreePerformanceUpgrades = Hub.Instance.InventoryManager.GetCount("pu");
		this._numFreeVisualUpgrades = Hub.Instance.InventoryManager.GetCount("vu");
		this._numFuelTokens = Hub.Instance.InventoryManager.GetCount("fuel");
		if (this._freeGachaSpins == null)
		{
			this._freeGachaSpins = new SafeInt[4];
		}
		for (int i = 0; i < this._freeGachaSpins.Length; i++)
		{
			this._freeGachaSpins[i] = Hub.Instance.InventoryManager.GetCount("gs_" + i.ToString());
		}
	}

	// Token: 0x06000F12 RID: 3858 RVA: 0x00059704 File Offset: 0x00057904
	private void GiveFreeCar(string freeCarName)
	{
		this._consuming.Add(freeCarName);
		global::EB.Debug.Log("InventoryListener > GiveFreeCar: " + freeCarName, new object[0]);
		if (Profile.Instance.IsMinOneRecipeOwned(CarDB.GetCarMetaData(freeCarName).hash))
		{
			global::EB.Debug.Log("We already have one of these cars!", new object[0]);
			if (Hub.Instance.InventoryManager.GetCount(freeCarName) > 0)
			{
				Hub.Instance.InventoryManager.UseItem(freeCarName, 1);
			}
			return;
		}
		CarDB.Recipe newRecipe = CarDB.GetRecipe(freeCarName);
		CarManager.CarRecord record = new CarManager.CarRecord();
		global::EB.Debug.Log("Getting engine upgrade metadata", new object[0]);
		newRecipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData(freeCarName, CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
		record.recipe = newRecipe;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		CarManager.Instance.SaveCar(record, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			bool flag = false;
			if (CarManager.Instance.OwnedCars.Count == 0)
			{
				global::EB.Debug.Log("No owned cars yet - use the new recipe as our active car", new object[0]);
				Profile.Instance.SetActiveRecipe(newRecipe.hash, record.carId);
				flag = true;
			}
			ScreenManager.Instance.HideBlockingOperationUI();
			if (success)
			{
				if (flag && ScreenManager.Instance.IsScreenOpen("GarageUI"))
				{
					this.SwapCar(newRecipe);
				}
				if (TutorialManager.Instance.CurrentTutorialId == 0 && ScreenManager.Instance.IsScreenOpen("MyCarsUI"))
				{
					ScreenManager.Instance.CloseScreen("MyCarsUI");
					if (ScreenManager.Instance.IsScreenOpen("MapUI"))
					{
						ScreenManager.Instance.CloseScreen("MapUI");
					}
				}
				if (!this._carGranted)
				{
					this._carGranted = true;
					global::EB.Sequence.Component.Activate(this.gameObject, "OnCarPurchased", typeof(SequenceEvent_GameEvent));
					global::EB.Sequence.Component.Activate(this.gameObject, "OnBeginnerSaleCar", typeof(SequenceEvent_GameEvent));
				}
				if (Hub.Instance.InventoryManager.GetCount(freeCarName) > 0)
				{
					Hub.Instance.InventoryManager.UseItem(freeCarName, 1);
				}
			}
		}));
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x0005984C File Offset: 0x00057A4C
	public void SwapCar(CarDB.Recipe recipe)
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject == null)
		{
			return;
		}
		GameObject gameObject2 = gameObject.GetComponentInChildren<CarEngine>().gameObject;
		if (gameObject2 == null)
		{
			return;
		}
		CarCreator carCreator = gameObject2.GetComponent<CarCreator>();
		if (carCreator == null)
		{
			return;
		}
		global::UnityEngine.Object @object = Assets.Load(recipe.PrefabPath);
		global::UnityEngine.Object.Destroy(gameObject2);
		gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(@object, gameObject.transform.position, gameObject.transform.rotation);
		gameObject2.transform.parent = gameObject.transform;
		global::EB.Debug.LogWarning("Instantiating new car " + gameObject2.name, new object[0]);
		foreach (MonoBehaviour monoBehaviour in gameObject2.GetComponents<MonoBehaviour>())
		{
			monoBehaviour.enabled = false;
		}
		foreach (MonoBehaviour monoBehaviour2 in gameObject2.GetComponentsInChildren<MonoBehaviour>())
		{
			monoBehaviour2.enabled = false;
		}
		foreach (Renderer renderer in gameObject2.GetComponentsInChildren<Renderer>())
		{
			if (renderer.name.Contains("blur"))
			{
				renderer.enabled = false;
			}
		}
		carCreator = gameObject2.GetComponent<CarCreator>();
		carCreator.BuildVisualUpgrade(recipe, gameObject2, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
		gameObject2.GetComponent<CarEngine>().TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
		LightProbeAnchor.Instance.UpdateLightProbes(gameObject2);
		global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
	}

	// Token: 0x04000DF0 RID: 3568
	public const string CarTokensInventoryName = "ct";

	// Token: 0x04000DF1 RID: 3569
	public const string FreePerformanceUpgradesInventoryName = "pu";

	// Token: 0x04000DF2 RID: 3570
	public const string FreeVisualUpgradesInventoryName = "vu";

	// Token: 0x04000DF3 RID: 3571
	public const string HeroCarInventoryName = "hc";

	// Token: 0x04000DF4 RID: 3572
	public const string LegendaryCarInventoryName = "lc";

	// Token: 0x04000DF5 RID: 3573
	public const string SoftCurrencyInventoryName = "sc";

	// Token: 0x04000DF6 RID: 3574
	public const string FuelInventoryName = "fuel";

	// Token: 0x04000DF7 RID: 3575
	public const string PvpFuelBasicInventoryName = "pvp_f_b";

	// Token: 0x04000DF8 RID: 3576
	public const string PvpFuelPremiumInventoryName = "pvp_f_p";

	// Token: 0x04000DF9 RID: 3577
	public const string GachaSpinInventoryNamePrefix = "gs_";

	// Token: 0x04000DFA RID: 3578
	public const string JerryCanInventoryName = "jcan";

	// Token: 0x04000DFB RID: 3579
	public const string ReFillInventoryName = "refill";

	// Token: 0x04000DFC RID: 3580
	public const string _eliteCarLicenseName = "ecl";

	// Token: 0x04000DFD RID: 3581
	public const float minTime = 0.6f;

	// Token: 0x04000DFE RID: 3582
	private SafeInt _numCarTokens;

	// Token: 0x04000DFF RID: 3583
	private SafeInt _numFreePerformanceUpgrades;

	// Token: 0x04000E00 RID: 3584
	private SafeInt _numFreeVisualUpgrades;

	// Token: 0x04000E01 RID: 3585
	private SafeInt _numFuelTokens;

	// Token: 0x04000E02 RID: 3586
	private SafeInt[] _freeGachaSpins;

	// Token: 0x04000E03 RID: 3587
	private bool _carGranted;

	// Token: 0x04000E04 RID: 3588
	private List<string> _consuming = new List<string>();

	// Token: 0x04000E05 RID: 3589
	private Dictionary<int, global::EB.Action<global::InventoryListener.PurchaseResult>> _callbacks = new Dictionary<int, global::EB.Action<global::InventoryListener.PurchaseResult>>();

	// Token: 0x0200023A RID: 570
	public enum PurchaseResult
	{
		// Token: 0x04000E08 RID: 3592
		Ok,
		// Token: 0x04000E09 RID: 3593
		Failed
	}
}
