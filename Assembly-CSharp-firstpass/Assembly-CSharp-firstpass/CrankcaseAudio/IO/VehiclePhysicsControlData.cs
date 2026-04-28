using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x020002D7 RID: 727
	public class VehiclePhysicsControlData : ISerializable
	{
		// Token: 0x060015AB RID: 5547 RVA: 0x00065388 File Offset: 0x00063588
		public uint GetSize()
		{
			return 36U;
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x0006538C File Offset: 0x0006358C
		public void Deserialize(BinaryReader reader)
		{
			this.EndianStatus = reader.ReadUInt16(2);
			this.Weight = reader.ReadSingle();
			this.EngineTorque = reader.ReadSingle();
			this.BrakingHorsePower = reader.ReadSingle();
			for (int i = 0; i < 5; i++)
			{
				this.GearRatios[i] = reader.ReadSingle();
			}
		}

		// Token: 0x04000DC6 RID: 3526
		private const int MaxNumberOfGear = 5;

		// Token: 0x04000DC7 RID: 3527
		public ushort EndianStatus;

		// Token: 0x04000DC8 RID: 3528
		public float Weight;

		// Token: 0x04000DC9 RID: 3529
		public float EngineTorque;

		// Token: 0x04000DCA RID: 3530
		public float BrakingHorsePower;

		// Token: 0x04000DCB RID: 3531
		public float[] GearRatios = new float[5];
	}
}
