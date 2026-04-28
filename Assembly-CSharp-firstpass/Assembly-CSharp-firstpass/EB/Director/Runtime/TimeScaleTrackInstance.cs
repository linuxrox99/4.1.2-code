using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000B0 RID: 176
	public class TimeScaleTrackInstance : BlendableTrackInstance
	{
		// Token: 0x06000584 RID: 1412 RVA: 0x0001C360 File Offset: 0x0001A560
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._parent.IsPaused || DirectorInformation.Paused)
			{
				return;
			}
			if (DirectorInformation.LerpToNextCamera)
			{
				Time.timeScale = Mathf.Lerp(DirectorInformation.LastTimeScale, from.FloatValue, DirectorInformation.LerpProgress);
				DirectorInformation.LastTimeScale = Time.timeScale;
				return;
			}
			Time.timeScale = Mathf.Lerp(from.FloatValue, to.FloatValue, blend);
			DirectorInformation.LastTimeScale = Time.timeScale;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001C3D8 File Offset: 0x0001A5D8
		public override void SaveState()
		{
			this._state = Time.timeScale;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001C3E8 File Offset: 0x0001A5E8
		public override void RestoreState()
		{
			Time.timeScale = this._state;
		}

		// Token: 0x04000347 RID: 839
		private float _state;
	}
}
