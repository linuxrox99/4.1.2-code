using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000096 RID: 150
	public static class Time
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00018984 File Offset: 0x00016B84
		public static bool Valid
		{
			get
			{
				return Time._offset > 0;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x00018990 File Offset: 0x00016B90
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x00018998 File Offset: 0x00016B98
		public static int Now
		{
			get
			{
				return Time.GetNow();
			}
			set
			{
				Time.SetNow(value);
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x000189A0 File Offset: 0x00016BA0
		private static int GetNow()
		{
			if (!Time.Valid)
			{
				return Time.ToPosixTime(DateTime.UtcNow);
			}
			int num;
			try
			{
				num = Mathf.FloorToInt(Time.realtimeSinceStartup) + Time._offset;
			}
			catch
			{
				num = Time.ToPosixTime(DateTime.UtcNow);
			}
			return num;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00018A10 File Offset: 0x00016C10
		public static int Since(DateTime dt)
		{
			int num = (int)(DateTime.Now - dt).TotalSeconds;
			return Mathf.Max(0, num);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00018A3C File Offset: 0x00016C3C
		public static int Since(int t)
		{
			return Mathf.Max(0, Time.Now - t);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00018A4C File Offset: 0x00016C4C
		private static void SetNow(int value)
		{
			Time._offset = value - Mathf.FloorToInt(Time.realtimeSinceStartup);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00018A60 File Offset: 0x00016C60
		public static int ToPosixTime(DateTime time)
		{
			return (int)(time - Time._epoc).TotalSeconds;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00018A84 File Offset: 0x00016C84
		public static DateTime FromPosixTime(int time)
		{
			return Time._epoc + TimeSpan.FromSeconds((double)time);
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x00018A98 File Offset: 0x00016C98
		public static float deltaTime
		{
			get
			{
				return Time.deltaTime;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00018AA0 File Offset: 0x00016CA0
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00018AA8 File Offset: 0x00016CA8
		public static float timeScale
		{
			get
			{
				return Time.timeScale;
			}
			set
			{
				Time.timeScale = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x00018AB0 File Offset: 0x00016CB0
		public static float realtimeSinceStartup
		{
			get
			{
				return Time.realtimeSinceStartup;
			}
		}

		// Token: 0x040002C2 RID: 706
		private static int _offset = -1;

		// Token: 0x040002C3 RID: 707
		private static DateTime _epoc = new DateTime(1970, 1, 1);
	}
}
