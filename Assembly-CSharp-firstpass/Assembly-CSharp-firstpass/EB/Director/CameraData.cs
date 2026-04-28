using System;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020000A4 RID: 164
	public struct CameraData
	{
		// Token: 0x06000553 RID: 1363 RVA: 0x0001ADD4 File Offset: 0x00018FD4
		public CameraData(Camera cam)
		{
			this.position = cam.transform.position;
			this.rotation = cam.transform.rotation;
			this.orthographic = cam.orthographic;
			this.orthographicSize = cam.orthographicSize;
			if (cam.orthographic)
			{
				this.projection = cam.projectionMatrix;
			}
			else
			{
				this.projection = Matrix4x4.Perspective(cam.fieldOfView, cam.aspect, cam.nearClipPlane, cam.farClipPlane);
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0001AE5C File Offset: 0x0001905C
		public static Matrix4x4 Lerp(Matrix4x4 a, Matrix4x4 b, float t)
		{
			Matrix4x4 matrix4x = default(Matrix4x4);
			matrix4x.SetRow(0, Vector4.Lerp(a.GetRow(0), b.GetRow(0), t));
			matrix4x.SetRow(1, Vector4.Lerp(a.GetRow(1), b.GetRow(1), t));
			matrix4x.SetRow(2, Vector4.Lerp(a.GetRow(2), b.GetRow(2), t));
			matrix4x.SetRow(3, Vector4.Lerp(a.GetRow(3), b.GetRow(3), t));
			return matrix4x;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0001AEEC File Offset: 0x000190EC
		public static CameraData Lerp(CameraData from, CameraData to, float t)
		{
			CameraData cameraData;
			cameraData.projection = CameraData.Lerp(from.projection, to.projection, t);
			cameraData.position = Vector3.Lerp(from.position, to.position, t);
			cameraData.rotation = Quaternion.Lerp(from.rotation, to.rotation, t);
			cameraData.orthographic = to.orthographic;
			cameraData.orthographicSize = Mathf.Lerp(from.orthographicSize, to.orthographicSize, t);
			return cameraData;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001AF74 File Offset: 0x00019174
		public void Apply(Camera camera)
		{
			camera.orthographic = this.orthographic;
			camera.orthographicSize = this.orthographicSize;
			camera.projectionMatrix = this.projection;
			camera.transform.position = this.position;
			camera.transform.rotation = this.rotation;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001AFC8 File Offset: 0x000191C8
		public static implicit operator CameraData(Camera cam)
		{
			CameraData cameraData = new CameraData(cam);
			return cameraData;
		}

		// Token: 0x0400031A RID: 794
		public Matrix4x4 projection;

		// Token: 0x0400031B RID: 795
		public Vector3 position;

		// Token: 0x0400031C RID: 796
		public Quaternion rotation;

		// Token: 0x0400031D RID: 797
		public bool orthographic;

		// Token: 0x0400031E RID: 798
		public float orthographicSize;
	}
}
