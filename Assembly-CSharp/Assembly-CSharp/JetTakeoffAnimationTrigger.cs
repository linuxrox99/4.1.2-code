using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020000A6 RID: 166
public class JetTakeoffAnimationTrigger : MonoBehaviour
{
	// Token: 0x06000533 RID: 1331 RVA: 0x00021380 File Offset: 0x0001F580
	private void OnTriggerEnter(Collider col)
	{
		if (col.transform.root.tag == "Player" && !this._played)
		{
			float num = (float)CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
			this._target = GameObject.Find(this._targetName);
			this._played = true;
			if (this._useDelay)
			{
				this._delay = Mathf.Clamp((1f - Mathf.Clamp01((Mathf.Clamp(num, this._minPI, this._maxPI) - this._minPI) / (this._maxPI - this._minPI))) * this._maxAnimDelay, 0f, this._maxAnimDelay) + 0.01f;
			}
			else if (this._target != null)
			{
				if (this._target.animation.GetClip(this._animationName) != null)
				{
					this._target.animation.Play(this._animationName);
					global::EB.Sequence.Component.Activate(base.gameObject, "OnJetTakeoff", typeof(SequenceEvent_GameEvent));
				}
				else
				{
					global::EB.Debug.LogWarning("Animation: " + this._animationName + " does not exist on object: " + this._targetName, new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogWarning("Can not find target: " + this._targetName + " to play animation: " + this._animationName, new object[0]);
			}
		}
	}

	// Token: 0x06000534 RID: 1332 RVA: 0x00021504 File Offset: 0x0001F704
	private void Update()
	{
		if (this._delay > 0f)
		{
			this._delay -= global::UnityEngine.Time.deltaTime;
			if (this._delay <= 0f)
			{
				this._delay = 0f;
				if (this._target != null)
				{
					if (this._target.animation.GetClip(this._animationName) != null)
					{
						this._target.animation.Play(this._animationName);
						global::EB.Sequence.Component.Activate(base.gameObject, "OnJetTakeoff", typeof(SequenceEvent_GameEvent));
					}
					else
					{
						global::EB.Debug.LogWarning("Animation: " + this._animationName + " does not exist on object: " + this._targetName, new object[0]);
					}
				}
				else
				{
					global::EB.Debug.LogWarning("Can not find target: " + this._targetName + " to play animation: " + this._animationName, new object[0]);
				}
			}
		}
	}

	// Token: 0x040004C3 RID: 1219
	public string _targetName;

	// Token: 0x040004C4 RID: 1220
	public string _animationName;

	// Token: 0x040004C5 RID: 1221
	public bool _useDelay;

	// Token: 0x040004C6 RID: 1222
	public float _maxAnimDelay;

	// Token: 0x040004C7 RID: 1223
	public float _minPI;

	// Token: 0x040004C8 RID: 1224
	public float _maxPI;

	// Token: 0x040004C9 RID: 1225
	private bool _played;

	// Token: 0x040004CA RID: 1226
	private GameObject _target;

	// Token: 0x040004CB RID: 1227
	private float _delay;

	// Token: 0x040004CC RID: 1228
	private float _timer;
}
