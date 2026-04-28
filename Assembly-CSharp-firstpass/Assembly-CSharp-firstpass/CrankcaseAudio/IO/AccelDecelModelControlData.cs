using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x020002C8 RID: 712
	public class AccelDecelModelControlData : GranularModelControlData
	{
		// Token: 0x06001585 RID: 5509 RVA: 0x000649D8 File Offset: 0x00062BD8
		public new uint GetSize()
		{
			return 36U;
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x000649DC File Offset: 0x00062BDC
		public new void Deserialize(BinaryReader reader)
		{
			base.Deserialize(reader);
			this.DecelVolume_Off = reader.ReadSingle();
			this.DecelVolume_On = reader.ReadSingle();
			this.PopsEnabled = reader.ReadBoolean(3);
			this.PopsVolumeMax = reader.ReadSingle();
			this.PopsVolumeMin = reader.ReadSingle();
			this.PopsFreqMin = reader.ReadSingle();
			this.PopsFreqMax = reader.ReadSingle();
			this.PopsEngineDuck = reader.ReadSingle();
			this.PopRange = reader.ReadInt32();
			this.PopDuration = reader.ReadSingle();
			this.IdleVolume = reader.ReadSingle();
			this.IdleTechnique = reader.ReadInt32();
			this.IdleRampIn = reader.ReadSingle();
		}

		// Token: 0x04000D4E RID: 3406
		public const int IDLE_TECHNIQUE_COVERUP = 0;

		// Token: 0x04000D4F RID: 3407
		public const int IDLE_TECHNIQUE_RAMPIN = 1;

		// Token: 0x04000D50 RID: 3408
		public float DecelVolume_Off;

		// Token: 0x04000D51 RID: 3409
		public float DecelVolume_On;

		// Token: 0x04000D52 RID: 3410
		public bool PopsEnabled;

		// Token: 0x04000D53 RID: 3411
		public float PopsVolumeMax;

		// Token: 0x04000D54 RID: 3412
		public float PopsVolumeMin;

		// Token: 0x04000D55 RID: 3413
		public float PopsFreqMin;

		// Token: 0x04000D56 RID: 3414
		public float PopsFreqMax;

		// Token: 0x04000D57 RID: 3415
		public float PopsEngineDuck;

		// Token: 0x04000D58 RID: 3416
		public int PopRange;

		// Token: 0x04000D59 RID: 3417
		public float PopDuration;

		// Token: 0x04000D5A RID: 3418
		public float IdleVolume;

		// Token: 0x04000D5B RID: 3419
		public int IdleTechnique;

		// Token: 0x04000D5C RID: 3420
		public float IdleRampIn;
	}
}
