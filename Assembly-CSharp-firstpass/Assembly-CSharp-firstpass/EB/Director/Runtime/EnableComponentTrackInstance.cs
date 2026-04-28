using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000B4 RID: 180
	public class EnableComponentTrackInstance : ComponentTrackInstance
	{
		// Token: 0x06000593 RID: 1427 RVA: 0x0001C934 File Offset: 0x0001AB34
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._component != null)
			{
				bool boolValue = from.BoolValue;
				if (this._component.enabled != boolValue)
				{
					this._component.enabled = boolValue;
				}
			}
		}
	}
}
