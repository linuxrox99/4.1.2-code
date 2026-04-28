using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x020002CD RID: 717
	public class GrainFileHeader : Container, ISerializable
	{
		// Token: 0x06001594 RID: 5524 RVA: 0x00064E34 File Offset: 0x00063034
		public uint GetSize()
		{
			return 144U;
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x00064E3C File Offset: 0x0006303C
		public void Deserialize(BinaryReader reader)
		{
			this.ID = reader.ReadID(1);
			this.EndianStatus = reader.ReadUInt16(0);
			this.Version = reader.ReadUInt32();
			this.MetaDataSize = reader.ReadUInt32();
			this.NumberOfGrains = reader.ReadInt32();
			this.RampType = (GrainFileHeader.eRampType)reader.ReadUInt32();
			this.MinFrequency = reader.ReadSingle();
			this.MaxFrequency = reader.ReadSingle();
			this.Duration = reader.ReadSingle();
			this.SamplingRate = reader.ReadSingle();
			this.ControlData.Deserialize(reader);
			this.pGrainsOffset = reader.ReadUInt32();
			this.pSampleFileOffset = reader.ReadUInt32();
			this.pGrains = new GrainHeader[this.NumberOfGrains];
			uint num = this.pGrainsOffset;
			for (int i = 0; i < this.NumberOfGrains; i++)
			{
				this.pGrains[i] = new GrainHeader();
				base.DeserializeChild(reader, num, this.pGrains[i]);
				num += this.pGrains[i].GetSize();
			}
			base.DeserializeChild(reader, this.pSampleFileOffset, this.pSampleFile);
			this.pad1 = reader.ReadBoolean(3);
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x00064F64 File Offset: 0x00063164
		public GrainHeader BinarySearchForGrainAccel(float freq, int grainWidth)
		{
			int i = grainWidth + 1;
			int num = this.NumberOfGrains - 1 - grainWidth;
			while (i <= num)
			{
				int num2 = (i + num) / 2;
				float frequency = this.pGrains[num2].Frequency;
				if (freq >= frequency)
				{
					if (num2 == num)
					{
						return this.pGrains[num];
					}
					float frequency2 = this.pGrains[num2 + 1].Frequency;
					if (frequency2 > freq)
					{
						return this.pGrains[num2];
					}
					i = num2 + 1;
				}
				else if (freq < frequency)
				{
					num = num2 - 1;
				}
			}
			return this.pGrains[i];
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x00064FF8 File Offset: 0x000631F8
		public GrainHeader BinarySearchForGrainDecel(float freq, int grainWidth)
		{
			int i = grainWidth + 1;
			int num = this.NumberOfGrains - 1 - grainWidth;
			while (i <= num)
			{
				int num2 = (i + num) / 2;
				float frequency = this.pGrains[num2].Frequency;
				if (freq >= frequency)
				{
					if (num2 == num)
					{
						return this.pGrains[i];
					}
					float frequency2 = this.pGrains[num2 - 1].Frequency;
					if (frequency2 > freq)
					{
						return this.pGrains[num2];
					}
					num = num2 - 1;
				}
				else if (freq < frequency)
				{
					i = num2 + 1;
				}
			}
			return this.pGrains[num];
		}

		// Token: 0x04000D84 RID: 3460
		public const int MAX_CROSSFADE_SIZE = 40;

		// Token: 0x04000D85 RID: 3461
		private const uint VERSION = 65536U;

		// Token: 0x04000D86 RID: 3462
		public char[] ID = new char[] { '0', '1', '2', '3', '4' };

		// Token: 0x04000D87 RID: 3463
		public ushort EndianStatus;

		// Token: 0x04000D88 RID: 3464
		public uint Version;

		// Token: 0x04000D89 RID: 3465
		public uint MetaDataSize;

		// Token: 0x04000D8A RID: 3466
		public int NumberOfGrains;

		// Token: 0x04000D8B RID: 3467
		public GrainFileHeader.eRampType RampType;

		// Token: 0x04000D8C RID: 3468
		public float MinFrequency;

		// Token: 0x04000D8D RID: 3469
		public float MaxFrequency;

		// Token: 0x04000D8E RID: 3470
		public float Duration;

		// Token: 0x04000D8F RID: 3471
		public float SamplingRate;

		// Token: 0x04000D90 RID: 3472
		public GranularModelControlData ControlData = new GranularModelControlData();

		// Token: 0x04000D91 RID: 3473
		public uint pGrainsOffset;

		// Token: 0x04000D92 RID: 3474
		public uint pSampleFileOffset;

		// Token: 0x04000D93 RID: 3475
		public GrainHeader[] pGrains = new GrainHeader[0];

		// Token: 0x04000D94 RID: 3476
		public SampleFile pSampleFile = new SampleFile();

		// Token: 0x04000D95 RID: 3477
		public bool pad1;

		// Token: 0x020002CE RID: 718
		public enum eRampType
		{
			// Token: 0x04000D97 RID: 3479
			eRampTypeAcceleration,
			// Token: 0x04000D98 RID: 3480
			eRampTypeDeceleration,
			// Token: 0x04000D99 RID: 3481
			eRampTypeTimeOffset
		}
	}
}
