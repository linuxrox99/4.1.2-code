using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000195 RID: 405
public class CarController : MonoBehaviour
{
	// Token: 0x0600089E RID: 2206 RVA: 0x00033784 File Offset: 0x00031984
	private void Start()
	{
		if (base.gameObject.transform.parent.gameObject.tag == "AI")
		{
			this._isAI = true;
		}
		this._soundRadiusRange = Tuning.Instance.SoundMaxRadius - Tuning.Instance.SoundMinRadius;
		this._engineSoundVolRange = ((!this._isAI) ? (Tuning.Instance.MaxPlayerEngineSoundModulation - Tuning.Instance.MinPlayerEngineSoundModulation) : (Tuning.Instance.MaxAiEngineSoundModulation - Tuning.Instance.MinAiEngineSoundModulation)) * AudioControl.SFXLevel;
		this._sfxVolRange = (Tuning.Instance.MaxCarSFXVolume - Tuning.Instance.MinCarSFXVolume) * AudioControl.SFXLevel;
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this.InitializeCarReflection();
		this.InitializeWheels();
		this.InitializeSmoke();
		this._isInited = true;
		this._directorCameraGameObj = GameObject.FindWithTag("DirectorCamera");
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x00033880 File Offset: 0x00031A80
	private void InitializeSmoke()
	{
		if (RenderQualitySettings.IsSlowDevice())
		{
			return;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Model");
		if (objectExactMatch == null)
		{
			return;
		}
		Transform transform = objectExactMatch.transform;
		GameObject gameObject = new GameObject("Smoke_RR");
		gameObject.transform.position = Util.GetObjectExactMatch(base.gameObject, "Wheel_RR").transform.position;
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, 0f, gameObject.transform.position.z);
		gameObject.transform.parent = transform;
		GameObject gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/Smoke"), Vector3.zero, Quaternion.identity);
		gameObject2.transform.parent = gameObject.transform;
		gameObject2.transform.localPosition = Vector3.zero;
		GameObject gameObject3 = new GameObject("Start_Smoke_RR");
		gameObject3.transform.position = gameObject.transform.position;
		gameObject3.transform.parent = transform;
		GameObject gameObject4 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/start_smoke"), Vector3.zero, Quaternion.identity);
		gameObject4.transform.parent = gameObject3.transform;
		gameObject4.transform.localPosition = Vector3.zero;
		gameObject4.transform.rotation = base.gameObject.transform.root.rotation;
		GameObject gameObject5 = new GameObject("Smoke_RL");
		gameObject5.transform.position = Util.GetObjectExactMatch(base.gameObject, "Wheel_RL").transform.position;
		gameObject5.transform.position = new Vector3(gameObject5.transform.position.x, 0f, gameObject5.transform.position.z);
		gameObject5.transform.parent = transform;
		GameObject gameObject6 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/Smoke"), Vector3.zero, Quaternion.identity);
		gameObject6.transform.parent = gameObject5.transform;
		gameObject6.transform.localPosition = Vector3.zero;
		GameObject gameObject7 = new GameObject("Start_Smoke_RL");
		gameObject7.transform.position = gameObject5.transform.position;
		gameObject7.transform.parent = transform;
		GameObject gameObject8 = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("Prefab_Effects/start_smoke"), Vector3.zero, Quaternion.identity);
		gameObject8.transform.parent = gameObject7.transform;
		gameObject8.transform.localPosition = Vector3.zero;
		gameObject8.transform.rotation = base.gameObject.transform.root.rotation;
		foreach (ParticleSystem particleSystem in gameObject5.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelSmokeParticles.Add(particleSystem);
		}
		foreach (ParticleSystem particleSystem2 in gameObject.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelSmokeParticles.Add(particleSystem2);
		}
		foreach (ParticleSystem particleSystem3 in gameObject7.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelStartSmokeParticles.Add(particleSystem3);
		}
		foreach (ParticleSystem particleSystem4 in gameObject3.GetComponentsInChildren<ParticleSystem>())
		{
			this._rearWheelStartSmokeParticles.Add(particleSystem4);
		}
		foreach (ParticleSystem particleSystem5 in this._rearWheelStartSmokeParticles)
		{
			particleSystem5.enableEmission = false;
		}
		foreach (ParticleSystem particleSystem6 in this._rearWheelSmokeParticles)
		{
			particleSystem6.enableEmission = false;
		}
	}

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00033CF4 File Offset: 0x00031EF4
	// (set) Token: 0x060008A1 RID: 2209 RVA: 0x00033CFC File Offset: 0x00031EFC
	public CarController.WHEEL_BLUR_STATE WheelBlurState
	{
		get
		{
			return this._wheelBlurState;
		}
		set
		{
			this._wheelBlurState = value;
			this.UpdateWheels();
		}
	}

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x060008A2 RID: 2210 RVA: 0x00033D0C File Offset: 0x00031F0C
	public float TurnCompletionPercentage
	{
		get
		{
			return Mathf.Clamp(Mathf.Abs(this._carEngine.CarAngle - this._carEngine.StartingTurnAngle) / Mathf.Abs(this._carEngine.AngleToReach - this._carEngine.StartingTurnAngle), 0.01f, 1f);
		}
	}

	// Token: 0x17000138 RID: 312
	// (set) Token: 0x060008A3 RID: 2211 RVA: 0x00033D64 File Offset: 0x00031F64
	public bool ForceSmokeOn
	{
		set
		{
			this._forceSmokeOn = value;
		}
	}

	// Token: 0x17000139 RID: 313
	// (set) Token: 0x060008A4 RID: 2212 RVA: 0x00033D70 File Offset: 0x00031F70
	public bool ForceStartSmokeOn
	{
		set
		{
			this._forceStartSmokeOn = value;
		}
	}

	// Token: 0x1700013A RID: 314
	// (set) Token: 0x060008A5 RID: 2213 RVA: 0x00033D7C File Offset: 0x00031F7C
	public bool ForceTireSkidOn
	{
		set
		{
			this._forceTireSkidOn = value;
		}
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x00033D88 File Offset: 0x00031F88
	private void InitializeCarReflection()
	{
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			foreach (Material material in renderer.materials)
			{
				if (material.HasProperty("_SpeedZ"))
				{
					this._reflectionsToUpdate.Add(material);
				}
			}
		}
		this._updateReflections = true;
	}

	// Token: 0x060008A7 RID: 2215 RVA: 0x00033E08 File Offset: 0x00032008
	private void InitializeWheels()
	{
		this._wheelRenderers.Clear();
		this._wheelBlurRenderers.Clear();
		this._tireAnimations.Clear();
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_FRONT, base.gameObject);
		CarCreator.GetBodyPartObjects(bodyPartObjects, CarDB.PART_CATEGORY.RIM_REAR, base.gameObject);
		foreach (GameObject gameObject in bodyPartObjects)
		{
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				this._wheelRenderers.Add(meshRenderer);
			}
		}
		List<GameObject> bodyPartObjects2 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_BLUR_FRONT, base.gameObject);
		CarCreator.GetBodyPartObjects(bodyPartObjects2, CarDB.PART_CATEGORY.RIM_BLUR_REAR, base.gameObject);
		foreach (GameObject gameObject2 in bodyPartObjects2)
		{
			MeshRenderer[] componentsInChildren2 = gameObject2.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer2 in componentsInChildren2)
			{
				this._wheelBlurRenderers.Add(meshRenderer2);
				meshRenderer2.enabled = false;
			}
		}
		List<GameObject> bodyPartObjects3 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.TIRE_FRONT, base.gameObject);
		CarCreator.GetBodyPartObjects(bodyPartObjects3, CarDB.PART_CATEGORY.TIRE_REAR, base.gameObject);
		foreach (GameObject gameObject3 in bodyPartObjects3)
		{
			Animation[] componentsInChildren3 = gameObject3.GetComponentsInChildren<Animation>();
			foreach (Animation animation in componentsInChildren3)
			{
				this._tireAnimations.Add(animation);
			}
		}
	}

	// Token: 0x060008A8 RID: 2216 RVA: 0x00034028 File Offset: 0x00032228
	private void FixedUpdate()
	{
		if (!this._isInited)
		{
			this.InitializeCarReflection();
			this.InitializeWheels();
			this.InitializeSmoke();
			this._isInited = true;
		}
		if (!this._carEngine.EngineOn)
		{
			this.UpdateWheels();
			return;
		}
		this.UpdateAudio();
		this.UpdateSmoke();
		this.UpdateStartSmoke();
		this.UpdateDistanceTravelled();
		this.UpdateWheels();
	}

	// Token: 0x060008A9 RID: 2217 RVA: 0x00034090 File Offset: 0x00032290
	private void Update()
	{
		if (this._updateReflections)
		{
			this.UpdateReflections();
		}
	}

	// Token: 0x060008AA RID: 2218 RVA: 0x000340A4 File Offset: 0x000322A4
	private void UpdateDistanceTravelled()
	{
		if (this._carEngine.EngineOn)
		{
			this.DistanceTravelled += this._carEngine.Speed * global::UnityEngine.Time.deltaTime;
		}
	}

	// Token: 0x060008AB RID: 2219 RVA: 0x000340E0 File Offset: 0x000322E0
	private void UpdateReflections()
	{
		if (this._carEngine.EngineOn)
		{
			this.ReflectionDistanceTravelled += this._carEngine.Speed * global::UnityEngine.Time.deltaTime;
		}
		foreach (Material material in this._reflectionsToUpdate)
		{
			if (material)
			{
				material.SetFloat("_SpeedZ", this.ReflectionDistanceTravelled * 0.5f);
			}
		}
	}

	// Token: 0x060008AC RID: 2220 RVA: 0x00034190 File Offset: 0x00032390
	private void UpdateWheels()
	{
		if (!this._carEngine.EngineOn)
		{
			foreach (Renderer renderer in this._wheelBlurRenderers)
			{
				if (renderer && renderer.animation && renderer.animation.isPlaying)
				{
					renderer.animation.Stop();
				}
			}
			foreach (Animation animation in this._tireAnimations)
			{
				if (animation.isPlaying)
				{
					animation.Stop();
				}
			}
			this._wheelsBlurred = false;
			return;
		}
		if (this._wheelBlurState == CarController.WHEEL_BLUR_STATE.FORCE_ON || (this._carEngine.Speed > Tuning.Instance.WheelBlurSpeed && this._wheelBlurState == CarController.WHEEL_BLUR_STATE.NONE))
		{
			if (this._wheelsBlurred)
			{
				return;
			}
			this._wheelsBlurred = true;
			this._carEngine.RotateWheels = false;
		}
		else if (this._wheelBlurState == CarController.WHEEL_BLUR_STATE.FORCE_OFF || (this._carEngine.Speed <= Tuning.Instance.WheelBlurSpeed && this._wheelBlurState == CarController.WHEEL_BLUR_STATE.NONE))
		{
			if (!this._wheelsBlurred)
			{
				return;
			}
			this._wheelsBlurred = false;
			this._carEngine.RotateWheels = true;
		}
		foreach (Renderer renderer2 in this._wheelRenderers)
		{
			if (renderer2 != null)
			{
				renderer2.enabled = !this._wheelsBlurred;
			}
		}
		foreach (Renderer renderer3 in this._wheelBlurRenderers)
		{
			if (renderer3 != null)
			{
				renderer3.enabled = this._wheelsBlurred;
				if (this._wheelsBlurred)
				{
					if (renderer3.animation != null && !renderer3.animation.isPlaying)
					{
						renderer3.animation.Play();
					}
				}
				else if (renderer3.animation != null && renderer3.animation.isPlaying)
				{
					renderer3.animation.Stop();
				}
			}
			else
			{
				this._isInited = false;
				this._wheelBlurState = CarController.WHEEL_BLUR_STATE.NONE;
				this._wheelsBlurred = false;
				this._carEngine.RotateWheels = true;
			}
		}
		foreach (Animation animation2 in this._tireAnimations)
		{
			if (this._wheelsBlurred)
			{
				if (!animation2.isPlaying)
				{
					animation2.Play();
				}
			}
			else if (animation2.isPlaying)
			{
				animation2.Stop();
			}
		}
	}

	// Token: 0x060008AD RID: 2221 RVA: 0x00034538 File Offset: 0x00032738
	private void UpdateSmoke()
	{
		if (!this._smokeOn)
		{
			if (this._forceSmokeOn || this._carEngine.TiresSkidding || this._carEngine.EBraking)
			{
				foreach (ParticleSystem particleSystem in this._rearWheelSmokeParticles)
				{
					particleSystem.enableEmission = true;
				}
				this._smokeOn = true;
			}
		}
		else if (!this._forceSmokeOn || (!this._carEngine.TiresSkidding && !this._carEngine.EBraking))
		{
			foreach (ParticleSystem particleSystem2 in this._rearWheelSmokeParticles)
			{
				particleSystem2.enableEmission = false;
			}
			this._smokeOn = false;
		}
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x00034668 File Offset: 0x00032868
	private void UpdateStartSmoke()
	{
		if (!this._startSmokeOn)
		{
			if (this._forceStartSmokeOn || (this._carEngine.Speed == 0f && this._carEngine.TiresSkidding))
			{
				foreach (ParticleSystem particleSystem in this._rearWheelStartSmokeParticles)
				{
					particleSystem.enableEmission = true;
				}
				this._startSmokeOn = true;
			}
		}
		else if (!this._forceStartSmokeOn || (this._carEngine.Speed == 0f && !this._carEngine.TiresSkidding))
		{
			foreach (ParticleSystem particleSystem2 in this._rearWheelStartSmokeParticles)
			{
				particleSystem2.enableEmission = false;
			}
			this._startSmokeOn = false;
		}
	}

	// Token: 0x060008AF RID: 2223 RVA: 0x000347A4 File Offset: 0x000329A4
	private void UpdateAudio()
	{
		if (this._directorCameraGameObj == null)
		{
			this._directorCameraGameObj = GameObject.FindWithTag("DirectorCamera");
		}
		if (this._directorCameraGameObj == null)
		{
			this._carEngine.DistanceModulateEngineVolume = this._audioMod;
			return;
		}
		float num = 1f - (Mathf.Clamp(Vector3.Distance(base.transform.position, this._directorCameraGameObj.transform.position), Tuning.Instance.SoundMinRadius, Tuning.Instance.SoundMaxRadius) - Tuning.Instance.SoundMinRadius) / this._soundRadiusRange;
		if (this._isAI)
		{
			this._audioMod = num * this._engineSoundVolRange + Tuning.Instance.MinAiEngineSoundModulation;
		}
		else
		{
			this._audioMod = num * this._engineSoundVolRange + Tuning.Instance.MinPlayerEngineSoundModulation;
		}
		this._carEngine.DistanceModulateEngineVolume = this._audioMod;
		if (!this._isAI || !RenderQualitySettings.IsSlowDevice())
		{
			float num2 = num * this._sfxVolRange + Tuning.Instance.MinCarSFXVolume;
			this._carEngine.DistanceModulateSFXVolume = num2;
			if (this._carEngine.TiresSkidding || this._carEngine.EBraking || this._forceTireSkidOn)
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kSkid, true, num2);
			}
			else if (!this._carEngine.TiresSkidding && !this._carEngine.EBraking && !this._forceTireSkidOn)
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kSkid, false, num2);
			}
			if (!this._carEngine.Braking || (this._carEngine.Braking && this._carEngine.Speed < 10f))
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kBraking, false, num2);
			}
			else if (this._carEngine.Braking)
			{
				this._carEngine.CarAudio.LoopingAudio(CarAudio.LoopingAudioType.kBraking, true, num2);
			}
		}
	}

	// Token: 0x04000845 RID: 2117
	private CarEngine _carEngine;

	// Token: 0x04000846 RID: 2118
	private List<Material> _reflectionsToUpdate = new List<Material>();

	// Token: 0x04000847 RID: 2119
	private bool _updateReflections;

	// Token: 0x04000848 RID: 2120
	public float DistanceTravelled;

	// Token: 0x04000849 RID: 2121
	private float ReflectionDistanceTravelled;

	// Token: 0x0400084A RID: 2122
	private List<Renderer> _wheelRenderers = new List<Renderer>();

	// Token: 0x0400084B RID: 2123
	private List<Renderer> _wheelBlurRenderers = new List<Renderer>();

	// Token: 0x0400084C RID: 2124
	private List<Animation> _tireAnimations = new List<Animation>();

	// Token: 0x0400084D RID: 2125
	private bool _wheelsBlurred;

	// Token: 0x0400084E RID: 2126
	private List<ParticleSystem> _rearWheelSmokeParticles = new List<ParticleSystem>();

	// Token: 0x0400084F RID: 2127
	private List<ParticleSystem> _rearWheelStartSmokeParticles = new List<ParticleSystem>();

	// Token: 0x04000850 RID: 2128
	private bool _smokeOn;

	// Token: 0x04000851 RID: 2129
	private bool _forceSmokeOn;

	// Token: 0x04000852 RID: 2130
	private bool _forceTireSkidOn;

	// Token: 0x04000853 RID: 2131
	private bool _startSmokeOn;

	// Token: 0x04000854 RID: 2132
	private bool _forceStartSmokeOn;

	// Token: 0x04000855 RID: 2133
	private CarController.WHEEL_BLUR_STATE _wheelBlurState;

	// Token: 0x04000856 RID: 2134
	private float _audioMod = 1f;

	// Token: 0x04000857 RID: 2135
	private bool _isAI;

	// Token: 0x04000858 RID: 2136
	private float _soundRadiusRange;

	// Token: 0x04000859 RID: 2137
	private float _engineSoundVolRange;

	// Token: 0x0400085A RID: 2138
	private float _sfxVolRange;

	// Token: 0x0400085B RID: 2139
	private GameObject _directorCameraGameObj;

	// Token: 0x0400085C RID: 2140
	private bool _isInited;

	// Token: 0x02000196 RID: 406
	public enum WHEEL_BLUR_STATE
	{
		// Token: 0x0400085E RID: 2142
		NONE,
		// Token: 0x0400085F RID: 2143
		FORCE_ON,
		// Token: 0x04000860 RID: 2144
		FORCE_OFF
	}
}
