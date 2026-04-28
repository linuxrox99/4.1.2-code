using System;

namespace CrankcaseAudio.ADPCM
{
	// Token: 0x020002DE RID: 734
	internal class ADPCMDecoder
	{
		// Token: 0x060015E6 RID: 5606 RVA: 0x00065FB4 File Offset: 0x000641B4
		public ADPCMDecoder()
		{
			this.Init();
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x0006600C File Offset: 0x0006420C
		public void Init()
		{
			this.currentFrameIndex = -1;
			for (int i = 0; i < this.SampleBuffer.Length; i++)
			{
				this.SampleBuffer[i] = 0f;
			}
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x00066048 File Offset: 0x00064248
		public float Read(int sampleIndex, byte[] data)
		{
			int num = sampleIndex / 64;
			if (num != this.currentFrameIndex && num * 34 < data.Length)
			{
				ArraySegment<byte> arraySegment = new ArraySegment<byte>(data, num * 34, 34);
				this.DecodeFrame(arraySegment, this.SampleBuffer, 0);
			}
			int num2 = sampleIndex % 64;
			return this.SampleBuffer[num2];
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x0006609C File Offset: 0x0006429C
		public float[] ReadAll(byte[] data, int numSamples)
		{
			int num = numSamples / 64;
			int num2 = num * 64;
			float[] array = new float[numSamples + 16];
			for (int i = 0; i < num; i++)
			{
				if (i * 34 < data.Length)
				{
					ArraySegment<byte> arraySegment = new ArraySegment<byte>(data, i * 34, 34);
					this.DecodeFrame(arraySegment, array, i * 64);
				}
			}
			for (int j = num2; j < numSamples; j++)
			{
				array[j] = this.Read(j, data);
			}
			return array;
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x0006611C File Offset: 0x0006431C
		public void ReadFrame(int frameIndex, byte[] data, float[] outBuffer, int outBufferOffset)
		{
			ArraySegment<byte> arraySegment = new ArraySegment<byte>(data, frameIndex * 34, 34);
			this.DecodeFrame(arraySegment, outBuffer, outBufferOffset);
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x00066144 File Offset: 0x00064344
		private void DecodeFrame(ArraySegment<byte> inputCompressedData, float[] outBuffer, int outBufferOffset)
		{
			ADPCMDecoder.Reader reader = new ADPCMDecoder.Reader
			{
				segment = inputCompressedData
			};
			ADPCMDecoder.EncodingStructure encodingStructure = default(ADPCMDecoder.EncodingStructure);
			byte b = reader.Next();
			byte b2 = reader.Next();
			ushort num = (ushort)(((int)b << 8) | (int)b2);
			ushort num2 = num & 65408;
			if ((num2 & 32768) != 0)
			{
				encodingStructure.predictedSample = -65536 | (int)num2;
			}
			else
			{
				encodingStructure.predictedSample = (int)num2;
			}
			encodingStructure.stepIndex = (int)(num & 127);
			for (int i = 0; i < 64; i += 2)
			{
				byte b3 = reader.Next();
				byte b4 = b3 & 15;
				byte b5 = (byte)(b3 >> 4);
				short num3 = this.DecodeSample(ref encodingStructure, b4);
				short num4 = this.DecodeSample(ref encodingStructure, b5);
				outBuffer[outBufferOffset++] = (float)num3 / 32767f;
				outBuffer[outBufferOffset++] = (float)num4 / 32767f;
			}
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x00066234 File Offset: 0x00064434
		private short DecodeSample(ref ADPCMDecoder.EncodingStructure encoder, byte nibble)
		{
			int num = (int)(nibble & 7);
			int num2 = ADPCMDecoder.stepsizeTable[encoder.stepIndex];
			if ((nibble & 4) != 0)
			{
				num += num2;
			}
			if ((nibble & 2) != 0)
			{
				num += num2 >> 1;
			}
			if ((nibble & 1) != 0)
			{
				num += num2 >> 2;
			}
			num += num2 >> 3;
			if ((nibble & 8) != 0)
			{
				num = -num;
			}
			int num3 = encoder.predictedSample;
			num3 += num;
			if (num3 > 32767)
			{
				num3 = 32767;
			}
			else if (num3 < -32768)
			{
				num3 = -32768;
			}
			encoder.predictedSample = num3;
			encoder.stepIndex += ADPCMDecoder.indexTable[(int)nibble];
			if (encoder.stepIndex < 0)
			{
				encoder.stepIndex = 0;
			}
			else if (encoder.stepIndex > 88)
			{
				encoder.stepIndex = 88;
			}
			return (short)num3;
		}

		// Token: 0x04000DFF RID: 3583
		public const int FRAME_SIZE = 34;

		// Token: 0x04000E00 RID: 3584
		public const int SAMPLE_PER_FRAME = 64;

		// Token: 0x04000E01 RID: 3585
		private static int[] indexTable = new int[]
		{
			-1, -1, -1, -1, 2, 4, 6, 8, -1, -1,
			-1, -1, 2, 4, 6, 8
		};

		// Token: 0x04000E02 RID: 3586
		private static int[] stepsizeTable = new int[]
		{
			7, 8, 9, 10, 11, 12, 13, 14, 16, 17,
			19, 21, 23, 25, 28, 31, 34, 37, 41, 45,
			50, 55, 60, 66, 73, 80, 88, 97, 107, 118,
			130, 143, 157, 173, 190, 209, 230, 253, 279, 307,
			337, 371, 408, 449, 494, 544, 598, 658, 724, 796,
			876, 963, 1060, 1166, 1282, 1411, 1552, 1707, 1878, 2066,
			2272, 2499, 2749, 3024, 3327, 3660, 4026, 4428, 4871, 5358,
			5894, 6484, 7132, 7845, 8630, 9493, 10442, 11487, 12635, 13899,
			15289, 16818, 18500, 20350, 22385, 24623, 27086, 29794, 32767
		};

		// Token: 0x04000E03 RID: 3587
		private float[] SampleBuffer = new float[64];

		// Token: 0x04000E04 RID: 3588
		private int currentFrameIndex;

		// Token: 0x020002DF RID: 735
		private struct EncodingStructure
		{
			// Token: 0x04000E05 RID: 3589
			public int stepIndex;

			// Token: 0x04000E06 RID: 3590
			public int predictedSample;
		}

		// Token: 0x020002E0 RID: 736
		private struct Reader
		{
			// Token: 0x060015EE RID: 5614 RVA: 0x00066308 File Offset: 0x00064508
			public byte Next()
			{
				byte b = this.segment.Array[this.segment.Offset + this.index];
				this.index++;
				return b;
			}

			// Token: 0x04000E07 RID: 3591
			public ArraySegment<byte> segment;

			// Token: 0x04000E08 RID: 3592
			public int index;
		}
	}
}
