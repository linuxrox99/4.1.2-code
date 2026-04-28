using System;
using EB;
using UnityEngine;

// Token: 0x0200022B RID: 555
[ExecuteInEditMode]
public class ShaderGlobals : MonoBehaviour
{
	// Token: 0x06000E3F RID: 3647 RVA: 0x0005477C File Offset: 0x0005297C
	private void UpdateCameras()
	{
		if (!this.DCCamera)
		{
			GameObject gameObject = GameObject.Find("DC");
			if (gameObject && gameObject.camera != null)
			{
				this.DCCamera = gameObject.camera;
			}
		}
		if (!this.PlayerCarScreenShotCamHeist)
		{
			GameObject gameObject2 = GameObject.Find("PlayerCarScreenShotCamHeist");
			if (gameObject2 && gameObject2.camera != null)
			{
				this.PlayerCarScreenShotCamHeist = gameObject2.camera;
			}
		}
		if (!this.PlayerCarScreenShotCamHeistShare)
		{
			GameObject gameObject3 = GameObject.Find("PlayerCarScreenShotCamHeistShare");
			if (gameObject3 && gameObject3.camera != null)
			{
				this.PlayerCarScreenShotCamHeistShare = gameObject3.camera;
			}
		}
		if (!this.PlayerCarScreenShotCamShare)
		{
			GameObject gameObject4 = GameObject.Find("PlayerCarScreenShotCamShare");
			if (gameObject4 && gameObject4.camera != null)
			{
				this.PlayerCarScreenShotCamShare = gameObject4.camera;
			}
		}
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x00054898 File Offset: 0x00052A98
	private void UpdateSkybox(Camera cam)
	{
		if (cam == null)
		{
			return;
		}
		Skybox component = cam.GetComponent<Skybox>();
		if (component == null)
		{
			return;
		}
		if (this.cameraClearFlags == CameraClearFlags.Skybox && this.skybox != null)
		{
			component.material = this.skybox;
		}
		else
		{
			component.material = null;
		}
	}

	// Token: 0x06000E41 RID: 3649 RVA: 0x000548FC File Offset: 0x00052AFC
	private void UpdateSkyboxes()
	{
		this.UpdateSkybox(this.DCCamera);
		this.UpdateSkybox(this.PlayerCarScreenShotCamHeist);
		this.UpdateSkybox(this.PlayerCarScreenShotCamHeistShare);
		this.UpdateSkybox(this.PlayerCarScreenShotCamShare);
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x0005493C File Offset: 0x00052B3C
	public void Apply()
	{
		Shader.SetGlobalColor("_FogColor", this.FogColor);
		Vector4 vector;
		vector.x = this.FogDistStart;
		vector.y = 1f / (this.FogDistEnd - this.FogDistStart);
		vector.z = this.FogHeightEnd;
		vector.w = 1f / (this.FogHeightEnd - this.FogHeightStart);
		Shader.SetGlobalVector("_FogParams", vector);
		Shader.SetGlobalColor("_PropAmbient", this.PropAmbient);
		Shader.SetGlobalColor("_PropColor", this.PropColor);
		this.PropLightPosition.Normalize();
		Shader.SetGlobalVector("_PropLightPosition", this.PropLightPosition);
		Vector4 vector2 = new Vector4(this.PlanarReflectionRoughnessX, this.PlanarReflectionRoughnessY, this.PlanarReflectionOffsetX, this.PlanarReflectionOffset);
		Shader.SetGlobalFloat("_PlanarReflectionRamp", this.PlanarReflectionRamp);
		Shader.SetGlobalVector("_PlanarReflectionRoughnessOffset", vector2);
		Shader.SetGlobalColor("_PlanarReflectionColor", this.PlanarReflectionColorRGBPuddleA);
		PlanarReflectionManager.Instance.SetBackgroundColor(this.PlanarReflectionCameraClearColor);
		if (SnowManager.Instance.IsSnowing())
		{
			Shader.SetGlobalVector("_SnowLightmapBoost", this.SnowLightmapBoost);
			Shader.SetGlobalFloat("_SnowAccumlationCar", this.SnowAccumulationCar);
			Shader.SetGlobalFloat("_SnowAccumlationWorld", this.SnowAccumulationWorld);
		}
		this.UpdateCameras();
		if (this.DCCamera != null)
		{
			this.DCCamera.clearFlags = this.cameraClearFlags;
			this.DCCamera.backgroundColor = this.cameraClearColor;
		}
		this.UpdateSkyboxes();
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x00054AD0 File Offset: 0x00052CD0
	public void DidLoad()
	{
		if (this.cameraClearFlags == CameraClearFlags.Skybox && this.skyboxMaterialName != string.Empty)
		{
			this.skybox = Assets.Load<Material>("Bundles/environments/Skyboxes/" + this.skyboxMaterialName);
		}
		else
		{
			this.skybox = null;
		}
	}

	// Token: 0x06000E44 RID: 3652 RVA: 0x00054B28 File Offset: 0x00052D28
	public void WillUnload()
	{
		if (this.skybox != null)
		{
			Assets.Unload(this.skybox);
			this.skybox = null;
			this.UpdateSkyboxes();
		}
	}

	// Token: 0x04000D73 RID: 3443
	public Color FogColor = new Color(0.3f, 0.3f, 0.3f, 0f);

	// Token: 0x04000D74 RID: 3444
	public float FogDistStart = 5f;

	// Token: 0x04000D75 RID: 3445
	public float FogDistEnd = 50f;

	// Token: 0x04000D76 RID: 3446
	public float FogHeightStart = -1f;

	// Token: 0x04000D77 RID: 3447
	public float FogHeightEnd = 20f;

	// Token: 0x04000D78 RID: 3448
	public Color PropAmbient = new Color(0f, 0f, 0f, 1f);

	// Token: 0x04000D79 RID: 3449
	public Color PropColor = new Color(0.3f, 0.3f, 0.3f, 0f);

	// Token: 0x04000D7A RID: 3450
	public Vector3 PropLightPosition = new Vector3(1f, 1f, 1f);

	// Token: 0x04000D7B RID: 3451
	public Color PlanarReflectionCameraClearColor = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04000D7C RID: 3452
	public float PlanarReflectionRamp = 3f;

	// Token: 0x04000D7D RID: 3453
	public Color PlanarReflectionColorRGBPuddleA = new Color(0f, 0f, 0f, 0f);

	// Token: 0x04000D7E RID: 3454
	public float PlanarReflectionRoughnessX;

	// Token: 0x04000D7F RID: 3455
	public float PlanarReflectionRoughnessY = 0.2f;

	// Token: 0x04000D80 RID: 3456
	public float PlanarReflectionOffsetX;

	// Token: 0x04000D81 RID: 3457
	public float PlanarReflectionOffset = -0.1f;

	// Token: 0x04000D82 RID: 3458
	public Color SnowLightmapBoost = new Color(0.35f, 0.35f, 0.35f, 1f);

	// Token: 0x04000D83 RID: 3459
	public float SnowAccumulationWorld = 0.8f;

	// Token: 0x04000D84 RID: 3460
	public float SnowAccumulationCar = 0.8f;

	// Token: 0x04000D85 RID: 3461
	public CameraClearFlags cameraClearFlags = CameraClearFlags.Skybox;

	// Token: 0x04000D86 RID: 3462
	public Color cameraClearColor = Color.black;

	// Token: 0x04000D87 RID: 3463
	public string skyboxMaterialName = string.Empty;

	// Token: 0x04000D88 RID: 3464
	private Material skybox;

	// Token: 0x04000D89 RID: 3465
	private Camera DCCamera;

	// Token: 0x04000D8A RID: 3466
	private Camera PlayerCarScreenShotCamHeist;

	// Token: 0x04000D8B RID: 3467
	private Camera PlayerCarScreenShotCamHeistShare;

	// Token: 0x04000D8C RID: 3468
	private Camera PlayerCarScreenShotCamShare;
}
