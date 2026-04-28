using System;
using System.Collections.Generic;
using System.IO;
using EB;
using UnityEngine;

// Token: 0x02000278 RID: 632
public static class NGUITools
{
	// Token: 0x170002FD RID: 765
	// (get) Token: 0x060012A5 RID: 4773 RVA: 0x00052234 File Offset: 0x00050434
	// (set) Token: 0x060012A6 RID: 4774 RVA: 0x00052260 File Offset: 0x00050460
	public static float soundVolume
	{
		get
		{
			if (!NGUITools.mLoaded)
			{
				NGUITools.mLoaded = true;
				NGUITools.mGlobalVolume = PlayerPrefs.GetFloat("Sound", 1f);
			}
			return NGUITools.mGlobalVolume;
		}
		set
		{
			if (NGUITools.mGlobalVolume != value)
			{
				NGUITools.mLoaded = true;
				NGUITools.mGlobalVolume = value;
				PlayerPrefs.SetFloat("Sound", value);
			}
		}
	}

	// Token: 0x170002FE RID: 766
	// (get) Token: 0x060012A7 RID: 4775 RVA: 0x00052290 File Offset: 0x00050490
	public static bool fileAccess
	{
		get
		{
			return Application.platform != RuntimePlatform.WindowsWebPlayer && Application.platform != RuntimePlatform.OSXWebPlayer;
		}
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x000522AC File Offset: 0x000504AC
	public static AudioSource PlaySound(AudioClip clip)
	{
		return NGUITools.PlaySound(clip, 1f, 1f);
	}

	// Token: 0x060012A9 RID: 4777 RVA: 0x000522C0 File Offset: 0x000504C0
	public static AudioSource PlaySound(AudioClip clip, float volume)
	{
		return NGUITools.PlaySound(clip, volume, 1f);
	}

	// Token: 0x060012AA RID: 4778 RVA: 0x000522D0 File Offset: 0x000504D0
	public static AudioSource PlaySound(AudioClip clip, float volume, float pitch)
	{
		volume *= NGUITools.soundVolume;
		if (clip != null && volume > 0.01f)
		{
			if (NGUITools.mListener == null)
			{
				NGUITools.mListener = global::UnityEngine.Object.FindObjectOfType(typeof(AudioListener)) as AudioListener;
				if (NGUITools.mListener == null)
				{
					Camera camera = Camera.main;
					if (camera == null)
					{
						camera = global::UnityEngine.Object.FindObjectOfType(typeof(Camera)) as Camera;
					}
					if (camera != null)
					{
						NGUITools.mListener = camera.gameObject.AddComponent<AudioListener>();
					}
				}
			}
			if (NGUITools.mListener != null)
			{
				AudioSource audioSource = NGUITools.mListener.audio;
				if (audioSource == null)
				{
					audioSource = NGUITools.mListener.gameObject.AddComponent<AudioSource>();
				}
				audioSource.pitch = pitch;
				audioSource.PlayOneShot(clip, volume);
				return audioSource;
			}
		}
		return null;
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x000523C4 File Offset: 0x000505C4
	public static WWW OpenURL(string url)
	{
		WWW www = null;
		try
		{
			www = new WWW(url);
		}
		catch (Exception ex)
		{
			global::EB.Debug.LogError(ex.Message, new object[0]);
		}
		return www;
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x00052414 File Offset: 0x00050614
	public static WWW OpenURL(string url, WWWForm form)
	{
		if (form == null)
		{
			return NGUITools.OpenURL(url);
		}
		WWW www = null;
		try
		{
			www = new WWW(url, form);
		}
		catch (Exception ex)
		{
			global::EB.Debug.LogError((ex == null) ? "<null>" : ex.Message, new object[0]);
		}
		return www;
	}

	// Token: 0x060012AD RID: 4781 RVA: 0x00052484 File Offset: 0x00050684
	public static int RandomRange(int min, int max)
	{
		if (min == max)
		{
			return min;
		}
		return global::UnityEngine.Random.Range(min, max + 1);
	}

	// Token: 0x060012AE RID: 4782 RVA: 0x00052498 File Offset: 0x00050698
	public static string GetHierarchy(GameObject obj)
	{
		string text = obj.name;
		while (obj.transform.parent != null)
		{
			obj = obj.transform.parent.gameObject;
			text = obj.name + "/" + text;
		}
		return "\"" + text + "\"";
	}

	// Token: 0x060012AF RID: 4783 RVA: 0x000524FC File Offset: 0x000506FC
	public static Color ParseColor(string text, int offset)
	{
		int num = (NGUIMath.HexToDecimal(text[offset]) << 4) | NGUIMath.HexToDecimal(text[offset + 1]);
		int num2 = (NGUIMath.HexToDecimal(text[offset + 2]) << 4) | NGUIMath.HexToDecimal(text[offset + 3]);
		int num3 = (NGUIMath.HexToDecimal(text[offset + 4]) << 4) | NGUIMath.HexToDecimal(text[offset + 5]);
		float num4 = 0.003921569f;
		return new Color(num4 * (float)num, num4 * (float)num2, num4 * (float)num3);
	}

	// Token: 0x060012B0 RID: 4784 RVA: 0x00052580 File Offset: 0x00050780
	public static string EncodeColor(Color c)
	{
		int num = 16777215 & (NGUIMath.ColorToInt(c) >> 8);
		return NGUIMath.DecimalToHex(num);
	}

	// Token: 0x060012B1 RID: 4785 RVA: 0x000525A4 File Offset: 0x000507A4
	public static int ParseSymbol(string text, int index, List<Color> colors, bool premultiply)
	{
		int length = text.Length;
		if (index + 2 < length)
		{
			if (text[index + 1] == '-')
			{
				if (text[index + 2] == ']')
				{
					if (colors != null && colors.Count > 1)
					{
						colors.RemoveAt(colors.Count - 1);
					}
					return 3;
				}
			}
			else if (index + 7 < length && text[index + 7] == ']')
			{
				if (colors != null)
				{
					Color color = NGUITools.ParseColor(text, index + 1);
					if (NGUITools.EncodeColor(color) != text.Substring(index + 1, 6).ToUpper())
					{
						return 0;
					}
					color.a = ((colors.Count < 1) ? 1f : colors[colors.Count - 1].a);
					if (premultiply && color.a != 1f)
					{
						color = Color.Lerp(NGUITools.mInvisible, color, color.a);
					}
					colors.Add(color);
				}
				return 8;
			}
		}
		return 0;
	}

	// Token: 0x060012B2 RID: 4786 RVA: 0x000526BC File Offset: 0x000508BC
	public static string StripSymbols(string text)
	{
		if (text != null)
		{
			text = text.Replace("\\n", "\n");
			int i = 0;
			int num = text.Length;
			while (i < num)
			{
				char c = text[i];
				if (c == '[')
				{
					int num2 = NGUITools.ParseSymbol(text, i, null, false);
					if (num2 > 0)
					{
						text = text.Remove(i, num2);
						num = text.Length;
						continue;
					}
				}
				i++;
			}
		}
		return text;
	}

	// Token: 0x060012B3 RID: 4787 RVA: 0x00052734 File Offset: 0x00050934
	public static T[] FindActive<T>() where T : Component
	{
		return global::UnityEngine.Object.FindSceneObjectsOfType(typeof(T)) as T[];
	}

	// Token: 0x060012B4 RID: 4788 RVA: 0x0005274C File Offset: 0x0005094C
	public static Camera FindCameraForLayer(int layer)
	{
		int num = 1 << layer;
		Camera[] array = NGUITools.FindActive<Camera>();
		int i = 0;
		int num2 = array.Length;
		while (i < num2)
		{
			Camera camera = array[i];
			if ((camera.cullingMask & num) != 0)
			{
				return camera;
			}
			i++;
		}
		return null;
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x00052794 File Offset: 0x00050994
	public static BoxCollider AddWidgetCollider(GameObject go)
	{
		if (go != null)
		{
			Collider component = go.GetComponent<Collider>();
			BoxCollider boxCollider = component as BoxCollider;
			if (boxCollider == null)
			{
				if (component != null)
				{
					if (Application.isPlaying)
					{
						global::UnityEngine.Object.Destroy(component);
					}
					else
					{
						global::UnityEngine.Object.DestroyImmediate(component);
					}
				}
				boxCollider = go.AddComponent<BoxCollider>();
			}
			int num = NGUITools.CalculateNextDepth(go);
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(go.transform);
			boxCollider.isTrigger = true;
			boxCollider.center = bounds.center + Vector3.back * ((float)num * 0.25f);
			boxCollider.size = new Vector3(bounds.size.x, bounds.size.y, 0f);
			return boxCollider;
		}
		return null;
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x00052868 File Offset: 0x00050A68
	public static string GetName<T>() where T : Component
	{
		string text = typeof(T).ToString();
		if (text.StartsWith("UI"))
		{
			text = text.Substring(2);
		}
		else if (text.StartsWith("UnityEngine."))
		{
			text = text.Substring(12);
		}
		return text;
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x000528BC File Offset: 0x00050ABC
	public static GameObject AddChild(GameObject parent)
	{
		GameObject gameObject = new GameObject();
		if (parent != null)
		{
			Transform transform = gameObject.transform;
			transform.parent = parent.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			gameObject.layer = parent.layer;
		}
		return gameObject;
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x0005291C File Offset: 0x00050B1C
	public static GameObject AddChild(GameObject parent, GameObject prefab)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate(prefab) as GameObject;
		if (gameObject != null && parent != null)
		{
			Transform transform = gameObject.transform;
			transform.parent = parent.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			gameObject.layer = parent.layer;
		}
		return gameObject;
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x00052990 File Offset: 0x00050B90
	public static int CalculateNextDepth(GameObject go)
	{
		int num = -1;
		UIWidget[] componentsInChildren = go.GetComponentsInChildren<UIWidget>();
		int i = 0;
		int num2 = componentsInChildren.Length;
		while (i < num2)
		{
			num = Mathf.Max(num, componentsInChildren[i].depth);
			i++;
		}
		return num + 1;
	}

	// Token: 0x060012BA RID: 4794 RVA: 0x000529D0 File Offset: 0x00050BD0
	public static T AddChild<T>(GameObject parent) where T : Component
	{
		GameObject gameObject = NGUITools.AddChild(parent);
		gameObject.name = NGUITools.GetName<T>();
		return gameObject.AddComponent<T>();
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x000529F8 File Offset: 0x00050BF8
	public static T AddWidget<T>(GameObject go) where T : UIWidget
	{
		int num = NGUITools.CalculateNextDepth(go);
		T t = NGUITools.AddChild<T>(go);
		t.depth = num;
		Transform transform = t.transform;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = new Vector3(100f, 100f, 1f);
		t.gameObject.layer = go.layer;
		return t;
	}

	// Token: 0x060012BC RID: 4796 RVA: 0x00052A78 File Offset: 0x00050C78
	public static UISprite AddSprite(GameObject go, UIAtlas atlas, string spriteName)
	{
		UIAtlas.Sprite sprite = ((!(atlas != null)) ? null : atlas.GetSprite(spriteName));
		UISprite uisprite = ((sprite != null && !(sprite.inner == sprite.outer)) ? NGUITools.AddWidget<UISlicedSprite>(go) : NGUITools.AddWidget<UISprite>(go));
		uisprite.atlas = atlas;
		uisprite.spriteName = spriteName;
		return uisprite;
	}

	// Token: 0x060012BD RID: 4797 RVA: 0x00052ADC File Offset: 0x00050CDC
	public static T FindInParents<T>(GameObject go) where T : Component
	{
		if (go == null)
		{
			return (T)((object)null);
		}
		object obj = go.GetComponent<T>();
		if (obj == null)
		{
			Transform transform = go.transform.parent;
			while (transform != null && obj == null)
			{
				obj = transform.gameObject.GetComponent<T>();
				transform = transform.parent;
			}
		}
		return (T)((object)obj);
	}

	// Token: 0x060012BE RID: 4798 RVA: 0x00052B50 File Offset: 0x00050D50
	public static void Destroy(global::UnityEngine.Object obj)
	{
		if (obj != null)
		{
			if (Application.isPlaying)
			{
				if (obj is GameObject)
				{
					GameObject gameObject = obj as GameObject;
					gameObject.transform.parent = null;
				}
				global::UnityEngine.Object.Destroy(obj);
			}
			else
			{
				global::UnityEngine.Object.DestroyImmediate(obj);
			}
		}
	}

	// Token: 0x060012BF RID: 4799 RVA: 0x00052BA4 File Offset: 0x00050DA4
	public static void DestroyImmediate(global::UnityEngine.Object obj)
	{
		if (obj != null)
		{
			if (Application.isEditor)
			{
				global::UnityEngine.Object.DestroyImmediate(obj);
			}
			else
			{
				global::UnityEngine.Object.Destroy(obj);
			}
		}
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x00052BD0 File Offset: 0x00050DD0
	public static void Broadcast(string funcName)
	{
		GameObject[] array = global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			array[i].SendMessage(funcName, SendMessageOptions.DontRequireReceiver);
			i++;
		}
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x00052C14 File Offset: 0x00050E14
	public static void Broadcast(string funcName, object param)
	{
		GameObject[] array = global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			array[i].SendMessage(funcName, param, SendMessageOptions.DontRequireReceiver);
			i++;
		}
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x00052C58 File Offset: 0x00050E58
	public static bool IsChild(Transform parent, Transform child)
	{
		if (parent == null || child == null)
		{
			return false;
		}
		while (child != null)
		{
			if (child == parent)
			{
				return true;
			}
			child = child.parent;
		}
		return false;
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x00052CA8 File Offset: 0x00050EA8
	private static void Activate(Transform t)
	{
		NGUITools.SetActiveSelf(t.gameObject, true);
		int i = 0;
		int childCount = t.GetChildCount();
		while (i < childCount)
		{
			Transform child = t.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				return;
			}
			i++;
		}
		int j = 0;
		int childCount2 = t.GetChildCount();
		while (j < childCount2)
		{
			Transform child2 = t.GetChild(j);
			NGUITools.Activate(child2);
			j++;
		}
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x00052D20 File Offset: 0x00050F20
	private static void Deactivate(Transform t)
	{
		NGUITools.SetActiveSelf(t.gameObject, false);
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x00052D30 File Offset: 0x00050F30
	public static void SetActive(GameObject go, bool state)
	{
		if (state)
		{
			NGUITools.Activate(go.transform);
		}
		else
		{
			NGUITools.Deactivate(go.transform);
		}
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x00052D54 File Offset: 0x00050F54
	public static void SetActiveChildren(GameObject go, bool state)
	{
		Transform transform = go.transform;
		if (state)
		{
			int i = 0;
			int childCount = transform.GetChildCount();
			while (i < childCount)
			{
				Transform child = transform.GetChild(i);
				NGUITools.Activate(child);
				i++;
			}
		}
		else
		{
			int j = 0;
			int childCount2 = transform.GetChildCount();
			while (j < childCount2)
			{
				Transform child2 = transform.GetChild(j);
				NGUITools.Deactivate(child2);
				j++;
			}
		}
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x00052DCC File Offset: 0x00050FCC
	public static bool GetActive(GameObject go)
	{
		return go && go.activeInHierarchy;
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x00052DE4 File Offset: 0x00050FE4
	public static void SetActiveSelf(GameObject go, bool state)
	{
		go.SetActive(state);
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x00052DF0 File Offset: 0x00050FF0
	public static void SetLayer(GameObject go, int layer)
	{
		go.layer = layer;
		Transform transform = go.transform;
		int i = 0;
		int childCount = transform.GetChildCount();
		while (i < childCount)
		{
			Transform child = transform.GetChild(i);
			NGUITools.SetLayer(child.gameObject, layer);
			i++;
		}
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x00052E38 File Offset: 0x00051038
	public static Vector3 Round(Vector3 v)
	{
		v.x = Mathf.Round(v.x);
		v.y = Mathf.Round(v.y);
		v.z = Mathf.Round(v.z);
		return v;
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x00052E80 File Offset: 0x00051080
	public static void MakePixelPerfect(Transform t)
	{
		UIWidget component = t.GetComponent<UIWidget>();
		if (component != null)
		{
			component.MakePixelPerfect();
		}
		else
		{
			t.localPosition = NGUITools.Round(t.localPosition);
			t.localScale = NGUITools.Round(t.localScale);
			int i = 0;
			int childCount = t.childCount;
			while (i < childCount)
			{
				NGUITools.MakePixelPerfect(t.GetChild(i));
				i++;
			}
		}
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x00052EF4 File Offset: 0x000510F4
	public static bool Save(string fileName, byte[] bytes)
	{
		if (!NGUITools.fileAccess)
		{
			return false;
		}
		string text = Application.persistentDataPath + "/" + fileName;
		if (bytes == null)
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			return true;
		}
		FileStream fileStream = null;
		try
		{
			fileStream = File.Create(text);
		}
		catch (Exception ex)
		{
			NGUIDebug.Log(ex.Message);
			return false;
		}
		fileStream.Write(bytes, 0, bytes.Length);
		fileStream.Close();
		return true;
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x00052F90 File Offset: 0x00051190
	public static byte[] Load(string fileName)
	{
		if (!NGUITools.fileAccess)
		{
			return null;
		}
		string text = Application.persistentDataPath + "/" + fileName;
		if (File.Exists(text))
		{
			return File.ReadAllBytes(text);
		}
		return null;
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x00052FD0 File Offset: 0x000511D0
	public static Color ApplyPMA(Color c)
	{
		if (c.a != 1f)
		{
			c.r *= c.a;
			c.g *= c.a;
			c.b *= c.a;
		}
		return c;
	}

	// Token: 0x04000AF3 RID: 2803
	private static AudioListener mListener;

	// Token: 0x04000AF4 RID: 2804
	private static bool mLoaded = false;

	// Token: 0x04000AF5 RID: 2805
	private static float mGlobalVolume = 1f;

	// Token: 0x04000AF6 RID: 2806
	private static Color mInvisible = new Color(0f, 0f, 0f, 0f);
}
