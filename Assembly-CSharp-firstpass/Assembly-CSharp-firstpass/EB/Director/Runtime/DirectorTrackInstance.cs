using System;
using System.Collections.Generic;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000B1 RID: 177
	public class DirectorTrackInstance : BlendableTrackInstance
	{
		// Token: 0x06000589 RID: 1417 RVA: 0x0001C410 File Offset: 0x0001A610
		private CameraData GetCamera(int id)
		{
			Camera camera;
			if (this._cameraMap.TryGetValue(id, out camera))
			{
				return new CameraData(camera);
			}
			return new CameraData(this._camera);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0001C444 File Offset: 0x0001A644
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			CameraData camera = this.GetCamera((int)from.ByteValue);
			CameraData camera2 = this.GetCamera((int)to.ByteValue);
			CameraData.Lerp(camera, camera2, blend).Apply(this._camera);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0001C484 File Offset: 0x0001A684
		public override void SaveState()
		{
			this._camera = new GameObject("director_camera for " + this._parent.name, new Type[] { typeof(Camera) }).GetComponent<Camera>();
			global::UnityEngine.Object.DontDestroyOnLoad(this._camera.gameObject);
			this._main = Camera.mainCamera;
			float num = (float)Screen.width / (float)Screen.height;
			if (!Application.isPlaying)
			{
				num = 1.33333337f;
			}
			if (this._main != null)
			{
				if (this._main.cullingMask != 0)
				{
					DirectorTrackInstance._mainCullingMask = this._main.cullingMask;
				}
				this._camera.cullingMask = DirectorTrackInstance._mainCullingMask;
				this._camera.depth = 0f;
				this._camera.clearFlags = this._main.clearFlags;
				this._camera.backgroundColor = this._main.backgroundColor;
				this._camera.layerCullDistances = this._main.layerCullDistances;
				this._camera.depthTextureMode = this._main.depthTextureMode;
				this._camera.renderingPath = this._main.renderingPath;
				this._main.enabled = false;
				this._main.tag = string.Empty;
				this._cameraMap[0] = this._main;
				Debug.Log("MainCamera:" + this._main.name, new object[0]);
			}
			else
			{
				Debug.LogWarning("NO MAIN CAMERA!", new object[0]);
			}
			this._camera.aspect = num;
			this._camera.tag = "MainCamera";
			foreach (GroupInstance groupInstance in this._parent.Instances)
			{
				if (groupInstance._group.type == GroupType.Camera)
				{
					GameObject target = groupInstance._target;
					if (target != null)
					{
						Camera camera = target.camera;
						if (camera != null)
						{
							this._cameraMap[groupInstance._group.id] = camera;
							camera.ResetProjectionMatrix();
							camera.ResetWorldToCameraMatrix();
							camera.ResetAspect();
							camera.aspect = num;
						}
					}
				}
			}
			this._parent.DirectorCamera = this._camera.gameObject;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0001C71C File Offset: 0x0001A91C
		public override void RestoreState()
		{
			if (this._camera != null)
			{
				global::UnityEngine.Object.DestroyImmediate(this._camera.gameObject);
			}
			if (this._main != null)
			{
				this._main.enabled = true;
				this._main.tag = "MainCamera";
				this._main.ResetAspect();
				this._main.ResetProjectionMatrix();
				this._main.ResetWorldToCameraMatrix();
			}
			this._parent.DirectorCamera = null;
		}

		// Token: 0x04000348 RID: 840
		private Camera _camera;

		// Token: 0x04000349 RID: 841
		private Camera _main;

		// Token: 0x0400034A RID: 842
		private Dictionary<int, Camera> _cameraMap = new Dictionary<int, Camera>();

		// Token: 0x0400034B RID: 843
		private static int _mainCullingMask;
	}
}
