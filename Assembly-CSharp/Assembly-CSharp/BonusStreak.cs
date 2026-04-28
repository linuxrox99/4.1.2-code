using System;
using UnityEngine;

// Token: 0x020002D0 RID: 720
public class BonusStreak : MonoBehaviour
{
	// Token: 0x0600153F RID: 5439 RVA: 0x000883DC File Offset: 0x000865DC
	public void Init(string text, BonusStreak.TEXT_SIZE textSize, BonusStreak.TEXT_COLOR textColor)
	{
		UILabel component = base.gameObject.GetComponent<UILabel>();
		component.text = text;
		if (textColor == BonusStreak.TEXT_COLOR.BRIGHT)
		{
			component.color = this._brightColor;
		}
		else
		{
			component.color = this._darkColor;
		}
		if (textSize == BonusStreak.TEXT_SIZE.SMALL)
		{
			base.gameObject.transform.localScale = this._scaleSmall;
		}
		else
		{
			base.gameObject.transform.localScale = this._scaleBig;
		}
	}

	// Token: 0x04001537 RID: 5431
	public Color _darkColor = Color.white;

	// Token: 0x04001538 RID: 5432
	public Color _brightColor = Color.white;

	// Token: 0x04001539 RID: 5433
	public Vector3 _scaleBig = default(Vector3);

	// Token: 0x0400153A RID: 5434
	public Vector3 _scaleSmall = default(Vector3);

	// Token: 0x020002D1 RID: 721
	public enum TEXT_SIZE
	{
		// Token: 0x0400153C RID: 5436
		SMALL,
		// Token: 0x0400153D RID: 5437
		LARGE
	}

	// Token: 0x020002D2 RID: 722
	public enum TEXT_COLOR
	{
		// Token: 0x0400153F RID: 5439
		DARK,
		// Token: 0x04001540 RID: 5440
		BRIGHT
	}
}
