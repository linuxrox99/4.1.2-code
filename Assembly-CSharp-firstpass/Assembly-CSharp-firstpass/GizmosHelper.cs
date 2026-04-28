using System;
using UnityEngine;

// Token: 0x020001E1 RID: 481
public static class GizmosHelper
{
	// Token: 0x06000EEB RID: 3819 RVA: 0x0003DB64 File Offset: 0x0003BD64
	public static void DrawString(Vector3 position, string val)
	{
		GizmosHelper.DrawString(position, Vector3.one, val);
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x0003DB74 File Offset: 0x0003BD74
	public static void DrawString(Vector3 position, Vector3 scale, string val)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < val.Length; i++)
		{
			switch (val[i])
			{
			case '0':
				GizmosHelper.DrawChar_0(position + zero, scale);
				break;
			case '1':
				GizmosHelper.DrawChar_1(position + zero, scale);
				break;
			case '2':
				GizmosHelper.DrawChar_2(position + zero, scale);
				break;
			case '3':
				GizmosHelper.DrawChar_3(position + zero, scale);
				break;
			case '4':
				GizmosHelper.DrawChar_4(position + zero, scale);
				break;
			case '5':
				GizmosHelper.DrawChar_5(position + zero, scale);
				break;
			case '6':
				GizmosHelper.DrawChar_6(position + zero, scale);
				break;
			case '7':
				GizmosHelper.DrawChar_7(position + zero, scale);
				break;
			case '8':
				GizmosHelper.DrawChar_8(position + zero, scale);
				break;
			case '9':
				GizmosHelper.DrawChar_9(position + zero, scale);
				break;
			}
			zero.x += 0.3f * scale.x;
		}
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x0003DCAC File Offset: 0x0003BEAC
	private static void DrawChar_0(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[4, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		array[2, 0] = GizmosHelper.d1_2;
		array[2, 1] = GizmosHelper.d0_2;
		array[3, 0] = GizmosHelper.d0_2;
		array[3, 1] = GizmosHelper.d0_0;
		GizmosHelper.DrawChar(position, ref array, 4, scale);
	}

	// Token: 0x06000EEE RID: 3822 RVA: 0x0003DD34 File Offset: 0x0003BF34
	private static void DrawChar_1(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[2, 2];
		array[0, 0] = GizmosHelper.d0_1;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 2, scale);
	}

	// Token: 0x06000EEF RID: 3823 RVA: 0x0003DD88 File Offset: 0x0003BF88
	private static void DrawChar_2(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[5, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d0_1;
		array[3, 1] = GizmosHelper.d0_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 5, scale);
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x0003DE2C File Offset: 0x0003C02C
	private static void DrawChar_3(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[4, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		array[2, 0] = GizmosHelper.d0_1;
		array[2, 1] = GizmosHelper.d1_1;
		array[3, 0] = GizmosHelper.d0_2;
		array[3, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 4, scale);
	}

	// Token: 0x06000EF1 RID: 3825 RVA: 0x0003DEB4 File Offset: 0x0003C0B4
	private static void DrawChar_4(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[3, 2];
		array[0, 0] = GizmosHelper.d1_1;
		array[0, 1] = GizmosHelper.d0_1;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_0;
		array[2, 0] = GizmosHelper.d1_0;
		array[2, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 3, scale);
	}

	// Token: 0x06000EF2 RID: 3826 RVA: 0x0003DF24 File Offset: 0x0003C124
	private static void DrawChar_5(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[5, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_0;
		array[1, 1] = GizmosHelper.d0_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d1_1;
		array[3, 1] = GizmosHelper.d1_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 5, scale);
	}

	// Token: 0x06000EF3 RID: 3827 RVA: 0x0003DFC8 File Offset: 0x0003C1C8
	private static void DrawChar_6(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[6, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_0;
		array[1, 1] = GizmosHelper.d0_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d1_1;
		array[3, 1] = GizmosHelper.d1_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		array[5, 0] = GizmosHelper.d0_2;
		array[5, 1] = GizmosHelper.d0_1;
		GizmosHelper.DrawChar(position, ref array, 6, scale);
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x0003E084 File Offset: 0x0003C284
	private static void DrawChar_7(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[2, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 2, scale);
	}

	// Token: 0x06000EF5 RID: 3829 RVA: 0x0003E0D8 File Offset: 0x0003C2D8
	private static void DrawChar_8(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[7, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d0_2;
		array[2, 1] = GizmosHelper.d1_2;
		array[3, 0] = GizmosHelper.d0_0;
		array[3, 1] = GizmosHelper.d0_1;
		array[4, 0] = GizmosHelper.d1_0;
		array[4, 1] = GizmosHelper.d1_1;
		array[5, 0] = GizmosHelper.d0_1;
		array[5, 1] = GizmosHelper.d0_2;
		array[6, 0] = GizmosHelper.d1_1;
		array[6, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 7, scale);
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x0003E1B0 File Offset: 0x0003C3B0
	private static void DrawChar_9(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[6, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d0_2;
		array[2, 1] = GizmosHelper.d1_2;
		array[3, 0] = GizmosHelper.d0_0;
		array[3, 1] = GizmosHelper.d0_1;
		array[4, 0] = GizmosHelper.d1_0;
		array[4, 1] = GizmosHelper.d1_1;
		array[5, 0] = GizmosHelper.d1_1;
		array[5, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 6, scale);
	}

	// Token: 0x06000EF7 RID: 3831 RVA: 0x0003E26C File Offset: 0x0003C46C
	private static void DrawChar(Vector3 position, ref Vector3[,] points, int cols, Vector3 scale)
	{
		for (int i = 0; i < cols; i++)
		{
			points[i, 0].Scale(scale);
			points[i, 1].Scale(scale);
			Gizmos.DrawLine(position + points[i, 0] * 0.025f, position + points[i, 1] * 0.025f);
		}
	}

	// Token: 0x0400081B RID: 2075
	private static Vector3 d0_0 = new Vector3(-5f, 5f, 0f);

	// Token: 0x0400081C RID: 2076
	private static Vector3 d1_0 = new Vector3(5f, 5f, 0f);

	// Token: 0x0400081D RID: 2077
	private static Vector3 d0_1 = new Vector3(-5f, 0f, 0f);

	// Token: 0x0400081E RID: 2078
	private static Vector3 d1_1 = new Vector3(5f, 0f, 0f);

	// Token: 0x0400081F RID: 2079
	private static Vector3 d0_2 = new Vector3(-5f, -5f, 0f);

	// Token: 0x04000820 RID: 2080
	private static Vector3 d1_2 = new Vector3(5f, -5f, 0f);
}
