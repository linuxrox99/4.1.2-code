using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000AE RID: 174
	public class FarTrackInstance : BlendableTrackInstance
	{
		// Token: 0x0600057C RID: 1404 RVA: 0x0001C118 File Offset: 0x0001A318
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
			if (this._target != null && this._target.camera != null)
			{
				float floatValue = from.FloatValue;
				float floatValue2 = to.FloatValue;
				float num = Mathf.Lerp(floatValue, floatValue2, blend);
				this._target.camera.far = num;
			}
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001C1BC File Offset: 0x0001A3BC
		public override void SaveState()
		{
			if (this._target.camera == null)
			{
				this._target = this._target.GetComponentInChildren<Camera>().gameObject;
			}
			if (this._target != null)
			{
				this._state = this._target.camera.far;
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001C21C File Offset: 0x0001A41C
		public override void RestoreState()
		{
			if (this._target.camera == null)
			{
				this._target = this._target.GetComponentInChildren<Camera>().gameObject;
			}
			if (this._target != null)
			{
				this._target.camera.far = this._state;
			}
		}

		// Token: 0x04000345 RID: 837
		private float _state;
	}
}
