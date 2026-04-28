using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000276 RID: 630
[AddComponentMenu("NGUI/Internal/Debug")]
public class NGUIDebug : MonoBehaviour
{
	// Token: 0x06001281 RID: 4737 RVA: 0x0005107C File Offset: 0x0004F27C
	public static void Log(string text)
	{
		if (Application.isPlaying)
		{
			if (NGUIDebug.mLines.Count > 20)
			{
				NGUIDebug.mLines.RemoveAt(0);
			}
			NGUIDebug.mLines.Add(text);
			if (NGUIDebug.mInstance == null)
			{
				GameObject gameObject = new GameObject("_NGUI Debug");
				NGUIDebug.mInstance = gameObject.AddComponent<NGUIDebug>();
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}
		else
		{
			global::EB.Debug.Log(text, new object[0]);
		}
	}

	// Token: 0x06001282 RID: 4738 RVA: 0x000510F8 File Offset: 0x0004F2F8
	public static void DrawBounds(Bounds b)
	{
		Vector3 center = b.center;
		Vector3 vector = b.center - b.extents;
		Vector3 vector2 = b.center + b.extents;
		global::UnityEngine.Debug.DrawLine(new Vector3(vector.x, vector.y, center.z), new Vector3(vector2.x, vector.y, center.z), Color.red);
		global::UnityEngine.Debug.DrawLine(new Vector3(vector.x, vector.y, center.z), new Vector3(vector.x, vector2.y, center.z), Color.red);
		global::UnityEngine.Debug.DrawLine(new Vector3(vector2.x, vector.y, center.z), new Vector3(vector2.x, vector2.y, center.z), Color.red);
		global::UnityEngine.Debug.DrawLine(new Vector3(vector.x, vector2.y, center.z), new Vector3(vector2.x, vector2.y, center.z), Color.red);
	}

	// Token: 0x06001283 RID: 4739 RVA: 0x00051230 File Offset: 0x0004F430
	private void OnGUI()
	{
		int i = 0;
		int count = NGUIDebug.mLines.Count;
		while (i < count)
		{
			GUILayout.Label(NGUIDebug.mLines[i], new GUILayoutOption[0]);
			i++;
		}
	}

	// Token: 0x04000AF1 RID: 2801
	private static List<string> mLines = new List<string>();

	// Token: 0x04000AF2 RID: 2802
	private static NGUIDebug mInstance = null;
}
