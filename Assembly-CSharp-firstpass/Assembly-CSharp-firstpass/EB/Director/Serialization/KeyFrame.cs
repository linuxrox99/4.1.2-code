using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace EB.Director.Serialization
{
	// Token: 0x020000B9 RID: 185
	[Serializable]
	public class KeyFrame
	{
		// Token: 0x060005A7 RID: 1447 RVA: 0x0001CDD4 File Offset: 0x0001AFD4
		public KeyFrame Clone()
		{
			return new KeyFrame
			{
				frame = this.frame,
				mode = this.mode,
				data = (byte[])this.data.Clone()
			};
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001CE18 File Offset: 0x0001B018
		private void AddRange(List<byte> b, byte[] d)
		{
			foreach (byte b2 in d)
			{
				b.Add(b2);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0001CE48 File Offset: 0x0001B048
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x0001CE68 File Offset: 0x0001B068
		public bool BoolValue
		{
			get
			{
				return this.data.Length > 0 && this.data[0] != 0;
			}
			set
			{
				this.data = new byte[] { (!value) ? 0 : 1 };
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0001CE88 File Offset: 0x0001B088
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x0001CEA4 File Offset: 0x0001B0A4
		public byte ByteValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return this.data[0];
				}
				return 0;
			}
			set
			{
				this.data = new byte[] { value };
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001CEB8 File Offset: 0x0001B0B8
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x0001CEE8 File Offset: 0x0001B0E8
		public float FloatValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return BitConverter.ToSingle(this.data, 0);
				}
				return 0f;
			}
			set
			{
				this.data = BitConverter.GetBytes(value);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0001CEF8 File Offset: 0x0001B0F8
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x0001CF2C File Offset: 0x0001B12C
		public Vector2 Vector2Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector2(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4));
				}
				return Vector2.zero;
			}
			set
			{
				List<byte> list = new List<byte>(8);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001CF74 File Offset: 0x0001B174
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x0001CFB4 File Offset: 0x0001B1B4
		public Vector3 Vector3Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector3(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8));
				}
				return Vector3.zero;
			}
			set
			{
				List<byte> list = new List<byte>(12);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.AddRange(list, BitConverter.GetBytes(value.z));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x0001D010 File Offset: 0x0001B210
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x0001D068 File Offset: 0x0001B268
		public Vector4 Vector4Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector4(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
				}
				return Vector4.zero;
			}
			set
			{
				List<byte> list = new List<byte>(16);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.AddRange(list, BitConverter.GetBytes(value.z));
				this.AddRange(list, BitConverter.GetBytes(value.w));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0001D0D8 File Offset: 0x0001B2D8
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x0001D144 File Offset: 0x0001B344
		public Color ColorValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Color(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
				}
				return new Color(0f, 0f, 0f, 0f);
			}
			set
			{
				List<byte> list = new List<byte>(16);
				this.AddRange(list, BitConverter.GetBytes(value.r));
				this.AddRange(list, BitConverter.GetBytes(value.g));
				this.AddRange(list, BitConverter.GetBytes(value.b));
				this.AddRange(list, BitConverter.GetBytes(value.a));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001D1B4 File Offset: 0x0001B3B4
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x0001D24C File Offset: 0x0001B44C
		public QuatPos QuatPosValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					QuatPos quatPos;
					quatPos.quat = new Quaternion(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
					quatPos.pos = new Vector3(BitConverter.ToSingle(this.data, 16), BitConverter.ToSingle(this.data, 20), BitConverter.ToSingle(this.data, 24));
					return quatPos;
				}
				return default(QuatPos);
			}
			set
			{
				List<byte> list = new List<byte>(28);
				this.AddRange(list, BitConverter.GetBytes(value.quat.x));
				this.AddRange(list, BitConverter.GetBytes(value.quat.y));
				this.AddRange(list, BitConverter.GetBytes(value.quat.z));
				this.AddRange(list, BitConverter.GetBytes(value.quat.w));
				this.AddRange(list, BitConverter.GetBytes(value.pos.x));
				this.AddRange(list, BitConverter.GetBytes(value.pos.y));
				this.AddRange(list, BitConverter.GetBytes(value.pos.z));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001D318 File Offset: 0x0001B518
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x0001D34C File Offset: 0x0001B54C
		public string StringValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return KeyFrame._encoding.GetString(this.data);
				}
				return string.Empty;
			}
			set
			{
				this.data = KeyFrame._encoding.GetBytes(value);
			}
		}

		// Token: 0x0400035D RID: 861
		public int frame;

		// Token: 0x0400035E RID: 862
		public BlendMode mode = BlendMode.Linear;

		// Token: 0x0400035F RID: 863
		public byte[] data = new byte[0];

		// Token: 0x04000360 RID: 864
		private static Encoding _encoding = new UTF8Encoding();
	}
}
