using System;

namespace EB
{
	// Token: 0x02000097 RID: 151
	public interface ISerializable
	{
		// Token: 0x060004EB RID: 1259
		object Serialize();

		// Token: 0x060004EC RID: 1260
		void Deserialize(object src);
	}
}
