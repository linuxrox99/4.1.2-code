using System;
using UnityEngine;

namespace EB
{
	// Token: 0x0200004D RID: 77
	public class BitStream : IDisposable
	{
		// Token: 0x060002D0 RID: 720 RVA: 0x0000EEDC File Offset: 0x0000D0DC
		public BitStream(int capacity)
		{
			this.isReading = false;
			this._buffer = new Buffer(capacity);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000EF08 File Offset: 0x0000D108
		public BitStream(byte[] data)
		{
			this.isReading = true;
			this._buffer = new Buffer(data, false);
			this._buffer.Reset();
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000EF40 File Offset: 0x0000D140
		public BitStream(Buffer buffer, bool write)
		{
			this.isReading = !write;
			this._buffer = buffer;
			this._bufferStart = buffer.Length;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000EF74 File Offset: 0x0000D174
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000EF7C File Offset: 0x0000D17C
		public bool isReading { get; private set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000EF88 File Offset: 0x0000D188
		public bool isWriting
		{
			get
			{
				return !this.isReading;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000EF94 File Offset: 0x0000D194
		public bool DataAvailable
		{
			get
			{
				return this._buffer.Length < this._buffer.Capacity;
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000EFB0 File Offset: 0x0000D1B0
		public Buffer Slice()
		{
			if (this.isWriting)
			{
				int bufferStart = this._bufferStart;
				this._bufferStart = this._buffer.Length;
				return this._buffer.Slice(bufferStart, this._buffer.Length, true);
			}
			throw new Exception("Can't call to buffer when writing");
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000F004 File Offset: 0x0000D204
		public void Reset()
		{
			this._buffer.Reset();
			this._bufferStart = this._buffer.Length;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000F024 File Offset: 0x0000D224
		public int Reserve()
		{
			if (this.isWriting)
			{
				int length = this._buffer.Length;
				this._buffer.WriteByte(0);
				return length;
			}
			throw new Exception("Can't reserve space while reading");
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000F060 File Offset: 0x0000D260
		public void Poke(int index, byte data)
		{
			if (this.isWriting)
			{
				this._buffer[index] = data;
				return;
			}
			throw new Exception("Can't poke while reading");
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000F088 File Offset: 0x0000D288
		public void ResetBoolFlag()
		{
			this._bitIndex = -1;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000F094 File Offset: 0x0000D294
		public void Serialize(ref bool data)
		{
			if (this.isReading)
			{
				if (this._bitIndex == -1)
				{
					this._bitIndex = this._buffer.Length;
					this._buffer.ReadByte();
					this._bitShift = 0;
				}
				byte b = this._buffer[this._bitIndex];
				int num = 1 << this._bitShift;
				data = ((int)b & num) != 0;
				this._bitShift++;
				if (this._bitShift == 8)
				{
					this._bitIndex = -1;
				}
			}
			else
			{
				if (this._bitIndex == -1)
				{
					this._bitIndex = this._buffer.Length;
					this._buffer.WriteByte(0);
					this._bitShift = 0;
				}
				byte b2 = this._buffer[this._bitIndex];
				if (data)
				{
					b2 |= (byte)(1 << this._bitShift);
				}
				this._buffer[this._bitIndex] = b2;
				this._bitShift++;
				if (this._bitShift == 8)
				{
					this._bitIndex = -1;
				}
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000F1B8 File Offset: 0x0000D3B8
		public void Serialize(ref byte data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadByte();
			}
			else
			{
				this._buffer.WriteByte(data);
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000F1F0 File Offset: 0x0000D3F0
		public void Serialize(ref SafeInt data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt32LE();
			}
			else
			{
				this._buffer.WriteInt32LE(data);
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000F23C File Offset: 0x0000D43C
		public void Serialize(ref SafeFloat data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadFloatLE();
			}
			else
			{
				this._buffer.WriteFloatLE(data);
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000F288 File Offset: 0x0000D488
		public void Serialize(ref byte[] data)
		{
			if (this.isReading)
			{
				int num = (int)this._buffer.ReadByte();
				if (num == 255)
				{
					num = (int)this._buffer.ReadUInt16LE();
				}
				ArraySegment<byte> arraySegment = this._buffer.ReadBytes(num);
				data = new byte[num];
				Array.Copy(arraySegment.Array, arraySegment.Offset, data, 0, num);
			}
			else
			{
				int num2 = data.Length;
				if (num2 >= 65535)
				{
					throw new ArgumentException("Byte array too large for bitstream " + num2);
				}
				if (num2 >= 255)
				{
					this._buffer.WriteByte(byte.MaxValue);
					this._buffer.WriteUInt16LE((ushort)num2);
				}
				else
				{
					this._buffer.WriteByte((byte)num2);
				}
				this._buffer.WriteBytes(data);
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000F364 File Offset: 0x0000D564
		public void Serialize(ref Buffer data)
		{
			if (this.isReading)
			{
				int num = (int)this._buffer.ReadByte();
				if (num == 255)
				{
					num = (int)this._buffer.ReadUInt16LE();
				}
				data = new Buffer(this._buffer.ReadBytes(num), false);
			}
			else
			{
				int length = data.Length;
				if (length >= 65535)
				{
					throw new ArgumentException("Byte array too large for bitstream " + length);
				}
				if (length >= 255)
				{
					this._buffer.WriteByte(byte.MaxValue);
					this._buffer.WriteUInt16LE((ushort)length);
				}
				else
				{
					this._buffer.WriteByte((byte)length);
				}
				this._buffer.WriteBuffer(data);
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000F428 File Offset: 0x0000D628
		public void Serialize(ref ushort data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt16LE();
			}
			else
			{
				this._buffer.WriteUInt16LE(data);
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000F460 File Offset: 0x0000D660
		public void Serialize(ref short data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt16LE();
			}
			else
			{
				this._buffer.WriteInt16LE(data);
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000F498 File Offset: 0x0000D698
		public void Serialize(ref uint data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt32LE();
			}
			else
			{
				this._buffer.WriteUInt32LE(data);
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000F4D0 File Offset: 0x0000D6D0
		public void Serialize(ref int data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt32LE();
			}
			else
			{
				this._buffer.WriteInt32LE(data);
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000F508 File Offset: 0x0000D708
		public void Serialize(ref ulong data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt64LE();
			}
			else
			{
				this._buffer.WriteUInt64LE(data);
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000F540 File Offset: 0x0000D740
		public void Serialize(ref long data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt64LE();
			}
			else
			{
				this._buffer.WriteInt64LE(data);
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000F578 File Offset: 0x0000D778
		public void Serialize(ref float data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadFloatLE();
			}
			else
			{
				this._buffer.WriteFloatLE(data);
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000F5B0 File Offset: 0x0000D7B0
		public void Serialize(ref double data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadDoubleLE();
			}
			else
			{
				this._buffer.WriteDoubleLE(data);
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000F5E8 File Offset: 0x0000D7E8
		public void Serialize(ref string data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadString();
			}
			else
			{
				this._buffer.WriteString(data);
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000F620 File Offset: 0x0000D820
		public void Serialize(ref Vector2 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000F63C File Offset: 0x0000D83C
		public void Serialize(ref Vector3 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
			this.Serialize(ref data.z);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000F670 File Offset: 0x0000D870
		public void Serialize(ref Vector4 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
			this.Serialize(ref data.z);
			this.Serialize(ref data.w);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000F6B0 File Offset: 0x0000D8B0
		public void Serialize(ref Quaternion data)
		{
			if (this.isReading)
			{
				Vector3 vector = default(Vector3);
				this.Serialize(ref vector);
				data = Quaternion.Euler(vector);
			}
			else
			{
				Vector3 eulerAngles = data.eulerAngles;
				this.Serialize(ref eulerAngles);
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000F6FC File Offset: 0x0000D8FC
		public void Dispose()
		{
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000F700 File Offset: 0x0000D900
		public void SerializeFixed8(ref float value, int bits)
		{
			if (this.isReading)
			{
				byte b = this._buffer.ReadByte();
				value = Fixed.FromFixed8(b, bits);
			}
			else
			{
				byte b2 = Fixed.ToFixed8(value, bits);
				this._buffer.WriteByte(b2);
			}
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000F748 File Offset: 0x0000D948
		public void SerializeFixed16(ref float value, int bits)
		{
			if (this.isReading)
			{
				short num = this._buffer.ReadInt16LE();
				value = Fixed.FromFixed16(num, bits);
			}
			else
			{
				short num2 = Fixed.ToFixed16(value, bits);
				this._buffer.WriteInt16LE(num2);
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000F790 File Offset: 0x0000D990
		public void SerializeUInt24(ref uint value)
		{
			if (this.isReading)
			{
				value = 0U;
				value += (uint)((uint)this._buffer.ReadByte() << 16);
				value += (uint)((uint)this._buffer.ReadByte() << 8);
				value += (uint)this._buffer.ReadByte();
			}
			else
			{
				if (value > 16777215U)
				{
					throw new Exception("uint too big to store in 24-bits");
				}
				uint num = (value & 16711680U) >> 16;
				this._buffer.WriteByte((byte)num);
				num = (value & 65280U) >> 8;
				this._buffer.WriteByte((byte)num);
				num = value & 255U;
				this._buffer.WriteByte((byte)num);
			}
		}

		// Token: 0x040001D3 RID: 467
		private Buffer _buffer;

		// Token: 0x040001D4 RID: 468
		private int _bufferStart;

		// Token: 0x040001D5 RID: 469
		private int _bitIndex = -1;

		// Token: 0x040001D6 RID: 470
		private int _bitShift = -1;
	}
}
