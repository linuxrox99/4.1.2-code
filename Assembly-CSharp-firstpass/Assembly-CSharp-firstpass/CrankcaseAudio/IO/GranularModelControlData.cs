using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x020002D0 RID: 720
	public class GranularModelControlData : ISerializable
	{
		// Token: 0x0600159D RID: 5533 RVA: 0x00065138 File Offset: 0x00063338
		public uint GetSize()
		{
			return 72U;
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x0006513C File Offset: 0x0006333C
		public void Deserialize(BinaryReader reader)
		{
			this.EndianStatus = reader.ReadUInt16(2);
			this.MasterVolume = reader.ReadSingle();
			this.AccelVolume_Off = reader.ReadSingle();
			this.AccelVolume_On = reader.ReadSingle();
			this.GrainWidth = reader.ReadInt32();
			this.RPMSmoothness = reader.ReadSingle();
			this.VolumeSmoothness = reader.ReadSingle();
			this.CrossfadeDuration = reader.ReadInt32();
			this.RandomizationType = reader.ReadInt32();
			this.MaxPatternLength = reader.ReadInt32();
			this.MinPatternLength = reader.ReadInt32();
			this.PatternOscilation = reader.ReadInt32();
			this.LowPassEnabled = reader.ReadBoolean(3);
			this.HarmonicToTrack = reader.ReadInt32();
			this.QFactor = reader.ReadSingle();
			this.FilterDepth = reader.ReadSingle();
			this.CombFilterDepth = reader.ReadSingle();
			this.CombFilterOctave = reader.ReadSingle();
		}

		// Token: 0x04000D9E RID: 3486
		public ushort EndianStatus;

		// Token: 0x04000D9F RID: 3487
		public float MasterVolume;

		// Token: 0x04000DA0 RID: 3488
		public float AccelVolume_Off;

		// Token: 0x04000DA1 RID: 3489
		public float AccelVolume_On;

		// Token: 0x04000DA2 RID: 3490
		public int GrainWidth;

		// Token: 0x04000DA3 RID: 3491
		public float RPMSmoothness;

		// Token: 0x04000DA4 RID: 3492
		public float VolumeSmoothness;

		// Token: 0x04000DA5 RID: 3493
		public int CrossfadeDuration;

		// Token: 0x04000DA6 RID: 3494
		public int RandomizationType;

		// Token: 0x04000DA7 RID: 3495
		public int MaxPatternLength;

		// Token: 0x04000DA8 RID: 3496
		public int MinPatternLength;

		// Token: 0x04000DA9 RID: 3497
		public int PatternOscilation;

		// Token: 0x04000DAA RID: 3498
		public bool LowPassEnabled;

		// Token: 0x04000DAB RID: 3499
		public int HarmonicToTrack;

		// Token: 0x04000DAC RID: 3500
		public float QFactor;

		// Token: 0x04000DAD RID: 3501
		public float FilterDepth;

		// Token: 0x04000DAE RID: 3502
		public float CombFilterDepth;

		// Token: 0x04000DAF RID: 3503
		public float CombFilterOctave;
	}
}
