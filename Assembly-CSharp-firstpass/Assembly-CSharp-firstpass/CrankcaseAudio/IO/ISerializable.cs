using System;

namespace CrankcaseAudio.IO
{
	// Token: 0x020002D3 RID: 723
	public interface ISerializable
	{
		// Token: 0x0600159F RID: 5535
		uint GetSize();

		// Token: 0x060015A0 RID: 5536
		void Deserialize(BinaryReader reader);
	}
}
