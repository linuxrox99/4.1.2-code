using System;
using System.Collections;
using System.Reflection;

namespace EB
{
	// Token: 0x02000043 RID: 67
	public static class AOT
	{
		// Token: 0x06000271 RID: 625 RVA: 0x0000D530 File Offset: 0x0000B730
		public static IEnumerator GetEnumerator(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			Type[] interfaces = obj.GetType().GetInterfaces();
			Type type = Array.Find<Type>(interfaces, (Type x) => !x.IsGenericType && x == typeof(IEnumerable));
			if (type == null)
			{
				Debug.LogError("Object does not implement IEnumerable interface: " + obj.GetType(), new object[0]);
				return null;
			}
			MethodInfo method = type.GetMethod("GetEnumerator");
			if (method == null)
			{
				Debug.LogError("Failed to get method on: " + obj.GetType(), new object[0]);
				return null;
			}
			IEnumerator enumerator = null;
			try
			{
				enumerator = (IEnumerator)method.Invoke(obj, null);
			}
			catch
			{
			}
			return enumerator;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000D600 File Offset: 0x0000B800
		public static IDictionaryEnumerator GetDictionaryEnumerator(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			Type[] interfaces = obj.GetType().GetInterfaces();
			Type type = Array.Find<Type>(interfaces, (Type x) => !x.IsGenericType && x == typeof(IDictionary));
			if (type == null)
			{
				Debug.LogError("Object does not implement IEnumerable interface: " + obj.GetType(), new object[0]);
				return null;
			}
			MethodInfo method = type.GetMethod("GetEnumerator");
			if (method == null)
			{
				Debug.LogError("Failed to get method on: " + obj.GetType(), new object[0]);
				return null;
			}
			IDictionaryEnumerator dictionaryEnumerator = null;
			try
			{
				dictionaryEnumerator = (IDictionaryEnumerator)method.Invoke(obj, null);
			}
			catch
			{
			}
			return dictionaryEnumerator;
		}
	}
}
