using System;
using System.Collections.Generic;
using CrankcaseAudio.IO;

namespace CrankcaseAudio
{
	// Token: 0x020002E3 RID: 739
	public class AccelDecelModel
	{
		// Token: 0x060015F1 RID: 5617 RVA: 0x00066398 File Offset: 0x00064598
		public AccelDecelModel(AccelDecelModelFileHeader file, bool enableDecel = true)
		{
			this.LocalData = file;
			this.SampleRate = this.LocalData.AccelRamp.SamplingRate;
			this.DecelEnabled = enableDecel;
			for (int i = 0; i < 2; i++)
			{
				this.CurrentGrains[i] = GrainPlayerState.Default;
				this.CrossfadeGrains[i] = GrainPlayerState.Default;
			}
			this.Init(enableDecel);
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x0006647C File Offset: 0x0006467C
		private void Init(bool enableDecel = true)
		{
			this.ModelControlData = this.LocalData.mModelControlData;
			this.CrossfadeDuration = (float)this.LocalData.AccelRamp.ControlData.CrossfadeDuration;
			this.CurrentGrains[0].Init(this.LocalData.AccelRamp.pGrains[0], this.LocalData.AccelRamp, this.ModelControlData);
			float centreFrequency = this.CurrentGrains[0].GetCentreFrequency();
			this.UpdateParams.Frequency = centreFrequency;
			this.UpdateParams.Volume = 0f;
			this.TargetNumberOfSamples = this.CurrentGrains[0].GetTargetNumberOfSamples();
			this.DecelEnabled = this.LocalData.DecelRamp != null && enableDecel;
			if (this.DecelEnabled)
			{
				GrainHeader grainHeader = this.LocalData.DecelRamp.BinarySearchForGrainDecel(centreFrequency, this.ModelControlData.GrainWidth);
				this.CurrentGrains[1].Init(grainHeader, this.LocalData.DecelRamp, this.ModelControlData);
				this.TargetNumberOfSamples = (float)Math.Round((double)(this.SampleRate / centreFrequency));
				this.CurrentGrains[1].Shift((int)grainHeader.Index, GrainPlayerState.WalkState.eStay, this.ModelControlData.GrainWidth, centreFrequency, this.TargetNumberOfSamples);
			}
			if (this.LocalData.IdleSampleFile != null)
			{
				SamplePlayerUpdateParameters @default = SamplePlayerUpdateParameters.Default;
				this.IdlePlayer.Init(this.LocalData.IdleSampleFile, @default, true);
				this.IdlePlayer.Play();
			}
			this.UpdatePlayerVolumes(centreFrequency);
			this.mStartMixRatios = this.mTargetMixRatios;
			this.mCurrentMixRatios = this.mTargetMixRatios;
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x0006662C File Offset: 0x0006482C
		public void Update(AccelDecelModelUpdateParams updateParams)
		{
			this.UpdateParams = updateParams;
			this.UpdateParams.Frequency = Utils.Clamp(this.UpdateParams.Frequency, this.LocalData.AccelRamp.MaxFrequency, this.LocalData.AccelRamp.MinFrequency);
			this.TargetNumberOfSamples = (float)Math.Round((double)(this.SampleRate / this.UpdateParams.Frequency));
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x0006669C File Offset: 0x0006489C
		public void Write(float[] outBuffer, int size)
		{
			this.GrainReadActionQueue.Clear();
			this.PreProcess(size);
			this.PostProcess(outBuffer, size);
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x000666B8 File Offset: 0x000648B8
		private void PostProcess(float[] outBuffer, int size)
		{
			int num = 0;
			if (this.GrainReadActionQueue.Count == 0 && this.ReadActionQueue.Count == 0)
			{
				return;
			}
			float[] array = new float[40];
			int num2 = 0;
			while (this.GrainReadActionQueue.Count > 0)
			{
				GrainReadAction grainReadAction = this.GrainReadActionQueue.Dequeue();
				GrainReadAction grainReadAction2 = default(GrainReadAction);
				if (this.DecelEnabled)
				{
					grainReadAction2 = this.GrainReadActionQueue.Dequeue();
				}
				this.UpdatePlayerVolumes(grainReadAction.GrainCentreFrequency);
				this.mStartMixRatios = this.mCurrentMixRatios;
				if (grainReadAction.State == GrainReadAction.GrainReadState.ePlaying)
				{
					int num3;
					if (this.DecelEnabled)
					{
						num3 = this.PlayNormal_Both(grainReadAction, grainReadAction2, num, size, outBuffer);
					}
					else
					{
						num3 = this.PlayNormal(grainReadAction, num, size, outBuffer, 0);
					}
					size -= num3;
					num += num3;
				}
				else
				{
					if (grainReadAction.State == GrainReadAction.GrainReadState.eFadingOut)
					{
						num2 = 0;
						num2 += this.CrossFade(grainReadAction, 0, array.Length, array, 0);
						grainReadAction = this.GrainReadActionQueue.Dequeue();
						if (this.DecelEnabled)
						{
							this.CrossFade(grainReadAction2, num, size, outBuffer, 1);
							grainReadAction2 = this.GrainReadActionQueue.Dequeue();
						}
					}
					int num4 = this.CrossFade(grainReadAction, 0, array.Length - num2, array, 0);
					if (this.DecelEnabled)
					{
						this.CrossFade(grainReadAction2, num, size, outBuffer, 1);
						float num5 = 0f;
						float num6 = 1f / (float)num2;
						float num7 = this.mStartMixRatios.AccelRatio;
						float num8 = (this.mTargetMixRatios.AccelRatio - this.mStartMixRatios.AccelRatio) * num6;
						float num9 = this.mStartMixRatios.FilteredAccelRatio;
						float num10 = (this.mTargetMixRatios.FilteredAccelRatio - this.mStartMixRatios.FilteredAccelRatio) * num6;
						float num11 = this.ModelControlData.MasterVolume * this.UpdateParams.Volume;
						int i = 0;
						while (i < num2)
						{
							outBuffer[num + i] += num11 * array[i] * (num7 * this.ModelControlData.AccelVolume_On + num9 * this.ModelControlData.AccelVolume_Off);
							num7 += num8;
							num9 += num10;
							i++;
							num5 += num6;
						}
					}
					else
					{
						float num12 = 0f;
						float num13 = 1f / (float)num2;
						float num14 = this.mStartMixRatios.AccelRatio;
						float num15 = (this.mTargetMixRatios.AccelRatio - this.mStartMixRatios.AccelRatio) * num13;
						float num16 = this.mStartMixRatios.FilteredAccelRatio;
						float num17 = (this.mTargetMixRatios.FilteredAccelRatio - this.mStartMixRatios.FilteredAccelRatio) * num13;
						float num18 = this.ModelControlData.MasterVolume * this.UpdateParams.Volume;
						int j = 0;
						while (j < num2)
						{
							outBuffer[num + j] = num18 * array[j] * (num14 * this.ModelControlData.AccelVolume_On + num16 * this.ModelControlData.AccelVolume_Off);
							num14 += num15;
							num16 += num17;
							j++;
							num12 += num13;
						}
					}
					this.mCurrentMixRatios = this.mTargetMixRatios;
					size -= num4;
					num += num4;
				}
			}
			while (this.ReadActionQueue.Count > 0)
			{
				ReadAction readAction = this.ReadActionQueue.Dequeue();
				readAction.pSamplePlayer.PostProcess(readAction, outBuffer);
			}
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x00066A14 File Offset: 0x00064C14
		private int CrossFade(GrainReadAction entry, int writeIndex, int size, float[] nextToWrite, int grainPlayerType)
		{
			float num = entry.PitchedSize();
			int num2 = (int)num;
			float[] array = ((grainPlayerType != 0) ? this.LocalData.DecelRamp.pSampleFile.pSamples : this.LocalData.AccelRamp.pSampleFile.pSamples);
			float num3 = entry.EndSample - entry.StartSample;
			float num4 = 1f / this.CrossfadeDuration;
			float num5 = 1f / num;
			float num6 = 0f;
			float num7 = this.mStartMixRatios.AccelRatio;
			float num8 = (this.mTargetMixRatios.AccelRatio - this.mStartMixRatios.AccelRatio) * num5;
			float num9 = 0f;
			float num10 = 0f;
			float num11 = 1f;
			float num12 = 1f;
			float num13 = this.ModelControlData.MasterVolume * this.UpdateParams.Volume;
			if (grainPlayerType == 1)
			{
				num12 = this.ModelControlData.DecelVolume_Off;
				num11 = this.ModelControlData.DecelVolume_On;
				num9 = this.mStartMixRatios.DecelRampRatio;
				num10 = (this.mTargetMixRatios.DecelRampRatio - this.mStartMixRatios.DecelRampRatio) * num5;
			}
			float num14 = 0f;
			int i = 0;
			while (i < num2)
			{
				float num15 = num6 * num + entry.StartingCrossfadeProgress;
				float num16 = num3 * num6 + entry.StartSample;
				float num17 = ((entry.State != GrainReadAction.GrainReadState.eFadingOut) ? num15 : (this.CrossfadeDuration - num15));
				num17 *= num4;
				int num18 = (int)num16;
				float num19 = array[num18];
				float num20 = array[num18 + 1];
				float num21 = num16 - (float)num18;
				float num22 = Utils.Lerp(num19, num20, num21);
				num22 *= num17;
				if (grainPlayerType == 1)
				{
					num22 = num13 * num22 * (num7 * num11 + num9 * num12);
					num7 += num8;
					num9 += num10;
				}
				int num23 = writeIndex + i;
				if (entry.State == GrainReadAction.GrainReadState.eFadingOut)
				{
					nextToWrite[num23] = num22;
				}
				else
				{
					nextToWrite[num23] += num22;
				}
				num6 += num5;
				i++;
				num14 += 1f;
			}
			this.mCurrentMixRatios = this.mTargetMixRatios;
			return num2;
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x00066C3C File Offset: 0x00064E3C
		private int PlayNormal(GrainReadAction entry, int nextToWrite, int size, float[] outBuffer, int grainPlayerType)
		{
			float num = entry.PitchedSize();
			int num2 = (int)Math.Round((double)num);
			this.mCurrentMixRatios = this.mStartMixRatios;
			float[] array = ((grainPlayerType != 0) ? this.LocalData.DecelRamp.pSampleFile.pSamples : this.LocalData.AccelRamp.pSampleFile.pSamples);
			float num3 = 1f / num;
			float startSample = entry.StartSample;
			float num4 = entry.EndSample - entry.StartSample;
			float num5 = this.ModelControlData.MasterVolume * this.UpdateParams.Volume;
			float num6 = this.mStartMixRatios.AccelRatio;
			float num7 = (this.mTargetMixRatios.AccelRatio - this.mStartMixRatios.AccelRatio) * num3;
			float num8;
			float num9;
			float num10;
			float num11;
			if (grainPlayerType == 0)
			{
				num8 = this.ModelControlData.AccelVolume_Off;
				num9 = this.ModelControlData.AccelVolume_On;
				num10 = this.mStartMixRatios.FilteredAccelRatio;
				num11 = (this.mTargetMixRatios.FilteredAccelRatio - this.mStartMixRatios.FilteredAccelRatio) * num3;
			}
			else
			{
				num8 = this.ModelControlData.DecelVolume_Off;
				num9 = this.ModelControlData.DecelVolume_On;
				num10 = this.mStartMixRatios.DecelRampRatio;
				num11 = (this.mTargetMixRatios.DecelRampRatio - this.mStartMixRatios.DecelRampRatio) * num3;
			}
			float num12 = 0f;
			for (int i = 0; i < num2; i++)
			{
				float num13 = startSample + num4 * num12;
				int num14 = (int)num13;
				float num15 = array[num14];
				float num16 = array[num14 + 1];
				float num17 = num13 - (float)num14;
				num15 = Utils.Lerp(num15, num16, num17);
				num15 = num5 * num15 * (num6 * num9 + num10 * num8);
				outBuffer[nextToWrite++] = num15;
				num12 += num3;
				num10 += num11;
				num6 += num7;
			}
			this.mCurrentMixRatios = this.mTargetMixRatios;
			return num2;
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00066E2C File Offset: 0x0006502C
		private int PlayNormal_Both(GrainReadAction accelEntry, GrainReadAction decelEntry, int nextToWrite, int size, float[] outBuffer)
		{
			float num = accelEntry.PitchedSize();
			int num2 = (int)Math.Round((double)num);
			this.mCurrentMixRatios = this.mStartMixRatios;
			float[] pSamples = this.LocalData.AccelRamp.pSampleFile.pSamples;
			float[] pSamples2 = this.LocalData.DecelRamp.pSampleFile.pSamples;
			float num3 = 1f / num;
			float startSample = accelEntry.StartSample;
			float num4 = accelEntry.EndSample - accelEntry.StartSample;
			float startSample2 = decelEntry.StartSample;
			float num5 = decelEntry.EndSample - decelEntry.StartSample;
			float num6 = this.ModelControlData.MasterVolume * this.UpdateParams.Volume;
			float num7 = this.mStartMixRatios.AccelRatio;
			float num8 = (this.mTargetMixRatios.AccelRatio - this.mStartMixRatios.AccelRatio) * num3;
			float num9 = this.mStartMixRatios.FilteredAccelRatio;
			float num10 = (this.mTargetMixRatios.FilteredAccelRatio - this.mStartMixRatios.FilteredAccelRatio) * num3;
			float num11 = this.mStartMixRatios.DecelRampRatio;
			float num12 = (this.mTargetMixRatios.DecelRampRatio - this.mStartMixRatios.DecelRampRatio) * num3;
			float num13 = 0f;
			for (int i = 0; i < num2; i++)
			{
				float num14 = startSample + num4 * num13;
				float num15 = startSample2 + num5 * num13;
				int num16 = (int)num14;
				int num17 = (int)num15;
				float num18 = Utils.Lerp(pSamples[num16], pSamples[num16 + 1], num14 - (float)num16);
				float num19 = Utils.Lerp(pSamples2[num17], pSamples2[num17 + 1], num15 - (float)num17);
				num18 *= num7 * this.ModelControlData.AccelVolume_On + num9 * this.ModelControlData.AccelVolume_Off;
				num19 *= num7 * this.ModelControlData.DecelVolume_On + num11 * this.ModelControlData.DecelVolume_Off;
				outBuffer[nextToWrite++] = num6 * (num18 + num19);
				num13 += num3;
				num9 += num10;
				num11 += num12;
				num7 += num8;
			}
			this.mCurrentMixRatios = this.mTargetMixRatios;
			return num2;
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x0006703C File Offset: 0x0006523C
		private void PreProcess(int bufferSize)
		{
			float num = (float)bufferSize;
			float[] array = new float[] { -1f, -1f };
			bool flag = true;
			while (flag)
			{
				if (this.State == GrainPlayerState.GrainState.Playing)
				{
					GrainReadAction readUntilCrossfade = this.CurrentGrains[0].GetReadUntilCrossfade(num);
					this.GrainReadActionQueue.Enqueue(readUntilCrossfade);
					if (this.DecelEnabled)
					{
						GrainReadAction readUntilCrossfade2 = this.CurrentGrains[1].GetReadUntilCrossfade(num);
						this.GrainReadActionQueue.Enqueue(readUntilCrossfade2);
					}
					if (readUntilCrossfade.wasCapped)
					{
						break;
					}
					float[] array2 = new float[2];
					array2[0] = this.CurrentGrains[0].GetGrain().OffsetIntoWav + (float)this.CurrentGrains[0].GetGrain().SizeOfGrain;
					if (this.DecelEnabled)
					{
						array2[1] = this.CurrentGrains[1].GetGrain().OffsetIntoWav + (float)this.CurrentGrains[1].GetGrain().SizeOfGrain;
					}
					num -= readUntilCrossfade.NumberToRead;
					this.CrossfadeGrains[0] = this.CurrentGrains[0];
					if (this.DecelEnabled)
					{
						this.CrossfadeGrains[1] = this.CurrentGrains[1];
					}
					this.ProcessNextGrain();
					this.CrossfadeGrains[0].PreCrossfadeSetup();
					if (this.DecelEnabled)
					{
						this.CrossfadeGrains[1].PreCrossfadeSetup();
					}
					this.CurrentCrossfadeLocation = 0f;
				}
				this.State = GrainPlayerState.GrainState.Crossfading;
				GrainReadAction readUntilEndOfGrain = this.CurrentGrains[0].GetReadUntilEndOfGrain(num);
				readUntilEndOfGrain.State = GrainReadAction.GrainReadState.eFadingOut;
				GrainReadAction readUntilEndOfGrain2 = this.CrossfadeGrains[0].GetReadUntilEndOfGrain(num);
				readUntilEndOfGrain2.State = GrainReadAction.GrainReadState.eFadingIn;
				readUntilEndOfGrain.StartingCrossfadeProgress = this.CurrentCrossfadeLocation;
				readUntilEndOfGrain2.StartingCrossfadeProgress = this.CurrentCrossfadeLocation;
				GrainReadAction grainReadAction = GrainReadAction.Default;
				GrainReadAction grainReadAction2 = GrainReadAction.Default;
				if (this.DecelEnabled)
				{
					grainReadAction = this.CurrentGrains[1].GetReadUntilEndOfGrain(num);
					grainReadAction.State = GrainReadAction.GrainReadState.eFadingOut;
					grainReadAction2 = this.CrossfadeGrains[1].GetReadUntilEndOfGrain(num);
					grainReadAction2.State = GrainReadAction.GrainReadState.eFadingIn;
					grainReadAction.StartingCrossfadeProgress = this.CurrentCrossfadeLocation;
					grainReadAction2.StartingCrossfadeProgress = this.CurrentCrossfadeLocation;
				}
				if (!this.DecelEnabled)
				{
					this.GrainReadActionQueue.Enqueue(readUntilEndOfGrain);
					this.GrainReadActionQueue.Enqueue(readUntilEndOfGrain2);
				}
				else
				{
					this.GrainReadActionQueue.Enqueue(readUntilEndOfGrain);
					this.GrainReadActionQueue.Enqueue(grainReadAction);
					this.GrainReadActionQueue.Enqueue(readUntilEndOfGrain2);
					this.GrainReadActionQueue.Enqueue(grainReadAction2);
				}
				if (readUntilEndOfGrain.wasCapped)
				{
					this.CurrentCrossfadeLocation += readUntilEndOfGrain.PitchedSize();
					break;
				}
				array[0] = readUntilEndOfGrain2.StartSample;
				if (this.DecelEnabled)
				{
					array[1] = grainReadAction2.StartSample;
				}
				num -= readUntilEndOfGrain2.PitchedSize();
				this.CrossfadeGrains[0].PostCrossfadeSetup();
				this.CurrentGrains[0] = this.CrossfadeGrains[0];
				if (this.DecelEnabled)
				{
					this.CrossfadeGrains[1].PostCrossfadeSetup();
					this.CurrentGrains[1] = this.CrossfadeGrains[1];
				}
				this.State = GrainPlayerState.GrainState.Playing;
			}
			this.PreProcessSweeteners(bufferSize);
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x000673D8 File Offset: 0x000655D8
		private void ProcessNextGrain()
		{
			if (this.UpdateParams.Frequency == this.CurrentGrains[0].GetCentreFrequency())
			{
				this.CrossfadeGrains[0].PlayAdjacentGrain(this.UpdateParams.Frequency, this.TargetNumberOfSamples);
				if (this.DecelEnabled)
				{
					this.CrossfadeGrains[1].PlayAdjacentGrain(this.UpdateParams.Frequency, this.TargetNumberOfSamples);
				}
			}
			else
			{
				int centreIndex = this.CurrentGrains[0].GetCentreIndex();
				float num = Utils.Smooth(this.UpdateParams.Frequency, this.CurrentGrains[0].GetCentreFrequency(), this.ModelControlData.RPMSmoothness);
				float num2 = (float)Math.Round((double)(this.SampleRate / num));
				GrainHeader grainHeader = this.LocalData.AccelRamp.BinarySearchForGrainAccel(num, this.ModelControlData.GrainWidth);
				int num3 = 1;
				int num4 = this.LocalData.AccelRamp.NumberOfGrains - 1 - this.ModelControlData.GrainWidth;
				int grainWidth = this.ModelControlData.GrainWidth;
				if ((int)grainHeader.Index == centreIndex)
				{
					GrainPlayerState.WalkState walkState;
					if (this.UpdateParams.Frequency > num)
					{
						if (centreIndex == num4 || this.LocalData.AccelRamp.pGrains[centreIndex + num3].Frequency > this.UpdateParams.Frequency)
						{
							walkState = GrainPlayerState.WalkState.eStay;
						}
						else
						{
							walkState = GrainPlayerState.WalkState.eUp;
						}
					}
					else if (centreIndex != grainWidth && this.LocalData.AccelRamp.pGrains[centreIndex - num3].Frequency > this.UpdateParams.Frequency)
					{
						walkState = GrainPlayerState.WalkState.eDown;
					}
					else
					{
						walkState = GrainPlayerState.WalkState.eStay;
					}
					switch (walkState)
					{
					case GrainPlayerState.WalkState.eUp:
					{
						int num5 = centreIndex + num3;
						this.CrossfadeGrains[0].Shift(num5, walkState, this.ModelControlData.GrainWidth, num, num2);
						break;
					}
					case GrainPlayerState.WalkState.eDown:
					{
						int num6 = centreIndex - num3;
						this.CrossfadeGrains[0].Shift(num6, walkState, this.ModelControlData.GrainWidth, num, num2);
						break;
					}
					case GrainPlayerState.WalkState.eStay:
						this.CrossfadeGrains[0].PlayAdjacentGrain(num, num2);
						this.UpdateParams.Frequency = this.CrossfadeGrains[0].GetCentreFrequency();
						break;
					}
				}
				else
				{
					this.CrossfadeGrains[0].Shift((int)grainHeader.Index, GrainPlayerState.WalkState.eStay, this.ModelControlData.GrainWidth, num, num2);
				}
				if (this.DecelEnabled)
				{
					float centreFrequency = this.CrossfadeGrains[0].GetCentreFrequency();
					grainHeader = this.LocalData.DecelRamp.BinarySearchForGrainDecel(centreFrequency, this.ModelControlData.GrainWidth);
					if ((int)grainHeader.Index == this.CurrentGrains[1].GetCentreIndex())
					{
						this.CrossfadeGrains[1].PlayAdjacentGrain(this.CrossfadeGrains[0].GetCentreFrequency(), this.CrossfadeGrains[0].GetTargetNumberOfSamples());
					}
					else
					{
						GrainPlayerState.WalkState walkState2 = (((int)grainHeader.Index <= this.CurrentGrains[1].GetCentreIndex()) ? GrainPlayerState.WalkState.eUp : GrainPlayerState.WalkState.eDown);
						this.CrossfadeGrains[1].Shift((int)grainHeader.Index, walkState2, this.ModelControlData.GrainWidth, num, num2);
					}
				}
			}
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x00067748 File Offset: 0x00065948
		private void PreProcessSweeteners(int size)
		{
			if (this.IdlePlayer.IsPlaying() && this.mTargetMixRatios.IdleRatio > 0.001f)
			{
				SamplePlayerUpdateParameters @default = SamplePlayerUpdateParameters.Default;
				@default.Pitch = this.mTargetMixRatios.IdlePitch;
				@default.Volume = this.mTargetMixRatios.IdleRatio * this.ModelControlData.IdleVolume;
				@default.Volume *= this.ModelControlData.MasterVolume * this.UpdateParams.Volume;
				this.IdlePlayer.Update(@default);
				int num = size;
				int num2 = 0;
				do
				{
					ReadAction readAction = this.IdlePlayer.PreProcess(num);
					readAction.BufferWriteIndex = num2;
					num2 += readAction.NumberToRead;
					num -= readAction.NumberToRead;
					this.ReadActionQueue.Enqueue(readAction);
				}
				while (num > 0);
			}
			else
			{
				this.IdlePlayer.SetCurrentVolume(0f);
			}
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x00067838 File Offset: 0x00065A38
		private void UpdatePlayerVolumes(float targetFreq)
		{
			float num = 1f;
			float num2 = 1f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 1f;
			if (this.DecelEnabled)
			{
				float num6 = 0f;
				if (this.ModelControlData.IdleTechnique == 0)
				{
					num6 = this.LocalData.DecelRamp.MinFrequency;
				}
				else if (this.ModelControlData.IdleTechnique == 1)
				{
					num6 = this.ModelControlData.IdleRampIn * (this.LocalData.AccelRamp.MaxFrequency - this.LocalData.AccelRamp.MinFrequency) + this.LocalData.AccelRamp.MinFrequency;
				}
				if (targetFreq < num6 && this.LocalData.IdleSampleFile != null)
				{
					float num7 = (targetFreq - this.LocalData.AccelRamp.MinFrequency) / (num6 - this.LocalData.AccelRamp.MinFrequency);
					num3 = Curve.Convert(1f - num7, Curve.eCurveType.CURVE_TYPE_SINE);
					num2 = Curve.Convert(num7, Curve.eCurveType.CURVE_TYPE_SINE);
					num5 = num2;
					num4 = targetFreq / this.LocalData.AccelRamp.MinFrequency;
				}
			}
			float load = this.UpdateParams.Load;
			float num8 = 1f - this.UpdateParams.Load;
			this.mTargetMixRatios.AccelRatio = num * load;
			this.mTargetMixRatios.FilteredAccelRatio = num5 * num8;
			this.mTargetMixRatios.DecelRampRatio = num2 * num8;
			this.mTargetMixRatios.IdleRatio = num3 * num8;
			this.mTargetMixRatios.IdlePitch = num4;
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x060015FD RID: 5629 RVA: 0x000679C8 File Offset: 0x00065BC8
		// (set) Token: 0x060015FE RID: 5630 RVA: 0x000679D0 File Offset: 0x00065BD0
		public bool DecelEnabled { get; private set; }

		// Token: 0x04000E14 RID: 3604
		private const int eGrainPlayerAccel = 0;

		// Token: 0x04000E15 RID: 3605
		private const int eGrainPlayerDecel = 1;

		// Token: 0x04000E16 RID: 3606
		private const int eMaxNumberGrainPlayers = 2;

		// Token: 0x04000E17 RID: 3607
		private const int GrainPlayerQueueSize = 46;

		// Token: 0x04000E18 RID: 3608
		private AccelDecelModelUpdateParams UpdateParams;

		// Token: 0x04000E19 RID: 3609
		private AccelDecelModelControlData ModelControlData;

		// Token: 0x04000E1A RID: 3610
		private GrainPlayerState[] CurrentGrains = new GrainPlayerState[2];

		// Token: 0x04000E1B RID: 3611
		private GrainPlayerState[] CrossfadeGrains = new GrainPlayerState[2];

		// Token: 0x04000E1C RID: 3612
		private Queue<GrainReadAction> GrainReadActionQueue = new Queue<GrainReadAction>(46);

		// Token: 0x04000E1D RID: 3613
		private Queue<ReadAction> ReadActionQueue = new Queue<ReadAction>(5);

		// Token: 0x04000E1E RID: 3614
		private SamplePlayer IdlePlayer = new SamplePlayer();

		// Token: 0x04000E1F RID: 3615
		private SamplePlayer PopPlayer = new SamplePlayer();

		// Token: 0x04000E20 RID: 3616
		private GrainPlayerState.GrainState State;

		// Token: 0x04000E21 RID: 3617
		private float CrossfadeDuration;

		// Token: 0x04000E22 RID: 3618
		private float CurrentCrossfadeLocation;

		// Token: 0x04000E23 RID: 3619
		private float TargetNumberOfSamples;

		// Token: 0x04000E24 RID: 3620
		private float SampleRate;

		// Token: 0x04000E25 RID: 3621
		private MixRatios mStartMixRatios = MixRatios.Default;

		// Token: 0x04000E26 RID: 3622
		private MixRatios mCurrentMixRatios = MixRatios.Default;

		// Token: 0x04000E27 RID: 3623
		private MixRatios mTargetMixRatios = MixRatios.Default;

		// Token: 0x04000E28 RID: 3624
		private int mPopsStatus;

		// Token: 0x04000E29 RID: 3625
		private AccelDecelModelFileHeader LocalData;
	}
}
