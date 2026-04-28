using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x020002CF RID: 719
	public class GrainHeader : ISerializable
	{
		// Token: 0x06001599 RID: 5529 RVA: 0x00065094 File Offset: 0x00063294
		public uint GetSize()
		{
			return 12U;
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x00065098 File Offset: 0x00063298
		public void Deserialize(BinaryReader reader)
		{
			this.Index = reader.ReadUInt16(0);
			this.SizeOfGrain = reader.ReadUInt16(0);
			this.Frequency = reader.ReadSingle();
			this.OffsetIntoWav = reader.ReadSingle();
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x000650D8 File Offset: 0x000632D8
		public override string ToString()
		{
			return string.Format("[GrainHeader Index:{0}, SizeOfGrain:{1}, Frequency:{2}, OffsetIntoWav:{3}]", new object[] { this.Index, this.SizeOfGrain, this.Frequency, this.OffsetIntoWav });
		}

		// Token: 0x04000D9A RID: 3482
		public ushort Index;

		// Token: 0x04000D9B RID: 3483
		public ushort SizeOfGrain;

		// Token: 0x04000D9C RID: 3484
		public float Frequency;

		// Token: 0x04000D9D RID: 3485
		public float OffsetIntoWav;
	}
}
