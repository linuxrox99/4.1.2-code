using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001CF RID: 463
public class FBScreen
{
	// Token: 0x1700024A RID: 586
	// (get) Token: 0x06000E66 RID: 3686 RVA: 0x0003BF70 File Offset: 0x0003A170
	// (set) Token: 0x06000E67 RID: 3687 RVA: 0x0003BF78 File Offset: 0x0003A178
	public static bool FullScreen
	{
		get
		{
			return Screen.fullScreen;
		}
		set
		{
			Screen.fullScreen = value;
		}
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x06000E68 RID: 3688 RVA: 0x0003BF80 File Offset: 0x0003A180
	public static bool Resizable
	{
		get
		{
			return FBScreen.resizable;
		}
	}

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x06000E69 RID: 3689 RVA: 0x0003BF88 File Offset: 0x0003A188
	public static int Width
	{
		get
		{
			return Screen.width;
		}
	}

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x06000E6A RID: 3690 RVA: 0x0003BF90 File Offset: 0x0003A190
	public static int Height
	{
		get
		{
			return Screen.height;
		}
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x0003BF98 File Offset: 0x0003A198
	public static void SetResolution(int width, int height, bool fullscreen, int preferredRefreshRate = 0, params FBScreen.Layout[] layoutParams)
	{
		Screen.SetResolution(width, height, fullscreen, preferredRefreshRate);
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x0003BFA4 File Offset: 0x0003A1A4
	public static void SetAspectRatio(int width, int height, params FBScreen.Layout[] layoutParams)
	{
		int num = Screen.height / height * width;
		Screen.SetResolution(num, Screen.height, Screen.fullScreen);
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x0003BFCC File Offset: 0x0003A1CC
	public static void SetUnityPlayerEmbedCSS(string key, string value)
	{
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x0003BFD0 File Offset: 0x0003A1D0
	public static FBScreen.Layout.OptionLeft Left(float amount)
	{
		return new FBScreen.Layout.OptionLeft
		{
			Amount = amount
		};
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x0003BFEC File Offset: 0x0003A1EC
	public static FBScreen.Layout.OptionTop Top(float amount)
	{
		return new FBScreen.Layout.OptionTop
		{
			Amount = amount
		};
	}

	// Token: 0x06000E70 RID: 3696 RVA: 0x0003C008 File Offset: 0x0003A208
	public static FBScreen.Layout.OptionCenterHorizontal CenterHorizontal()
	{
		return new FBScreen.Layout.OptionCenterHorizontal();
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x0003C010 File Offset: 0x0003A210
	public static FBScreen.Layout.OptionCenterVertical CenterVertical()
	{
		return new FBScreen.Layout.OptionCenterVertical();
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x0003C018 File Offset: 0x0003A218
	private static void SetLayout(IEnumerable<FBScreen.Layout> parameters)
	{
	}

	// Token: 0x040007E5 RID: 2021
	private static bool resizable;

	// Token: 0x020001D0 RID: 464
	public class Layout
	{
		// Token: 0x020001D1 RID: 465
		public class OptionLeft : FBScreen.Layout
		{
			// Token: 0x040007E6 RID: 2022
			public float Amount;
		}

		// Token: 0x020001D2 RID: 466
		public class OptionTop : FBScreen.Layout
		{
			// Token: 0x040007E7 RID: 2023
			public float Amount;
		}

		// Token: 0x020001D3 RID: 467
		public class OptionCenterHorizontal : FBScreen.Layout
		{
		}

		// Token: 0x020001D4 RID: 468
		public class OptionCenterVertical : FBScreen.Layout
		{
		}
	}
}
