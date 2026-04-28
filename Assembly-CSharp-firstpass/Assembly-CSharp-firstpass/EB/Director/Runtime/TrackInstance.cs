using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000A8 RID: 168
	public abstract class TrackInstance
	{
		// Token: 0x06000561 RID: 1377
		public abstract void Update(float frameTime);

		// Token: 0x06000562 RID: 1378 RVA: 0x0001B27C File Offset: 0x0001947C
		public virtual void SaveState()
		{
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001B280 File Offset: 0x00019480
		public virtual void RestoreState()
		{
		}

		// Token: 0x04000332 RID: 818
		public Track _track;

		// Token: 0x04000333 RID: 819
		public Group _group;

		// Token: 0x04000334 RID: 820
		public Component _parent;

		// Token: 0x04000335 RID: 821
		public GameObject _target;
	}
}
