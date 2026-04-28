using System;
using EB;
using UnityEngine;

// Token: 0x0200009A RID: 154
public class CarSwapper : MonoBehaviour
{
	// Token: 0x170000EA RID: 234
	// (get) Token: 0x060004CA RID: 1226 RVA: 0x0001A8B4 File Offset: 0x00018AB4
	// (set) Token: 0x060004CB RID: 1227 RVA: 0x0001A8BC File Offset: 0x00018ABC
	public static CarSwapper Instance { get; private set; }

	// Token: 0x060004CC RID: 1228 RVA: 0x0001A8C4 File Offset: 0x00018AC4
	private void Awake()
	{
		CarSwapper.Instance = this;
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x0001A8CC File Offset: 0x00018ACC
	public void SwapCar(CarDB.Recipe recipe, bool waitOneFrame = false)
	{
		this.InitializePlayerCar();
		if (this._playerCarLocator == null)
		{
			global::EB.Debug.LogError("car locator is null", new object[0]);
			return;
		}
		global::UnityEngine.Object @object = Assets.Load(recipe.PrefabPath);
		global::UnityEngine.Object.Destroy(this._playerCar);
		this._playerCar = (GameObject)global::UnityEngine.Object.Instantiate(@object, this._playerCarLocator.transform.position, this._playerCarLocator.transform.rotation);
		this._playerCar.transform.parent = this._playerCarLocator.transform;
		global::EB.Debug.LogWarning("Instantiating new car " + this._playerCar.name, new object[0]);
		foreach (MonoBehaviour monoBehaviour in this._playerCar.GetComponents<MonoBehaviour>())
		{
			monoBehaviour.enabled = false;
		}
		foreach (MonoBehaviour monoBehaviour2 in this._playerCar.GetComponentsInChildren<MonoBehaviour>())
		{
			monoBehaviour2.enabled = false;
		}
		foreach (Renderer renderer in this._playerCar.GetComponentsInChildren<Renderer>())
		{
			if (renderer.name.Contains("blur"))
			{
				renderer.enabled = false;
			}
		}
		this._carCreator = this._playerCar.GetComponent<CarCreator>();
		this._carCreator.BuildVisualUpgrade(recipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, waitOneFrame);
		this._playerCar.GetComponent<CarEngine>().TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
		if (!string.IsNullOrEmpty(recipe.PrestigeCar))
		{
			this._playerCar.GetComponent<CarEngineUpgrade>().LoadPrestigeUpgrade(recipe);
		}
		else
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag("Prestige");
			foreach (GameObject gameObject in array)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
			this._playerCar.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
		}
		LightProbeAnchor.Instance.UpdateLightProbes(this._playerCar);
		global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x0001AB00 File Offset: 0x00018D00
	private void InitializePlayerCar()
	{
		this._playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		this._playerCar = this._playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		this._carCreator = this._playerCar.GetComponent<CarCreator>();
	}

	// Token: 0x04000431 RID: 1073
	private GameObject _playerCarLocator;

	// Token: 0x04000432 RID: 1074
	private GameObject _playerCar;

	// Token: 0x04000433 RID: 1075
	private CarCreator _carCreator;
}
