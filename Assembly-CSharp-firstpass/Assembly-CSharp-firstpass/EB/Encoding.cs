using System;
using System.Text;

namespace EB
{
	// Token: 0x02000067 RID: 103
	public static class Encoding
	{
		// Token: 0x060003AF RID: 943 RVA: 0x00012018 File Offset: 0x00010218
		public static byte[] GetBytes(string str)
		{
			return Encoding._encoding.GetBytes(str ?? string.Empty);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00012034 File Offset: 0x00010234
		public static string GetString(byte[] bytes)
		{
			return Encoding._encoding.GetString(bytes);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00012044 File Offset: 0x00010244
		public static string GetString(Buffer buffer)
		{
			ArraySegment<byte> arraySegment = buffer.ToArraySegment(true);
			return Encoding.GetString(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00012074 File Offset: 0x00010274
		public static string GetString(byte[] bytes, int offset, int count)
		{
			return Encoding._encoding.GetString(bytes, offset, count);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00012084 File Offset: 0x00010284
		public static string ToBase64String(byte[] bytes)
		{
			return Convert.ToBase64String(bytes);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0001208C File Offset: 0x0001028C
		public static byte[] FromBase64String(string base64)
		{
			return Convert.FromBase64String(base64);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00012094 File Offset: 0x00010294
		public static string ToBase64Url(byte[] data)
		{
			string text = Convert.ToBase64String(data);
			text = text.Replace("=", string.Empty);
			text = text.Replace("+", "-");
			return text.Replace("/", "_");
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000120DC File Offset: 0x000102DC
		public static string ToBase64Url(string data)
		{
			return Encoding.ToBase64Url(Encoding.GetBytes(data));
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x000120EC File Offset: 0x000102EC
		public static byte[] BytesFromBase64Url(string base64Url)
		{
			string text = base64Url.Replace("-", "+");
			text = text.Replace("_", "/");
			while (text.Length % 4 != 0)
			{
				text += '=';
			}
			return Convert.FromBase64String(text);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00012144 File Offset: 0x00010344
		public static string StringFromBase64Url(string base64Url)
		{
			return Encoding.GetString(Encoding.BytesFromBase64Url(base64Url));
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00012154 File Offset: 0x00010354
		public static byte[] FromHexString(string str)
		{
			str = str.Replace(" ", string.Empty);
			if ((str.Length & 1) != 0)
			{
				throw new Exception("str must be even length");
			}
			int num = str.Length / 2;
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = Convert.ToByte(str.Substring(i * 2, 2), 16);
			}
			return array;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x000121C4 File Offset: 0x000103C4
		public static string ToHexString(byte[] bytes, int spacing = 0)
		{
			return Encoding.ToHexString(bytes, 0, bytes.Length, spacing);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x000121D4 File Offset: 0x000103D4
		public static string ToHexString(byte[] bytes, int offset, int count, int spacing = 0)
		{
			StringBuilder stringBuilder = new StringBuilder(count * 2);
			string text = string.Empty;
			for (int i = 0; i < spacing; i++)
			{
				text += " ";
			}
			for (int j = 0; j < count; j++)
			{
				stringBuilder.AppendFormat("{0:X2}", bytes[offset + j]);
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040001FF RID: 511
		private static Encoding _encoding = Encoding.UTF8;
	}
}
