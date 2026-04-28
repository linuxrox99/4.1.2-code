using System;
using EB;
using UnityEngine;

// Token: 0x020000A5 RID: 165
public class FinishLineFlareManager : MonoBehaviour
{
	// Token: 0x0600052F RID: 1327 RVA: 0x00021174 File Offset: 0x0001F374
	private void Start()
	{
		this._flaresStart = Util.GetObjectExactMatch(base.gameObject, "FlaresStart");
		this._flaresEnd = Util.GetObjectExactMatch(base.gameObject, "FlaresEnd");
		this.EnableFlares(this._flaresStart, true);
		this.EnableFlares(this._flaresEnd, false);
	}

	// Token: 0x06000530 RID: 1328 RVA: 0x000211C8 File Offset: 0x0001F3C8
	private void Update()
	{
		if (RaceManager.Instance != null)
		{
			if (this._flaresStartOn && RaceManager.Instance.RaceStarted)
			{
				this._startTimer += global::UnityEngine.Time.deltaTime;
				if (this._startTimer >= this._flaresStartDelayUntilOff)
				{
					if (this._flaresStart != null)
					{
						this.EnableFlares(this._flaresStart, false);
					}
					this._flaresStartOn = false;
				}
			}
			if (!this._flaresEndOn)
			{
				if (this._locatorPlayer == null)
				{
					this._locatorPlayer = GameObject.Find("LOCATOR_PLAYER");
				}
				else
				{
					this._pc = this._locatorPlayer.GetComponentInChildren<PlayerController>();
				}
				if (this._pc != null && this._pc.CurrentLap == RaceManager.Instance.RaceData.heistGateTimes.Length - 1)
				{
					if (this._flaresEnd != null)
					{
						this.EnableFlares(this._flaresEnd, true);
					}
					this._flaresEndOn = true;
				}
			}
		}
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x000212E4 File Offset: 0x0001F4E4
	private void EnableFlares(GameObject parentGO, bool enable)
	{
		if (parentGO == null)
		{
			global::EB.Debug.LogWarning("Flare object does not exist.", new object[0]);
			return;
		}
		foreach (ParticleSystem particleSystem in parentGO.GetComponentsInChildren<ParticleSystem>())
		{
			if (enable)
			{
				particleSystem.Play();
			}
			else
			{
				particleSystem.Stop();
			}
		}
		if (parentGO.particleSystem != null)
		{
			if (enable)
			{
				parentGO.particleSystem.Play();
			}
			else
			{
				parentGO.particleSystem.Stop();
			}
		}
	}

	// Token: 0x040004BB RID: 1211
	private GameObject _flaresStart;

	// Token: 0x040004BC RID: 1212
	private GameObject _flaresEnd;

	// Token: 0x040004BD RID: 1213
	private bool _flaresStartOn = true;

	// Token: 0x040004BE RID: 1214
	private bool _flaresEndOn;

	// Token: 0x040004BF RID: 1215
	private float _startTimer;

	// Token: 0x040004C0 RID: 1216
	private float _flaresStartDelayUntilOff = 4f;

	// Token: 0x040004C1 RID: 1217
	private PlayerController _pc;

	// Token: 0x040004C2 RID: 1218
	private GameObject _locatorPlayer;
}
