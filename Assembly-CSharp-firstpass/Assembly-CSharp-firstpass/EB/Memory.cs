using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace EB
{
	// Token: 0x0200007E RID: 126
	public static class Memory
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000446 RID: 1094 RVA: 0x00015E18 File Offset: 0x00014018
		// (remove) Token: 0x06000447 RID: 1095 RVA: 0x00015E30 File Offset: 0x00014030
		public static event Action OnBreach;

		// Token: 0x06000448 RID: 1096 RVA: 0x00015E48 File Offset: 0x00014048
		private static Memory.TypeInfo GetTypeInfo(Type type)
		{
			Dictionary<Type, Memory.TypeInfo> types = Memory._types;
			Memory.TypeInfo typeInfo;
			lock (types)
			{
				if (!Memory._types.TryGetValue(type, out typeInfo))
				{
					typeInfo = new Memory.TypeInfo(type);
					Memory._types[type] = typeInfo;
				}
			}
			return typeInfo;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00015EB0 File Offset: 0x000140B0
		public static void Lock(object instance)
		{
			Memory.Lock(instance, false);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00015EBC File Offset: 0x000140BC
		public static void Lock(object instance, bool deep)
		{
			if (instance == null)
			{
				return;
			}
			Memory.Locked locked = new Memory.Locked();
			locked.instance = instance;
			locked.info = Memory.GetTypeInfo(instance.GetType());
			locked.deep = deep;
			locked.hash = locked.info.GetHash(instance, locked.deep);
			List<Memory.Locked> locked2 = Memory._locked;
			lock (locked2)
			{
				Memory._locked.Add(locked);
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00015F4C File Offset: 0x0001414C
		public static void Unlock(object instance)
		{
			List<Memory.Locked> locked = Memory._locked;
			lock (locked)
			{
				Memory._locked.RemoveAll((Memory.Locked obj) => obj.instance == instance);
			}
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00015FB4 File Offset: 0x000141B4
		public static void Update(int maxItems)
		{
			if (Memory.Breach)
			{
				return;
			}
			List<Memory.Locked> locked = Memory._locked;
			lock (locked)
			{
				maxItems = Mathf.Min(maxItems, Memory._locked.Count);
				for (int i = 0; i < maxItems; i++)
				{
					Memory._index = (Memory._index + 1) % Memory._locked.Count;
					Memory.Locked locked2 = Memory._locked[Memory._index];
					if (locked2.instance == null)
					{
						Memory._locked[Memory._index] = Memory._locked[Memory._locked.Count - 1];
						Memory._locked.RemoveAt(Memory._locked.Count - 1);
					}
					else
					{
						byte[] hash = locked2.info.GetHash(locked2.instance, locked2.deep);
						for (int j = 0; j < hash.Length; j++)
						{
							if (hash[j] != locked2.hash[j])
							{
								Memory.Breach = true;
								Debug.LogError(string.Concat(new object[]
								{
									"Breach detected! for object ",
									locked2.instance,
									" ",
									Encoding.ToHexString(hash, 0),
									" != ",
									Encoding.ToHexString(locked2.hash, 0)
								}), new object[0]);
								if (Memory.OnBreach != null)
								{
									Memory.OnBreach();
								}
								return;
							}
						}
					}
				}
			}
		}

		// Token: 0x0400028B RID: 651
		private static Dictionary<Type, Memory.TypeInfo> _types = new Dictionary<Type, Memory.TypeInfo>();

		// Token: 0x0400028C RID: 652
		private static List<Memory.Locked> _locked = new List<Memory.Locked>();

		// Token: 0x0400028D RID: 653
		private static int _index = 0;

		// Token: 0x0400028E RID: 654
		public static SafeBool Breach = false;

		// Token: 0x0200007F RID: 127
		private class TypeInfo
		{
			// Token: 0x0600044D RID: 1101 RVA: 0x00016154 File Offset: 0x00014354
			public TypeInfo(Type type)
			{
				FieldInfo[] array = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
				foreach (FieldInfo fieldInfo in array)
				{
					if (fieldInfo.GetCustomAttributes(typeof(UncheckedAttribute), true).Length == 0)
					{
						this.fields.Add(fieldInfo);
					}
				}
			}

			// Token: 0x0600044E RID: 1102 RVA: 0x000161BC File Offset: 0x000143BC
			private void Hash(Digest digest, object value, bool deep)
			{
				if (value != null)
				{
					Type type = value.GetType();
					if (type.IsArray || value is IList)
					{
						IEnumerator enumerator = AOT.GetEnumerator(value);
						if (enumerator != null)
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								this.Hash(digest, obj, deep);
							}
						}
					}
					else if (value is IDictionary)
					{
						IDictionaryEnumerator dictionaryEnumerator = AOT.GetDictionaryEnumerator(value);
						if (dictionaryEnumerator != null)
						{
							while (dictionaryEnumerator.MoveNext())
							{
								this.Hash(digest, dictionaryEnumerator.Key, deep);
								this.Hash(digest, dictionaryEnumerator.Value, deep);
							}
						}
					}
					else if (type == typeof(int))
					{
						digest.Update(BitConverter.GetBytes((int)value));
					}
					else if (type == typeof(uint))
					{
						digest.Update(BitConverter.GetBytes((uint)value));
					}
					else if (type == typeof(bool))
					{
						digest.Update(BitConverter.GetBytes((bool)value));
					}
					else if (type == typeof(ushort))
					{
						digest.Update(BitConverter.GetBytes((ushort)value));
					}
					else if (type == typeof(short))
					{
						digest.Update(BitConverter.GetBytes((short)value));
					}
					else if (type == typeof(float))
					{
						digest.Update(BitConverter.GetBytes((float)value));
					}
					else if (type == typeof(double))
					{
						digest.Update(BitConverter.GetBytes((double)value));
					}
					else if (type == typeof(ulong))
					{
						digest.Update(BitConverter.GetBytes((ulong)value));
					}
					else if (type == typeof(long))
					{
						digest.Update(BitConverter.GetBytes((uint)value));
					}
					else if (type == typeof(string))
					{
						digest.Update(Encoding.GetBytes((string)value));
					}
					else if (type.IsEnum)
					{
						digest.Update(BitConverter.GetBytes(Convert.ToInt32(value)));
					}
					else if (type.IsClass && deep)
					{
						Memory.TypeInfo typeInfo = Memory.GetTypeInfo(type);
						typeInfo._GetHash(digest, value, deep);
					}
				}
			}

			// Token: 0x0600044F RID: 1103 RVA: 0x00016430 File Offset: 0x00014630
			private void _GetHash(Digest digest, object instance, bool deep)
			{
				foreach (FieldInfo fieldInfo in this.fields)
				{
					object value = fieldInfo.GetValue(instance);
					this.Hash(digest, value, deep);
				}
			}

			// Token: 0x06000450 RID: 1104 RVA: 0x000164A0 File Offset: 0x000146A0
			public byte[] GetHash(object instance, bool deep)
			{
				Digest digest = Digest.FNV64();
				this._GetHash(digest, instance, deep);
				return digest.Final();
			}

			// Token: 0x04000290 RID: 656
			public List<FieldInfo> fields = new List<FieldInfo>();
		}

		// Token: 0x02000080 RID: 128
		private class Locked
		{
			// Token: 0x04000291 RID: 657
			public object instance;

			// Token: 0x04000292 RID: 658
			public Memory.TypeInfo info;

			// Token: 0x04000293 RID: 659
			public byte[] hash;

			// Token: 0x04000294 RID: 660
			public bool deep;
		}
	}
}
