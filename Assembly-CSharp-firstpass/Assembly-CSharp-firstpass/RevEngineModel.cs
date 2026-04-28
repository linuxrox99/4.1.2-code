using System;
using System.IO;
using CrankcaseAudio;
using CrankcaseAudio.IO;
using EB;
using Rev;
using UnityEngine;

// Token: 0x020002DB RID: 731
public class RevEngineModel : MonoBehaviour
{
	// Token: 0x1700038C RID: 908
	// (get) Token: 0x060015C2 RID: 5570 RVA: 0x000656E0 File Offset: 0x000638E0
	// (set) Token: 0x060015C1 RID: 5569 RVA: 0x000656D0 File Offset: 0x000638D0
	public float Throttle
	{
		get
		{
			return this.GetParam(DspParam.THROTTLE);
		}
		set
		{
			this.SetParam(DspParam.THROTTLE, Mathf.Clamp01(value));
		}
	}

	// Token: 0x1700038D RID: 909
	// (get) Token: 0x060015C4 RID: 5572 RVA: 0x000656FC File Offset: 0x000638FC
	// (set) Token: 0x060015C3 RID: 5571 RVA: 0x000656EC File Offset: 0x000638EC
	public float RPM
	{
		get
		{
			return this.GetParam(DspParam.RPM);
		}
		set
		{
			this.SetParam(DspParam.RPM, Mathf.Clamp01(value));
		}
	}

	// Token: 0x1700038E RID: 910
	// (get) Token: 0x060015C6 RID: 5574 RVA: 0x0006571C File Offset: 0x0006391C
	// (set) Token: 0x060015C5 RID: 5573 RVA: 0x00065708 File Offset: 0x00063908
	public int Gear
	{
		get
		{
			return (int)this.GetParam(DspParam.GEAR);
		}
		set
		{
			this.SetParam(DspParam.GEAR, (float)Mathf.Clamp(value, 1, 7));
		}
	}

	// Token: 0x1700038F RID: 911
	// (get) Token: 0x060015C8 RID: 5576 RVA: 0x00065734 File Offset: 0x00063934
	// (set) Token: 0x060015C7 RID: 5575 RVA: 0x00065728 File Offset: 0x00063928
	public float Velocity
	{
		get
		{
			return this.GetParam(DspParam.SPEED);
		}
		set
		{
			this.SetParam(DspParam.SPEED, value);
		}
	}

	// Token: 0x17000390 RID: 912
	// (get) Token: 0x060015C9 RID: 5577 RVA: 0x00065740 File Offset: 0x00063940
	// (set) Token: 0x060015CA RID: 5578 RVA: 0x00065748 File Offset: 0x00063948
	public bool isAICar { get; set; }

	// Token: 0x17000391 RID: 913
	// (set) Token: 0x060015CB RID: 5579 RVA: 0x00065754 File Offset: 0x00063954
	public static float GlobalVolume
	{
		set
		{
			RevEngineModel._sGlobalSFXVolume = value;
		}
	}

	// Token: 0x17000392 RID: 914
	// (get) Token: 0x060015CD RID: 5581 RVA: 0x0006576C File Offset: 0x0006396C
	// (set) Token: 0x060015CC RID: 5580 RVA: 0x0006575C File Offset: 0x0006395C
	public float Volume
	{
		get
		{
			return this._volume;
		}
		set
		{
			this._volume = Mathf.Clamp01(value);
		}
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x00065774 File Offset: 0x00063974
	public void CopyFrom(RevEngineModel fromData)
	{
		this._defaultEngineSoundModFileName = fromData._defaultEngineSoundModFileName;
		this._defaultMaxVolume = fromData._defaultMaxVolume;
	}

	// Token: 0x17000393 RID: 915
	// (get) Token: 0x060015D0 RID: 5584 RVA: 0x0006579C File Offset: 0x0006399C
	// (set) Token: 0x060015CF RID: 5583 RVA: 0x00065790 File Offset: 0x00063990
	public float MaxVolume
	{
		get
		{
			return this._maxVolume;
		}
		set
		{
			this._maxVolume = value;
		}
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x000657A4 File Offset: 0x000639A4
	public void ToggleMute(bool muteON)
	{
		global::EB.Debug.Log("[RevEngineModel] ENGINE RECEIVED MUTEON " + muteON, new object[0]);
		this._muted = muteON;
	}

	// Token: 0x060015D2 RID: 5586 RVA: 0x000657D4 File Offset: 0x000639D4
	private void Start()
	{
		if (AudioSettings.speakerMode != AudioSpeakerMode.Mono)
		{
			AudioSettings.speakerMode = AudioSpeakerMode.Mono;
		}
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x000657E8 File Offset: 0x000639E8
	public void Initialize(string engineSoundModFileName, float volume)
	{
		this.isAICar = base.transform.root.tag == "AI";
		this.MaxVolume = volume;
		if (string.IsNullOrEmpty(engineSoundModFileName))
		{
			engineSoundModFileName = this._defaultEngineSoundModFileName;
		}
		string text = "Bundles/audio/engineSound/" + engineSoundModFileName;
		TextAsset textAsset = Assets.Load(text, typeof(TextAsset)) as TextAsset;
		if (textAsset != null)
		{
			this._file = engineSoundModFileName;
			DateTime now = DateTime.Now;
			using (MemoryStream memoryStream = new MemoryStream(textAsset.bytes))
			{
				using (global::CrankcaseAudio.IO.BinaryReader binaryReader = new global::CrankcaseAudio.IO.BinaryReader(memoryStream))
				{
					this._hdr = new AccelDecelModelFileHeader();
					this._hdr.Deserialize(binaryReader);
				}
			}
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"[RevEngineModel] Decoded \"",
				engineSoundModFileName,
				"\" Time: ",
				(DateTime.Now - now).TotalSeconds
			}), new object[0]);
			this._physics = new PhysicsSimulation(this._hdr.mVehiclePhysicsControlData);
			this._engine = new EngineSimulator(this._hdr);
			this._model = new AccelDecelModel(this._hdr, AudioControl.IsSlowDevice);
			int num = (int)this._hdr.AccelRamp.SamplingRate;
			AudioSettings.outputSampleRate = num;
			AudioSettings.speakerMode = AudioSpeakerMode.Mono;
			this._audioInfo = new RevEngineModel.AudioInfo
			{
				HwSampleRate = AudioSettings.outputSampleRate,
				FileSampleRate = (int)this._hdr.AccelRamp.SamplingRate,
				Channels = (int)AudioSettings.speakerMode,
				ResampleScale = (float)num / (float)AudioSettings.outputSampleRate,
				NeedResample = (AudioSettings.outputSampleRate != num)
			};
			AudioClip audioClip = AudioClip.Create("rev", 1, 1, num, false, false, new AudioClip.PCMReaderCallback(this.OnRead));
			AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
			audioSource.bypassEffects = false;
			audioSource.bypassListenerEffects = true;
			audioSource.bypassReverbZones = true;
			audioSource.loop = true;
			audioSource.clip = audioClip;
			audioSource.Play();
			this.Update();
		}
		else
		{
			global::EB.Debug.LogError("[RevEngineModel] Failed to load " + text + ": " + engineSoundModFileName, new object[0]);
		}
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x00065A7C File Offset: 0x00063C7C
	private void OnRead(float[] data)
	{
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x00065A80 File Offset: 0x00063C80
	private void OnApplicationPause(bool paused)
	{
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x00065A84 File Offset: 0x00063C84
	private void OnAudioFilterRead(float[] data, int channels)
	{
		int num = data.Length / channels;
		float[] array = data;
		if (channels != 1 || this._audioInfo.NeedResample)
		{
			int num2 = Mathf.CeilToInt((float)num * this._audioInfo.ResampleScale);
			if (RevEngineModel._buffer.Length != num2)
			{
				RevEngineModel._buffer = new float[num2];
				global::EB.Debug.Log(string.Format("[RevEngineModel] New Buffer: Date Length:{0}->{5}, HwSample:{1}, FileSampleRate:{2} ResampleScale:{3}, NeedResample:{4}, Channel:{6}", new object[]
				{
					data.Length,
					this._audioInfo.HwSampleRate,
					this._audioInfo.FileSampleRate,
					this._audioInfo.ResampleScale,
					this._audioInfo.NeedResample,
					num2,
					channels
				}), new object[0]);
			}
			array = RevEngineModel._buffer;
		}
		if (this._model != null)
		{
			this._model.Write(array, array.Length);
		}
		if (this._audioInfo.NeedResample)
		{
			for (int i = 0; i < data.Length; i += this._audioInfo.Channels)
			{
				float num3 = (float)i * this._audioInfo.ResampleScale;
				int num4 = Mathf.Min(Mathf.FloorToInt(num3), array.Length - 1);
				int num5 = Mathf.Min(num4 + 1, array.Length - 1);
				data[i] = Mathf.Lerp(array[num4], array[num5], this._audioInfo.ResampleScale);
				for (int j = 1; j < this._audioInfo.Channels; j++)
				{
					data[i + j] = data[i];
				}
			}
		}
		else if (channels == 2)
		{
			int num6 = 0;
			for (int k = 0; k < num; k++)
			{
				data[num6++] = array[k];
				data[num6++] = array[k];
			}
		}
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x00065C64 File Offset: 0x00063E64
	private void Update()
	{
		if (this._model != null)
		{
			float deltaTime = global::UnityEngine.Time.deltaTime;
			this._modelParams = this._engine.Update(this._engineParams, deltaTime);
			this._modelParams.Volume = ((!this._muted) ? (this._volume * RevEngineModel._sGlobalSFXVolume) : 0f);
			this._model.Update(this._modelParams);
		}
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x00065CD8 File Offset: 0x00063ED8
	private void OnDestroy()
	{
		this.DestroyRevDSP();
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x00065CE0 File Offset: 0x00063EE0
	private void DestroyRevDSP()
	{
		global::UnityEngine.Object.Destroy(base.GetComponent<AudioSource>());
		this._model = null;
		this._engine = null;
		this._physics = null;
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x00065D10 File Offset: 0x00063F10
	private void SetParam(DspParam p, float value)
	{
		switch (p)
		{
		case DspParam.VOLUME:
			this._engineParams.Volume = value;
			return;
		case DspParam.THROTTLE:
			this._engineParams.Throttle = value;
			return;
		case DspParam.RPM:
			this._engineParams.Rpm = value;
			return;
		case DspParam.GEAR:
			this._engineParams.Gear = (int)value;
			return;
		case DspParam.SPEED:
			this._engineParams.Velocity = value;
			return;
		}
		global::EB.Debug.LogError("[RevEngineModel] DSP unknown set params", new object[0]);
	}

	// Token: 0x060015DB RID: 5595 RVA: 0x00065DB0 File Offset: 0x00063FB0
	private float GetParam(DspParam p)
	{
		switch (p)
		{
		case DspParam.VOLUME:
			return this._engineParams.Volume;
		case DspParam.THROTTLE:
			return this._engineParams.Throttle;
		case DspParam.RPM:
			return this._engineParams.Rpm;
		case DspParam.GEAR:
			return (float)this._engineParams.Gear;
		case DspParam.SPEED:
			return this._engineParams.Velocity;
		}
		global::EB.Debug.LogError("[RevEngineModel] DSP unknown set params", new object[0]);
		return 0f;
	}

	// Token: 0x04000DE6 RID: 3558
	public string _defaultEngineSoundModFileName = string.Empty;

	// Token: 0x04000DE7 RID: 3559
	public float _defaultMaxVolume = 0.5f;

	// Token: 0x04000DE8 RID: 3560
	private static float _sGlobalSFXVolume = 1f;

	// Token: 0x04000DE9 RID: 3561
	private static float[] _buffer = new float[22528];

	// Token: 0x04000DEA RID: 3562
	private float _volume;

	// Token: 0x04000DEB RID: 3563
	private float _maxVolume = 0.5f;

	// Token: 0x04000DEC RID: 3564
	private bool _muted;

	// Token: 0x04000DED RID: 3565
	private string _file = string.Empty;

	// Token: 0x04000DEE RID: 3566
	private RevEngineModel.AudioInfo _audioInfo;

	// Token: 0x04000DEF RID: 3567
	private AccelDecelModelFileHeader _hdr;

	// Token: 0x04000DF0 RID: 3568
	private PhysicsSimulation _physics;

	// Token: 0x04000DF1 RID: 3569
	private EngineSimulator _engine;

	// Token: 0x04000DF2 RID: 3570
	private AccelDecelModel _model;

	// Token: 0x04000DF3 RID: 3571
	private PhysicsUpdateParams _control = default(PhysicsUpdateParams);

	// Token: 0x04000DF4 RID: 3572
	private EngineSimulationUpdateParams _engineParams = default(EngineSimulationUpdateParams);

	// Token: 0x04000DF5 RID: 3573
	private AccelDecelModelUpdateParams _modelParams = default(AccelDecelModelUpdateParams);

	// Token: 0x020002DC RID: 732
	private struct AudioInfo
	{
		// Token: 0x04000DF7 RID: 3575
		public int HwSampleRate;

		// Token: 0x04000DF8 RID: 3576
		public int FileSampleRate;

		// Token: 0x04000DF9 RID: 3577
		public float ResampleScale;

		// Token: 0x04000DFA RID: 3578
		public bool NeedResample;

		// Token: 0x04000DFB RID: 3579
		public int Channels;
	}
}
