using System;
using UnityEngine;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000111 RID: 273
	[Serializable]
	public class Property : ICloneable
	{
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x000260BC File Offset: 0x000242BC
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x000260DC File Offset: 0x000242DC
		public Vector2 vector2Value
		{
			get
			{
				return new Vector2(this.vector4Value.x, this.vector4Value.y);
			}
			set
			{
				this.vector4Value = new Vector4(value.x, value.y, 0f, 0f);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00026104 File Offset: 0x00024304
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x00026138 File Offset: 0x00024338
		public Vector3 vector3Value
		{
			get
			{
				return new Vector3(this.vector4Value.x, this.vector4Value.y, this.vector4Value.z);
			}
			set
			{
				this.vector4Value = new Vector4(value.x, value.y, value.z, 0f);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00026160 File Offset: 0x00024360
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x00026210 File Offset: 0x00024410
		public object Value
		{
			get
			{
				switch (this.type)
				{
				case PropertyType.Int:
					return this.intValue;
				case PropertyType.Float:
					return this.floatValue;
				case PropertyType.String:
					return this.stringValue;
				case PropertyType.GameObject:
					return this.gameObjectValue;
				case PropertyType.Boolean:
					return this.intValue != 0;
				case PropertyType.Color:
					return this.colorValue;
				case PropertyType.Vector2:
					return this.vector2Value;
				case PropertyType.Vector3:
					return this.vector3Value;
				case PropertyType.Vector4:
					return this.vector4Value;
				default:
					return null;
				}
			}
			set
			{
				switch (this.type)
				{
				case PropertyType.Int:
					this.intValue = (int)value;
					break;
				case PropertyType.Float:
					this.floatValue = (float)value;
					break;
				case PropertyType.String:
					this.stringValue = (string)value;
					break;
				case PropertyType.GameObject:
					this.gameObjectValue = (GameObject)value;
					break;
				case PropertyType.Boolean:
				{
					bool flag = (bool)value;
					this.intValue = ((!flag) ? 0 : 1);
					break;
				}
				case PropertyType.Color:
				{
					Color color = (Color)value;
					this.vector4Value = new Vector4(color.r, color.g, color.b, color.a);
					this.colorValue = color;
					break;
				}
				case PropertyType.Vector2:
					this.vector2Value = (Vector2)value;
					break;
				case PropertyType.Vector3:
					this.vector3Value = (Vector3)value;
					break;
				case PropertyType.Vector4:
					this.vector4Value = (Vector4)value;
					break;
				}
			}
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00026328 File Offset: 0x00024528
		public object Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x040004DA RID: 1242
		public PropertyType type;

		// Token: 0x040004DB RID: 1243
		public string name;

		// Token: 0x040004DC RID: 1244
		public int intValue;

		// Token: 0x040004DD RID: 1245
		public float floatValue;

		// Token: 0x040004DE RID: 1246
		public string stringValue = string.Empty;

		// Token: 0x040004DF RID: 1247
		public GameObject gameObjectValue;

		// Token: 0x040004E0 RID: 1248
		public Color colorValue = default(Color);

		// Token: 0x040004E1 RID: 1249
		public Vector4 vector4Value = Vector4.zero;
	}
}
