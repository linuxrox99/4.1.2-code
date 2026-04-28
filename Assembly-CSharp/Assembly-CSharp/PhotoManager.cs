using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001E5 RID: 485
public class PhotoManager : MonoBehaviour
{
	// Token: 0x170001F0 RID: 496
	// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x00048020 File Offset: 0x00046220
	// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x00048028 File Offset: 0x00046228
	public static PhotoManager Instance { get; private set; }

	// Token: 0x06000BF6 RID: 3062 RVA: 0x00048030 File Offset: 0x00046230
	private void Awake()
	{
		PhotoManager.Instance = this;
		this._photos = new Dictionary<string, Texture2D>();
	}

	// Token: 0x06000BF7 RID: 3063 RVA: 0x00048044 File Offset: 0x00046244
	private void Start()
	{
		string text = "watermark/fb_watermark_logo_" + Misc.GetLocaleSuffix();
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x06000BF8 RID: 3064 RVA: 0x0004807C File Offset: 0x0004627C
	private void OnTextureLoaded(Texture2D texture)
	{
		this._watermark = texture;
	}

	// Token: 0x06000BF9 RID: 3065 RVA: 0x00048088 File Offset: 0x00046288
	public void StorePhoto(string key, Texture2D val)
	{
		this._photos[key] = val;
	}

	// Token: 0x06000BFA RID: 3066 RVA: 0x00048098 File Offset: 0x00046298
	public Texture2D GetPhoto(string key)
	{
		Texture2D texture2D = null;
		this._photos.TryGetValue(key, out texture2D);
		return texture2D;
	}

	// Token: 0x06000BFB RID: 3067 RVA: 0x000480B8 File Offset: 0x000462B8
	public bool RemovePhoto(string key)
	{
		return this._photos.Remove(key);
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x000480C8 File Offset: 0x000462C8
	public void ClearPhotos()
	{
		this._photos.Clear();
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x000480D8 File Offset: 0x000462D8
	private void SetFlagGirlVisibility(bool show)
	{
		if (this._flaggirl == null)
		{
			this._flaggirl = GameObject.Find("flaggirl");
		}
		if (this._flaggirl != null)
		{
			this._flaggirl.SetActive(show);
		}
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x00048124 File Offset: 0x00046324
	public void TakePlayerRaceStartPhoto()
	{
		this.SetFlagGirlVisibility(false);
		GameObject aiCarGameObject = RaceManager.Instance.AiCarGameObject;
		if (aiCarGameObject != null)
		{
			aiCarGameObject.SetActive(false);
		}
		RaceDB.RACE_TYPE raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		Camera camera = null;
		if (raceType == RaceDB.RACE_TYPE.DRAG || raceType == RaceDB.RACE_TYPE.DRIFT || raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCam").camera;
		}
		else if (raceType == RaceDB.RACE_TYPE.HEIST || raceType == RaceDB.RACE_TYPE.WAREHOUSE || raceType == RaceDB.RACE_TYPE.LAP || raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCamHeist").camera;
		}
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject && gameObject.camera)
		{
			gameObject.camera.GetComponent<PartitionCull>().EnableAllForAFrame();
			gameObject.camera.GetComponent<BlockCull>().EnableAllForAFrame();
		}
		if (camera != null)
		{
			Texture2D texture2D = global::TextureUtils.TakeScreenshot(camera, Tuning.Instance.ResultsWidth, Tuning.Instance.ResultsHeight, 2, 2);
			this.StorePhoto("player", texture2D);
		}
		this.SetFlagGirlVisibility(true);
		if (aiCarGameObject != null)
		{
			aiCarGameObject.SetActive(true);
		}
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x0004825C File Offset: 0x0004645C
	public void TakeAiRaceStartPhoto()
	{
		this.SetFlagGirlVisibility(false);
		RaceManager.Instance.PlayerCarGameObject.SetActive(false);
		Camera camera = GameObject.Find("AICarScreenShotCam").camera;
		if (camera != null)
		{
			Texture2D texture2D = global::TextureUtils.TakeScreenshot(camera, Tuning.Instance.ResultsWidth, Tuning.Instance.ResultsHeight, 2, 2);
			this.StorePhoto("ai", texture2D);
		}
		this.SetFlagGirlVisibility(true);
		RaceManager.Instance.PlayerCarGameObject.SetActive(true);
	}

	// Token: 0x06000C00 RID: 3072 RVA: 0x000482DC File Offset: 0x000464DC
	public void TakeSharingPhoto()
	{
		RaceDB.RACE_TYPE raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		Camera camera = null;
		if (raceType == RaceDB.RACE_TYPE.DRAG || raceType == RaceDB.RACE_TYPE.DRIFT || raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCamShare").camera;
		}
		else if (raceType == RaceDB.RACE_TYPE.HEIST || raceType == RaceDB.RACE_TYPE.WAREHOUSE || raceType == RaceDB.RACE_TYPE.LAP || raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			camera = GameObject.Find("PlayerCarScreenShotCamHeist").camera;
		}
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject && gameObject.camera)
		{
			gameObject.camera.GetComponent<PartitionCull>().EnableAllForAFrame();
			gameObject.camera.GetComponent<BlockCull>().EnableAllForAFrame();
		}
		if (camera != null)
		{
			Texture2D texture2D = global::TextureUtils.TakeScreenshot(camera, 512, 384, 2, 2);
			base.StartCoroutine(this.GenerateCompositeImage(texture2D, delegate(Texture2D compositeTex)
			{
				this.StorePhoto("sharing", compositeTex);
			}));
		}
	}

	// Token: 0x06000C01 RID: 3073 RVA: 0x000483D4 File Offset: 0x000465D4
	public IEnumerator GenerateCompositeImage(Texture2D sourceImage, global::EB.Action<Texture2D> callback)
	{
		yield return Assets.UnloadUnusedAssets();
		Texture2D outTex = sourceImage;
		global::UnityEngine.Object prefab = Assets.Load("Bundles/global/Branding/ScreenShotContainer");
		if (prefab != null)
		{
			GameObject container = global::UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity) as GameObject;
			Camera cam = container.GetComponentInChildren<Camera>();
			if (cam != null)
			{
				string overlayName = "WatermarkOverlay";
				global::UnityEngine.Object overlayPrefab = Assets.Load("Bundles/global/Branding/" + overlayName);
				if (overlayPrefab != null)
				{
					GameObject overlay = global::UnityEngine.Object.Instantiate(overlayPrefab, Vector3.zero, Quaternion.identity) as GameObject;
					GameObject panel = Util.GetObjectExactMatch(container, "Panel");
					overlay.transform.parent = panel.transform;
					overlay.transform.localPosition = Vector3.back * 5f;
					overlay.transform.localRotation = Quaternion.identity;
					overlay.transform.localScale = Vector3.one;
					UITexture overlayTex = Util.GetObjectExactMatch(overlay, "Texture").GetComponent<UITexture>();
					overlayTex.mainTexture = this._watermark;
					overlayTex.MakePixelPerfect();
					GameObject textureObj = Util.GetObjectExactMatch(container, "Texture");
					UITexture carTex = textureObj.GetComponent<UITexture>();
					if (carTex != null)
					{
						carTex.mainTexture = sourceImage;
						carTex.MakePixelPerfect();
					}
					yield return new WaitForEndOfFrame();
					RenderTexture rt = RenderTexture.GetTemporary(sourceImage.width, sourceImage.height, 32, RenderTextureFormat.ARGB32);
					cam.targetTexture = rt;
					cam.Render();
					cam.targetTexture = null;
					outTex = global::EB.TextureUtils.FromRenderTexture(rt, false, true);
					outTex.wrapMode = TextureWrapMode.Clamp;
					RenderTexture.ReleaseTemporary(rt);
					if (callback != null)
					{
						callback(outTex);
					}
				}
			}
			global::UnityEngine.Object.Destroy(container);
		}
		yield break;
	}

	// Token: 0x04000B64 RID: 2916
	public const string playerCar = "player";

	// Token: 0x04000B65 RID: 2917
	public const string aiCar = "ai";

	// Token: 0x04000B66 RID: 2918
	public const int MyCarsWidth = 300;

	// Token: 0x04000B67 RID: 2919
	public const int MyCarsHeight = 152;

	// Token: 0x04000B68 RID: 2920
	private Dictionary<string, Texture2D> _photos;

	// Token: 0x04000B69 RID: 2921
	private Texture2D _watermark;

	// Token: 0x04000B6A RID: 2922
	private GameObject _flaggirl;
}
