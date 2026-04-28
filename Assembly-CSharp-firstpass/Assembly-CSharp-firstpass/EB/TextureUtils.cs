using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000093 RID: 147
	public static class TextureUtils
	{
		// Token: 0x060004CE RID: 1230 RVA: 0x000185E0 File Offset: 0x000167E0
		public static Texture2D GetFader(Color color)
		{
			Texture2D texture2D = new Texture2D(1, 1);
			texture2D.SetPixel(0, 0, color);
			texture2D.Apply();
			global::UnityEngine.Object.DontDestroyOnLoad(texture2D);
			return texture2D;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0001860C File Offset: 0x0001680C
		public static Texture2D FromRenderTexture(RenderTexture rt, bool mipMaps = false, bool readable = true)
		{
			Texture2D texture2D = new Texture2D(rt.width, rt.height, TextureFormat.ARGB32, mipMaps);
			return TextureUtils.FromRenderTexture(rt, texture2D, mipMaps, readable);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00018638 File Offset: 0x00016838
		public static Texture2D FromRenderTexture(RenderTexture rt, Texture2D texture, bool mipMaps = false, bool readable = true)
		{
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = rt;
			texture.ReadPixels(new Rect(0f, 0f, (float)rt.width, (float)rt.height), 0, 0);
			RenderTexture.active = active;
			texture.Apply(mipMaps, !readable);
			return texture;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00018688 File Offset: 0x00016888
		public static byte[] ToPNG(RenderTexture rt)
		{
			Texture2D texture2D = TextureUtils.FromRenderTexture(rt, false, true);
			byte[] array = TextureUtils.ToPNG(texture2D);
			global::UnityEngine.Object.Destroy(texture2D);
			return array;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x000186AC File Offset: 0x000168AC
		public static byte[] ToPNG(Texture2D texture)
		{
			return texture.EncodeToPNG();
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000186B4 File Offset: 0x000168B4
		public static byte[] ToJPG(RenderTexture rt, float quality)
		{
			Texture2D texture2D = TextureUtils.FromRenderTexture(rt, false, true);
			byte[] array = TextureUtils.ToJPG(texture2D, quality);
			global::UnityEngine.Object.Destroy(texture2D);
			return array;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x000186DC File Offset: 0x000168DC
		public static byte[] ToJPG(Texture2D texture, float quality)
		{
			JPGEncoder jpgencoder = new JPGEncoder(texture, quality);
			return jpgencoder.GetBytes();
		}
	}
}
