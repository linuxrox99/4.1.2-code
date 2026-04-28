using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB
{
	// Token: 0x0200009B RID: 155
	public static class Util
	{
		// Token: 0x06000500 RID: 1280 RVA: 0x00018FE8 File Offset: 0x000171E8
		public static T[] GetEnumValues<T>()
		{
			return (T[])Enum.GetValues(typeof(T));
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00019000 File Offset: 0x00017200
		public static T GetEnumValueFromString<T>(string s)
		{
			T t;
			try
			{
				t = (T)((object)Enum.Parse(typeof(T), s, true));
			}
			catch
			{
				t = default(T);
			}
			return t;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00019060 File Offset: 0x00017260
		public static Hashtable FromList(params object[] list)
		{
			if ((list.Length & 1) == 1)
			{
				throw new Exception("List must be even length!");
			}
			Hashtable hashtable = new Hashtable();
			int num = list.Length / 2;
			for (int i = 0; i < num; i++)
			{
				hashtable.Add(list[i * 2], list[i * 2 + 1]);
			}
			return hashtable;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000190B4 File Offset: 0x000172B4
		public static Rect RectFromPointSize(Vector2 pt, Vector2 size)
		{
			Vector2 vector = size * 0.5f;
			return new Rect(pt.x - vector.x, pt.y - vector.y, size.x, size.y);
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00019100 File Offset: 0x00017300
		public static Vector2 ScreenSize
		{
			get
			{
				return new Vector2((float)Screen.width, (float)Screen.height);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x00019114 File Offset: 0x00017314
		public static Vector2 ScreenCenter
		{
			get
			{
				return Util.ScreenSize * 0.5f;
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00019128 File Offset: 0x00017328
		public static void SetActiveRecursive(GameObject obj, bool active)
		{
			if (obj != null)
			{
				obj.SetActive(active);
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Util.SetActiveRecursive(transform.gameObject, active);
				}
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x000191B0 File Offset: 0x000173B0
		public static void SetActiveRecursive(GameObject obj, string name, bool active)
		{
			Util.SetActiveRecursive(Util.GetObject(obj, name, true), active);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000191C0 File Offset: 0x000173C0
		public static void SetLayerRecursive(GameObject obj, string name, int layer)
		{
			Util.SetLayerRecursive(Util.GetObject(obj, name), layer);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x000191D0 File Offset: 0x000173D0
		public static void SetLayerRecursive(GameObject obj, int layer)
		{
			if (obj != null)
			{
				obj.layer = layer;
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Util.SetLayerRecursive(transform.gameObject, layer);
				}
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00019258 File Offset: 0x00017458
		public static void SetLayerRecursive(GameObject obj, int layer, int checkLayer)
		{
			if (obj != null && obj.layer == checkLayer)
			{
				obj.layer = layer;
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Util.SetLayerRecursive(transform.gameObject, layer, checkLayer);
				}
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000192EC File Offset: 0x000174EC
		public static void SetLayerRecursiveCheckRoot(GameObject obj, string name, int layer)
		{
			if (obj != null && obj.layer != layer)
			{
				Util.SetLayerRecursive(obj, name, layer);
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001931C File Offset: 0x0001751C
		public static void SetLayerRecursiveCheckRoot(GameObject root, int layer)
		{
			if (root != null && root.layer != layer)
			{
				Util.SetLayerRecursive(root, layer);
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00019340 File Offset: 0x00017540
		public static T FindComponent<T>(GameObject obj) where T : Component
		{
			if (obj != null)
			{
				T t = obj.GetComponent<T>();
				if (t != null)
				{
					return t;
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					t = Util.FindComponent<T>(transform.gameObject);
					if (t != null)
					{
						return t;
					}
				}
			}
			return (T)((object)null);
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00019400 File Offset: 0x00017600
		public static Component FindComponent(GameObject obj, Type type)
		{
			if (obj != null)
			{
				Component component = obj.GetComponent(type);
				if (component != null)
				{
					return component;
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					component = Util.FindComponent(transform.gameObject, type);
					if (component != null)
					{
						return component;
					}
				}
			}
			return null;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x000194B0 File Offset: 0x000176B0
		public static T FindComponentUpwards<T>(GameObject obj) where T : Component
		{
			if (obj != null)
			{
				T t = obj.GetComponent<T>();
				if (t != null)
				{
					return t;
				}
				Transform parent = obj.transform.parent;
				if (parent != null)
				{
					t = Util.FindComponentUpwards<T>(obj.transform.parent.gameObject);
					if (t != null)
					{
						return t;
					}
				}
			}
			return (T)((object)null);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001952C File Offset: 0x0001772C
		public static Component[] FindAllComponents(GameObject obj, Type type)
		{
			List<Component> list = new List<Component>();
			if (obj != null)
			{
				Component[] array = obj.GetComponents(type);
				if (array != null)
				{
					foreach (Component component in array)
					{
						list.Add(component);
					}
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					array = Util.FindAllComponents(transform.gameObject, type);
					if (array != null)
					{
						foreach (Component component2 in array)
						{
							list.Add(component2);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00019628 File Offset: 0x00017828
		public static T[] FindAllComponents<T>(GameObject obj) where T : Component
		{
			List<T> list = new List<T>();
			if (obj != null)
			{
				T[] array = obj.GetComponents<T>();
				if (array != null)
				{
					foreach (T t in array)
					{
						list.Add(t);
					}
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					array = Util.FindAllComponents<T>(transform.gameObject);
					if (array != null)
					{
						foreach (T t2 in array)
						{
							list.Add(t2);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001972C File Offset: 0x0001792C
		public static void Parent(GameObject parent, string name, GameObject child)
		{
			Util.Parent(Util.GetObjectExactMatch(parent, name), child);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001973C File Offset: 0x0001793C
		public static void Parent(Transform parent, Transform child)
		{
			Vector3 localPosition = child.localPosition;
			Quaternion localRotation = child.localRotation;
			Vector3 localScale = child.localScale;
			child.parent = parent;
			child.localPosition = localPosition;
			child.localRotation = localRotation;
			child.localScale = localScale;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0001977C File Offset: 0x0001797C
		public static void Parent(GameObject parent, GameObject child)
		{
			if (parent != null && child != null)
			{
				Util.Parent(parent.transform, child.transform);
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000197B4 File Offset: 0x000179B4
		public static GameObject[] GetObjects(GameObject obj, string name = null)
		{
			List<GameObject> list = new List<GameObject>();
			if (obj == null)
			{
				return list.ToArray();
			}
			if (name == null || obj.name.Contains(name))
			{
				list.Add(obj);
			}
			foreach (object obj2 in obj.transform)
			{
				Transform transform = (Transform)obj2;
				GameObject[] objects = Util.GetObjects(transform.gameObject, name);
				foreach (GameObject gameObject in objects)
				{
					list.Add(gameObject);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00019894 File Offset: 0x00017A94
		public static GameObject GetObject(GameObject obj, string name)
		{
			return Util.GetObject(obj, name, false);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000198A0 File Offset: 0x00017AA0
		public static GameObject GetObjectExactMatch(GameObject obj, string name)
		{
			return Util.GetObject(obj, name, true);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x000198AC File Offset: 0x00017AAC
		public static GameObject GetObject(GameObject obj, string name, bool bExactMatch)
		{
			if (obj == null || string.IsNullOrEmpty(name))
			{
				return null;
			}
			if (!bExactMatch)
			{
				if (obj.name.Contains(name))
				{
					return obj;
				}
			}
			else if (obj.name == name)
			{
				return obj;
			}
			Transform transform = obj.transform;
			if (transform)
			{
				int childCount = transform.GetChildCount();
				for (int i = 0; i < childCount; i++)
				{
					Transform child = transform.GetChild(i);
					if (child)
					{
						GameObject @object = Util.GetObject(child.gameObject, name, bExactMatch);
						if (@object != null)
						{
							return @object;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00019968 File Offset: 0x00017B68
		public static Material[] GatherMaterials(GameObject obj, string name)
		{
			List<Material> list = new List<Material>();
			if (obj != null)
			{
				if (obj.renderer != null)
				{
					if (string.IsNullOrEmpty(name))
					{
						foreach (Material material in obj.renderer.materials)
						{
							list.Add(material);
						}
					}
					else
					{
						foreach (Material material2 in obj.renderer.materials)
						{
							if (material2.name.Contains(name))
							{
								list.Add(material2);
							}
						}
					}
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Material[] array = Util.GatherMaterials(transform.gameObject, name);
					foreach (Material material3 in array)
					{
						list.Add(material3);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00019AC0 File Offset: 0x00017CC0
		public static int[] GetIntArray(ArrayList data)
		{
			List<int> list = new List<int>();
			if (data != null)
			{
				foreach (object obj in data)
				{
					if (obj != null)
					{
						int num = 0;
						if (int.TryParse(obj.ToString(), out num))
						{
							list.Add(num);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00019B54 File Offset: 0x00017D54
		public static void BroadcastMessage(string message)
		{
			foreach (GameObject gameObject in global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)))
			{
				if (gameObject)
				{
					gameObject.SendMessage(message, SendMessageOptions.DontRequireReceiver);
				}
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00019BA4 File Offset: 0x00017DA4
		public static void BroadcastMessage(string message, object value)
		{
			foreach (GameObject gameObject in global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)))
			{
				if (gameObject)
				{
					gameObject.SendMessage(message, value, SendMessageOptions.DontRequireReceiver);
				}
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00019BF4 File Offset: 0x00017DF4
		public static float[] GetFloatArray(ArrayList data)
		{
			List<float> list = new List<float>();
			if (data != null)
			{
				foreach (object obj in data)
				{
					if (obj != null)
					{
						float num = 0f;
						if (float.TryParse(obj.ToString(), out num))
						{
							list.Add(num);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00019C8C File Offset: 0x00017E8C
		public static Transform Ascend(string ancestorName, Transform child)
		{
			if (!(child.transform.parent != null))
			{
				return null;
			}
			if (child.transform.parent.name == ancestorName)
			{
				return child.transform.parent;
			}
			return Util.Ascend(ancestorName, child.transform.parent);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00019CEC File Offset: 0x00017EEC
		public static bool FloatEquals(float a, float b, float epsilon)
		{
			return Mathf.Abs(a - b) <= epsilon;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00019CFC File Offset: 0x00017EFC
		public static Color ColourFromString(string rgba, Color defaultValue)
		{
			if (rgba != null && rgba.StartsWith("rgba(") && rgba.EndsWith(")"))
			{
				string text = rgba.Substring(5, rgba.Length - 6);
				string[] array = text.Split(new char[] { ',' });
				int num;
				int num2;
				int num3;
				float num4;
				if (array.Length == 4 && int.TryParse(array[0], out num) && int.TryParse(array[1], out num2) && int.TryParse(array[2], out num3) && float.TryParse(array[3], out num4))
				{
					Color white = Color.white;
					white.r = (float)num / 255f;
					white.g = (float)num2 / 255f;
					white.b = (float)num3 / 255f;
					white.a = num4;
					return white;
				}
			}
			return defaultValue;
		}
	}
}
