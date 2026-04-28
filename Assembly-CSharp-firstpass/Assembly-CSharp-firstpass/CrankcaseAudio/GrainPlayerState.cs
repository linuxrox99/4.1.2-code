using System;
using CrankcaseAudio.IO;
using EB;

namespace CrankcaseAudio
{
	// Token: 0x020002F4 RID: 756
	public struct GrainPlayerState
	{
		// Token: 0x0600161D RID: 5661 RVA: 0x00068BC4 File Offset: 0x00066DC4
		public void Init(GrainHeader _pGrain, GrainFileHeader _pData, GranularModelControlData pControlData)
		{
			Debug.Log("Init: " + _pGrain.ToString(), new object[0]);
			this.PatternGenerator = new PatternGenerator();
			this.pData = _pData;
			this.pGrain = _pGrain;
			this.NumberOfSamples = (float)this.pGrain.SizeOfGrain;
			this.mpControlData = pControlData;
			this.SampleRate = this.pData.SamplingRate;
			this.CentreIndex = (int)this.pGrain.Index;
			this.GrainIndex = (int)this.pGrain.Index;
			this.TargetNumberOfSamples = (float)this.pGrain.SizeOfGrain;
			this.CentreFrequency = this.pGrain.Frequency;
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00068C74 File Offset: 0x00066E74
		public void Shift(int centre, GrainPlayerState.WalkState walkState, int width, float centreFrequency, float targetNumberOfSamples)
		{
			this.CentreIndex = centre;
			if (walkState != GrainPlayerState.WalkState.eUp)
			{
				if (walkState == GrainPlayerState.WalkState.eDown)
				{
					this.PreviousOffset = -width;
				}
			}
			else
			{
				this.PreviousOffset = width;
			}
			if (centre + this.PreviousOffset > this.pData.NumberOfGrains - 1)
			{
				this.PreviousOffset = 0;
			}
			else if (centre + this.PreviousOffset < 1)
			{
				this.PreviousOffset = 0;
			}
			this.TargetNumberOfSamples = targetNumberOfSamples;
			this.CentreFrequency = centreFrequency;
			this.GrainIndex = centre + this.PreviousOffset;
			this.pGrain = this.pData.pGrains[this.GrainIndex];
			this.NumberOfSamples = (float)this.pGrain.SizeOfGrain;
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x00068D40 File Offset: 0x00066F40
		public void PlayAdjacentGrain(float centreFrequency, float targetNumberOfSamples)
		{
			int num = this.pData.NumberOfGrains - 1 - this.mpControlData.GrainWidth;
			int num2 = this.mpControlData.GrainWidth + 1;
			if (this.CentreIndex > num)
			{
				this.CentreIndex = num;
			}
			if (this.CentreIndex < num2)
			{
				this.CentreIndex = num2;
			}
			int num3 = 65535;
			switch (this.mpControlData.RandomizationType)
			{
			default:
				do
				{
					float num4 = Utils.Rand();
					num3 = (int)((float)(this.mpControlData.GrainWidth * 2 + 1) * num4) - this.mpControlData.GrainWidth;
				}
				while ((num3 == this.PreviousOffset && this.mpControlData.GrainWidth != 0) || this.CentreIndex + num3 < 0 || this.CentreIndex + num3 >= this.pData.NumberOfGrains);
				break;
			case 1:
				GrainPlayerState.nextRandom++;
				GrainPlayerState.nextRandom %= GrainPlayerState.randoms.Length;
				num3 = GrainPlayerState.randoms[GrainPlayerState.nextRandom];
				break;
			case 2:
				num3 = this.PatternGenerator.ReadNextOffset(this.mpControlData);
				break;
			case 3:
				break;
			}
			this.GrainIndex = this.CentreIndex + num3;
			this.pGrain = this.pData.pGrains[this.GrainIndex];
			this.NumberOfSamples = (float)this.pGrain.SizeOfGrain;
			this.TargetNumberOfSamples = targetNumberOfSamples;
			this.CentreFrequency = centreFrequency;
			this.PreviousOffset = num3;
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x00068ED8 File Offset: 0x000670D8
		public GrainReadAction GetReadUntilCrossfade(float maxPlayable)
		{
			GrainReadAction @default = GrainReadAction.Default;
			@default.GrainCentreFrequency = this.CentreFrequency;
			@default.NumberToRead = this.TargetNumberOfSamples - (float)this.mpControlData.CrossfadeDuration - this.CurrentSample;
			if (@default.NumberToRead >= maxPlayable)
			{
				@default.wasCapped = true;
				@default.NumberToRead = maxPlayable;
			}
			float num = this.ConvertPitchedToUnpitched(this.CurrentSample);
			@default.StartSample = num + this.pGrain.OffsetIntoWav;
			@default.EndSample = @default.StartSample + this.ConvertPitchedToUnpitched(@default.NumberToRead);
			@default.State = GrainReadAction.GrainReadState.ePlaying;
			this.CurrentSample += @default.NumberToRead;
			if (this.mpControlData.LowPassEnabled)
			{
				@default.Cutoff = this.GetCentreFrequency() * (float)this.mpControlData.HarmonicToTrack;
			}
			return @default;
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x00068FBC File Offset: 0x000671BC
		public GrainReadAction GetReadUntilEndOfGrain(float maxPlayable)
		{
			GrainReadAction @default = GrainReadAction.Default;
			@default.GrainCentreFrequency = this.CentreFrequency;
			@default.NumberToRead = this.TargetNumberOfSamples - this.CurrentSample;
			if (@default.NumberToRead > maxPlayable)
			{
				@default.wasCapped = true;
				@default.NumberToRead = maxPlayable;
			}
			float num = this.ConvertPitchedToUnpitched(this.CurrentSample);
			@default.StartSample = num + this.pGrain.OffsetIntoWav;
			@default.EndSample = @default.StartSample + this.ConvertPitchedToUnpitched(@default.NumberToRead);
			@default.State = GrainReadAction.GrainReadState.ePlaying;
			this.CurrentSample += @default.NumberToRead;
			if (this.mpControlData.LowPassEnabled)
			{
				@default.Cutoff = this.GetCentreFrequency() * (float)this.mpControlData.HarmonicToTrack;
			}
			return @default;
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x00069094 File Offset: 0x00067294
		private float ConvertPitchedToUnpitched(float pitchedSampleCount)
		{
			float num = this.NumberOfSamples / this.TargetNumberOfSamples;
			return pitchedSampleCount * num;
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x000690B4 File Offset: 0x000672B4
		private float ConvertUnpitchedToPitched(float unPitchedSampleCount)
		{
			float num = this.NumberOfSamples / this.TargetNumberOfSamples;
			return unPitchedSampleCount / num;
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x000690D4 File Offset: 0x000672D4
		public float GetSizeFrequency()
		{
			return this.SampleRate / (float)this.pGrain.SizeOfGrain;
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x000690EC File Offset: 0x000672EC
		public void PreCrossfadeSetup()
		{
			this.GrainIndex = (int)(this.pGrain.Index - 1);
			this.pGrain = this.pData.pGrains[this.GrainIndex];
			this.NumberOfSamples = (float)this.pGrain.SizeOfGrain;
			this.CurrentSample = this.TargetNumberOfSamples - (float)this.mpControlData.CrossfadeDuration;
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x00069150 File Offset: 0x00067350
		public void PostCrossfadeSetup()
		{
			this.GrainIndex = (int)(this.pGrain.Index + 1);
			this.pGrain = this.pData.pGrains[this.GrainIndex];
			this.NumberOfSamples = (float)this.pGrain.SizeOfGrain;
			this.CurrentSample = 0f;
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06001627 RID: 5671 RVA: 0x000691A8 File Offset: 0x000673A8
		public static GrainPlayerState Default
		{
			get
			{
				return new GrainPlayerState
				{
					pGrain = new GrainHeader(),
					pData = new GrainFileHeader(),
					mpControlData = new GranularModelControlData(),
					GrainIndex = -1,
					CentreIndex = -1,
					PreviousOffset = -1
				};
			}
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x000691FC File Offset: 0x000673FC
		public float GetCentreFrequency()
		{
			return this.CentreFrequency;
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x00069204 File Offset: 0x00067404
		public float GetNumberOfSamples()
		{
			return this.NumberOfSamples;
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x0006920C File Offset: 0x0006740C
		public float GetTargetNumberOfSamples()
		{
			return this.TargetNumberOfSamples;
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x00069214 File Offset: 0x00067414
		public GrainHeader GetGrain()
		{
			return this.pGrain;
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x0006921C File Offset: 0x0006741C
		public int GetCentreIndex()
		{
			return this.CentreIndex;
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600162D RID: 5677 RVA: 0x00069224 File Offset: 0x00067424
		// (set) Token: 0x0600162E RID: 5678 RVA: 0x0006922C File Offset: 0x0006742C
		public PatternGenerator PatternGenerator { get; private set; }

		// Token: 0x04000E85 RID: 3717
		private static int[] randoms = new int[] { -2, 1, 0, -2, 2, 0, -1, 2 };

		// Token: 0x04000E86 RID: 3718
		private static int nextRandom = 0;

		// Token: 0x04000E87 RID: 3719
		private GrainHeader pGrain;

		// Token: 0x04000E88 RID: 3720
		private GrainFileHeader pData;

		// Token: 0x04000E89 RID: 3721
		private GranularModelControlData mpControlData;

		// Token: 0x04000E8A RID: 3722
		private int GrainIndex;

		// Token: 0x04000E8B RID: 3723
		private int CentreIndex;

		// Token: 0x04000E8C RID: 3724
		private int PreviousOffset;

		// Token: 0x04000E8D RID: 3725
		private float SampleRate;

		// Token: 0x04000E8E RID: 3726
		private float NumberOfSamples;

		// Token: 0x04000E8F RID: 3727
		private float CentreFrequency;

		// Token: 0x04000E90 RID: 3728
		private float TargetNumberOfSamples;

		// Token: 0x04000E91 RID: 3729
		private float CurrentSample;

		// Token: 0x020002F5 RID: 757
		public enum GrainState
		{
			// Token: 0x04000E94 RID: 3732
			Playing,
			// Token: 0x04000E95 RID: 3733
			Crossfading
		}

		// Token: 0x020002F6 RID: 758
		public enum WalkState
		{
			// Token: 0x04000E97 RID: 3735
			eUp,
			// Token: 0x04000E98 RID: 3736
			eDown,
			// Token: 0x04000E99 RID: 3737
			eStay
		}
	}
}
