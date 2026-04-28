using System;

namespace CrankcaseAudio
{
	// Token: 0x020002FF RID: 767
	public static class Curve
	{
		// Token: 0x06001645 RID: 5701 RVA: 0x00069810 File Offset: 0x00067A10
		public static float Convert(float input, Curve.eCurveType curve)
		{
			switch (curve)
			{
			default:
				return input;
			case Curve.eCurveType.CURVE_TYPE_S_CURVE:
				return (float)(2.0 - (Math.Cos((double)input * 3.1415926535897931) + 1.0)) / 2f;
			case Curve.eCurveType.CURVE_TYPE_SINE:
				return (float)Math.Sin((double)input * 3.1415926535897931 / 2.0);
			}
		}

		// Token: 0x02000300 RID: 768
		public enum eCurveType
		{
			// Token: 0x04000EBC RID: 3772
			CURVE_TYPE_LINEAR,
			// Token: 0x04000EBD RID: 3773
			CURVE_TYPE_S_CURVE,
			// Token: 0x04000EBE RID: 3774
			CURVE_TYPE_SINE
		}
	}
}
