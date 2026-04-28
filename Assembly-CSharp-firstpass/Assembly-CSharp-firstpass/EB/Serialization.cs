using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace EB
{
	// Token: 0x0200008C RID: 140
	public static class Serialization
	{
		// Token: 0x060004A2 RID: 1186 RVA: 0x000172FC File Offset: 0x000154FC
		public static void RegisterCallbacks(Type type, Serialization.SerializeDelagate serialize, Serialization.DeserializeDelagate deserialize)
		{
			Serialization.SerializationCallbacks serializationCallbacks = default(Serialization.SerializationCallbacks);
			serializationCallbacks.serialize = serialize;
			serializationCallbacks.deserialize = deserialize;
			Serialization._callbacks[type] = serializationCallbacks;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00017330 File Offset: 0x00015530
		public static void RegisterDefault(object value)
		{
			Serialization.RegisterDefault(value.GetType(), value);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00017340 File Offset: 0x00015540
		public static void RegisterDefault(Type type, object value)
		{
			Serialization._defaults[type] = value;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00017350 File Offset: 0x00015550
		public static bool DeserializeUntyped(string name, IDictionary hashtable, ref object result)
		{
			try
			{
				object obj = hashtable[name];
				if (obj == null)
				{
					return false;
				}
				result = Serialization.InternalDeserialize(obj, result.GetType());
			}
			catch (Exception ex)
			{
				Debug.Log("Failed to deserialize: " + ex.ToString(), new object[0]);
				return false;
			}
			return result != null;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x000173DC File Offset: 0x000155DC
		public static bool Deserialize<T>(string name, IDictionary hashtable, ref T result)
		{
			try
			{
				object obj = hashtable[name];
				if (obj == null)
				{
					return false;
				}
				result = (T)((object)Serialization.InternalDeserialize(obj, typeof(T)));
			}
			catch (Exception ex)
			{
				Debug.Log("Failed to deserialize: " + ex.ToString(), new object[0]);
				return false;
			}
			return result != null;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0001747C File Offset: 0x0001567C
		public static bool Deserialize<T>(object value, ref T result)
		{
			try
			{
				if (value == null)
				{
					return false;
				}
				result = (T)((object)Serialization.InternalDeserialize(value, typeof(T)));
			}
			catch (Exception ex)
			{
				Debug.Log("Failed to deserialize: " + ex.ToString(), new object[0]);
				return false;
			}
			return result != null;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00017514 File Offset: 0x00015714
		public static Serialization.CachedClassInfo GetClassInfo(Type type)
		{
			Serialization.CachedClassInfo cachedClassInfo = null;
			if (!Serialization._classInfo.TryGetValue(type, out cachedClassInfo))
			{
				object[] customAttributes = type.GetCustomAttributes(typeof(SerializableAttribute), true);
				if (customAttributes.Length > 0)
				{
					cachedClassInfo = new Serialization.CachedClassInfo();
					cachedClassInfo.type = type;
					cachedClassInfo.main = (SerializableAttribute)customAttributes[0];
					cachedClassInfo.fields = new Dictionary<string, FieldInfo>();
					FieldInfo[] fields = type.GetFields();
					foreach (FieldInfo fieldInfo in fields)
					{
						if (fieldInfo.GetCustomAttributes(typeof(NoSerializeAttribute), true).Length <= 0 && fieldInfo.IsPublic)
						{
							string fieldName = Serialization.GetFieldName(fieldInfo);
							if (cachedClassInfo.fields.ContainsKey(fieldName))
							{
								Debug.LogError("Error: Type {0} contains conflicting field name {1}", new object[] { type.Name, fieldName });
							}
							cachedClassInfo.fields[fieldName] = fieldInfo;
						}
					}
					Serialization._classInfo[type] = cachedClassInfo;
				}
			}
			return cachedClassInfo;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0001761C File Offset: 0x0001581C
		private static object CopyArray(List<object> items, Type arrayType, ArrayList counts)
		{
			if (!arrayType.IsArray)
			{
				IList list = (IList)Activator.CreateInstance(arrayType);
				foreach (object obj in items)
				{
					list.Add(obj);
				}
				return list;
			}
			if (arrayType.GetArrayRank() == 2)
			{
				int num = int.Parse(counts[0].ToString());
				int num2 = int.Parse(counts[1].ToString());
				Array array = Array.CreateInstance(arrayType.GetElementType(), num, num2);
				int num3 = num * num2;
				if (num3 != items.Count)
				{
					Debug.Log(string.Concat(new object[] { "Bad!!! size= ", num3, " count=", items.Count }), new object[0]);
				}
				int num4 = 0;
				int num5 = 0;
				for (int i = 0; i < items.Count; i++)
				{
					array.SetValue(items[i], num4, num5);
					num5++;
					if (num5 == num2)
					{
						num5 = 0;
						num4++;
					}
				}
				return array;
			}
			Array array2 = Array.CreateInstance(arrayType.GetElementType(), items.Count);
			Array.Copy(items.ToArray(), array2, items.Count);
			return array2;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x000177A0 File Offset: 0x000159A0
		private static Type GetType(object name)
		{
			if (name == null)
			{
				return null;
			}
			Type type = Type.GetType(name.ToString(), false);
			if (type == null)
			{
				string fullName = Assembly.GetExecutingAssembly().FullName;
				type = Type.GetType(string.Format("{0}, {1}", name.ToString(), fullName));
			}
			return type;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000177EC File Offset: 0x000159EC
		private static Type GetElementType(Type type)
		{
			if (type.IsArray)
			{
				return type.GetElementType();
			}
			if (type.IsGenericType)
			{
				Type[] genericArguments = type.GetGenericArguments();
				if (genericArguments.Length > 0)
				{
					return genericArguments[0];
				}
			}
			return null;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0001782C File Offset: 0x00015A2C
		private static object InternalDeserializeArray(object value, Type type)
		{
			Type elementType = Serialization.GetElementType(type);
			if (elementType == null)
			{
				Debug.LogError("failed to determine element type of :" + type.ToString(), new object[0]);
				return null;
			}
			ArrayList arrayList = null;
			ArrayList arrayList2 = new ArrayList();
			if (value is ArrayList)
			{
				arrayList = (ArrayList)value;
				arrayList2 = new ArrayList();
				arrayList2.Add(arrayList.Count);
			}
			else if (value is Hashtable)
			{
				Hashtable hashtable = (Hashtable)value;
				arrayList = hashtable["items"] as ArrayList;
				arrayList2 = hashtable["ranks"] as ArrayList;
			}
			if (arrayList != null)
			{
				List<object> list = new List<object>();
				foreach (object obj in arrayList)
				{
					object obj2 = Serialization.InternalDeserialize(obj, elementType);
					if (obj2 != null)
					{
						list.Add(obj2);
					}
				}
				return Serialization.CopyArray(list, type, arrayList2);
			}
			Debug.LogError("Failed to deserialize array of type:" + type.ToString(), new object[0]);
			return null;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00017974 File Offset: 0x00015B74
		private static object InternalDeserialize(object value, Type type)
		{
			if (value == null || value.ToString() == "null")
			{
				return null;
			}
			if (Serialization._callbacks.ContainsKey(type))
			{
				return Serialization._callbacks[type].deserialize(value);
			}
			if (Serialization.IsArray(type))
			{
				return Serialization.InternalDeserializeArray(value, type);
			}
			if (type.IsEnum)
			{
				try
				{
					return Enum.Parse(type, value.ToString(), true);
				}
				catch
				{
					return null;
				}
			}
			if (type == typeof(string))
			{
				return value.ToString();
			}
			if (type == typeof(bool))
			{
				string text = value.ToString().ToLower();
				switch (text)
				{
				case "true":
					return true;
				case "false":
					return false;
				case "0":
					return false;
				case "1":
					return true;
				}
				return false;
			}
			if (type.IsPrimitive)
			{
				return Convert.ChangeType(value.ToString(), type);
			}
			Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(type);
			if (classInfo != null)
			{
				object obj = Activator.CreateInstance(type);
				if (value is Hashtable)
				{
					Hashtable hashtable = (Hashtable)value;
					foreach (KeyValuePair<string, FieldInfo> keyValuePair in classInfo.fields)
					{
						FieldInfo value2 = keyValuePair.Value;
						string key = keyValuePair.Key;
						object obj2 = Serialization.InternalDeserialize(hashtable[key], value2.FieldType);
						if (obj2 != null)
						{
							value2.SetValue(obj, obj2);
						}
					}
				}
				return obj;
			}
			Debug.Log("missing serialization attribute " + type.FullName, new object[0]);
			return null;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00017BEC File Offset: 0x00015DEC
		public static T CopyFields<T>(object dest, object src)
		{
			Type typeFromHandle = typeof(T);
			FieldInfo[] fields = typeFromHandle.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.GetCustomAttributes(typeof(NoSerializeAttribute), true).Length <= 0 && fieldInfo.IsPublic && !fieldInfo.IsStatic)
				{
					object value = fieldInfo.GetValue(src);
					fieldInfo.SetValue(dest, value);
				}
			}
			return (T)((object)dest);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00017C78 File Offset: 0x00015E78
		public static void Serialize(string name, object obj, IDictionary hashtable)
		{
			hashtable[name] = Serialization.InternalSerialize(obj);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00017C88 File Offset: 0x00015E88
		public static object Serialize(object obj)
		{
			return Serialization.InternalSerialize(obj);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00017C90 File Offset: 0x00015E90
		private static object InternalSerializeArray(object obj)
		{
			if (obj == null || !(obj is IList))
			{
				return string.Empty;
			}
			IList list = obj as IList;
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < list.Count; i++)
			{
				arrayList.Add(Serialization.InternalSerialize(list[i]));
			}
			return arrayList;
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00017CEC File Offset: 0x00015EEC
		private static bool IsNumeric(object o)
		{
			return Array.IndexOf<Type>(Serialization.kNumericTypes, o.GetType()) >= 0;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00017D04 File Offset: 0x00015F04
		private static bool IsArray(Type type)
		{
			if (type.IsArray)
			{
				return true;
			}
			foreach (Type type2 in type.GetInterfaces())
			{
				if (type2.Equals(typeof(IList)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00017D58 File Offset: 0x00015F58
		private static string GetFieldName(FieldInfo field)
		{
			object[] customAttributes = field.GetCustomAttributes(typeof(SerializableAttribute), true);
			if (customAttributes.Length > 0)
			{
				SerializableAttribute serializableAttribute = (SerializableAttribute)customAttributes[0];
				if (!string.IsNullOrEmpty(serializableAttribute.Tag))
				{
					return serializableAttribute.Tag;
				}
			}
			return field.Name.Replace("_", string.Empty);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00017DB8 File Offset: 0x00015FB8
		private static object InternalSerialize(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			Type type = obj.GetType();
			if (Serialization._callbacks.ContainsKey(type))
			{
				return Serialization._callbacks[type].serialize(obj);
			}
			if (Serialization.IsNumeric(obj) || obj is bool)
			{
				return obj;
			}
			if (Serialization.IsArray(type))
			{
				return Serialization.InternalSerializeArray(obj);
			}
			if (type.IsEnum)
			{
				return Convert.ChangeType(obj, typeof(int));
			}
			if (type.IsPrimitive || type == typeof(string))
			{
				return obj.ToString();
			}
			Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(type);
			if (classInfo != null)
			{
				Hashtable hashtable = new Hashtable();
				object obj2 = null;
				Serialization._defaults.TryGetValue(type, out obj2);
				foreach (KeyValuePair<string, FieldInfo> keyValuePair in classInfo.fields)
				{
					FieldInfo value = keyValuePair.Value;
					string key = keyValuePair.Key;
					object value2 = value.GetValue(obj);
					if (obj2 != null)
					{
						object value3 = value.GetValue(obj2);
						if (value3 != null && value3.Equals(value2))
						{
							continue;
						}
					}
					hashtable[key] = Serialization.InternalSerialize(value2);
				}
				return hashtable;
			}
			Debug.Log("missing serialization attribute " + type.Name, new object[0]);
			return string.Empty;
		}

		// Token: 0x040002A1 RID: 673
		private static Dictionary<Type, Serialization.SerializationCallbacks> _callbacks = new Dictionary<Type, Serialization.SerializationCallbacks>();

		// Token: 0x040002A2 RID: 674
		private static Dictionary<Type, object> _defaults = new Dictionary<Type, object>();

		// Token: 0x040002A3 RID: 675
		private static Dictionary<Type, Serialization.CachedClassInfo> _classInfo = new Dictionary<Type, Serialization.CachedClassInfo>();

		// Token: 0x040002A4 RID: 676
		private static Type[] kNumericTypes = new Type[]
		{
			typeof(short),
			typeof(int),
			typeof(long),
			typeof(double),
			typeof(float),
			typeof(byte)
		};

		// Token: 0x0200008D RID: 141
		private struct SerializationCallbacks
		{
			// Token: 0x040002A6 RID: 678
			public Serialization.SerializeDelagate serialize;

			// Token: 0x040002A7 RID: 679
			public Serialization.DeserializeDelagate deserialize;
		}

		// Token: 0x0200008E RID: 142
		public class CachedClassInfo
		{
			// Token: 0x040002A8 RID: 680
			public Type type;

			// Token: 0x040002A9 RID: 681
			public SerializableAttribute main;

			// Token: 0x040002AA RID: 682
			public Dictionary<string, FieldInfo> fields;
		}

		// Token: 0x02000335 RID: 821
		// (Invoke) Token: 0x060017EA RID: 6122
		public delegate object SerializeDelagate(object obj);

		// Token: 0x02000336 RID: 822
		// (Invoke) Token: 0x060017EE RID: 6126
		public delegate object DeserializeDelagate(object value);
	}
}
