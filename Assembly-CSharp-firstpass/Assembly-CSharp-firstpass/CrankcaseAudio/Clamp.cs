using System;

namespace CrankcaseAudio
{
	// Token: 0x02000301 RID: 769
	public static class Clamp
	{
		// Token: 0x06001646 RID: 5702 RVA: 0x00069884 File Offset: 0x00067A84
		public static void Restrict(ref float value, float target, float maxUp, float maxDown)
		{
			float num = target - value;
			float num2 = num;
			if (num > maxUp)
			{
				num2 = maxUp;
			}
			if (num < maxDown)
			{
				num2 = maxDown;
			}
			value += num2;
		}
	}
}
