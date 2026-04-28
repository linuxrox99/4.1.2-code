using System;
using System.Collections;
using UnityEngine;

// Token: 0x020002B4 RID: 692
public class LoadingVuUI : PopupScript
{
	// Token: 0x0600139C RID: 5020 RVA: 0x00079AE0 File Offset: 0x00077CE0
	private void Start()
	{
	}

	// Token: 0x0600139D RID: 5021 RVA: 0x00079AE4 File Offset: 0x00077CE4
	private IEnumerator UpdateLoadingAnimation()
	{
		int frame = 0;
		for (;;)
		{
			frame++;
			if (this._loadingProgress.invert)
			{
				this.fill -= Time.deltaTime * 2f;
			}
			else
			{
				this.fill += Time.deltaTime * 2f;
			}
			if (this.fill < 0f)
			{
				this.fill = 0f;
				this._loadingProgress.invert = false;
			}
			else if (this.fill > 1f)
			{
				this.fill = 1f;
				this._loadingProgress.invert = true;
			}
			this._loadingProgress.fillAmount = this.fill;
			if (frame > 40)
			{
				this.OnClose();
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x00079B00 File Offset: 0x00077D00
	protected override void OnClose()
	{
		base.OnClose();
		base.StopAllCoroutines();
	}

	// Token: 0x040013CE RID: 5070
	public UIFilledSprite _loadingProgress;

	// Token: 0x040013CF RID: 5071
	public GameObject _loadingInfoHolder;

	// Token: 0x040013D0 RID: 5072
	private float fill;
}
