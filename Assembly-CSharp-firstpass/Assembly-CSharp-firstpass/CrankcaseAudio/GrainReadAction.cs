using System;

namespace CrankcaseAudio
{
	// Token: 0x020002F2 RID: 754
	public struct GrainReadAction
	{
		// Token: 0x06001618 RID: 5656 RVA: 0x00068AB4 File Offset: 0x00066CB4
		public float UnpitchedSize()
		{
			return this.EndSample - this.StartSample;
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x00068AC4 File Offset: 0x00066CC4
		public float PitchedSize()
		{
			return this.NumberToRead;
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x00068ACC File Offset: 0x00066CCC
		public override string ToString()
		{
			return string.Format("[GrainReadAction: StartSample:{0}, EndSample:{1} NumberToRead:{2} GrainCentreFrequency:{3} StartingCrossfadeProgress:{4} wasCapped:{5} State:{6} Cutoff:{7} ]", new object[] { this.StartSample, this.EndSample, this.NumberToRead, this.GrainCentreFrequency, this.StartingCrossfadeProgress, this.wasCapped, this.State, this.Cutoff });
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600161B RID: 5659 RVA: 0x00068B5C File Offset: 0x00066D5C
		public static GrainReadAction Default
		{
			get
			{
				return new GrainReadAction
				{
					StartSample = -1f,
					EndSample = -1f,
					NumberToRead = -1f,
					Cutoff = 22000f
				};
			}
		}

		// Token: 0x04000E79 RID: 3705
		public float StartSample;

		// Token: 0x04000E7A RID: 3706
		public float EndSample;

		// Token: 0x04000E7B RID: 3707
		public float NumberToRead;

		// Token: 0x04000E7C RID: 3708
		public float GrainCentreFrequency;

		// Token: 0x04000E7D RID: 3709
		public float StartingCrossfadeProgress;

		// Token: 0x04000E7E RID: 3710
		public bool wasCapped;

		// Token: 0x04000E7F RID: 3711
		public GrainReadAction.GrainReadState State;

		// Token: 0x04000E80 RID: 3712
		public float Cutoff;

		// Token: 0x020002F3 RID: 755
		public enum GrainReadState
		{
			// Token: 0x04000E82 RID: 3714
			ePlaying,
			// Token: 0x04000E83 RID: 3715
			eFadingIn,
			// Token: 0x04000E84 RID: 3716
			eFadingOut
		}
	}
}
