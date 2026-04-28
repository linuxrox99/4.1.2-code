using System;
using CrankcaseAudio.IO;

namespace CrankcaseAudio
{
	// Token: 0x020002F0 RID: 752
	public class PatternGenerator
	{
		// Token: 0x06001613 RID: 5651 RVA: 0x00068860 File Offset: 0x00066A60
		public void Init(GranularModelControlData pControlData)
		{
			this.mActivePattern = 0;
			this.mOscillator = 0;
			this.mPatterns[0].Init(pControlData);
			this.mPatterns[1].Init(pControlData);
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x00068898 File Offset: 0x00066A98
		public int ReadNextOffset(GranularModelControlData pControlData)
		{
			this.mOscillator++;
			if (this.mOscillator > pControlData.PatternOscilation)
			{
				PatternGenerator.Pattern pattern = this.mPatterns[this.mActivePattern];
				this.mOscillator = 0;
				this.mActivePattern++;
				this.mActivePattern %= 2;
				pattern.Init(pControlData);
			}
			float num = (float)this.mOscillator / (float)pControlData.PatternOscilation;
			num = (float)Math.Cos((double)(1f - num) * 3.1415926535897931) / 2f + 0.5f;
			float num2 = 1f - num;
			float num3 = Utils.Rand();
			PatternGenerator.Pattern pattern2 = this.mPatterns[(num3 >= num2) ? ((this.mActivePattern + 1) % 2) : this.mActivePattern];
			PatternGenerator.Pattern pattern3 = this.mPatterns[(num3 <= num2) ? ((this.mActivePattern + 1) % 2) : this.mActivePattern];
			int num4 = pattern2.Increment();
			pattern3.Increment();
			return num4;
		}

		// Token: 0x04000E72 RID: 3698
		private const int MaxPossibleLength = 70;

		// Token: 0x04000E73 RID: 3699
		private PatternGenerator.Pattern[] mPatterns = new PatternGenerator.Pattern[2];

		// Token: 0x04000E74 RID: 3700
		private int mActivePattern;

		// Token: 0x04000E75 RID: 3701
		private int mOscillator;

		// Token: 0x020002F1 RID: 753
		private class Pattern
		{
			// Token: 0x06001615 RID: 5653 RVA: 0x0006899C File Offset: 0x00066B9C
			public Pattern()
			{
				this.Size = 0;
				this.Next = 0;
				for (int i = 0; i < 70; i++)
				{
					this.Offset[i] = 65535;
				}
			}

			// Token: 0x06001616 RID: 5654 RVA: 0x000689EC File Offset: 0x00066BEC
			public void Init(GranularModelControlData pControlData)
			{
				float num = Utils.Rand();
				this.Size = (int)(num * (float)(pControlData.MaxPatternLength - pControlData.MinPatternLength) + (float)pControlData.MinPatternLength);
				int num2 = 268435455;
				for (int i = 0; i < this.Size; i++)
				{
					int num3;
					do
					{
						num = Utils.Rand();
						num3 = (int)((float)(pControlData.GrainWidth * 2 + 1) * num) - pControlData.GrainWidth;
					}
					while (num3 == num2);
					this.Offset[i] = num3;
					num2 = num3;
				}
				this.Next = 0;
			}

			// Token: 0x06001617 RID: 5655 RVA: 0x00068A74 File Offset: 0x00066C74
			public int Increment()
			{
				int num = this.Offset[this.Next];
				this.Next++;
				this.Next %= this.Size;
				return num;
			}

			// Token: 0x04000E76 RID: 3702
			private int[] Offset = new int[70];

			// Token: 0x04000E77 RID: 3703
			private int Size;

			// Token: 0x04000E78 RID: 3704
			private int Next;
		}
	}
}
