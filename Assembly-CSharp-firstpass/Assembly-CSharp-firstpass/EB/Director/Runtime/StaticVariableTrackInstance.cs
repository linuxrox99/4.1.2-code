using System;
using System.Reflection;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000B6 RID: 182
	public class StaticVariableTrackInstance : BlendableTrackInstance
	{
		// Token: 0x06000598 RID: 1432 RVA: 0x0001C9FC File Offset: 0x0001ABFC
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			Utils.ApplyVariable(this._type, this._field, null, blend, from, to);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001CA14 File Offset: 0x0001AC14
		public override void SaveState()
		{
			base.SaveState();
			Type type = Utils.GetType(this._group.targetName);
			if (type != null)
			{
				this._field = type.GetField(this._track.target);
				this._type = Utils.GetVariableType(this._field);
				if (this._field != null)
				{
					this._default = this._field.GetValue(null);
				}
			}
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001CA84 File Offset: 0x0001AC84
		public override void RestoreState()
		{
			if (this._default != null)
			{
				this._field.SetValue(null, this._default);
			}
			base.RestoreState();
		}

		// Token: 0x04000352 RID: 850
		private FieldInfo _field;

		// Token: 0x04000353 RID: 851
		private VariableType _type;

		// Token: 0x04000354 RID: 852
		private object _default;
	}
}
