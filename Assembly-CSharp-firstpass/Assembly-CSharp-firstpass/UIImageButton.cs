using System;
using UnityEngine;

// Token: 0x0200025B RID: 603
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Image Button")]
public class UIImageButton : MonoBehaviour
{
	// Token: 0x060011DC RID: 4572 RVA: 0x0004CA9C File Offset: 0x0004AC9C
	private void OnEnable()
	{
		if (this.target != null)
		{
			this.target.spriteName = ((!UICamera.IsHighlighted(base.gameObject)) ? this.normalSprite : this.hoverSprite);
		}
	}

	// Token: 0x060011DD RID: 4573 RVA: 0x0004CADC File Offset: 0x0004ACDC
	private void Start()
	{
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<UISprite>();
		}
	}

	// Token: 0x060011DE RID: 4574 RVA: 0x0004CAFC File Offset: 0x0004ACFC
	private void OnHover(bool isOver)
	{
		if (base.enabled && this.target != null)
		{
			this.target.spriteName = ((!isOver) ? this.normalSprite : this.hoverSprite);
			this.target.MakePixelPerfect();
		}
	}

	// Token: 0x060011DF RID: 4575 RVA: 0x0004CB54 File Offset: 0x0004AD54
	private void OnPress(bool pressed)
	{
		if (base.enabled && this.target != null)
		{
			this.target.spriteName = ((!pressed) ? this.normalSprite : this.pressedSprite);
			this.target.MakePixelPerfect();
		}
	}

	// Token: 0x04000A40 RID: 2624
	public UISprite target;

	// Token: 0x04000A41 RID: 2625
	public string normalSprite;

	// Token: 0x04000A42 RID: 2626
	public string hoverSprite;

	// Token: 0x04000A43 RID: 2627
	public string pressedSprite;
}
