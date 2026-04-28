using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000AF RID: 175
	public class OrthographicSizeTrackInstance : BlendableTrackInstance
	{
		// Token: 0x06000580 RID: 1408 RVA: 0x0001C284 File Offset: 0x0001A484
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._target != null && this._target.camera != null)
			{
				float floatValue = from.FloatValue;
				float floatValue2 = to.FloatValue;
				float num = Mathf.Lerp(floatValue, floatValue2, blend);
				this._target.camera.orthographicSize = num;
			}
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001C2E0 File Offset: 0x0001A4E0
		public override void SaveState()
		{
			if (this._target != null && this._target.camera != null)
			{
				this._state = this._target.camera.orthographicSize;
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0001C32C File Offset: 0x0001A52C
		public override void RestoreState()
		{
			if (this._target != null)
			{
				this._target.camera.orthographicSize = this._state;
			}
		}

		// Token: 0x04000346 RID: 838
		private float _state;
	}
}
