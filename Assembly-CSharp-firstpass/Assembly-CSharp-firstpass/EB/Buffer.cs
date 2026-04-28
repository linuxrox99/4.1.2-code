using System;

namespace EB
{
	// Token: 0x0200004E RID: 78
	public class Buffer
	{
		// Token: 0x060002F3 RID: 755 RVA: 0x0000F844 File Offset: 0x0000DA44
		public Buffer(int capacity)
		{
			this._buffer = new byte[capacity];
			this._offset = 0;
			this._capacity = capacity;
			this._length = 0;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000F870 File Offset: 0x0000DA70
		public Buffer(byte[] bytes, bool setLength)
		{
			this._buffer = bytes;
			this._offset = 0;
			this._capacity = bytes.Length;
			this._length = ((!setLength) ? 0 : this._capacity);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000F8A8 File Offset: 0x0000DAA8
		public Buffer(ArraySegment<byte> segment, bool setLength)
		{
			this._buffer = segment.Array;
			this._offset = segment.Offset;
			this._capacity = segment.Count;
			this._length = ((!setLength) ? 0 : this._capacity);
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x0000F8FC File Offset: 0x0000DAFC
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000F904 File Offset: 0x0000DB04
		public int Capacity
		{
			get
			{
				return this._capacity;
			}
		}

		// Token: 0x1700003C RID: 60
		public byte this[int index]
		{
			get
			{
				return this._buffer[this._offset + index];
			}
			set
			{
				if (index >= this._capacity)
				{
					throw new IndexOutOfRangeException("Buffer Overflow");
				}
				this._buffer[this._offset + index] = value;
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000F94C File Offset: 0x0000DB4C
		public void Reset()
		{
			this._length = 0;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000F958 File Offset: 0x0000DB58
		public byte ReadByte()
		{
			return this[this._length++];
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000F97C File Offset: 0x0000DB7C
		public int Digest()
		{
			return Hash.FNV32(this._buffer, this._offset, this._length, (int)Hash.HASH_INIT_32);
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000F99C File Offset: 0x0000DB9C
		public void WriteBuffer(Buffer other)
		{
			for (int i = 0; i < other.Length; i++)
			{
				this.WriteByte(other[i]);
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000F9D0 File Offset: 0x0000DBD0
		public void WriteByte(byte value)
		{
			this[this._length++] = value;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000F9F8 File Offset: 0x0000DBF8
		public void Sign(Hmac hmac)
		{
			hmac.Update(this._buffer, this._offset, this.Length);
			byte[] array = hmac.Final();
			this.WriteBytes(array);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000FA2C File Offset: 0x0000DC2C
		public bool Verify(Hmac hmac)
		{
			int digestSize = hmac.DigestSize;
			if (this._capacity < digestSize)
			{
				return false;
			}
			hmac.Update(this._buffer, this._offset, this._capacity - digestSize);
			byte[] array = hmac.Final();
			int num = this._offset + this._capacity - array.Length;
			int i = 0;
			while (i < array.Length)
			{
				if (this._buffer[num] != array[i])
				{
					return false;
				}
				i++;
				num++;
			}
			this._capacity -= array.Length;
			return true;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000FABC File Offset: 0x0000DCBC
		public void WriteBytes(byte[] array)
		{
			int num = array.Length;
			if (num + this._length > this._capacity)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new object[] { "WriteBytes buffer overflow length: ", this.Length, " count:", num, " capacity", this._capacity }));
			}
			int num2 = this._offset + this._length;
			for (int i = 0; i < num; i++)
			{
				this._buffer[num2++] = array[i];
			}
			this._length += array.Length;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000FB70 File Offset: 0x0000DD70
		public ArraySegment<byte> ReadBytes(int count)
		{
			if (count + this.Length > this._capacity)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new object[] { "ReadBytes buffer underun length: ", this.Length, " count:", count, " capacity", this._capacity }));
			}
			ArraySegment<byte> arraySegment = new ArraySegment<byte>(this._buffer, this._offset + this._length, count);
			this._length += count;
			return arraySegment;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000FC08 File Offset: 0x0000DE08
		public Buffer Slice(int start, int end, bool setLength)
		{
			return new Buffer(new ArraySegment<byte>(this._buffer, this._offset + start, end - start), setLength);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000FC28 File Offset: 0x0000DE28
		public Buffer Slice(int start)
		{
			return this.Slice(start, this.Length, true);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000FC38 File Offset: 0x0000DE38
		public Buffer Slice()
		{
			return this.Slice(0, this.Length, true);
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000FC48 File Offset: 0x0000DE48
		public Buffer Clone()
		{
			return this.Slice(0, this.Length, false);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000FC58 File Offset: 0x0000DE58
		public Buffer Remaining()
		{
			return this.Slice(this.Length, this.Capacity, false);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000FC78 File Offset: 0x0000DE78
		public ArraySegment<byte> ToArraySegment(bool all)
		{
			return new ArraySegment<byte>(this._buffer, this._offset, (!all) ? this._length : this._capacity);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000FCB0 File Offset: 0x0000DEB0
		public ushort ReadUInt16LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			ushort num = BitConverter.ToUInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000FD08 File Offset: 0x0000DF08
		public ushort ReadUInt16BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			ushort num = BitConverter.ToUInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000FD60 File Offset: 0x0000DF60
		public void WriteUInt16LE(ushort value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000FD8C File Offset: 0x0000DF8C
		public void WriteUInt16BE(ushort value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000FDB8 File Offset: 0x0000DFB8
		public short ReadInt16LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			short num = BitConverter.ToInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000FE10 File Offset: 0x0000E010
		public short ReadInt16BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			short num = BitConverter.ToInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000FE68 File Offset: 0x0000E068
		public void WriteInt16LE(short value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000FE94 File Offset: 0x0000E094
		public void WriteInt16BE(short value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000FEC0 File Offset: 0x0000E0C0
		public uint ReadUInt32LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			uint num = BitConverter.ToUInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000FF18 File Offset: 0x0000E118
		public uint ReadUInt32BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			uint num = BitConverter.ToUInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000FF70 File Offset: 0x0000E170
		public void WriteUInt32LE(uint value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000FF9C File Offset: 0x0000E19C
		public void WriteUInt32BE(uint value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000FFC8 File Offset: 0x0000E1C8
		public int ReadInt32LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			int num = BitConverter.ToInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00010020 File Offset: 0x0000E220
		public int ReadInt32BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			int num = BitConverter.ToInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00010078 File Offset: 0x0000E278
		public void WriteInt32LE(int value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x000100A4 File Offset: 0x0000E2A4
		public void WriteInt32BE(int value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000100D0 File Offset: 0x0000E2D0
		public ulong ReadUInt64LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			ulong num = BitConverter.ToUInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00010128 File Offset: 0x0000E328
		public ulong ReadUInt64BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			ulong num = BitConverter.ToUInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00010180 File Offset: 0x0000E380
		public void WriteUInt64LE(ulong value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000101AC File Offset: 0x0000E3AC
		public void WriteUInt64BE(ulong value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x000101D8 File Offset: 0x0000E3D8
		public long ReadInt64LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			long num = BitConverter.ToInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00010230 File Offset: 0x0000E430
		public long ReadInt64BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			long num = BitConverter.ToInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00010288 File Offset: 0x0000E488
		public void WriteInt64LE(long value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000320 RID: 800 RVA: 0x000102B4 File Offset: 0x0000E4B4
		public void WriteInt64BE(long value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000321 RID: 801 RVA: 0x000102E0 File Offset: 0x0000E4E0
		public float ReadFloatLE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			float num = BitConverter.ToSingle(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00010338 File Offset: 0x0000E538
		public float ReadFloatBE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			float num = BitConverter.ToSingle(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00010390 File Offset: 0x0000E590
		public void WriteFloatLE(float value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000324 RID: 804 RVA: 0x000103BC File Offset: 0x0000E5BC
		public void WriteFloatBE(float value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000103E8 File Offset: 0x0000E5E8
		public double ReadDoubleLE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			double num = BitConverter.ToDouble(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00010440 File Offset: 0x0000E640
		public double ReadDoubleBE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			double num = BitConverter.ToDouble(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00010498 File Offset: 0x0000E698
		public void WriteDoubleLE(double value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000104C4 File Offset: 0x0000E6C4
		public void WriteDoubleBE(double value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x000104F0 File Offset: 0x0000E6F0
		public void WriteString(string value)
		{
			byte[] bytes = Encoding.GetBytes(value);
			this.WriteBytes(bytes);
			this.WriteByte(0);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00010514 File Offset: 0x0000E714
		public string ReadString()
		{
			int length = this._length;
			while (this._length < this._capacity)
			{
				if (this[this._length] == 0)
				{
					break;
				}
				this._length++;
			}
			string @string = Encoding.GetString(this._buffer, this._offset + length, this._length - length);
			this._length++;
			return @string;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00010590 File Offset: 0x0000E790
		public string ToHexString()
		{
			return Encoding.ToHexString(this._buffer, this._offset, this.Length, 0);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000105AC File Offset: 0x0000E7AC
		public override string ToString()
		{
			return string.Format("[Buffer: Length={0}, Capacity={1}, Offset={2}]", this.Length, this.Capacity, this._offset);
		}

		// Token: 0x040001D8 RID: 472
		private byte[] _buffer;

		// Token: 0x040001D9 RID: 473
		private int _offset;

		// Token: 0x040001DA RID: 474
		private int _capacity;

		// Token: 0x040001DB RID: 475
		private int _length;
	}
}
