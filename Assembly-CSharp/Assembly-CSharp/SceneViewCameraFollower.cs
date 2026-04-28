using System;
using UnityEngine;

// Token: 0x020000A2 RID: 162
[ExecuteInEditMode]
public class SceneViewCameraFollower : MonoBehaviour
{
	// Token: 0x020000A3 RID: 163
	[Serializable]
	public class SceneViewFollower
	{
		// Token: 0x06000528 RID: 1320 RVA: 0x00020AA8 File Offset: 0x0001ECA8
		private SceneViewFollower()
		{
			this.enable = false;
			this.positionOffset = Vector3.zero;
			this.enableFixedRotation = false;
			this.fixedRotation = Vector3.zero;
			this.size = 5f;
			this.orthographic = true;
			this.sceneViewIndex = 0;
		}

		// Token: 0x040004AE RID: 1198
		public bool enable;

		// Token: 0x040004AF RID: 1199
		public Vector3 positionOffset;

		// Token: 0x040004B0 RID: 1200
		public bool enableFixedRotation;

		// Token: 0x040004B1 RID: 1201
		public Vector3 fixedRotation;

		// Token: 0x040004B2 RID: 1202
		public Transform targetTransform;

		// Token: 0x040004B3 RID: 1203
		public float size;

		// Token: 0x040004B4 RID: 1204
		public bool orthographic;

		// Token: 0x040004B5 RID: 1205
		public int sceneViewIndex;
	}
}
