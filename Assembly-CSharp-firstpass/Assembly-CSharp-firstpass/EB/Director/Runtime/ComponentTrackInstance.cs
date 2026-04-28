using System;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000B3 RID: 179
	public abstract class ComponentTrackInstance : BlendableTrackInstance
	{
		// Token: 0x06000590 RID: 1424 RVA: 0x0001C864 File Offset: 0x0001AA64
		public override void SaveState()
		{
			if (this._target != null)
			{
				string targetName = this._group.targetName;
				this._component = (Behaviour)this._target.GetComponent(targetName);
				if (this._component == null)
				{
					this._component = (Behaviour)this._target.AddComponent(targetName);
					this._component.enabled = false;
					this._added = true;
				}
			}
			else
			{
				Debug.LogError("Failed to get target for component enable", new object[0]);
			}
			base.SaveState();
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0001C8FC File Offset: 0x0001AAFC
		public override void RestoreState()
		{
			base.RestoreState();
			if (this._component != null && this._added)
			{
				global::UnityEngine.Object.Destroy(this._component);
			}
		}

		// Token: 0x0400034E RID: 846
		protected Behaviour _component;

		// Token: 0x0400034F RID: 847
		private bool _added;
	}
}
