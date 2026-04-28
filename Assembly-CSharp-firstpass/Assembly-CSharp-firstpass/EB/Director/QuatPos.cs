using System;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020000A3 RID: 163
	public struct QuatPos
	{
		// Token: 0x0600054D RID: 1357 RVA: 0x0001ACA4 File Offset: 0x00018EA4
		public static QuatPos FromTransformGlobal(Transform t)
		{
			QuatPos quatPos;
			quatPos.quat = t.rotation;
			quatPos.pos = t.position;
			return quatPos;
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001ACCC File Offset: 0x00018ECC
		public static QuatPos FromTransformLocal(Transform t)
		{
			QuatPos quatPos;
			quatPos.quat = t.localRotation;
			quatPos.pos = t.localPosition;
			return quatPos;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0001ACF4 File Offset: 0x00018EF4
		public static QuatPos FromTransform(Transform t, SpaceType space)
		{
			if (space == SpaceType.Local)
			{
				return QuatPos.FromTransformLocal(t);
			}
			return QuatPos.FromTransformGlobal(t);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001AD0C File Offset: 0x00018F0C
		public void Apply(Transform t, SpaceType space)
		{
			if (space == SpaceType.Local)
			{
				t.localPosition = this.pos;
				t.localRotation = this.quat;
			}
			else if (space == SpaceType.World)
			{
				t.position = this.pos;
				t.rotation = this.quat;
			}
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0001AD5C File Offset: 0x00018F5C
		public static QuatPos Lerp(QuatPos from, QuatPos to, float t)
		{
			QuatPos quatPos;
			quatPos.quat = Quaternion.Lerp(from.quat, to.quat, t);
			quatPos.pos = Vector3.Lerp(from.pos, to.pos, t);
			return quatPos;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0001ADA0 File Offset: 0x00018FA0
		public override string ToString()
		{
			return "quat: " + this.quat.ToString() + " pos: " + this.pos.ToString();
		}

		// Token: 0x04000318 RID: 792
		public Quaternion quat;

		// Token: 0x04000319 RID: 793
		public Vector3 pos;
	}
}
