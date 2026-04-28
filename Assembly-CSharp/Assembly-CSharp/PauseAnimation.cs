using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200019B RID: 411
public class PauseAnimation : MonoBehaviour, IPausable
{
	// Token: 0x060008C9 RID: 2249 RVA: 0x00035AE4 File Offset: 0x00033CE4
	private void Start()
	{
		this.Register();
		this._savedSpeeds = new List<float>();
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x00035AF8 File Offset: 0x00033CF8
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x00035B00 File Offset: 0x00033D00
	public void Pause()
	{
		if (!this._isPaused)
		{
			this._savedSpeeds.Clear();
			foreach (Animation animation in base.GetComponentsInChildren<Animation>())
			{
				foreach (object obj in animation)
				{
					AnimationState animationState = (AnimationState)obj;
					this._savedSpeeds.Add(animationState.speed);
					animationState.speed = 0f;
				}
			}
			this._isPaused = true;
		}
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x00035BC4 File Offset: 0x00033DC4
	public void Resume()
	{
		if (this._isPaused)
		{
			int num = 0;
			foreach (Animation animation in base.GetComponentsInChildren<Animation>())
			{
				foreach (object obj in animation)
				{
					AnimationState animationState = (AnimationState)obj;
					animationState.speed = this._savedSpeeds[num];
					num++;
				}
			}
			this._isPaused = false;
		}
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x00035C7C File Offset: 0x00033E7C
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x00035C84 File Offset: 0x00033E84
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x0400087D RID: 2173
	private bool _isPaused;

	// Token: 0x0400087E RID: 2174
	private List<float> _savedSpeeds;
}
