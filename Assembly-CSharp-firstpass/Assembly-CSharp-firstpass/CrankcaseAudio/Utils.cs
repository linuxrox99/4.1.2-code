using System;

namespace CrankcaseAudio
{
	// Token: 0x020002FD RID: 765
	public static class Utils
	{
		// Token: 0x0600163F RID: 5695 RVA: 0x00069798 File Offset: 0x00067998
		public static float Rand()
		{
			return (float)Utils._random.NextDouble();
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x000697A8 File Offset: 0x000679A8
		public static float Smooth(float lTarget, float lCurrent, float lSmoothness)
		{
			return (lTarget - lCurrent) / lSmoothness + lCurrent;
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x000697C0 File Offset: 0x000679C0
		public static float Lerp(float TZero, float TOne, float T)
		{
			return (TOne - TZero) * T + TZero;
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x000697D8 File Offset: 0x000679D8
		public static int Clamp(int value, int Max, int Min)
		{
			if (value > Max)
			{
				return Max;
			}
			if (value < Min)
			{
				return Min;
			}
			return value;
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x000697F0 File Offset: 0x000679F0
		public static float Clamp(float value, float Max, float Min)
		{
			if (value > Max)
			{
				return Max;
			}
			if (value < Min)
			{
				return Min;
			}
			return value;
		}

		// Token: 0x04000EBA RID: 3770
		private static Random _random = new Random();
	}
}
