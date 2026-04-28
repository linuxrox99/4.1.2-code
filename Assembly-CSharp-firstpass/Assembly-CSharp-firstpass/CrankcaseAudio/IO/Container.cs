using System;
using System.IO;

namespace CrankcaseAudio.IO
{
	// Token: 0x020002D4 RID: 724
	public class Container
	{
		// Token: 0x060015A2 RID: 5538 RVA: 0x0006522C File Offset: 0x0006342C
		public void DeserializeChild(BinaryReader reader, uint offset, ISerializable child)
		{
			long position = reader.BaseStream.Position;
			reader.BaseStream.Seek((long)((ulong)offset), SeekOrigin.Begin);
			child.Deserialize(reader);
			reader.BaseStream.Seek(position, SeekOrigin.Begin);
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x0006526C File Offset: 0x0006346C
		public byte[] GetData(BinaryReader reader, uint offset, int size)
		{
			long position = reader.BaseStream.Position;
			reader.BaseStream.Seek((long)((ulong)offset), SeekOrigin.Begin);
			byte[] array = reader.ReadBytes(size);
			reader.BaseStream.Seek(position, SeekOrigin.Begin);
			return array;
		}
	}
}
