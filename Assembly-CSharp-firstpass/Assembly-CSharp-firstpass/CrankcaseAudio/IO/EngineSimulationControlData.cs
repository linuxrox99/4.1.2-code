using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x020002CC RID: 716
	public class EngineSimulationControlData : ISerializable
	{
		// Token: 0x06001591 RID: 5521 RVA: 0x00064D08 File Offset: 0x00062F08
		public uint GetSize()
		{
			return 68U;
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x00064D0C File Offset: 0x00062F0C
		public void Deserialize(BinaryReader reader)
		{
			this.EndianStatus = reader.ReadUInt16(2);
			this.UpShiftDuration = reader.ReadSingle();
			this.UpShiftAttackDuration = reader.ReadSingle();
			this.UpShiftAttackVolumeSpike = reader.ReadSingle();
			this.UpShiftAttackRPM = reader.ReadSingle();
			this.UpShiftAttackThrottleTime = reader.ReadSingle();
			this.UpShiftWobbleEnabled = reader.ReadBoolean(3);
			this.UpShiftWobblePitchFreq = reader.ReadSingle();
			this.UpShiftWobblePitchAmp = reader.ReadSingle();
			this.UpShiftWobbleVolFreq = reader.ReadSingle();
			this.UpShiftWobbleVolAmp = reader.ReadSingle();
			this.UpShiftWobbleDuration = reader.ReadSingle();
			this.DownShiftDuration = reader.ReadSingle();
			this.PopDuration = reader.ReadSingle();
			this.ClutchRPMSpike = reader.ReadSingle();
			this.ClutchRPMSpikeDuration = reader.ReadSingle();
			this.ClutchRPMMergeTime = reader.ReadSingle();
		}

		// Token: 0x04000D73 RID: 3443
		public ushort EndianStatus;

		// Token: 0x04000D74 RID: 3444
		public float UpShiftDuration;

		// Token: 0x04000D75 RID: 3445
		public float UpShiftAttackDuration;

		// Token: 0x04000D76 RID: 3446
		public float UpShiftAttackVolumeSpike;

		// Token: 0x04000D77 RID: 3447
		public float UpShiftAttackRPM;

		// Token: 0x04000D78 RID: 3448
		public float UpShiftAttackThrottleTime;

		// Token: 0x04000D79 RID: 3449
		public bool UpShiftWobbleEnabled;

		// Token: 0x04000D7A RID: 3450
		public float UpShiftWobblePitchFreq;

		// Token: 0x04000D7B RID: 3451
		public float UpShiftWobblePitchAmp;

		// Token: 0x04000D7C RID: 3452
		public float UpShiftWobbleVolFreq;

		// Token: 0x04000D7D RID: 3453
		public float UpShiftWobbleVolAmp;

		// Token: 0x04000D7E RID: 3454
		public float UpShiftWobbleDuration;

		// Token: 0x04000D7F RID: 3455
		public float DownShiftDuration;

		// Token: 0x04000D80 RID: 3456
		public float PopDuration;

		// Token: 0x04000D81 RID: 3457
		public float ClutchRPMSpike;

		// Token: 0x04000D82 RID: 3458
		public float ClutchRPMSpikeDuration;

		// Token: 0x04000D83 RID: 3459
		public float ClutchRPMMergeTime;
	}
}
