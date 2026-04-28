using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200022B RID: 555
[RequireComponent(typeof(UITexture))]
public class DownloadTexture : MonoBehaviour
{
	// Token: 0x060010FD RID: 4349 RVA: 0x000473D0 File Offset: 0x000455D0
	private IEnumerator Start()
	{
		WWW www = new WWW(this.url);
		yield return www;
		this.mTex = www.texture;
		if (this.mTex != null)
		{
			UITexture ut = base.GetComponent<UITexture>();
			if (ut.material == null)
			{
				this.mMat = new Material(Shader.Find("Unlit/Transparent Colored"));
			}
			else
			{
				this.mMat = new Material(ut.material);
			}
			ut.material = this.mMat;
			this.mMat.mainTexture = this.mTex;
			ut.MakePixelPerfect();
		}
		www.Dispose();
		yield break;
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x000473EC File Offset: 0x000455EC
	private void OnDestroy()
	{
		if (this.mMat != null)
		{
			global::UnityEngine.Object.Destroy(this.mMat);
		}
		if (this.mTex != null)
		{
			global::UnityEngine.Object.Destroy(this.mTex);
		}
	}

	// Token: 0x04000937 RID: 2359
	public string url = "http://www.tasharen.com/misc/logo.png";

	// Token: 0x04000938 RID: 2360
	private Material mMat;

	// Token: 0x04000939 RID: 2361
	private Texture2D mTex;
}
