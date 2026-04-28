using System;
using System.Reflection;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020000A5 RID: 165
	public static class Utils
	{
		// Token: 0x06000558 RID: 1368 RVA: 0x0001AFE0 File Offset: 0x000191E0
		public static bool HasGroupInput(GroupType type)
		{
			switch (type)
			{
			case GroupType.Actor:
			case GroupType.Camera:
			case GroupType.ImageEffect:
				return true;
			}
			return false;
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0001B014 File Offset: 0x00019214
		public static bool HasBlendMode(TrackType type)
		{
			switch (type)
			{
			case TrackType.Event:
			case TrackType.EnableComponent:
				return false;
			}
			return true;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0001B044 File Offset: 0x00019244
		private static void SetValue(FieldInfo field, object instance, object value)
		{
			try
			{
				field.SetValue(instance, value);
			}
			catch
			{
			}
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0001B080 File Offset: 0x00019280
		public static void ApplyVariable(VariableType type, FieldInfo field, object instance, float blend, KeyFrame from, KeyFrame to)
		{
			switch (type)
			{
			case VariableType.Float:
				Utils.SetValue(field, instance, Mathf.Lerp(from.FloatValue, to.FloatValue, blend));
				break;
			case VariableType.Vector2:
				Utils.SetValue(field, instance, Vector2.Lerp(from.Vector2Value, to.Vector2Value, blend));
				break;
			case VariableType.Vector3:
				Utils.SetValue(field, instance, Vector3.Lerp(from.Vector3Value, to.Vector3Value, blend));
				break;
			case VariableType.Vector4:
				Utils.SetValue(field, instance, Vector4.Lerp(from.Vector4Value, to.Vector4Value, blend));
				break;
			case VariableType.Color:
				Utils.SetValue(field, instance, Color.Lerp(from.ColorValue, to.ColorValue, blend));
				break;
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0001B16C File Offset: 0x0001936C
		public static VariableType GetVariableType(FieldInfo field)
		{
			if (field != null)
			{
				if (field.FieldType == typeof(float))
				{
					return VariableType.Float;
				}
				if (field.FieldType == typeof(Vector2))
				{
					return VariableType.Vector2;
				}
				if (field.FieldType == typeof(Vector3))
				{
					return VariableType.Vector3;
				}
				if (field.FieldType == typeof(Vector4))
				{
					return VariableType.Vector4;
				}
				if (field.FieldType == typeof(Color))
				{
					return VariableType.Color;
				}
			}
			return VariableType.None;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001B1F4 File Offset: 0x000193F4
		public static Type GetType(string name)
		{
			return Type.GetType(name, false);
		}
	}
}
