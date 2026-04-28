using System;
using EB;
using UnityEngine;

// Token: 0x020002C0 RID: 704
public class MotdPopupTab : MonoBehaviour
{
	// Token: 0x0600146D RID: 5229 RVA: 0x00082078 File Offset: 0x00080278
	private void Awake()
	{
		this._sprite = Util.GetObjectExactMatch(base.gameObject, "dot").GetComponent<UIWidget>();
	}

	// Token: 0x0600146E RID: 5230 RVA: 0x00082098 File Offset: 0x00080298
	public void Enable()
	{
		this._sprite.alpha = 1f;
	}

	// Token: 0x0600146F RID: 5231 RVA: 0x000820AC File Offset: 0x000802AC
	public void Disable()
	{
		this._sprite.alpha = this.spriteAlpha;
	}

	// Token: 0x04001497 RID: 5271
	private UIWidget _sprite;

	// Token: 0x04001498 RID: 5272
	public float spriteAlpha = 0.2f;
}
