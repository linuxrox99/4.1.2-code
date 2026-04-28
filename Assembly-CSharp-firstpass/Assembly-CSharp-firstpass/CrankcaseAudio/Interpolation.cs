using System;

namespace CrankcaseAudio
{
	// Token: 0x02000302 RID: 770
	public class Interpolation
	{
		// Token: 0x06001647 RID: 5703 RVA: 0x000698B0 File Offset: 0x00067AB0
		public Interpolation()
		{
			this.Init(0f, 0f, 1f, Curve.eCurveType.CURVE_TYPE_LINEAR);
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x000698D0 File Offset: 0x00067AD0
		public void Init(float start, float end, float duration, Curve.eCurveType curveType = Curve.eCurveType.CURVE_TYPE_LINEAR)
		{
			this.mStart = start;
			this.mEnd = end;
			this.mDuration = duration;
			this.mCurveType = curveType;
			this.mElapsedTime = 0f;
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x00069908 File Offset: 0x00067B08
		public float Update(float deltaTime)
		{
			this.mElapsedTime += deltaTime;
			return this.GetValue();
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x00069920 File Offset: 0x00067B20
		public float Update(float deltaTime, float newTarget)
		{
			this.mElapsedTime += deltaTime;
			this.mEnd = newTarget;
			return this.GetValue();
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x00069940 File Offset: 0x00067B40
		public float GetValue()
		{
			float num = this.Percentage();
			float num2 = 0f;
			switch (this.mCurveType)
			{
			case Curve.eCurveType.CURVE_TYPE_LINEAR:
				num2 = (this.mEnd - this.mStart) * num + this.mStart;
				break;
			case Curve.eCurveType.CURVE_TYPE_S_CURVE:
				num = (2f - ((float)Math.Cos((double)num * 3.1415926535897931) + 1f)) / 2f;
				num2 = (this.mEnd - this.mStart) * num + this.mStart;
				break;
			case Curve.eCurveType.CURVE_TYPE_SINE:
				throw new Exception("Not implemented");
			}
			return num2;
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x000699E4 File Offset: 0x00067BE4
		public float Percentage()
		{
			float num = this.mElapsedTime / this.mDuration;
			if (num > 1f)
			{
				num = 1f;
			}
			return num;
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x00069A14 File Offset: 0x00067C14
		public bool IsFinished()
		{
			return this.mElapsedTime > this.mDuration;
		}

		// Token: 0x04000EBF RID: 3775
		private float mStart;

		// Token: 0x04000EC0 RID: 3776
		private float mEnd;

		// Token: 0x04000EC1 RID: 3777
		private float mDuration;

		// Token: 0x04000EC2 RID: 3778
		private Curve.eCurveType mCurveType;

		// Token: 0x04000EC3 RID: 3779
		private float mElapsedTime;
	}
}
