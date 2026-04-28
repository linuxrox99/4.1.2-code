using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using EB.Sequence.Runtime;
using EB.Sequence.Serialization;
using UnityEngine;

namespace EB.Sequence
{
	// Token: 0x0200011C RID: 284
	public static class Utils
	{
		// Token: 0x060007BA RID: 1978 RVA: 0x00026BB8 File Offset: 0x00024DB8
		public static void Initialize(Assembly[] assemblies)
		{
			Utils._assemblies = assemblies;
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00026BC0 File Offset: 0x00024DC0
		public static MenuItemAttribute GetMenuAttribute(Type type)
		{
			object[] customAttributes = type.GetCustomAttributes(typeof(MenuItemAttribute), false);
			if (customAttributes.Length > 0)
			{
				return customAttributes[0] as MenuItemAttribute;
			}
			return null;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00026BF4 File Offset: 0x00024DF4
		public static PropertyAttribute GetPropertyAttribute(Type type, string name)
		{
			FieldInfo field = type.GetField(name);
			if (field != null)
			{
				object[] customAttributes = field.GetCustomAttributes(typeof(PropertyAttribute), true);
				if (customAttributes.Length > 0)
				{
					return customAttributes[0] as PropertyAttribute;
				}
			}
			return null;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00026C34 File Offset: 0x00024E34
		public static VariableAttribute GetVariableAttribute(Type type, string name)
		{
			FieldInfo field = type.GetField(name);
			if (field != null)
			{
				object[] customAttributes = field.GetCustomAttributes(typeof(VariableAttribute), true);
				if (customAttributes.Length > 0)
				{
					return customAttributes[0] as VariableAttribute;
				}
			}
			return null;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00026C74 File Offset: 0x00024E74
		public static TriggerAttribute GetTriggerAttribute(Type type, string name)
		{
			FieldInfo field = type.GetField(name);
			if (field != null)
			{
				object[] customAttributes = field.GetCustomAttributes(typeof(TriggerAttribute), true);
				if (customAttributes.Length > 0)
				{
					return customAttributes[0] as TriggerAttribute;
				}
			}
			return null;
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00026CB4 File Offset: 0x00024EB4
		public static EntryAttribute GetEntryAttribute(Type type, string name)
		{
			MethodInfo method = type.GetMethod(name);
			if (method != null)
			{
				object[] customAttributes = method.GetCustomAttributes(typeof(EntryAttribute), true);
				if (customAttributes.Length > 0)
				{
					return customAttributes[0] as EntryAttribute;
				}
			}
			return null;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00026CF4 File Offset: 0x00024EF4
		public static Type[] GetAllTypes()
		{
			List<Type> list = new List<Type>();
			foreach (Assembly assembly in Utils._assemblies)
			{
				foreach (Type type in assembly.GetTypes())
				{
					if (type.GetCustomAttributes(typeof(MenuItemAttribute), false).Length > 0)
					{
						list.Add(type);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00026D78 File Offset: 0x00024F78
		public static NodeType GetNodeType(Type type)
		{
			if (type.IsSubclassOf(typeof(EB.Sequence.Runtime.Event)))
			{
				return NodeType.Event;
			}
			if (type.IsSubclassOf(typeof(EB.Sequence.Runtime.Action)))
			{
				return NodeType.Action;
			}
			if (type.IsSubclassOf(typeof(Condition)))
			{
				return NodeType.Condition;
			}
			if (type.IsSubclassOf(typeof(Variable)))
			{
				return NodeType.Variable;
			}
			throw new global::System.Exception("Invalid node type of type: " + type.Name);
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00026DF8 File Offset: 0x00024FF8
		public static PropertyType GetPropertyType(Type type)
		{
			if (type == typeof(int))
			{
				return PropertyType.Int;
			}
			if (type == typeof(float))
			{
				return PropertyType.Float;
			}
			if (type == typeof(string))
			{
				return PropertyType.String;
			}
			if (type == typeof(GameObject))
			{
				return PropertyType.GameObject;
			}
			if (type == typeof(bool))
			{
				return PropertyType.Boolean;
			}
			if (type == typeof(Color))
			{
				return PropertyType.Color;
			}
			if (type == typeof(Vector2))
			{
				return PropertyType.Vector2;
			}
			if (type == typeof(Vector3))
			{
				return PropertyType.Vector3;
			}
			if (type == typeof(Vector4))
			{
				return PropertyType.Vector4;
			}
			throw new global::System.Exception("Invalid property of type: " + type.Name);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00026EC0 File Offset: 0x000250C0
		public static Type GetTypeFromName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			Type type = Type.GetType(name, false);
			if (type == null)
			{
				foreach (Assembly assembly in Utils._assemblies)
				{
					type = assembly.GetType(name, false);
					if (type != null)
					{
						return type;
					}
				}
			}
			return type;
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x00026F18 File Offset: 0x00025118
		public static EB.Sequence.Serialization.Node CreateSerializationNode(Type runtimeType, int id)
		{
			EB.Sequence.Serialization.Node node = new EB.Sequence.Serialization.Node();
			node.nodeType = Utils.GetNodeType(runtimeType);
			node.id = id;
			node.RuntimeType = runtimeType;
			Utils.UpdateSerializationNode(node);
			return node;
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x00026F4C File Offset: 0x0002514C
		public static void UpdateSerializationNode(EB.Sequence.Serialization.Node node)
		{
			Type runtimeType = node.RuntimeType;
			if (runtimeType != null)
			{
				object obj = Activator.CreateInstance(runtimeType);
				foreach (FieldInfo fieldInfo in runtimeType.GetFields())
				{
					PropertyAttribute[] array = (PropertyAttribute[])fieldInfo.GetCustomAttributes(typeof(PropertyAttribute), true);
					if (array.Length > 0)
					{
						if (fieldInfo.FieldType.IsArray)
						{
							PropertyArray propertyArray = node.GetPropertyArray(fieldInfo.Name);
							if (propertyArray == null)
							{
								propertyArray = new PropertyArray();
								propertyArray.name = fieldInfo.Name;
								propertyArray.type = Utils.GetPropertyType(fieldInfo.FieldType.GetElementType());
								node.propertyArrays.Add(propertyArray);
							}
							foreach (Property property in propertyArray.items)
							{
								property.Value = property.Value;
							}
						}
						else
						{
							Property property2 = node.GetProperty(fieldInfo.Name);
							if (property2 == null)
							{
								property2 = new Property();
								property2.name = fieldInfo.Name;
								property2.type = Utils.GetPropertyType(fieldInfo.FieldType);
								property2.Value = fieldInfo.GetValue(obj);
								node.properties.Add(property2);
							}
							property2.Value = property2.Value;
						}
					}
				}
				foreach (Property property3 in node.properties.ToArray())
				{
					FieldInfo field = runtimeType.GetField(property3.name);
					if (field == null || field.GetCustomAttributes(typeof(PropertyAttribute), true).Length == 0)
					{
						node.properties.Remove(property3);
					}
				}
				foreach (PropertyArray propertyArray2 in node.propertyArrays.ToArray())
				{
					FieldInfo field2 = runtimeType.GetField(propertyArray2.name);
					if (field2 == null || field2.GetCustomAttributes(typeof(PropertyAttribute), true).Length == 0)
					{
						node.propertyArrays.Remove(propertyArray2);
					}
				}
			}
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x000271B4 File Offset: 0x000253B4
		public static EB.Sequence.Runtime.Node CreateRuntimeNode(EB.Sequence.Serialization.Node node, Component parent)
		{
			Type runtimeType = node.RuntimeType;
			if (runtimeType == null)
			{
				Debug.LogError("No type for class " + node.runtimeTypeName, new object[0]);
				return null;
			}
			EB.Sequence.Runtime.Node node2 = (EB.Sequence.Runtime.Node)Activator.CreateInstance(runtimeType);
			node2.Parent = parent;
			node2.Id = node.id;
			foreach (Property property in node.properties)
			{
				FieldInfo field = runtimeType.GetField(property.name);
				if (field != null && !field.FieldType.IsArray)
				{
					field.SetValue(node2, property.Value);
				}
			}
			foreach (PropertyArray propertyArray in node.propertyArrays)
			{
				FieldInfo field2 = runtimeType.GetField(propertyArray.name);
				if (field2 == null || !field2.FieldType.IsArray)
				{
					Debug.LogWarning("Failed to find property:" + propertyArray.name, new object[0]);
				}
				else
				{
					Array array = Array.CreateInstance(field2.FieldType.GetElementType(), propertyArray.items.Count);
					for (int i = 0; i < propertyArray.items.Count; i++)
					{
						array.SetValue(propertyArray.items[i].Value, i);
					}
					field2.SetValue(node2, array);
				}
			}
			node2.Init();
			return node2;
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x0002739C File Offset: 0x0002559C
		public static void SetProperyValue(EB.Sequence.Serialization.Node node, string name, object value)
		{
			foreach (Property property in node.properties)
			{
				if (property.name == name)
				{
					property.Value = value;
				}
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00027414 File Offset: 0x00025614
		public static string EditorName(string name, Type type)
		{
			TriggerAttribute triggerAttribute = Utils.GetTriggerAttribute(type, name);
			if (triggerAttribute != null && !string.IsNullOrEmpty(triggerAttribute.EditorName))
			{
				return triggerAttribute.EditorName;
			}
			return Utils.NiceName(name);
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x0002744C File Offset: 0x0002564C
		public static string NiceName(string name)
		{
			string[] array = name.Split(new char[] { '_' });
			name = array[array.Length - 1];
			string text = string.Empty;
			while (name.Length > 0)
			{
				int num = name.IndexOfAny(Utils.UpperCase, 1);
				if (num > 0)
				{
					text = text + name.Substring(0, num) + " ";
					name = name.Substring(num);
				}
				else
				{
					text += name;
					name = string.Empty;
				}
			}
			return text;
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x000274D4 File Offset: 0x000256D4
		public static bool IsCompatableType(Type type1, Type type2)
		{
			type1 = type1 ?? typeof(object);
			type2 = type2 ?? typeof(object);
			if (type1 == type2)
			{
				return true;
			}
			if (type1.IsArray)
			{
				return Utils.IsCompatableType(type1.GetElementType(), type2);
			}
			return type1.IsSubclassOf(type2);
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00027534 File Offset: 0x00025734
		public static bool ValidateTrigger(EB.Sequence.Serialization.Node node, string name)
		{
			FieldInfo field = node.RuntimeType.GetField(Utils.FieldName(name));
			return field != null && Utils.IsCompatableType(field.FieldType, typeof(Trigger));
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00027570 File Offset: 0x00025770
		public static bool ValidateVariable(EB.Sequence.Serialization.Node node, string name)
		{
			FieldInfo field = node.RuntimeType.GetField(Utils.FieldName(name));
			if (field != null)
			{
				return Utils.IsCompatableType(field.FieldType, typeof(Variable));
			}
			return node.nodeType == NodeType.Variable && name == "Value";
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x000275CC File Offset: 0x000257CC
		public static bool ValidateVariableTypes(EB.Sequence.Serialization.Node variable, EB.Sequence.Serialization.Node input, string name)
		{
			MenuItemAttribute menuAttribute = Utils.GetMenuAttribute(variable.RuntimeType);
			VariableAttribute variableAttribute = Utils.GetVariableAttribute(input.RuntimeType, Utils.FieldName(name));
			return menuAttribute != null && variableAttribute != null && Utils.IsCompatableType(menuAttribute.VariableType, variableAttribute.ExpectedType);
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00027618 File Offset: 0x00025818
		public static bool ValidateEntry(EB.Sequence.Serialization.Node node, string name)
		{
			return Utils.GetEntryAttribute(node.RuntimeType, name) != null;
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0002763C File Offset: 0x0002583C
		public static T[] GetObjectList<T>(object value)
		{
			List<T> list = new List<T>();
			if (value != null)
			{
				if (value is T)
				{
					list.Add((T)((object)value));
				}
				else if (value is IEnumerable)
				{
					IEnumerable enumerable = (IEnumerable)value;
					foreach (object obj in enumerable)
					{
						T[] objectList = Utils.GetObjectList<T>(obj);
						foreach (T t in objectList)
						{
							list.Add(t);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00027718 File Offset: 0x00025918
		public static bool Filter<T>(Variable variable, T obj)
		{
			return variable.IsNull || Utils.Contains<T>(variable.Value, obj);
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00027734 File Offset: 0x00025934
		public static bool Contains<T>(object value, T obj)
		{
			if (value != null)
			{
				if (value is T)
				{
					return obj.Equals(value);
				}
				if (value is IEnumerable)
				{
					IEnumerable enumerable = (IEnumerable)value;
					foreach (object obj2 in enumerable)
					{
						if (Utils.Contains<T>(obj2, obj))
						{
							return true;
						}
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x000277E0 File Offset: 0x000259E0
		public static LinkFieldInfo ParseField(string name)
		{
			string[] array = name.Split(Utils.kSplits, StringSplitOptions.RemoveEmptyEntries);
			LinkFieldInfo linkFieldInfo;
			if (array.Length == 1)
			{
				linkFieldInfo.field = name;
				linkFieldInfo.index = -1;
			}
			else
			{
				linkFieldInfo.field = array[0];
				linkFieldInfo.index = int.Parse(array[1]);
			}
			return linkFieldInfo;
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00027834 File Offset: 0x00025A34
		public static string FieldName(string name)
		{
			int num = name.IndexOf('[');
			if (num >= 0)
			{
				return name.Substring(0, num);
			}
			return name;
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0002785C File Offset: 0x00025A5C
		public static Utils.LinkType GetLinkType(EB.Sequence.Serialization.Node node, string name)
		{
			if (node.nodeType == NodeType.Variable && (name == "Value" || name == string.Empty))
			{
				return Utils.LinkType.Variable;
			}
			string text = Utils.FieldName(name);
			VariableAttribute variableAttribute = Utils.GetVariableAttribute(node.RuntimeType, text);
			if (variableAttribute != null)
			{
				return Utils.LinkType.Variable;
			}
			TriggerAttribute triggerAttribute = Utils.GetTriggerAttribute(node.RuntimeType, text);
			if (triggerAttribute != null)
			{
				return Utils.LinkType.Trigger;
			}
			EntryAttribute entryAttribute = Utils.GetEntryAttribute(node.RuntimeType, text);
			if (entryAttribute != null)
			{
				return Utils.LinkType.Entry;
			}
			return Utils.LinkType.None;
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x000278E0 File Offset: 0x00025AE0
		public static Utils.ValidateLinkResult ValidateLink(EB.Sequence.Serialization.Node outNode, string outName, EB.Sequence.Serialization.Node inNode, string inName)
		{
			Utils.LinkType linkType = Utils.GetLinkType(outNode, outName);
			Utils.LinkType linkType2 = Utils.GetLinkType(inNode, inName);
			Debug.Log(string.Format("ValidateLink: ({0}:{1} => {2}:{3})", new object[] { linkType, outName, linkType2, inName }), new object[0]);
			Utils.LinkType linkType3 = linkType;
			if (linkType3 != Utils.LinkType.Variable)
			{
				if (linkType3 == Utils.LinkType.Trigger)
				{
					if (Utils.ValidateTrigger(outNode, outName) && linkType2 == Utils.LinkType.Entry && Utils.ValidateEntry(inNode, inName))
					{
						return Utils.ValidateLinkResult.Ok;
					}
				}
			}
			else if (Utils.ValidateVariable(outNode, outName) && linkType2 == Utils.LinkType.Variable && Utils.ValidateVariable(inNode, inName))
			{
				if (Utils.ValidateVariableTypes(outNode, inNode, inName))
				{
					Debug.LogWarning("Invalid Variable: " + inName, new object[0]);
					return Utils.ValidateLinkResult.Ok;
				}
				Debug.LogWarning("Invalid Variable Type: " + inName, new object[0]);
				return Utils.ValidateLinkResult.InvalidType;
			}
			return Utils.ValidateLinkResult.InvalidLink;
		}

		// Token: 0x04000501 RID: 1281
		private static Assembly[] _assemblies = new Assembly[0];

		// Token: 0x04000502 RID: 1282
		private static char[] UpperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();

		// Token: 0x04000503 RID: 1283
		private static char[] kSplits = new char[] { '[', ']' };

		// Token: 0x0200011D RID: 285
		public enum ValidateLinkResult
		{
			// Token: 0x04000505 RID: 1285
			Ok,
			// Token: 0x04000506 RID: 1286
			InvalidType,
			// Token: 0x04000507 RID: 1287
			InvalidLink
		}

		// Token: 0x0200011E RID: 286
		public enum LinkType
		{
			// Token: 0x04000509 RID: 1289
			None,
			// Token: 0x0400050A RID: 1290
			Variable,
			// Token: 0x0400050B RID: 1291
			Trigger,
			// Token: 0x0400050C RID: 1292
			Entry
		}
	}
}
