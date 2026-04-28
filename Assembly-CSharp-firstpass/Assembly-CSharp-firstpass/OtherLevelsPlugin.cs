using System;
using EB;
using UnityEngine;

// Token: 0x020002C6 RID: 710
public class OtherLevelsPlugin : MonoBehaviour
{
	// Token: 0x17000389 RID: 905
	// (get) Token: 0x0600156E RID: 5486 RVA: 0x000641EC File Offset: 0x000623EC
	// (set) Token: 0x0600156F RID: 5487 RVA: 0x000641F4 File Offset: 0x000623F4
	public static OtherLevelsPlugin Instance { get; private set; }

	// Token: 0x1700038A RID: 906
	// (set) Token: 0x06001570 RID: 5488 RVA: 0x000641FC File Offset: 0x000623FC
	public string naid
	{
		set
		{
			string naid = this._naid;
			if (!string.IsNullOrEmpty(value))
			{
				this._naid = value;
				global::EB.Debug.Log("setting naid to " + this._naid, new object[0]);
				if (!string.IsNullOrEmpty(this._naid) && !this._naid.Equals(naid))
				{
					this.UnregisterDevice();
				}
			}
		}
	}

	// Token: 0x1700038B RID: 907
	// (set) Token: 0x06001571 RID: 5489 RVA: 0x00064264 File Offset: 0x00062464
	public string deviceToken
	{
		set
		{
			this._deviceToken = value;
			global::EB.Debug.Log("_deviceToken set to " + this._deviceToken, new object[0]);
		}
	}

	// Token: 0x06001572 RID: 5490 RVA: 0x00064294 File Offset: 0x00062494
	private void Awake()
	{
		OtherLevelsPlugin.Instance = this;
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x06001573 RID: 5491 RVA: 0x000642A8 File Offset: 0x000624A8
	public void InitSettings(string gameId, string channel, string auth)
	{
		global::EB.Debug.Log(string.Concat(new string[] { "OtherLevel InitSettings: gameId = ", gameId, " channel = ", channel, " auth = ", auth }), new object[0]);
		this._gameId = gameId;
		this._channel = channel;
		this._auth = auth;
	}

	// Token: 0x06001574 RID: 5492 RVA: 0x00064304 File Offset: 0x00062504
	private void Update()
	{
		if (!this._initialized && OtherLevelsPlugin.enabledInTuning && !string.IsNullOrEmpty(this._channel) && !string.IsNullOrEmpty(this._auth) && !string.IsNullOrEmpty(this._naid) && !string.IsNullOrEmpty(this._deviceToken))
		{
			this._puid = this._naid + "-" + this._gameId;
			global::EB.Debug.Log(string.Concat(new string[] { "Registering device with OtherLevels with deviceToken ", this._deviceToken, ", puid ", this._puid, ", channel ", this._channel, ", auth ", this._auth }), new object[0]);
			OtherLevelsSDK.RegisterDevice(this._deviceToken, this._puid, this._channel, this._auth);
			global::EB.Debug.Log("Linking device with OtherLevels", new object[0]);
			OtherLevelsSDK.LinkDeviceWithTrackingId(this._puid);
			global::EB.Debug.Log("OtherLevels done", new object[0]);
			this._initialized = true;
		}
	}

	// Token: 0x06001575 RID: 5493 RVA: 0x0006442C File Offset: 0x0006262C
	private void UnregisterDevice()
	{
		if (this._initialized && OtherLevelsPlugin.enabledInTuning)
		{
			global::EB.Debug.Log("Unregistering device with OtherLevels with puid " + this._puid, new object[0]);
			OtherLevelsSDK.UnlinkDeviceWithTrackingId(this._puid);
			OtherLevelsSDK.UnregisterDevice(this._deviceToken, this._puid, this._channel, this._auth);
			this._initialized = false;
			this._puid = string.Empty;
		}
	}

	// Token: 0x04000D43 RID: 3395
	private string _naid;

	// Token: 0x04000D44 RID: 3396
	private string _deviceToken;

	// Token: 0x04000D45 RID: 3397
	private string _gameId = string.Empty;

	// Token: 0x04000D46 RID: 3398
	private string _channel = string.Empty;

	// Token: 0x04000D47 RID: 3399
	private string _auth = string.Empty;

	// Token: 0x04000D48 RID: 3400
	private bool _initialized;

	// Token: 0x04000D49 RID: 3401
	public static bool enabledInTuning;

	// Token: 0x04000D4A RID: 3402
	private string _puid = string.Empty;
}
