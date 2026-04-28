using System;
using System.IO;

namespace Ionic.Crc
{
	// Token: 0x02000310 RID: 784
	public class CRC32
	{
		// Token: 0x060016B7 RID: 5815 RVA: 0x0006B074 File Offset: 0x00069274
		public CRC32()
			: this(false)
		{
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x0006B080 File Offset: 0x00069280
		public CRC32(bool reverseBits)
			: this(-306674912, reverseBits)
		{
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x0006B090 File Offset: 0x00069290
		public CRC32(int polynomial, bool reverseBits)
		{
			this.reverseBits = reverseBits;
			this.dwPolynomial = (uint)polynomial;
			this.GenerateLookupTable();
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x0006B0B4 File Offset: 0x000692B4
		public long TotalBytesRead
		{
			get
			{
				return this._TotalBytesRead;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060016BB RID: 5819 RVA: 0x0006B0BC File Offset: 0x000692BC
		public int Crc32Result
		{
			get
			{
				return (int)(~(int)this._register);
			}
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x0006B0C8 File Offset: 0x000692C8
		public int GetCrc32(Stream input)
		{
			return this.GetCrc32AndCopy(input, null);
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x0006B0D4 File Offset: 0x000692D4
		public int GetCrc32AndCopy(Stream input, Stream output)
		{
			if (input == null)
			{
				throw new Exception("The input stream must not be null.");
			}
			byte[] array = new byte[8192];
			int num = 8192;
			this._TotalBytesRead = 0L;
			int i = input.Read(array, 0, num);
			if (output != null)
			{
				output.Write(array, 0, i);
			}
			this._TotalBytesRead += (long)i;
			while (i > 0)
			{
				this.SlurpBlock(array, 0, i);
				i = input.Read(array, 0, num);
				if (output != null)
				{
					output.Write(array, 0, i);
				}
				this._TotalBytesRead += (long)i;
			}
			return (int)(~(int)this._register);
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x0006B178 File Offset: 0x00069378
		public int ComputeCrc32(int W, byte B)
		{
			return this._InternalComputeCrc32((uint)W, B);
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x0006B184 File Offset: 0x00069384
		internal int _InternalComputeCrc32(uint W, byte B)
		{
			return (int)(this.crc32Table[(int)((UIntPtr)((W ^ (uint)B) & 255U))] ^ (W >> 8));
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x0006B19C File Offset: 0x0006939C
		public void SlurpBlock(byte[] block, int offset, int count)
		{
			if (block == null)
			{
				throw new Exception("The data buffer must not be null.");
			}
			for (int i = 0; i < count; i++)
			{
				int num = offset + i;
				byte b = block[num];
				if (this.reverseBits)
				{
					uint num2 = (this._register >> 24) ^ (uint)b;
					this._register = (this._register << 8) ^ this.crc32Table[(int)((UIntPtr)num2)];
				}
				else
				{
					uint num3 = (this._register & 255U) ^ (uint)b;
					this._register = (this._register >> 8) ^ this.crc32Table[(int)((UIntPtr)num3)];
				}
			}
			this._TotalBytesRead += (long)count;
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x0006B240 File Offset: 0x00069440
		public void UpdateCRC(byte b)
		{
			if (this.reverseBits)
			{
				uint num = (this._register >> 24) ^ (uint)b;
				this._register = (this._register << 8) ^ this.crc32Table[(int)((UIntPtr)num)];
			}
			else
			{
				uint num2 = (this._register & 255U) ^ (uint)b;
				this._register = (this._register >> 8) ^ this.crc32Table[(int)((UIntPtr)num2)];
			}
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x0006B2A8 File Offset: 0x000694A8
		public void UpdateCRC(byte b, int n)
		{
			while (n-- > 0)
			{
				if (this.reverseBits)
				{
					uint num = (this._register >> 24) ^ (uint)b;
					this._register = (this._register << 8) ^ this.crc32Table[(int)((UIntPtr)((num < 0U) ? (num + 256U) : num))];
				}
				else
				{
					uint num2 = (this._register & 255U) ^ (uint)b;
					this._register = (this._register >> 8) ^ this.crc32Table[(int)((UIntPtr)((num2 < 0U) ? (num2 + 256U) : num2))];
				}
			}
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x0006B348 File Offset: 0x00069548
		private static uint ReverseBits(uint data)
		{
			uint num = ((data & 1431655765U) << 1) | ((data >> 1) & 1431655765U);
			num = ((num & 858993459U) << 2) | ((num >> 2) & 858993459U);
			num = ((num & 252645135U) << 4) | ((num >> 4) & 252645135U);
			return (num << 24) | ((num & 65280U) << 8) | ((num >> 8) & 65280U) | (num >> 24);
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x0006B3B4 File Offset: 0x000695B4
		private static byte ReverseBits(byte data)
		{
			uint num = (uint)data * 131586U;
			uint num2 = 17055760U;
			uint num3 = num & num2;
			uint num4 = (num << 2) & (num2 << 1);
			return (byte)(16781313U * (num3 + num4) >> 24);
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x0006B3E8 File Offset: 0x000695E8
		private void GenerateLookupTable()
		{
			this.crc32Table = new uint[256];
			byte b = 0;
			do
			{
				uint num = (uint)b;
				for (byte b2 = 8; b2 > 0; b2 -= 1)
				{
					if ((num & 1U) == 1U)
					{
						num = (num >> 1) ^ this.dwPolynomial;
					}
					else
					{
						num >>= 1;
					}
				}
				if (this.reverseBits)
				{
					this.crc32Table[(int)CRC32.ReverseBits(b)] = CRC32.ReverseBits(num);
				}
				else
				{
					this.crc32Table[(int)b] = num;
				}
				b += 1;
			}
			while (b != 0);
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x0006B470 File Offset: 0x00069670
		private uint gf2_matrix_times(uint[] matrix, uint vec)
		{
			uint num = 0U;
			int num2 = 0;
			while (vec != 0U)
			{
				if ((vec & 1U) == 1U)
				{
					num ^= matrix[num2];
				}
				vec >>= 1;
				num2++;
			}
			return num;
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x0006B4A8 File Offset: 0x000696A8
		private void gf2_matrix_square(uint[] square, uint[] mat)
		{
			for (int i = 0; i < 32; i++)
			{
				square[i] = this.gf2_matrix_times(mat, mat[i]);
			}
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x0006B4D8 File Offset: 0x000696D8
		public void Combine(int crc, int length)
		{
			uint[] array = new uint[32];
			uint[] array2 = new uint[32];
			if (length == 0)
			{
				return;
			}
			uint num = ~this._register;
			array2[0] = this.dwPolynomial;
			uint num2 = 1U;
			for (int i = 1; i < 32; i++)
			{
				array2[i] = num2;
				num2 <<= 1;
			}
			this.gf2_matrix_square(array, array2);
			this.gf2_matrix_square(array2, array);
			uint num3 = (uint)length;
			do
			{
				this.gf2_matrix_square(array, array2);
				if ((num3 & 1U) == 1U)
				{
					num = this.gf2_matrix_times(array, num);
				}
				num3 >>= 1;
				if (num3 == 0U)
				{
					break;
				}
				this.gf2_matrix_square(array2, array);
				if ((num3 & 1U) == 1U)
				{
					num = this.gf2_matrix_times(array2, num);
				}
				num3 >>= 1;
			}
			while (num3 != 0U);
			num ^= (uint)crc;
			this._register = ~num;
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x0006B5AC File Offset: 0x000697AC
		public void Reset()
		{
			this._register = uint.MaxValue;
		}

		// Token: 0x04000EE9 RID: 3817
		private const int BUFFER_SIZE = 8192;

		// Token: 0x04000EEA RID: 3818
		private uint dwPolynomial;

		// Token: 0x04000EEB RID: 3819
		private long _TotalBytesRead;

		// Token: 0x04000EEC RID: 3820
		private bool reverseBits;

		// Token: 0x04000EED RID: 3821
		private uint[] crc32Table;

		// Token: 0x04000EEE RID: 3822
		private uint _register = uint.MaxValue;
	}
}
