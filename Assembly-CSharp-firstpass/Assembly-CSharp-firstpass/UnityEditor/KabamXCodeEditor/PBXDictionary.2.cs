using System;
using System.Collections.Generic;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x020001FD RID: 509
	public class PBXDictionary<T> : Dictionary<string, T> where T : PBXObject
	{
		// Token: 0x06000FDF RID: 4063 RVA: 0x00041750 File Offset: 0x0003F950
		public PBXDictionary()
		{
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x00041758 File Offset: 0x0003F958
		public PBXDictionary(PBXDictionary genericDictionary)
		{
			foreach (KeyValuePair<string, object> keyValuePair in genericDictionary)
			{
				if (((string)((PBXDictionary)keyValuePair.Value)["isa"]).CompareTo(typeof(T).Name) == 0)
				{
					T t = (T)((object)Activator.CreateInstance(typeof(T), new object[]
					{
						keyValuePair.Key,
						(PBXDictionary)keyValuePair.Value
					}));
					this.Add(keyValuePair.Key, t);
				}
			}
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x00041830 File Offset: 0x0003FA30
		public void Add(T newObject)
		{
			this.Add(newObject.guid, newObject);
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x00041848 File Offset: 0x0003FA48
		public void Append(PBXDictionary<T> dictionary)
		{
			foreach (KeyValuePair<string, T> keyValuePair in dictionary)
			{
				this.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}
	}
}
