using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001C8 RID: 456
public static class Misc
{
	// Token: 0x06000AFA RID: 2810 RVA: 0x00044358 File Offset: 0x00042558
	public static bool IsPhone()
	{
		return false;
	}

	// Token: 0x06000AFB RID: 2811 RVA: 0x0004435C File Offset: 0x0004255C
	public static bool IsTablet()
	{
		return false;
	}

	// Token: 0x06000AFC RID: 2812 RVA: 0x00044360 File Offset: 0x00042560
	public static bool IsRetina()
	{
		return Screen.dpi > 300f;
	}

	// Token: 0x06000AFD RID: 2813 RVA: 0x00044374 File Offset: 0x00042574
	public static bool IsSlow()
	{
		return false;
	}

	// Token: 0x06000AFE RID: 2814 RVA: 0x00044378 File Offset: 0x00042578
	public static float OSVersion()
	{
		return -1f;
	}

	// Token: 0x06000AFF RID: 2815 RVA: 0x0004438C File Offset: 0x0004258C
	public static Mesh MakeQuadMesh(float xmin, float ymin, float xmax, float ymax)
	{
		return new Mesh
		{
			vertices = new Vector3[]
			{
				new Vector3(xmin, ymin, 0f),
				new Vector3(xmin, ymax, 0f),
				new Vector3(xmax, ymax, 0f),
				new Vector3(xmax, ymin, 0f)
			},
			uv = new Vector2[]
			{
				new Vector2(0f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 0f)
			},
			triangles = new int[] { 0, 1, 3, 1, 2, 3 }
		};
	}

	// Token: 0x06000B00 RID: 2816 RVA: 0x0004449C File Offset: 0x0004269C
	public static Mesh MakeCircleMesh(float radius, int segs)
	{
		Mesh mesh = new Mesh();
		Vector3[] array = new Vector3[segs + 1];
		Vector2[] array2 = new Vector2[segs + 1];
		int[] array3 = new int[segs * 3];
		float num = 360f / (float)segs * 0.0174532924f;
		float num2 = Mathf.Sin(num);
		float num3 = Mathf.Cos(num);
		float num4 = 1f;
		float num5 = 0f;
		int i;
		for (i = 0; i < segs; i++)
		{
			array[i] = new Vector3(num4 * radius, num5 * radius, 0f);
			array2[i] = new Vector2(num4 * radius + 0.5f, num5 * radius + 0.5f);
			float num6 = num4 * num3 - num5 * num2;
			num5 = num4 * num2 + num5 * num3;
			num4 = num6;
			int num7 = i * 3;
			array3[num7] = (i + 1) % segs;
			array3[num7 + 1] = i % segs;
			array3[num7 + 2] = segs;
		}
		array[i] = Vector3.zero;
		array2[i] = new Vector2(0.5f, 0.5f);
		mesh.vertices = array;
		mesh.triangles = array3;
		mesh.uv = array2;
		return mesh;
	}

	// Token: 0x06000B01 RID: 2817 RVA: 0x000445D8 File Offset: 0x000427D8
	public static GameObject[] GetObjects(GameObject obj, string name)
	{
		List<GameObject> list = new List<GameObject>();
		if (obj == null)
		{
			return list.ToArray();
		}
		if (obj.name.Contains(name))
		{
			list.Add(obj);
		}
		foreach (object obj2 in obj.transform)
		{
			Transform transform = (Transform)obj2;
			foreach (GameObject gameObject in Misc.GetObjects(transform.gameObject, name))
			{
				list.Add(gameObject);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x000446B0 File Offset: 0x000428B0
	public static GameObject GetObject(GameObject obj, string name)
	{
		return Misc.GetObject(obj, name, false);
	}

	// Token: 0x06000B03 RID: 2819 RVA: 0x000446BC File Offset: 0x000428BC
	public static GameObject GetObjectExactMatch(GameObject obj, string name)
	{
		return Misc.GetObject(obj, name, true);
	}

	// Token: 0x06000B04 RID: 2820 RVA: 0x000446C8 File Offset: 0x000428C8
	public static GameObject GetObject(GameObject obj, string name, bool bExactMatch)
	{
		if (obj == null)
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
		foreach (object obj2 in obj.transform)
		{
			Transform transform = (Transform)obj2;
			GameObject @object = Misc.GetObject(transform.gameObject, name, bExactMatch);
			if (@object != null)
			{
				return @object;
			}
		}
		return null;
	}

	// Token: 0x06000B05 RID: 2821 RVA: 0x00044798 File Offset: 0x00042998
	public static T FindOrAdd<T>(GameObject root) where T : Component
	{
		T component = root.GetComponent<T>();
		if (!component)
		{
			return root.AddComponent<T>();
		}
		return component;
	}

	// Token: 0x06000B06 RID: 2822 RVA: 0x000447C4 File Offset: 0x000429C4
	public static T FindInTreeOrAdd<T>(GameObject root) where T : Component
	{
		T componentInChildren = root.GetComponentInChildren<T>();
		if (!componentInChildren)
		{
			return root.AddComponent<T>();
		}
		return componentInChildren;
	}

	// Token: 0x06000B07 RID: 2823 RVA: 0x000447F0 File Offset: 0x000429F0
	public static string GetLocaleSuffix()
	{
		switch (global::EB.Version.GetCountry())
		{
		case Country.Argentina:
		case Country.Bolivia:
		case Country.Chile:
		case Country.Colombia:
		case Country.CostaRica:
		case Country.DominicanRepublic:
		case Country.Ecuador:
		case Country.ElSalvador:
		case Country.Guatemala:
		case Country.Honduras:
		case Country.Mexico:
		case Country.Nicaragua:
		case Country.Panama:
		case Country.Paraguay:
		case Country.Peru:
		case Country.Uruguay:
		case Country.Venezuela:
			return "SP_LATAM";
		case Country.Brazil:
			return "BRZ";
		case Country.China:
			return "SIM_CHN";
		case Country.France:
			return "FR";
		case Country.Germany:
			return "GER";
		case Country.HongKong:
			return "HK";
		case Country.Italy:
			return "ITY";
		case Country.Japon:
			return "JAP";
		case Country.Korea:
			return "KOR";
		case Country.Portugal:
			return "POR";
		case Country.Russia:
			return "RUS";
		case Country.Spain:
			return "SP_SPAIN";
		case Country.Taiwan:
			return "TRAD_CHN";
		}
		return "ENG";
	}
}
