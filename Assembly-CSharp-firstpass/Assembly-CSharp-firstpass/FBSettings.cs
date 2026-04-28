using System;
using UnityEngine;

// Token: 0x020001D5 RID: 469
public class FBSettings : ScriptableObject
{
	// Token: 0x1700024E RID: 590
	// (get) Token: 0x06000E79 RID: 3705 RVA: 0x0003C0E0 File Offset: 0x0003A2E0
	public static FBSettings Instance
	{
		get
		{
			if (FBSettings.instance == null)
			{
				FBSettings.instance = Resources.Load("FacebookSettings") as FBSettings;
				if (FBSettings.instance == null)
				{
					FBSettings.instance = ScriptableObject.CreateInstance<FBSettings>();
				}
			}
			return FBSettings.instance;
		}
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x0003C130 File Offset: 0x0003A330
	public void SetAppIndex(int index)
	{
		if (this.selectedAppIndex != index)
		{
			this.selectedAppIndex = index;
			FBSettings.DirtyEditor();
		}
	}

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x06000E7B RID: 3707 RVA: 0x0003C14C File Offset: 0x0003A34C
	public int SelectedAppIndex
	{
		get
		{
			return this.selectedAppIndex;
		}
	}

	// Token: 0x06000E7C RID: 3708 RVA: 0x0003C154 File Offset: 0x0003A354
	public void SetAppId(int index, string value)
	{
		if (this.appIds[index] != value)
		{
			this.appIds[index] = value;
			FBSettings.DirtyEditor();
		}
	}

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x06000E7D RID: 3709 RVA: 0x0003C178 File Offset: 0x0003A378
	// (set) Token: 0x06000E7E RID: 3710 RVA: 0x0003C180 File Offset: 0x0003A380
	public string[] AppIds
	{
		get
		{
			return this.appIds;
		}
		set
		{
			if (this.appIds != value)
			{
				this.appIds = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x06000E7F RID: 3711 RVA: 0x0003C19C File Offset: 0x0003A39C
	public void SetAppLabel(int index, string value)
	{
		if (this.appLabels[index] != value)
		{
			this.AppLabels[index] = value;
			FBSettings.DirtyEditor();
		}
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x06000E80 RID: 3712 RVA: 0x0003C1C0 File Offset: 0x0003A3C0
	// (set) Token: 0x06000E81 RID: 3713 RVA: 0x0003C1C8 File Offset: 0x0003A3C8
	public string[] AppLabels
	{
		get
		{
			return this.appLabels;
		}
		set
		{
			if (this.appLabels != value)
			{
				this.appLabels = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x06000E82 RID: 3714 RVA: 0x0003C1E4 File Offset: 0x0003A3E4
	public static string AppId
	{
		get
		{
			return FBSettings.Instance.AppIds[FBSettings.Instance.SelectedAppIndex];
		}
	}

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x06000E83 RID: 3715 RVA: 0x0003C208 File Offset: 0x0003A408
	public static bool IsValidAppId
	{
		get
		{
			return FBSettings.AppId != null && FBSettings.AppId.Length > 0 && !FBSettings.AppId.Equals("0");
		}
	}

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x06000E84 RID: 3716 RVA: 0x0003C244 File Offset: 0x0003A444
	// (set) Token: 0x06000E85 RID: 3717 RVA: 0x0003C250 File Offset: 0x0003A450
	public static bool Cookie
	{
		get
		{
			return FBSettings.Instance.cookie;
		}
		set
		{
			if (FBSettings.Instance.cookie != value)
			{
				FBSettings.Instance.cookie = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x06000E86 RID: 3718 RVA: 0x0003C280 File Offset: 0x0003A480
	// (set) Token: 0x06000E87 RID: 3719 RVA: 0x0003C28C File Offset: 0x0003A48C
	public static bool Logging
	{
		get
		{
			return FBSettings.Instance.logging;
		}
		set
		{
			if (FBSettings.Instance.logging != value)
			{
				FBSettings.Instance.logging = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000256 RID: 598
	// (get) Token: 0x06000E88 RID: 3720 RVA: 0x0003C2BC File Offset: 0x0003A4BC
	// (set) Token: 0x06000E89 RID: 3721 RVA: 0x0003C2C8 File Offset: 0x0003A4C8
	public static bool Status
	{
		get
		{
			return FBSettings.Instance.status;
		}
		set
		{
			if (FBSettings.Instance.status != value)
			{
				FBSettings.Instance.status = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000257 RID: 599
	// (get) Token: 0x06000E8A RID: 3722 RVA: 0x0003C2F8 File Offset: 0x0003A4F8
	// (set) Token: 0x06000E8B RID: 3723 RVA: 0x0003C304 File Offset: 0x0003A504
	public static bool Xfbml
	{
		get
		{
			return FBSettings.Instance.xfbml;
		}
		set
		{
			if (FBSettings.Instance.xfbml != value)
			{
				FBSettings.Instance.xfbml = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x06000E8C RID: 3724 RVA: 0x0003C334 File Offset: 0x0003A534
	// (set) Token: 0x06000E8D RID: 3725 RVA: 0x0003C340 File Offset: 0x0003A540
	public static string IosURLSuffix
	{
		get
		{
			return FBSettings.Instance.iosURLSuffix;
		}
		set
		{
			if (FBSettings.Instance.iosURLSuffix != value)
			{
				FBSettings.Instance.iosURLSuffix = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x06000E8E RID: 3726 RVA: 0x0003C368 File Offset: 0x0003A568
	public static string ChannelUrl
	{
		get
		{
			return "/channel.html";
		}
	}

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x06000E8F RID: 3727 RVA: 0x0003C370 File Offset: 0x0003A570
	// (set) Token: 0x06000E90 RID: 3728 RVA: 0x0003C37C File Offset: 0x0003A57C
	public static bool FrictionlessRequests
	{
		get
		{
			return FBSettings.Instance.frictionlessRequests;
		}
		set
		{
			if (FBSettings.Instance.frictionlessRequests != value)
			{
				FBSettings.Instance.frictionlessRequests = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x0003C3AC File Offset: 0x0003A5AC
	private static void DirtyEditor()
	{
	}

	// Token: 0x040007E8 RID: 2024
	private const string facebookSettingsAssetName = "FacebookSettings";

	// Token: 0x040007E9 RID: 2025
	private const string facebookSettingsPath = "Facebook/Resources";

	// Token: 0x040007EA RID: 2026
	private const string facebookSettingsAssetExtension = ".asset";

	// Token: 0x040007EB RID: 2027
	private static FBSettings instance;

	// Token: 0x040007EC RID: 2028
	[SerializeField]
	private int selectedAppIndex = 1;

	// Token: 0x040007ED RID: 2029
	[SerializeField]
	private string[] appIds = new string[] { "0", "352930141483598", "145130572313729", "180296902011536" };

	// Token: 0x040007EE RID: 2030
	[SerializeField]
	private string[] appLabels = new string[] { "ebg-placeholder", "ff-six-the-game", "ffsixdev", "spxalocal" };

	// Token: 0x040007EF RID: 2031
	[SerializeField]
	private bool cookie = true;

	// Token: 0x040007F0 RID: 2032
	[SerializeField]
	private bool logging = true;

	// Token: 0x040007F1 RID: 2033
	[SerializeField]
	private bool status = true;

	// Token: 0x040007F2 RID: 2034
	[SerializeField]
	private bool xfbml;

	// Token: 0x040007F3 RID: 2035
	[SerializeField]
	private bool frictionlessRequests = true;

	// Token: 0x040007F4 RID: 2036
	[SerializeField]
	private string iosURLSuffix = string.Empty;
}
