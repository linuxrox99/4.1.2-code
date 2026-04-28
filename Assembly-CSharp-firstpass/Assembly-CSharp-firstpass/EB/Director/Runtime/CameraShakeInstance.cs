using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000AB RID: 171
	public class CameraShakeInstance : BlendableTrackInstance
	{
		// Token: 0x0600056F RID: 1391 RVA: 0x0001B830 File Offset: 0x00019A30
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._target != null)
			{
				QuatPos quatPosValue = from.QuatPosValue;
				QuatPos quatPosValue2 = to.QuatPosValue;
				QuatPos quatPos = QuatPos.Lerp(quatPosValue, quatPosValue2, blend);
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001B868 File Offset: 0x00019A68
		public override void SaveState()
		{
			if (this._target != null)
			{
				this._state = QuatPos.FromTransform(this._target.transform, this._track.space);
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001B8A8 File Offset: 0x00019AA8
		public override void RestoreState()
		{
			if (this._target != null)
			{
				this._state.Apply(this._target.transform, this._track.space);
			}
		}

		// Token: 0x04000339 RID: 825
		private QuatPos _state;
	}
}
