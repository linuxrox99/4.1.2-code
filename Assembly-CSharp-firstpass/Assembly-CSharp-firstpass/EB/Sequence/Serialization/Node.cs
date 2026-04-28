using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000114 RID: 276
	[Serializable]
	public class Node : ICloneable
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x000264E0 File Offset: 0x000246E0
		// (set) Token: 0x060007A9 RID: 1961 RVA: 0x000264F0 File Offset: 0x000246F0
		public Type RuntimeType
		{
			get
			{
				return Utils.GetTypeFromName(this.runtimeTypeName);
			}
			set
			{
				this.runtimeTypeName = value.Name;
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00026500 File Offset: 0x00024700
		public int GetPropertyCount()
		{
			int num = this.properties.Count;
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				num += 1 + propertyArray.items.Count;
			}
			return num;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0002657C File Offset: 0x0002477C
		public Property FindByHint(string hint)
		{
			foreach (Property property in this.properties)
			{
				PropertyAttribute propertyAttribute = this.GetPropertyAttribute(property.name);
				if (propertyAttribute != null && propertyAttribute.Hint == hint)
				{
					return property;
				}
			}
			return null;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0002660C File Offset: 0x0002480C
		public PropertyAttribute GetPropertyAttribute(string name)
		{
			try
			{
				return Utils.GetPropertyAttribute(this.RuntimeType, name);
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00026658 File Offset: 0x00024858
		public Property GetOrAddProperty(string name)
		{
			foreach (Property property in this.properties)
			{
				if (property.name == name)
				{
					return property;
				}
			}
			Property property2 = new Property();
			property2.name = name;
			this.properties.Add(property2);
			return property2;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x000266EC File Offset: 0x000248EC
		public Property GetProperty(string name)
		{
			foreach (Property property in this.properties)
			{
				if (property.name == name)
				{
					return property;
				}
			}
			return null;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00026768 File Offset: 0x00024968
		public PropertyArray GetPropertyArray(string name)
		{
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				if (propertyArray.name == name)
				{
					return propertyArray;
				}
			}
			return null;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000267E4 File Offset: 0x000249E4
		public object Clone()
		{
			Node node = (Node)base.MemberwiseClone();
			node.properties = new List<Property>();
			node.propertyArrays = new List<PropertyArray>();
			foreach (Property property in this.properties)
			{
				node.properties.Add((Property)property.Clone());
			}
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				node.propertyArrays.Add((PropertyArray)propertyArray.Clone());
			}
			return node;
		}

		// Token: 0x040004EB RID: 1259
		public NodeType nodeType;

		// Token: 0x040004EC RID: 1260
		public string comment = string.Empty;

		// Token: 0x040004ED RID: 1261
		public Rect rect = new Rect(0f, 0f, 100f, 100f);

		// Token: 0x040004EE RID: 1262
		public int id;

		// Token: 0x040004EF RID: 1263
		public string runtimeTypeName = string.Empty;

		// Token: 0x040004F0 RID: 1264
		public List<Property> properties = new List<Property>();

		// Token: 0x040004F1 RID: 1265
		public List<PropertyArray> propertyArrays = new List<PropertyArray>();
	}
}
