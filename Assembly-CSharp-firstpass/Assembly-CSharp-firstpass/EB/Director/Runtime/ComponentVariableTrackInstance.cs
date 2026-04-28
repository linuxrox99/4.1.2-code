using System;
using System.Reflection;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000B5 RID: 181
	public class ComponentVariableTrackInstance : ComponentTrackInstance
	{
		// Token: 0x06000595 RID: 1429 RVA: 0x0001C980 File Offset: 0x0001AB80
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			Utils.ApplyVariable(this._type, this._field, this._component, blend, from, to);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0001C99C File Offset: 0x0001AB9C
		public override void SaveState()
		{
			base.SaveState();
			if (this._component != null)
			{
				this._field = this._component.GetType().GetField(this._track.target);
				this._type = Utils.GetVariableType(this._field);
			}
		}

		// Token: 0x04000350 RID: 848
		private FieldInfo _field;

		// Token: 0x04000351 RID: 849
		private VariableType _type;
	}
}
