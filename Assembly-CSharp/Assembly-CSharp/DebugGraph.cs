using System;
using UnityEngine;

// Token: 0x0200009B RID: 155
public class DebugGraph : MonoBehaviour
{
	// Token: 0x060004D0 RID: 1232 RVA: 0x0001ABB8 File Offset: 0x00018DB8
	public void AddPoint(float newPoint)
	{
	}

	// Token: 0x04000435 RID: 1077
	public bool _visible = true;

	// Token: 0x04000436 RID: 1078
	public int _min;

	// Token: 0x04000437 RID: 1079
	public int _max = 5;

	// Token: 0x04000438 RID: 1080
	public Vector2 _location = new Vector2(0f, 0f);

	// Token: 0x04000439 RID: 1081
	public Vector2 _bgSize = new Vector2(100f, 100f);

	// Token: 0x0400043A RID: 1082
	public Color _graphColor = Color.red;

	// Token: 0x0400043B RID: 1083
	public Color _bgColor = Color.white;

	// Token: 0x0400043C RID: 1084
	public string _label = "Graph";

	// Token: 0x0400043D RID: 1085
	public int _widthScale = 1;

	// Token: 0x0400043E RID: 1086
	public float _latestValue;
}
