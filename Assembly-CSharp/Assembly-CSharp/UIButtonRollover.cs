using System;
using UnityEngine;

// Token: 0x0200031E RID: 798
public class UIButtonRollover : MonoBehaviour
{
	// Token: 0x0600189E RID: 6302 RVA: 0x000A94D4 File Offset: 0x000A76D4
	private void Start()
	{
		this._defaultSpriteName = this.Sprite.spriteName;
	}

	// Token: 0x0600189F RID: 6303 RVA: 0x000A94E8 File Offset: 0x000A76E8
	private void OnPress(bool isPressed)
	{
		if (isPressed)
		{
			this.Sprite.spriteName = this._rolloverSpriteName;
		}
		else
		{
			this.Sprite.spriteName = this._defaultSpriteName;
		}
	}

	// Token: 0x04001948 RID: 6472
	private string _defaultSpriteName;

	// Token: 0x04001949 RID: 6473
	public string _rolloverSpriteName;

	// Token: 0x0400194A RID: 6474
	public UISprite Sprite;
}
