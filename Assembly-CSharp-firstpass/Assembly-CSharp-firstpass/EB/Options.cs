using System;

namespace EB
{
	// Token: 0x02000081 RID: 129
	public static class Options
	{
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000453 RID: 1107 RVA: 0x000164D0 File Offset: 0x000146D0
		// (remove) Token: 0x06000454 RID: 1108 RVA: 0x000164E8 File Offset: 0x000146E8
		public static event Action SettingsChanged;

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00016500 File Offset: 0x00014700
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x00016514 File Offset: 0x00014714
		public static float SFX
		{
			get
			{
				return Options.GetOption("sfx", 1f);
			}
			set
			{
				Options.SetOption("sfx", value);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00016524 File Offset: 0x00014724
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x00016538 File Offset: 0x00014738
		public static float Music
		{
			get
			{
				return Options.GetOption("music", 1f);
			}
			set
			{
				Options.SetOption("music", value);
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00016548 File Offset: 0x00014748
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x0001655C File Offset: 0x0001475C
		public static bool UseImperial
		{
			get
			{
				return Options.GetOption("units", Options.defaultUnit) == 1;
			}
			set
			{
				Options.SetOption("units", (!value) ? 0 : 1);
			}
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00016578 File Offset: 0x00014778
		public static int GetOption(string name, int def)
		{
			return SecurePrefs.GetInt(name, def);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00016584 File Offset: 0x00014784
		public static void SetOption(string name, int value)
		{
			SecurePrefs.SetInt(name, value);
			SecurePrefs.Save();
			if (Options.SettingsChanged != null)
			{
				Options.SettingsChanged();
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x000165B4 File Offset: 0x000147B4
		public static float GetOption(string name, float def)
		{
			return SecurePrefs.GetFloat(name, def);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x000165C0 File Offset: 0x000147C0
		public static void SetOption(string name, float value)
		{
			SecurePrefs.SetFloat(name, value);
			SecurePrefs.Save();
			if (Options.SettingsChanged != null)
			{
				Options.SettingsChanged();
			}
		}

		// Token: 0x04000295 RID: 661
		public static int defaultUnit;
	}
}
