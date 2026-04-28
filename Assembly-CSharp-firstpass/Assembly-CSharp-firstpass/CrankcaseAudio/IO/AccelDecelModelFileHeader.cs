using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x020002C9 RID: 713
	public class AccelDecelModelFileHeader : Container, ISerializable
	{
		// Token: 0x06001587 RID: 5511 RVA: 0x00064A90 File Offset: 0x00062C90
		public AccelDecelModelFileHeader()
		{
			this.AccelRampOffset = 0U;
			this.DecelRampOffset = 0U;
			this.IdleSampleFileOffset = 0U;
			this.PopsSampleBankOffset = 0U;
			this.MetaDataSize = 0U;
			this.EndianStatus = 1;
			this.Version = 0U;
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x00064B0C File Offset: 0x00062D0C
		public uint GetSize()
		{
			return 304U;
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x00064B14 File Offset: 0x00062D14
		public void Deserialize(BinaryReader reader)
		{
			long position = reader.BaseStream.Position;
			this.ID = reader.ReadID(3);
			this.Version = reader.ReadUInt32();
			this.MetaDataSize = reader.ReadUInt32();
			this.mVehiclePhysicsControlData.Deserialize(reader);
			this.mEngineSimulationControlData.Deserialize(reader);
			this.mModelControlData.Deserialize(reader);
			this.EndianStatus = reader.ReadUInt16(2);
			this.AccelRampOffset = reader.ReadUInt32();
			this.DecelRampOffset = reader.ReadUInt32();
			this.IdleSampleFileOffset = reader.ReadUInt32();
			this.PopsSampleBankOffset = reader.ReadUInt32();
			if (this.AccelRampOffset > 0U)
			{
				this.AccelRamp = new GrainFileHeader();
				base.DeserializeChild(reader, this.AccelRampOffset, this.AccelRamp);
			}
			if (this.DecelRampOffset > 0U)
			{
				this.DecelRamp = new GrainFileHeader();
				base.DeserializeChild(reader, this.DecelRampOffset, this.DecelRamp);
			}
			if (this.IdleSampleFileOffset > 0U)
			{
				this.IdleSampleFile = new SampleFile();
				base.DeserializeChild(reader, this.IdleSampleFileOffset, this.IdleSampleFile);
			}
			if (this.PopsSampleBankOffset > 0U)
			{
				this.PopsSampleBank = new SampleBank();
				base.DeserializeChild(reader, this.PopsSampleBankOffset, this.PopsSampleBank);
			}
			this.pad1 = reader.ReadBoolean(3);
		}

		// Token: 0x04000D5D RID: 3421
		private const uint VERSION = 65536U;

		// Token: 0x04000D5E RID: 3422
		public char[] ID = new char[] { '0', '1', '2', '3', '4' };

		// Token: 0x04000D5F RID: 3423
		public uint Version;

		// Token: 0x04000D60 RID: 3424
		public uint MetaDataSize;

		// Token: 0x04000D61 RID: 3425
		public VehiclePhysicsControlData mVehiclePhysicsControlData = new VehiclePhysicsControlData();

		// Token: 0x04000D62 RID: 3426
		public EngineSimulationControlData mEngineSimulationControlData = new EngineSimulationControlData();

		// Token: 0x04000D63 RID: 3427
		public AccelDecelModelControlData mModelControlData = new AccelDecelModelControlData();

		// Token: 0x04000D64 RID: 3428
		public ushort EndianStatus;

		// Token: 0x04000D65 RID: 3429
		public uint AccelRampOffset;

		// Token: 0x04000D66 RID: 3430
		public uint DecelRampOffset;

		// Token: 0x04000D67 RID: 3431
		public uint IdleSampleFileOffset;

		// Token: 0x04000D68 RID: 3432
		public uint PopsSampleBankOffset;

		// Token: 0x04000D69 RID: 3433
		public bool pad1;

		// Token: 0x04000D6A RID: 3434
		public GrainFileHeader AccelRamp;

		// Token: 0x04000D6B RID: 3435
		public GrainFileHeader DecelRamp;

		// Token: 0x04000D6C RID: 3436
		public SampleFile IdleSampleFile;

		// Token: 0x04000D6D RID: 3437
		public SampleBank PopsSampleBank;

		// Token: 0x020002CA RID: 714
		private enum AccelDecelFileContents
		{
			// Token: 0x04000D6F RID: 3439
			AccelDecelFileContents_Decel = 1,
			// Token: 0x04000D70 RID: 3440
			AccelDecelFileContents_Idle,
			// Token: 0x04000D71 RID: 3441
			AccelDecelFileContents_Pops = 4
		}
	}
}
