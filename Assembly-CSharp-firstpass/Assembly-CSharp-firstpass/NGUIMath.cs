using System;
using UnityEngine;

// Token: 0x02000277 RID: 631
public static class NGUIMath
{
	// Token: 0x06001284 RID: 4740 RVA: 0x00051270 File Offset: 0x0004F470
	public static float Lerp(float from, float to, float factor)
	{
		return from * (1f - factor) + to * factor;
	}

	// Token: 0x06001285 RID: 4741 RVA: 0x00051280 File Offset: 0x0004F480
	public static int ClampIndex(int val, int max)
	{
		return (val >= 0) ? ((val >= max) ? (max - 1) : val) : 0;
	}

	// Token: 0x06001286 RID: 4742 RVA: 0x000512A0 File Offset: 0x0004F4A0
	public static int RepeatIndex(int val, int max)
	{
		if (max < 1)
		{
			return 0;
		}
		while (val < 0)
		{
			val += max;
		}
		while (val >= max)
		{
			val -= max;
		}
		return val;
	}

	// Token: 0x06001287 RID: 4743 RVA: 0x000512DC File Offset: 0x0004F4DC
	public static float WrapAngle(float angle)
	{
		while (angle > 180f)
		{
			angle -= 360f;
		}
		while (angle < -180f)
		{
			angle += 360f;
		}
		return angle;
	}

	// Token: 0x06001288 RID: 4744 RVA: 0x00051314 File Offset: 0x0004F514
	public static float Wrap01(float val)
	{
		return val - (float)Mathf.FloorToInt(val);
	}

	// Token: 0x06001289 RID: 4745 RVA: 0x00051320 File Offset: 0x0004F520
	public static int HexToDecimal(char ch)
	{
		switch (ch)
		{
		case '0':
			return 0;
		case '1':
			return 1;
		case '2':
			return 2;
		case '3':
			return 3;
		case '4':
			return 4;
		case '5':
			return 5;
		case '6':
			return 6;
		case '7':
			return 7;
		case '8':
			return 8;
		case '9':
			return 9;
		default:
			switch (ch)
			{
			case 'a':
				break;
			case 'b':
				return 11;
			case 'c':
				return 12;
			case 'd':
				return 13;
			case 'e':
				return 14;
			case 'f':
				return 15;
			default:
				return 15;
			}
			break;
		case 'A':
			break;
		case 'B':
			return 11;
		case 'C':
			return 12;
		case 'D':
			return 13;
		case 'E':
			return 14;
		case 'F':
			return 15;
		}
		return 10;
	}

	// Token: 0x0600128A RID: 4746 RVA: 0x000513E4 File Offset: 0x0004F5E4
	public static char DecimalToHexChar(int num)
	{
		if (num > 15)
		{
			return 'F';
		}
		if (num < 10)
		{
			return (char)(48 + num);
		}
		return (char)(65 + num - 10);
	}

	// Token: 0x0600128B RID: 4747 RVA: 0x00051408 File Offset: 0x0004F608
	public static string DecimalToHex(int num)
	{
		num &= 16777215;
		return num.ToString("X6");
	}

	// Token: 0x0600128C RID: 4748 RVA: 0x00051420 File Offset: 0x0004F620
	public static int ColorToInt(Color c)
	{
		int num = 0;
		num |= Mathf.RoundToInt(c.r * 255f) << 24;
		num |= Mathf.RoundToInt(c.g * 255f) << 16;
		num |= Mathf.RoundToInt(c.b * 255f) << 8;
		return num | Mathf.RoundToInt(c.a * 255f);
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x0005148C File Offset: 0x0004F68C
	public static Color IntToColor(int val)
	{
		float num = 0.003921569f;
		Color black = Color.black;
		black.r = num * (float)((val >> 24) & 255);
		black.g = num * (float)((val >> 16) & 255);
		black.b = num * (float)((val >> 8) & 255);
		black.a = num * (float)(val & 255);
		return black;
	}

	// Token: 0x0600128E RID: 4750 RVA: 0x000514F4 File Offset: 0x0004F6F4
	public static string IntToBinary(int val, int bits)
	{
		string text = string.Empty;
		int i = bits;
		while (i > 0)
		{
			if (i == 8 || i == 16 || i == 24)
			{
				text += " ";
			}
			text += (((val & (1 << --i)) == 0) ? '0' : '1');
		}
		return text;
	}

	// Token: 0x0600128F RID: 4751 RVA: 0x00051564 File Offset: 0x0004F764
	public static Color HexToColor(uint val)
	{
		return NGUIMath.IntToColor((int)val);
	}

	// Token: 0x06001290 RID: 4752 RVA: 0x0005156C File Offset: 0x0004F76C
	public static Rect ConvertToTexCoords(Rect rect, int width, int height)
	{
		Rect rect2 = rect;
		if ((float)width != 0f && (float)height != 0f)
		{
			rect2.xMin = rect.xMin / (float)width;
			rect2.xMax = rect.xMax / (float)width;
			rect2.yMin = 1f - rect.yMax / (float)height;
			rect2.yMax = 1f - rect.yMin / (float)height;
		}
		return rect2;
	}

	// Token: 0x06001291 RID: 4753 RVA: 0x000515E4 File Offset: 0x0004F7E4
	public static Rect ConvertToPixels(Rect rect, int width, int height, bool round)
	{
		Rect rect2 = rect;
		if (round)
		{
			rect2.xMin = (float)Mathf.RoundToInt(rect.xMin * (float)width);
			rect2.xMax = (float)Mathf.RoundToInt(rect.xMax * (float)width);
			rect2.yMin = (float)Mathf.RoundToInt((1f - rect.yMax) * (float)height);
			rect2.yMax = (float)Mathf.RoundToInt((1f - rect.yMin) * (float)height);
		}
		else
		{
			rect2.xMin = rect.xMin * (float)width;
			rect2.xMax = rect.xMax * (float)width;
			rect2.yMin = (1f - rect.yMax) * (float)height;
			rect2.yMax = (1f - rect.yMin) * (float)height;
		}
		return rect2;
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x000516B8 File Offset: 0x0004F8B8
	public static Rect MakePixelPerfect(Rect rect)
	{
		rect.xMin = (float)Mathf.RoundToInt(rect.xMin);
		rect.yMin = (float)Mathf.RoundToInt(rect.yMin);
		rect.xMax = (float)Mathf.RoundToInt(rect.xMax);
		rect.yMax = (float)Mathf.RoundToInt(rect.yMax);
		return rect;
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x00051718 File Offset: 0x0004F918
	public static Rect MakePixelPerfect(Rect rect, int width, int height)
	{
		rect = NGUIMath.ConvertToPixels(rect, width, height, true);
		rect.xMin = (float)Mathf.RoundToInt(rect.xMin);
		rect.yMin = (float)Mathf.RoundToInt(rect.yMin);
		rect.xMax = (float)Mathf.RoundToInt(rect.xMax);
		rect.yMax = (float)Mathf.RoundToInt(rect.yMax);
		return NGUIMath.ConvertToTexCoords(rect, width, height);
	}

	// Token: 0x06001294 RID: 4756 RVA: 0x00051788 File Offset: 0x0004F988
	public static Vector3 ApplyHalfPixelOffset(Vector3 pos)
	{
		RuntimePlatform platform = Application.platform;
		if (platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.WindowsWebPlayer || platform == RuntimePlatform.WindowsEditor)
		{
			pos.x -= 0.5f;
			pos.y += 0.5f;
		}
		return pos;
	}

	// Token: 0x06001295 RID: 4757 RVA: 0x000517DC File Offset: 0x0004F9DC
	public static Vector3 ApplyHalfPixelOffset(Vector3 pos, Vector3 scale)
	{
		RuntimePlatform platform = Application.platform;
		if (platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.WindowsWebPlayer || platform == RuntimePlatform.WindowsEditor)
		{
			if (Mathf.RoundToInt(scale.x) == Mathf.RoundToInt(scale.x * 0.5f) * 2)
			{
				pos.x -= 0.5f;
			}
			if (Mathf.RoundToInt(scale.y) == Mathf.RoundToInt(scale.y * 0.5f) * 2)
			{
				pos.y += 0.5f;
			}
		}
		return pos;
	}

	// Token: 0x06001296 RID: 4758 RVA: 0x00051878 File Offset: 0x0004FA78
	public static Vector2 ConstrainRect(Vector2 minRect, Vector2 maxRect, Vector2 minArea, Vector2 maxArea)
	{
		Vector2 zero = Vector2.zero;
		float num = maxRect.x - minRect.x;
		float num2 = maxRect.y - minRect.y;
		float num3 = maxArea.x - minArea.x;
		float num4 = maxArea.y - minArea.y;
		if (num > num3)
		{
			float num5 = num - num3;
			minArea.x -= num5;
			maxArea.x += num5;
		}
		if (num2 > num4)
		{
			float num6 = num2 - num4;
			minArea.y -= num6;
			maxArea.y += num6;
		}
		if (minRect.x < minArea.x)
		{
			zero.x += minArea.x - minRect.x;
		}
		if (maxRect.x > maxArea.x)
		{
			zero.x -= maxRect.x - maxArea.x;
		}
		if (minRect.y < minArea.y)
		{
			zero.y += minArea.y - minRect.y;
		}
		if (maxRect.y > maxArea.y)
		{
			zero.y -= maxRect.y - maxArea.y;
		}
		return zero;
	}

	// Token: 0x06001297 RID: 4759 RVA: 0x000519E8 File Offset: 0x0004FBE8
	public static Bounds CalculateAbsoluteWidgetBounds(Transform trans)
	{
		UIWidget[] componentsInChildren = trans.GetComponentsInChildren<UIWidget>();
		if (componentsInChildren.Length == 0)
		{
			return new Bounds(trans.position, Vector3.zero);
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		int i = 0;
		int num = componentsInChildren.Length;
		while (i < num)
		{
			UIWidget uiwidget = componentsInChildren[i];
			Vector2 vector3 = uiwidget.relativeSize;
			Vector2 pivotOffset = uiwidget.pivotOffset;
			float num2 = (pivotOffset.x + 0.5f) * vector3.x;
			float num3 = (pivotOffset.y - 0.5f) * vector3.y;
			vector3 *= 0.5f;
			Transform cachedTransform = uiwidget.cachedTransform;
			Vector3 vector4 = cachedTransform.TransformPoint(new Vector3(num2 - vector3.x, num3 - vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = cachedTransform.TransformPoint(new Vector3(num2 - vector3.x, num3 + vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = cachedTransform.TransformPoint(new Vector3(num2 + vector3.x, num3 - vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = cachedTransform.TransformPoint(new Vector3(num2 + vector3.x, num3 + vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			i++;
		}
		Bounds bounds = new Bounds(vector, Vector3.zero);
		bounds.Encapsulate(vector2);
		return bounds;
	}

	// Token: 0x06001298 RID: 4760 RVA: 0x00051BAC File Offset: 0x0004FDAC
	public static Bounds CalculateRelativeWidgetBounds(Transform root, Transform child)
	{
		UIWidget[] componentsInChildren = child.GetComponentsInChildren<UIWidget>();
		if (componentsInChildren.Length == 0)
		{
			return new Bounds(Vector3.zero, Vector3.zero);
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = root.worldToLocalMatrix;
		int i = 0;
		int num = componentsInChildren.Length;
		while (i < num)
		{
			UIWidget uiwidget = componentsInChildren[i];
			Vector2 vector3 = uiwidget.relativeSize;
			Vector2 pivotOffset = uiwidget.pivotOffset;
			Transform cachedTransform = uiwidget.cachedTransform;
			float num2 = (pivotOffset.x + 0.5f) * vector3.x;
			float num3 = (pivotOffset.y - 0.5f) * vector3.y;
			vector3 *= 0.5f;
			Vector3 vector4 = new Vector3(num2 - vector3.x, num3 - vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = new Vector3(num2 - vector3.x, num3 + vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = new Vector3(num2 + vector3.x, num3 - vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = new Vector3(num2 + vector3.x, num3 + vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			i++;
		}
		Bounds bounds = new Bounds(vector, Vector3.zero);
		bounds.Encapsulate(vector2);
		return bounds;
	}

	// Token: 0x06001299 RID: 4761 RVA: 0x00051DBC File Offset: 0x0004FFBC
	public static Bounds CalculateRelativeInnerBounds(Transform root, UISlicedSprite sprite)
	{
		Matrix4x4 worldToLocalMatrix = root.worldToLocalMatrix;
		Vector2 vector = sprite.relativeSize;
		Vector2 pivotOffset = sprite.pivotOffset;
		Transform cachedTransform = sprite.cachedTransform;
		float num = (pivotOffset.x + 0.5f) * vector.x;
		float num2 = (pivotOffset.y - 0.5f) * vector.y;
		vector *= 0.5f;
		float x = cachedTransform.localScale.x;
		float y = cachedTransform.localScale.y;
		Vector4 border = sprite.border;
		if (x != 0f)
		{
			border.x /= x;
			border.z /= x;
		}
		if (y != 0f)
		{
			border.y /= y;
			border.w /= y;
		}
		float num3 = num - vector.x + border.x;
		float num4 = num + vector.x - border.z;
		float num5 = num2 - vector.y + border.y;
		float num6 = num2 + vector.y - border.w;
		Vector3 vector2 = new Vector3(num3, num5, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		Bounds bounds = new Bounds(vector2, Vector3.zero);
		vector2 = new Vector3(num3, num6, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		bounds.Encapsulate(vector2);
		vector2 = new Vector3(num4, num6, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		bounds.Encapsulate(vector2);
		vector2 = new Vector3(num4, num5, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		bounds.Encapsulate(vector2);
		return bounds;
	}

	// Token: 0x0600129A RID: 4762 RVA: 0x00051FB0 File Offset: 0x000501B0
	public static Bounds CalculateRelativeInnerBounds(Transform root, UISprite sprite)
	{
		if (sprite is UISlicedSprite)
		{
			return NGUIMath.CalculateRelativeInnerBounds(root, sprite as UISlicedSprite);
		}
		return NGUIMath.CalculateRelativeWidgetBounds(root, sprite.cachedTransform);
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x00051FE4 File Offset: 0x000501E4
	public static Bounds CalculateRelativeWidgetBounds(Transform trans)
	{
		return NGUIMath.CalculateRelativeWidgetBounds(trans, trans);
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x00051FF0 File Offset: 0x000501F0
	public static Vector3 SpringDampen(ref Vector3 velocity, float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		float num = 1f - strength * 0.001f;
		int num2 = Mathf.RoundToInt(deltaTime * 1000f);
		Vector3 vector = Vector3.zero;
		for (int i = 0; i < num2; i++)
		{
			vector += velocity * 0.06f;
			velocity *= num;
		}
		return vector;
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x0005206C File Offset: 0x0005026C
	public static Vector2 SpringDampen(ref Vector2 velocity, float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		float num = 1f - strength * 0.001f;
		int num2 = Mathf.RoundToInt(deltaTime * 1000f);
		Vector2 vector = Vector2.zero;
		for (int i = 0; i < num2; i++)
		{
			vector += velocity * 0.06f;
			velocity *= num;
		}
		return vector;
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x000520E8 File Offset: 0x000502E8
	public static float SpringLerp(float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		int num = Mathf.RoundToInt(deltaTime * 1000f);
		deltaTime = 0.001f * strength;
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			num2 = Mathf.Lerp(num2, 1f, deltaTime);
		}
		return num2;
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x00052144 File Offset: 0x00050344
	public static float SpringLerp(float from, float to, float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		int num = Mathf.RoundToInt(deltaTime * 1000f);
		deltaTime = 0.001f * strength;
		for (int i = 0; i < num; i++)
		{
			from = Mathf.Lerp(from, to, deltaTime);
		}
		return from;
	}

	// Token: 0x060012A0 RID: 4768 RVA: 0x00052198 File Offset: 0x00050398
	public static Vector2 SpringLerp(Vector2 from, Vector2 to, float strength, float deltaTime)
	{
		return Vector2.Lerp(from, to, NGUIMath.SpringLerp(strength, deltaTime));
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x000521A8 File Offset: 0x000503A8
	public static Vector3 SpringLerp(Vector3 from, Vector3 to, float strength, float deltaTime)
	{
		return Vector3.Lerp(from, to, NGUIMath.SpringLerp(strength, deltaTime));
	}

	// Token: 0x060012A2 RID: 4770 RVA: 0x000521B8 File Offset: 0x000503B8
	public static Quaternion SpringLerp(Quaternion from, Quaternion to, float strength, float deltaTime)
	{
		return Quaternion.Slerp(from, to, NGUIMath.SpringLerp(strength, deltaTime));
	}

	// Token: 0x060012A3 RID: 4771 RVA: 0x000521C8 File Offset: 0x000503C8
	public static float RotateTowards(float from, float to, float maxAngle)
	{
		float num = NGUIMath.WrapAngle(to - from);
		if (Mathf.Abs(num) > maxAngle)
		{
			num = maxAngle * Mathf.Sign(num);
		}
		return from + num;
	}
}
