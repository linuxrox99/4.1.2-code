using System;

namespace EB
{
	// Token: 0x02000087 RID: 135
	public struct SafeFloat
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00016E54 File Offset: 0x00015054
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x00016E88 File Offset: 0x00015088
		public float Value
		{
			get
			{
				return (this._v == null) ? 0f : BitConverter.ToSingle(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00016E9C File Offset: 0x0001509C
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00016EAC File Offset: 0x000150AC
		private void Deserialize(object src)
		{
			float num = 0f;
			if (float.TryParse(src.ToString(), out num))
			{
				this.Value = num;
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00016ED8 File Offset: 0x000150D8
		public override bool Equals(object obj)
		{
			if (obj is float)
			{
				return this.Value == (float)obj;
			}
			if (obj is SafeFloat)
			{
				return this.Value == ((SafeFloat)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00016F34 File Offset: 0x00015134
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00016F50 File Offset: 0x00015150
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00016F6C File Offset: 0x0001516C
		public static implicit operator SafeFloat(float value)
		{
			return new SafeFloat
			{
				Value = value
			};
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00016F8C File Offset: 0x0001518C
		public static implicit operator float(SafeFloat rhs)
		{
			return rhs.Value;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00016F98 File Offset: 0x00015198
		public static SafeFloat operator +(SafeFloat a, SafeFloat b)
		{
			return a.Value + b.Value;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00016FB0 File Offset: 0x000151B0
		public static SafeFloat operator -(SafeFloat a, SafeFloat b)
		{
			return a.Value - b.Value;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00016FC8 File Offset: 0x000151C8
		public static SafeFloat operator --(SafeFloat a)
		{
			return a.Value - 1f;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00016FDC File Offset: 0x000151DC
		public static SafeFloat operator ++(SafeFloat a)
		{
			return a.Value + 1f;
		}

		// Token: 0x0400029E RID: 670
		private SafeValue _v;
	}
}
