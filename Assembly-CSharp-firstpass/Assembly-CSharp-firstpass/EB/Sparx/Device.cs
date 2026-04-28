using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001C0 RID: 448
	public static class Device
	{
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x0003A584 File Offset: 0x00038784
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x0003A5C4 File Offset: 0x000387C4
		public static string UniqueIdentifier
		{
			get
			{
				string text = PlayerPrefs.GetString("udid", string.Empty);
				if (string.IsNullOrEmpty(text))
				{
					text = Version.GetUDID();
					if (string.IsNullOrEmpty(text))
					{
						text = Device.NewUniqueIdentifier();
					}
				}
				return text;
			}
			set
			{
				PlayerPrefs.SetString("udid", value);
				PlayerPrefs.Save();
				Debug.Log("Setting udid: " + value, new object[0]);
			}
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0003A5F8 File Offset: 0x000387F8
		public static string NewUniqueIdentifier()
		{
			string text = Guid.NewGuid().ToString();
			PlayerPrefs.SetString("udid", text);
			PlayerPrefs.Save();
			return text;
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x0003A624 File Offset: 0x00038824
		public static string Platform
		{
			get
			{
				return "android";
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x0003A62C File Offset: 0x0003882C
		public static string DeviceModel
		{
			get
			{
				return SystemInfo.deviceModel;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x0003A634 File Offset: 0x00038834
		public static string DeviceGPU
		{
			get
			{
				return SystemInfo.graphicsDeviceName;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x0003A63C File Offset: 0x0003883C
		public static string DeviceCaps
		{
			get
			{
				return SystemInfo.graphicsDeviceVersion;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x0003A644 File Offset: 0x00038844
		public static string MobilePlatform
		{
			get
			{
				if (SystemInfo.deviceModel.ToLower().IndexOf("amazon") != -1)
				{
					return "amazonapp";
				}
				return "android";
			}
		}
	}
}
