using System;

namespace CrankcaseAudio
{
	// Token: 0x02000306 RID: 774
	public class Slope
	{
		// Token: 0x06001656 RID: 5718 RVA: 0x00069C68 File Offset: 0x00067E68
		public Slope()
		{
			this.mData = new SlopeData();
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00069C7C File Offset: 0x00067E7C
		public Slope(SlopeData _data)
		{
			this.Init(_data);
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x00069C8C File Offset: 0x00067E8C
		public Slope(MinMax minMax)
		{
			this.Init(minMax);
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00069C9C File Offset: 0x00067E9C
		private void Init(SlopeData _data)
		{
			this.mData = _data;
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00069CA8 File Offset: 0x00067EA8
		private void Init(float MinX, float MinY, float MaxX, float MaxY)
		{
			this.mData = new SlopeData();
			this.mData.Min[0] = MinX;
			this.mData.Min[1] = MinY;
			this.mData.Max[0] = MaxX;
			this.mData.Max[1] = MaxY;
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x00069CFC File Offset: 0x00067EFC
		private void Init(MinMax minMax)
		{
			this.Init(0f, minMax.Min, 1f, minMax.Max);
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00069D1C File Offset: 0x00067F1C
		private float GetValue(float xCoord)
		{
			if (xCoord > this.mData.Max[0])
			{
				return this.mData.Max[1];
			}
			if (xCoord < this.mData.Min[0])
			{
				return this.mData.Min[1];
			}
			float num = (xCoord - this.mData.Min[0]) / (this.mData.Max[0] - this.mData.Min[0]);
			return (this.mData.Max[1] - this.mData.Min[1]) * num + this.mData.Min[1];
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00069DC4 File Offset: 0x00067FC4
		private float GetValue(float xCoord, Curve.eCurveType curveType)
		{
			if (xCoord > this.mData.Max[0])
			{
				return this.mData.Max[1];
			}
			if (xCoord < this.mData.Min[0])
			{
				return this.mData.Min[1];
			}
			float num = (xCoord - this.mData.Min[0]) / (this.mData.Max[0] - this.mData.Min[0]);
			return Curve.Convert(num, curveType);
		}

		// Token: 0x04000ECE RID: 3790
		private SlopeData mData;
	}
}
