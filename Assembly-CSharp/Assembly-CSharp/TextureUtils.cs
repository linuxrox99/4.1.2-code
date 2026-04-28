using System;
using EB;
using UnityEngine;

// Token: 0x02000247 RID: 583
public static class TextureUtils
{
	// Token: 0x06000FA4 RID: 4004 RVA: 0x0005B658 File Offset: 0x00059858
	private static RenderTextureFormat GetBestSupportedScreenshotRenderTextureFormat()
	{
		RenderTextureFormat[] array = new RenderTextureFormat[]
		{
			RenderTextureFormat.ARGB32,
			RenderTextureFormat.RGB565,
			RenderTextureFormat.ARGB1555,
			RenderTextureFormat.ARGB4444
		};
		foreach (RenderTextureFormat renderTextureFormat in array)
		{
			if (SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
			{
				return renderTextureFormat;
			}
		}
		return RenderTextureFormat.Default;
	}

	// Token: 0x06000FA5 RID: 4005 RVA: 0x0005B6A0 File Offset: 0x000598A0
	public static Texture2D TakeScreenshot(Camera cam, int width, int height, int MSAAWidthMulti = 2, int MSAAHeightMulti = 2)
	{
		int num = width * MSAAWidthMulti;
		int num2 = height * MSAAHeightMulti;
		RenderTextureFormat bestSupportedScreenshotRenderTextureFormat = global::TextureUtils.GetBestSupportedScreenshotRenderTextureFormat();
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 24, bestSupportedScreenshotRenderTextureFormat);
		cam.targetTexture = temporary;
		cam.Render();
		cam.targetTexture = null;
		Texture2D texture2D = global::EB.TextureUtils.FromRenderTexture(temporary, false, true);
		texture2D.filterMode = FilterMode.Bilinear;
		texture2D.wrapMode = TextureWrapMode.Clamp;
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture temporary2 = RenderTexture.GetTemporary(width, height, 0, bestSupportedScreenshotRenderTextureFormat);
		Graphics.Blit(texture2D, temporary2);
		Texture2D texture2D2 = global::EB.TextureUtils.FromRenderTexture(temporary2, false, true);
		texture2D2.filterMode = FilterMode.Bilinear;
		texture2D2.wrapMode = TextureWrapMode.Clamp;
		RenderTexture.ReleaseTemporary(temporary2);
		return texture2D2;
	}

	// Token: 0x06000FA6 RID: 4006 RVA: 0x0005B734 File Offset: 0x00059934
	public static bool SavePictureToFile(Camera cam, int width, int height, string fileName, global::EB.Action<string> callback)
	{
		bool flag;
		try
		{
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 24, global::TextureUtils.GetBestSupportedScreenshotRenderTextureFormat());
			cam.targetTexture = temporary;
			cam.Render();
			cam.targetTexture = null;
			byte[] array = global::EB.TextureUtils.ToJPG(temporary, 100f);
			RenderTexture.ReleaseTemporary(temporary);
			global::EB.Debug.LogWarning("image != null? " + array != null, new object[0]);
			flag = array != null && NGUITools.Save(fileName, array);
		}
		catch
		{
			global::EB.Debug.LogError("RenderPicture failed!", new object[0]);
			flag = false;
		}
		return flag;
	}

	// Token: 0x06000FA7 RID: 4007 RVA: 0x0005B7EC File Offset: 0x000599EC
	public static Coroutine RenderProfilePicture(Camera cam, string category, global::EB.Action<string> callback)
	{
		return null;
	}
}
