using System;
using EB;
using UnityEngine;

// Token: 0x020000A7 RID: 167
public class LightProbeAnchor : MonoBehaviour
{
	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x06000536 RID: 1334 RVA: 0x00021634 File Offset: 0x0001F834
	public static LightProbeAnchor Instance
	{
		get
		{
			return LightProbeAnchor._instance;
		}
	}

	// Token: 0x06000537 RID: 1335 RVA: 0x0002163C File Offset: 0x0001F83C
	private void Awake()
	{
		LightProbeAnchor._instance = this;
	}

	// Token: 0x06000538 RID: 1336 RVA: 0x00021644 File Offset: 0x0001F844
	private void Update()
	{
		if (this._car == null)
		{
			this._car = GameObject.Find((!this.isAICar) ? "LOCATOR_PLAYER" : "LOCATOR_AI");
		}
		if (this._carController == null)
		{
			this._carController = this._car.GetComponentInChildren<CarController>();
		}
		if (this._car != null && this._carController != null)
		{
			float distanceTravelled = this._carController.DistanceTravelled;
			this.timer = distanceTravelled % this.distanceBetweenLights / this.distanceBetweenLights;
			this.timer = Mathf.Abs(this.timer - 0.5f) * 2f;
			base.transform.position = Vector3.Lerp(this.startPosition, this.endPosition, this.timer);
			this.UpdateLightProbes(this._car);
		}
	}

	// Token: 0x06000539 RID: 1337 RVA: 0x00021738 File Offset: 0x0001F938
	public void UpdateLightProbes(GameObject car)
	{
		Renderer[] componentsInChildren = car.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.lightProbeAnchor = base.transform;
		}
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x00021774 File Offset: 0x0001F974
	public void AssignLightProbes(GameObject car, CarDB.ENVIRONMENT_TYPE env)
	{
		LightProbes lightProbes;
		switch (env)
		{
		case CarDB.ENVIRONMENT_TYPE.CITY:
		{
			RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
			if (raceDB.sceneName.Contains("tunnel"))
			{
				lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Tunnel");
				RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.TUNNEL, false);
			}
			else
			{
				lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_City");
				RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.CITY, false);
			}
			break;
		}
		case CarDB.ENVIRONMENT_TYPE.WAREHOUSE:
			lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Warehouse");
			RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.WAREHOUSE, false);
			break;
		case CarDB.ENVIRONMENT_TYPE.AIRPORT:
			lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Runway");
			RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.RUNWAY, false);
			break;
		default:
			lightProbes = Assets.Load<LightProbes>("Bundles/environments/LightProbes/LightProbes_Garage");
			RenderQualitySettings.Instance.LoadEnvironmentSettings(RenderQualitySettings.EBG_ENV.GARAGE, false);
			break;
		}
		if (lightProbes != null)
		{
			LightmapSettings.lightProbes = lightProbes;
		}
		Renderer[] componentsInChildren = car.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.useLightProbes = true;
		}
	}

	// Token: 0x040004CD RID: 1229
	public Vector3 startPosition;

	// Token: 0x040004CE RID: 1230
	public Vector3 endPosition;

	// Token: 0x040004CF RID: 1231
	public float distanceBetweenLights = 50f;

	// Token: 0x040004D0 RID: 1232
	public float timer = 1f;

	// Token: 0x040004D1 RID: 1233
	public bool isAICar;

	// Token: 0x040004D2 RID: 1234
	private Vector3 _carStart = Vector3.zero;

	// Token: 0x040004D3 RID: 1235
	private GameObject _car;

	// Token: 0x040004D4 RID: 1236
	private CarController _carController;

	// Token: 0x040004D5 RID: 1237
	private static LightProbeAnchor _instance;
}
