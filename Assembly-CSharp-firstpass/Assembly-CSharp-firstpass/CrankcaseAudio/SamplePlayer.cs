using System;
using CrankcaseAudio.IO;

namespace CrankcaseAudio
{
	// Token: 0x020002FB RID: 763
	public class SamplePlayer
	{
		// Token: 0x06001635 RID: 5685 RVA: 0x00069514 File Offset: 0x00067714
		public void Init(SampleFile file, SamplePlayerUpdateParameters updateParams, bool loop)
		{
			this.pSampleFile = file;
			this.UpdateParams = updateParams;
			this.CurrentVolume = updateParams.Volume;
			this.CurrentSample = 0f;
			this.State = SamplePlayer.eSamplePlayerState.Playing;
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x00069544 File Offset: 0x00067744
		public void Play()
		{
			this.State = SamplePlayer.eSamplePlayerState.Playing;
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x00069550 File Offset: 0x00067750
		public void Pause()
		{
			this.State = SamplePlayer.eSamplePlayerState.Paused;
			this.CurrentVolume = 0f;
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x00069564 File Offset: 0x00067764
		public bool IsFinished()
		{
			return this.State == SamplePlayer.eSamplePlayerState.Invalid || this.State == SamplePlayer.eSamplePlayerState.Finished;
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x00069580 File Offset: 0x00067780
		public bool IsPlaying()
		{
			return this.State == SamplePlayer.eSamplePlayerState.Playing;
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x0006958C File Offset: 0x0006778C
		public void Update(SamplePlayerUpdateParameters updateParams)
		{
			this.UpdateParams = updateParams;
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x00069598 File Offset: 0x00067798
		public void SetCurrentVolume(float currentVolume)
		{
			this.CurrentVolume = currentVolume;
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x000695A4 File Offset: 0x000677A4
		public ReadAction PreProcess(int bufferSize)
		{
			float num = (float)(this.pSampleFile.DataLength - 1);
			float num2 = (float)bufferSize;
			float num3 = this.UpdateParams.Pitch * num2;
			float num4 = this.CurrentSample + num3;
			ReadAction readAction = default(ReadAction);
			readAction.StartSample = this.CurrentSample;
			readAction.StartVolume = this.CurrentVolume;
			readAction.EndVolume = this.UpdateParams.Volume;
			readAction.pSamplePlayer = this;
			this.CurrentVolume = this.UpdateParams.Volume;
			if (num4 > num)
			{
				readAction.EndSample = num;
				this.CurrentSample = 0f;
				readAction.NumberToRead = (int)((readAction.EndSample - readAction.StartSample) / this.UpdateParams.Pitch);
				bufferSize -= readAction.NumberToRead;
				return readAction;
			}
			readAction.EndSample = num4;
			readAction.NumberToRead = bufferSize;
			this.CurrentSample = num4;
			bufferSize = 0;
			return readAction;
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x00069690 File Offset: 0x00067890
		public void PostProcess(ReadAction entry, float[] outBuffer)
		{
			float num = (float)entry.NumberToRead;
			float num2 = 1f / num;
			if (this.State == SamplePlayer.eSamplePlayerState.Playing)
			{
				float num3 = entry.StartSample;
				float num4 = entry.StartVolume;
				float num5 = entry.EndSample - entry.StartSample;
				float num6 = (entry.EndVolume - entry.StartVolume) * num2;
				float num7 = 0f;
				float[] pSamples = this.pSampleFile.pSamples;
				int num8 = entry.BufferWriteIndex;
				for (int i = 0; i < entry.NumberToRead; i++)
				{
					float num9 = num3 + num5 * num7;
					int num10 = (int)num9;
					float num11 = pSamples[num10];
					float num12 = pSamples[num10 + 1];
					float num13 = num9 - (float)num10;
					float num14 = Utils.Lerp(num11, num12, num13);
					num14 *= num4;
					outBuffer[num8] = outBuffer[num8] * this.UpdateParams.DuckScale + num14;
					num8++;
					num7 += num2;
					num4 += num6;
				}
			}
		}

		// Token: 0x04000EB0 RID: 3760
		private SampleFile pSampleFile;

		// Token: 0x04000EB1 RID: 3761
		private SamplePlayerUpdateParameters UpdateParams;

		// Token: 0x04000EB2 RID: 3762
		private float CurrentSample;

		// Token: 0x04000EB3 RID: 3763
		private float CurrentVolume;

		// Token: 0x04000EB4 RID: 3764
		private SamplePlayer.eSamplePlayerState State;

		// Token: 0x020002FC RID: 764
		private enum eSamplePlayerState
		{
			// Token: 0x04000EB6 RID: 3766
			Invalid,
			// Token: 0x04000EB7 RID: 3767
			Playing,
			// Token: 0x04000EB8 RID: 3768
			Paused,
			// Token: 0x04000EB9 RID: 3769
			Finished
		}
	}
}
