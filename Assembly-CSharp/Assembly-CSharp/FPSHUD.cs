using System;
using EB;
using UnityEngine;

// Token: 0x020000A1 RID: 161
public class FPSHUD : MonoBehaviour
{
	// Token: 0x170000EE RID: 238
	// (get) Token: 0x0600051E RID: 1310 RVA: 0x00020840 File Offset: 0x0001EA40
	// (set) Token: 0x0600051F RID: 1311 RVA: 0x00020848 File Offset: 0x0001EA48
	public static FPSHUD Instance { get; private set; }

	// Token: 0x06000520 RID: 1312 RVA: 0x00020850 File Offset: 0x0001EA50
	private void Awake()
	{
		FPSHUD.Instance = this;
	}

	// Token: 0x06000521 RID: 1313 RVA: 0x00020858 File Offset: 0x0001EA58
	private void Start()
	{
		this._lastInterval = global::UnityEngine.Time.realtimeSinceStartup;
		this._frames = 0;
		base.useGUILayout = false;
	}

	// Token: 0x06000522 RID: 1314 RVA: 0x00020874 File Offset: 0x0001EA74
	private void Init()
	{
		if (DebugSettings.FpsOn)
		{
			this._lastInterval = global::UnityEngine.Time.realtimeSinceStartup;
			this._frames = 0;
			GameObject @object = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
			if (@object != null)
			{
				string text = "Misc/fpsHUD";
				this.screen = Util.GetObjectExactMatch(@object, text);
				if (this.screen == null)
				{
					GameObject gameObject = Resources.Load(text) as GameObject;
					this.screen = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
					this.screen.transform.parent = @object.transform;
					this.screen.transform.localScale = Vector3.one;
					this.screen.transform.localPosition = Vector3.zero;
					this.screen.name = gameObject.name;
					global::UnityEngine.Object.DontDestroyOnLoad(this.screen);
				}
			}
		}
	}

	// Token: 0x06000523 RID: 1315 RVA: 0x0002095C File Offset: 0x0001EB5C
	private void Update()
	{
		this._frames++;
		float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
		if (realtimeSinceStartup > this._lastInterval + this._updateInterval)
		{
			this._fps = (float)this._frames / (realtimeSinceStartup - this._lastInterval);
			this._frames = 0;
			this._lastInterval = realtimeSinceStartup;
			if (this._captureAvgRaceFps)
			{
				this._avgRaceFps = (this._avgRaceFps * (float)this._totalCapturedRaceFps + this._fps) / (float)(++this._totalCapturedRaceFps);
			}
		}
		if (DebugSettings.FpsOn)
		{
			if (this.screen != null)
			{
				UIUtils.SetLabelContents(this.screen, this._fps.ToString("f2"));
			}
			else
			{
				this.Init();
			}
		}
		else if (this.screen != null)
		{
			global::UnityEngine.Object.Destroy(this.screen);
			this.screen = null;
		}
	}

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x06000524 RID: 1316 RVA: 0x00020A58 File Offset: 0x0001EC58
	public float FPS
	{
		get
		{
			return this._fps;
		}
	}

	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x06000525 RID: 1317 RVA: 0x00020A60 File Offset: 0x0001EC60
	public float AverageRaceFPS
	{
		get
		{
			return this._avgRaceFps;
		}
	}

	// Token: 0x06000526 RID: 1318 RVA: 0x00020A68 File Offset: 0x0001EC68
	public void ToggleCaptureAverageRaceFps(bool capture)
	{
		if (!this._captureAvgRaceFps && capture)
		{
			this._totalCapturedRaceFps = 0;
			this._avgRaceFps = 0f;
		}
		this._captureAvgRaceFps = capture;
	}

	// Token: 0x040004A5 RID: 1189
	public float _updateInterval = 0.5f;

	// Token: 0x040004A6 RID: 1190
	private float _lastInterval;

	// Token: 0x040004A7 RID: 1191
	private int _frames;

	// Token: 0x040004A8 RID: 1192
	private float _fps;

	// Token: 0x040004A9 RID: 1193
	private float _avgRaceFps;

	// Token: 0x040004AA RID: 1194
	private bool _captureAvgRaceFps;

	// Token: 0x040004AB RID: 1195
	private int _totalCapturedRaceFps;

	// Token: 0x040004AC RID: 1196
	private GameObject screen;
}
