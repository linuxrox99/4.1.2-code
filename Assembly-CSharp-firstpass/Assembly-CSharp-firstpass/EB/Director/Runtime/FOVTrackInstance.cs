using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000AD RID: 173
	public class FOVTrackInstance : BlendableTrackInstance
	{
		// Token: 0x06000578 RID: 1400 RVA: 0x0001BEAC File Offset: 0x0001A0AC
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._parent.IsPaused || DirectorInformation.Paused)
			{
				return;
			}
			if (this._target.camera == null)
			{
				this._target = this._target.GetComponentInChildren<Camera>().gameObject;
			}
			if (DirectorInformation.LerpToNextCamera && Application.isPlaying)
			{
				this._parent.PlayTime = 0f;
				this.timeToLerp = DirectorInformation.LerpTime;
				if (this.timer < this.timeToLerp)
				{
					this.timer += Time.deltaTime;
					float num = EZAnimation.sinusInOut(this.timer, 0f, 1f, this.timeToLerp);
					float num2 = Mathf.Lerp(DirectorInformation.LastFOV, from.FloatValue, num);
					this._target.camera.fov = num2;
					DirectorInformation.LastFOV = num2;
					if (this.timer > this.timeToLerp)
					{
						this._target.camera.fov = from.FloatValue;
					}
				}
				return;
			}
			if (this._target != null && this._target.camera != null && !DirectorInformation.LerpToNextCamera)
			{
				float floatValue = from.FloatValue;
				float floatValue2 = to.FloatValue;
				float num3 = Mathf.Lerp(floatValue, floatValue2, blend);
				if (num3 == 0f)
				{
					num3 = 45f;
				}
				this._target.camera.fov = num3;
				DirectorInformation.LastFOV = num3;
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001C034 File Offset: 0x0001A234
		public override void SaveState()
		{
			if (this._target != null)
			{
				if (this._target.camera == null)
				{
					this._target = this._target.GetComponentInChildren<Camera>().gameObject;
				}
				this._state = this._target.camera.fov;
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001C094 File Offset: 0x0001A294
		public override void RestoreState()
		{
			if (this._target != null)
			{
				if (this._target.camera == null)
				{
					this._target = this._target.GetComponentInChildren<Camera>().gameObject;
				}
				if (this._state == 0f)
				{
					this._state = 45f;
				}
				this._target.camera.fov = this._state;
			}
		}

		// Token: 0x04000340 RID: 832
		private float _state;

		// Token: 0x04000341 RID: 833
		private Camera targetCamera;

		// Token: 0x04000342 RID: 834
		private float timer;

		// Token: 0x04000343 RID: 835
		private float timeToLerp = 0.75f;

		// Token: 0x04000344 RID: 836
		private bool lerpFOV;
	}
}
