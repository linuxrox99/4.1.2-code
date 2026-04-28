using System;
using CrankcaseAudio.ADPCM;

namespace CrankcaseAudio.IO
{
	// Token: 0x020002D6 RID: 726
	public class SampleFile : Container, ISerializable
	{
		// Token: 0x060015A8 RID: 5544 RVA: 0x000652E0 File Offset: 0x000634E0
		public uint GetSize()
		{
			return 32U;
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x000652E4 File Offset: 0x000634E4
		public void Deserialize(BinaryReader reader)
		{
			this.ID = reader.ReadID(1);
			this.EndianStatus = reader.ReadUInt16(0);
			this.SampleRate = reader.ReadInt32();
			this.DataLength = reader.ReadInt32();
			this.CompressedDataLength = reader.ReadInt32();
			this.pCompressedDataOffset = reader.ReadUInt32();
			byte[] data = base.GetData(reader, this.pCompressedDataOffset, this.CompressedDataLength);
			if (data.Length > 0)
			{
				ADPCMDecoder adpcmdecoder = new ADPCMDecoder();
				this.pSamples = adpcmdecoder.ReadAll(data, this.DataLength);
			}
		}

		// Token: 0x04000DBF RID: 3519
		public char[] ID = new char[] { '0', '1', '2', '3', '4' };

		// Token: 0x04000DC0 RID: 3520
		private ushort EndianStatus;

		// Token: 0x04000DC1 RID: 3521
		public int SampleRate;

		// Token: 0x04000DC2 RID: 3522
		public int DataLength;

		// Token: 0x04000DC3 RID: 3523
		public float[] pSamples;

		// Token: 0x04000DC4 RID: 3524
		private int CompressedDataLength;

		// Token: 0x04000DC5 RID: 3525
		private uint pCompressedDataOffset;
	}
}
