using System;
using System.Collections;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000ED RID: 237
[MenuItem(Path = "Actions/Race Start Transition")]
public class SequenceAction_RaceStartTransition : EB.Sequence.Runtime.Action
{
	// Token: 0x06000628 RID: 1576 RVA: 0x000262F4 File Offset: 0x000244F4
	[Entry]
	public void StartTransition()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("TrackProxy"))
		{
			if (gameObject.transform.root.name.ToLower().Contains("start") || gameObject.transform.root.name.ToLower().Contains("interior"))
			{
				this._startTrackProxies.Add(gameObject);
			}
			else
			{
				this._nonStartTrackProxies.Add(gameObject);
			}
		}
		this.Activate();
		this._findDC = true;
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x0002639C File Offset: 0x0002459C
	[Entry]
	public void FlickerEnvironment()
	{
		this._flickering = true;
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x000263A8 File Offset: 0x000245A8
	[Entry]
	public void Finish()
	{
		this.InstantFinish();
	}

	// Token: 0x0600062B RID: 1579 RVA: 0x000263B0 File Offset: 0x000245B0
	public void InstantFinish()
	{
		this._beginDestruction = false;
		this.ShowEnvironment(true);
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("TrackProxy"))
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this._flickering = false;
		this._fading = false;
		this._finished = true;
		this.Finished.Invoke();
	}

	// Token: 0x0600062C RID: 1580 RVA: 0x00026414 File Offset: 0x00024614
	private void ScaleUpTrackProxy()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("TrackPiece"))
		{
			Transform transform = gameObject.transform.FindChild("3dRoadProxy_buildings");
			if (transform != null)
			{
				AnimateScale.Do(transform.gameObject, EZAnimation.ANIM_MODE.To, Vector3.one, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, global::UnityEngine.Random.Range(0f, 0.1f), null, null);
			}
		}
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x00026498 File Offset: 0x00024698
	private void ShowEnvironment(bool show)
	{
		if (this._directorCamera != null)
		{
			if (show)
			{
				this._directorCamera.cullingMask |= this._layerMaskToggled;
			}
			else
			{
				this._directorCamera.cullingMask &= ~this._layerMaskToggled;
			}
		}
	}

	// Token: 0x0600062E RID: 1582 RVA: 0x000264F4 File Offset: 0x000246F4
	private void SetupCamera()
	{
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject != null)
		{
			this._directorCamera = gameObject.camera;
			this._layerMaskToggled = (1 << LayerMask.NameToLayer("environment")) | (1 << LayerMask.NameToLayer("props")) | (1 << LayerMask.NameToLayer("fx")) | (1 << LayerMask.NameToLayer("light_blooms")) | (1 << LayerMask.NameToLayer("road_decal"));
			this.ShowEnvironment(false);
			this.ScaleUpTrackProxy();
			this._findDC = false;
		}
	}

	// Token: 0x0600062F RID: 1583 RVA: 0x00026590 File Offset: 0x00024790
	public override bool Update()
	{
		if (this._findDC)
		{
			this.SetupCamera();
		}
		else
		{
			if (this._finished)
			{
				this.InstantFinish();
				return false;
			}
			if (this._flickering)
			{
				if (this._flickerCount < this._numFlickers)
				{
					if (this._flickerTime == 0f)
					{
						this._flickerTime = global::UnityEngine.Random.Range(this._minTimeBetweenFlickers, this._maxTimeBetweenFlickers);
					}
					this._timer += Time.deltaTime;
					if (this._timer > this._flickerTime)
					{
						this.ShowEnvironment(this._renderersAreOn);
						this._renderersAreOn = !this._renderersAreOn;
						this._flickerTime = 0f;
						this._timer = 0f;
						this._flickerCount++;
					}
				}
				else
				{
					this._timer = 0f;
					this._flickering = false;
					this._fading = true;
				}
			}
			if (this._fading)
			{
				if (this._timer < this._fadeTime)
				{
					this._timer += Time.deltaTime;
					foreach (object obj in this._startTrackProxies)
					{
						GameObject gameObject = (GameObject)obj;
						float num = 1f - this._timer / this._fadeTime;
						if (gameObject.renderer != null)
						{
							if (gameObject.renderer.material.HasProperty("_TintColor"))
							{
								gameObject.renderer.material.SetColor("_TintColor", new Color(num, num, num, 1f));
							}
						}
						else if (gameObject.GetComponent<MeshRenderer>() != null && gameObject.GetComponent<MeshRenderer>().material.HasProperty("_TintColor"))
						{
							gameObject.GetComponent<MeshRenderer>().material.SetColor("_TintColor", new Color(num, num, num, 1f));
						}
					}
				}
				else
				{
					foreach (object obj2 in this._startTrackProxies)
					{
						GameObject gameObject2 = (GameObject)obj2;
						global::UnityEngine.Object.Destroy(gameObject2);
					}
					this._fading = false;
					this._timer = 0f;
					this._beginDestruction = true;
				}
			}
			if (this._beginDestruction)
			{
				if (this.count < this._nonStartTrackProxies.Count)
				{
					global::UnityEngine.Object.Destroy((GameObject)this._nonStartTrackProxies[this.count]);
				}
				this.count++;
				if (this.count == this._nonStartTrackProxies.Count)
				{
					this._finished = true;
				}
			}
		}
		return true;
	}

	// Token: 0x0400059F RID: 1439
	private Camera _directorCamera;

	// Token: 0x040005A0 RID: 1440
	private int _layerMaskToggled;

	// Token: 0x040005A1 RID: 1441
	private int _flickerCount;

	// Token: 0x040005A2 RID: 1442
	private int _numFlickers = 10;

	// Token: 0x040005A3 RID: 1443
	private float _flickerTime;

	// Token: 0x040005A4 RID: 1444
	private float _minTimeBetweenFlickers = 0.05f;

	// Token: 0x040005A5 RID: 1445
	private float _maxTimeBetweenFlickers = 0.05f;

	// Token: 0x040005A6 RID: 1446
	private bool _renderersAreOn;

	// Token: 0x040005A7 RID: 1447
	private bool _flickering;

	// Token: 0x040005A8 RID: 1448
	private Color _startColor = new Color(1f, 1f, 1f, 1f);

	// Token: 0x040005A9 RID: 1449
	private Color _endColor = new Color(1f, 1f, 1f, 0f);

	// Token: 0x040005AA RID: 1450
	private float _fadeTime = 0.5f;

	// Token: 0x040005AB RID: 1451
	private bool _fading;

	// Token: 0x040005AC RID: 1452
	private bool _beginDestruction;

	// Token: 0x040005AD RID: 1453
	private ArrayList _nonStartTrackProxies = new ArrayList();

	// Token: 0x040005AE RID: 1454
	private ArrayList _startTrackProxies = new ArrayList();

	// Token: 0x040005AF RID: 1455
	private int count;

	// Token: 0x040005B0 RID: 1456
	private float _timer;

	// Token: 0x040005B1 RID: 1457
	private bool _finished;

	// Token: 0x040005B2 RID: 1458
	private bool _findDC;

	// Token: 0x040005B3 RID: 1459
	[Trigger]
	public Trigger Finished = new Trigger();
}
