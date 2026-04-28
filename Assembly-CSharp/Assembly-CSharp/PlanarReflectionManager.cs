using System;
using UnityEngine;

// Token: 0x02000221 RID: 545
public class PlanarReflectionManager : MonoBehaviour
{
	// Token: 0x06000E1C RID: 3612 RVA: 0x000532DC File Offset: 0x000514DC
	public PlanarReflectionManager()
	{
		float[] array = new float[5];
		array[0] = 0.07f;
		this.m_ReflectionPlaneHeight = array;
		this.m_ReflectionWidth = new int[] { 1024, 512 };
		this.m_ReflectionHeight = new int[] { 512, 256 };
		this.mBlurWidth = new int[] { 512, 256 };
		this.mBlurHeight = new int[] { 256, 128 };
		this.mBlurWidth2 = new int[] { 256, 256 };
		this.mBlurHeight2 = new int[] { 128, 128 };
		this.mBlurWidth3 = new int[] { 256, 256 };
		this.mBlurHeight3 = new int[] { 128, 128 };
		base..ctor();
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x06000E1D RID: 3613 RVA: 0x00053410 File Offset: 0x00051610
	public static PlanarReflectionManager Instance
	{
		get
		{
			if (PlanarReflectionManager._this == null)
			{
				GameObject gameObject = new GameObject("PlanarReflectionManager");
				PlanarReflectionManager._this = gameObject.AddComponent<PlanarReflectionManager>();
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return PlanarReflectionManager._this;
		}
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x00053450 File Offset: 0x00051650
	public void Init(PlanarReflectionManager.REFLECTION_QUALITY quality)
	{
		if (this.m_inited)
		{
			return;
		}
		this.m_ReplacementShader = Shader.Find("EBG/Effects/EBG_ReflectionReplacement");
		this.m_renderTexture = new RenderTexture(this.m_ReflectionWidth[(int)quality], this.m_ReflectionHeight[(int)quality], 24);
		this.m_renderTexture.isPowerOfTwo = true;
		this.m_renderTexture.hideFlags = HideFlags.DontSave;
		this.m_renderTexture.name = "PlanarReflectionTexture";
		this.m_renderTexture.Create();
		GameObject gameObject = new GameObject("Mirror Refl Camera", new Type[]
		{
			typeof(Camera),
			typeof(Skybox)
		});
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		this.m_ReflectionCamera = gameObject.camera;
		this.m_ReflectionCamera.enabled = false;
		this.m_ReflectionCamera.transform.position = Vector3.zero;
		this.m_ReflectionCamera.transform.rotation = Quaternion.identity;
		this.m_ReflectionCamera.targetTexture = this.m_renderTexture;
		this.m_ReflectionCamera.backgroundColor = Color.black;
		this.m_ReflectionCamera.clearFlags = CameraClearFlags.Color;
		this.m_blurTexture1 = new RenderTexture(this.mBlurWidth[(int)quality], this.mBlurHeight[(int)quality], 0);
		this.m_BlurTexture2 = new RenderTexture(this.mBlurWidth2[(int)quality], this.mBlurHeight2[(int)quality], 0);
		this.m_BlurTexture3 = new RenderTexture(this.mBlurWidth3[(int)quality], this.mBlurHeight3[(int)quality], 0);
		global::UnityEngine.Object.DontDestroyOnLoad(this.m_blurTexture1);
		global::UnityEngine.Object.DontDestroyOnLoad(this.m_BlurTexture2);
		global::UnityEngine.Object.DontDestroyOnLoad(this.m_BlurTexture3);
		this.m_blurTexture1.Create();
		this.m_BlurTexture2.Create();
		this.m_BlurTexture3.Create();
		this.m_powerBlitShader = Shader.Find("EBG/Effects/PowerBlit");
		this.m_vBlurShader = Shader.Find("EBG/Effects/VBlur");
		this.m_powerBlitMaterial = new Material(this.m_powerBlitShader);
		this.m_vBlurMaterial = new Material(this.m_vBlurShader);
		this.m_powerBlitMaterial.hideFlags = HideFlags.NotEditable;
		this.m_vBlurMaterial.hideFlags = HideFlags.NotEditable;
		this.m_inited = true;
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x0005366C File Offset: 0x0005186C
	public void Render(RenderQualitySettings.EBG_ENV environment)
	{
		if (this.m_paused || this.m_layerMask == 0)
		{
			return;
		}
		int pixelLightCount = QualitySettings.pixelLightCount;
		QualitySettings.pixelLightCount = 0;
		Camera camera = null;
		if (environment == RenderQualitySettings.EBG_ENV.GARAGE)
		{
			camera = Camera.mainCamera;
		}
		else
		{
			GameObject gameObject = GameObject.Find("DC");
			if (gameObject != null)
			{
				camera = gameObject.camera;
			}
		}
		if (!camera)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		zero.y = this.m_ReflectionPlaneHeight[(int)environment];
		Vector3 up = Vector3.up;
		this.UpdateCameraModes(camera, this.m_ReflectionCamera);
		float num = -Vector3.Dot(up, zero) - this.m_ClipPlaneOffset;
		Vector4 vector = new Vector4(up.x, up.y, up.z, num);
		Matrix4x4 matrix4x = PlanarReflectionManager.CalculateReflectionMatrix(vector);
		Vector3 position = camera.transform.position;
		Vector3 vector2 = matrix4x.MultiplyPoint(position);
		this.m_ReflectionCamera.worldToCameraMatrix = camera.worldToCameraMatrix * matrix4x;
		Vector4 vector3 = this.CameraSpacePlane(this.m_ReflectionCamera, zero, up, 1f);
		Matrix4x4 projectionMatrix = camera.projectionMatrix;
		PlanarReflectionManager.CalculateObliqueMatrix(ref projectionMatrix, vector3);
		this.m_ReflectionCamera.projectionMatrix = projectionMatrix;
		this.m_ReflectionCamera.farClipPlane = this.m_ReflectionCamera.farClipPlane;
		GL.SetRevertBackfacing(true);
		this.m_ReflectionCamera.transform.position = vector2;
		Vector3 eulerAngles = camera.transform.eulerAngles;
		this.m_ReflectionCamera.transform.eulerAngles = new Vector3(0f, eulerAngles.y, eulerAngles.z);
		this.m_ReflectionCamera.cullingMask = this.m_layerMask.value;
		if (!this.UseReplacementShaders)
		{
			this.m_ReflectionCamera.Render();
		}
		else
		{
			this.m_ReflectionCamera.RenderWithShader(this.m_ReplacementShader, "RenderType");
		}
		this.m_ReflectionCamera.transform.position = position;
		GL.SetRevertBackfacing(false);
		QualitySettings.pixelLightCount = pixelLightCount;
		this.m_BlurTexture3.DiscardContents();
		Graphics.Blit(this.m_renderTexture, this.m_blurTexture1);
		this.m_renderTexture.DiscardContents();
		Graphics.Blit(this.m_blurTexture1, this.m_BlurTexture2, this.m_powerBlitMaterial, 0);
		this.m_blurTexture1.DiscardContents();
		Graphics.Blit(this.m_BlurTexture2, this.m_BlurTexture3, this.m_vBlurMaterial, 0);
		this.m_BlurTexture2.DiscardContents();
		Shader.SetGlobalTexture(this.m_textureName, this.m_BlurTexture3);
	}

	// Token: 0x06000E20 RID: 3616 RVA: 0x000538EC File Offset: 0x00051AEC
	public void Pause()
	{
		this.m_paused = true;
	}

	// Token: 0x06000E21 RID: 3617 RVA: 0x000538F8 File Offset: 0x00051AF8
	public void Resume()
	{
		this.m_paused = false;
	}

	// Token: 0x06000E22 RID: 3618 RVA: 0x00053904 File Offset: 0x00051B04
	public void SetBackgroundColor(Color color)
	{
		this.m_backgroundColor = color;
	}

	// Token: 0x06000E23 RID: 3619 RVA: 0x00053910 File Offset: 0x00051B10
	public void SetLayerMask(LayerMask mask)
	{
		this.m_layerMask = mask;
	}

	// Token: 0x06000E24 RID: 3620 RVA: 0x0005391C File Offset: 0x00051B1C
	private void UpdateCameraModes(Camera src, Camera dest)
	{
		if (dest == null)
		{
			return;
		}
		dest.clearFlags = src.clearFlags;
		dest.backgroundColor = this.m_backgroundColor;
		dest.farClipPlane = src.farClipPlane;
		dest.nearClipPlane = src.nearClipPlane;
		dest.orthographic = src.orthographic;
		dest.fieldOfView = src.fieldOfView;
		dest.aspect = src.aspect;
		dest.orthographicSize = src.orthographicSize;
	}

	// Token: 0x06000E25 RID: 3621 RVA: 0x00053998 File Offset: 0x00051B98
	private static float sgn(float a)
	{
		if (a > 0f)
		{
			return 1f;
		}
		if (a < 0f)
		{
			return -1f;
		}
		return 0f;
	}

	// Token: 0x06000E26 RID: 3622 RVA: 0x000539C4 File Offset: 0x00051BC4
	private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
	{
		Vector3 vector = pos + normal * this.m_ClipPlaneOffset;
		Matrix4x4 worldToCameraMatrix = cam.worldToCameraMatrix;
		Vector3 vector2 = worldToCameraMatrix.MultiplyPoint(vector);
		Vector3 vector3 = worldToCameraMatrix.MultiplyVector(normal).normalized * sideSign;
		return new Vector4(vector3.x, vector3.y, vector3.z, -Vector3.Dot(vector2, vector3));
	}

	// Token: 0x06000E27 RID: 3623 RVA: 0x00053A30 File Offset: 0x00051C30
	private static void CalculateObliqueMatrix(ref Matrix4x4 projection, Vector4 clipPlane)
	{
		Vector4 vector = projection.inverse * new Vector4(PlanarReflectionManager.sgn(clipPlane.x), PlanarReflectionManager.sgn(clipPlane.y), 1f, 1f);
		Vector4 vector2 = clipPlane * (2f / Vector4.Dot(clipPlane, vector));
		projection[2] = vector2.x - projection[3];
		projection[6] = vector2.y - projection[7];
		projection[10] = vector2.z - projection[11];
		projection[14] = vector2.w - projection[15];
	}

	// Token: 0x06000E28 RID: 3624 RVA: 0x00053AE0 File Offset: 0x00051CE0
	private static Matrix4x4 CalculateReflectionMatrix(Vector4 plane)
	{
		Matrix4x4 matrix4x;
		matrix4x.m00 = 1f - 2f * plane[0] * plane[0];
		matrix4x.m01 = -2f * plane[0] * plane[1];
		matrix4x.m02 = -2f * plane[0] * plane[2];
		matrix4x.m03 = -2f * plane[3] * plane[0];
		matrix4x.m10 = -2f * plane[1] * plane[0];
		matrix4x.m11 = 1f - 2f * plane[1] * plane[1];
		matrix4x.m12 = -2f * plane[1] * plane[2];
		matrix4x.m13 = -2f * plane[3] * plane[1];
		matrix4x.m20 = -2f * plane[2] * plane[0];
		matrix4x.m21 = -2f * plane[2] * plane[1];
		matrix4x.m22 = 1f - 2f * plane[2] * plane[2];
		matrix4x.m23 = -2f * plane[3] * plane[2];
		matrix4x.m30 = 0f;
		matrix4x.m31 = 0f;
		matrix4x.m32 = 0f;
		matrix4x.m33 = 1f;
		return matrix4x;
	}

	// Token: 0x04000CE8 RID: 3304
	public LayerMask m_layerMask = -1;

	// Token: 0x04000CE9 RID: 3305
	private Color m_backgroundColor = Color.black;

	// Token: 0x04000CEA RID: 3306
	private string m_textureName = "_PlanarReflectionTex";

	// Token: 0x04000CEB RID: 3307
	private float m_ClipPlaneOffset = 0.07f;

	// Token: 0x04000CEC RID: 3308
	private float[] m_ReflectionPlaneHeight;

	// Token: 0x04000CED RID: 3309
	public Camera m_ReflectionCamera;

	// Token: 0x04000CEE RID: 3310
	private Shader m_ReplacementShader;

	// Token: 0x04000CEF RID: 3311
	private int[] m_ReflectionWidth;

	// Token: 0x04000CF0 RID: 3312
	private int[] m_ReflectionHeight;

	// Token: 0x04000CF1 RID: 3313
	private RenderTexture m_renderTexture;

	// Token: 0x04000CF2 RID: 3314
	private int[] mBlurWidth;

	// Token: 0x04000CF3 RID: 3315
	private int[] mBlurHeight;

	// Token: 0x04000CF4 RID: 3316
	private int[] mBlurWidth2;

	// Token: 0x04000CF5 RID: 3317
	private int[] mBlurHeight2;

	// Token: 0x04000CF6 RID: 3318
	private int[] mBlurWidth3;

	// Token: 0x04000CF7 RID: 3319
	private int[] mBlurHeight3;

	// Token: 0x04000CF8 RID: 3320
	private RenderTexture m_blurTexture1;

	// Token: 0x04000CF9 RID: 3321
	private RenderTexture m_BlurTexture2;

	// Token: 0x04000CFA RID: 3322
	private RenderTexture m_BlurTexture3;

	// Token: 0x04000CFB RID: 3323
	private Shader m_powerBlitShader;

	// Token: 0x04000CFC RID: 3324
	private Shader m_vBlurShader;

	// Token: 0x04000CFD RID: 3325
	private Material m_powerBlitMaterial;

	// Token: 0x04000CFE RID: 3326
	private Material m_vBlurMaterial;

	// Token: 0x04000CFF RID: 3327
	private bool m_paused;

	// Token: 0x04000D00 RID: 3328
	private bool m_inited;

	// Token: 0x04000D01 RID: 3329
	public bool UseReplacementShaders;

	// Token: 0x04000D02 RID: 3330
	private static PlanarReflectionManager _this;

	// Token: 0x02000222 RID: 546
	public enum REFLECTION_QUALITY
	{
		// Token: 0x04000D04 RID: 3332
		HIGH,
		// Token: 0x04000D05 RID: 3333
		LOW
	}
}
