using System;
using System.Collections.Generic;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000113 RID: 275
	[Serializable]
	public class PropertyArray : ICloneable
	{
		// Token: 0x060007A5 RID: 1957 RVA: 0x00026350 File Offset: 0x00024550
		public bool Resize(int count)
		{
			bool flag = false;
			if (count < this.items.Count)
			{
				this.items.RemoveRange(count, this.items.Count - count);
				flag = true;
			}
			else
			{
				while (this.items.Count < count)
				{
					Property property = new Property();
					property.name = string.Format("{0}[{1}]", this.name, this.items.Count);
					property.type = this.type;
					this.items.Add(property);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x000263F0 File Offset: 0x000245F0
		public object Clone()
		{
			PropertyArray propertyArray = (PropertyArray)base.MemberwiseClone();
			propertyArray.items = new List<Property>();
			foreach (Property property in this.items)
			{
				propertyArray.items.Add((Property)property.Clone());
			}
			return propertyArray;
		}

		// Token: 0x040004E8 RID: 1256
		public string name = string.Empty;

		// Token: 0x040004E9 RID: 1257
		public PropertyType type;

		// Token: 0x040004EA RID: 1258
		public List<Property> items = new List<Property>();
	}
}
