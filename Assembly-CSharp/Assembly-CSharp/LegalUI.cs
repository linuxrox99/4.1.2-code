using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002AF RID: 687
public class LegalUI : MonoBehaviour
{
	// Token: 0x06001370 RID: 4976 RVA: 0x00078258 File Offset: 0x00076458
	private void Awake()
	{
		this._logoNbc = Util.GetObjectExactMatch(base.gameObject, "Texture_NBC");
		this._logoNbc.SetActive(false);
		this._logoKabam = Util.GetObjectExactMatch(base.gameObject, "Texture_Kabam");
		this._logoKabam.SetActive(false);
	}

	// Token: 0x06001371 RID: 4977 RVA: 0x000782AC File Offset: 0x000764AC
	private void Start()
	{
		if (Misc.IsRetina() && Misc.IsTablet())
		{
			UIRoot uiroot = NGUITools.FindInParents<UIRoot>(base.gameObject);
			float num = (float)uiroot.manualHeight / (float)Screen.height;
			this._logoNbc.transform.localScale = this._logoNbc.transform.localScale * num;
		}
	}

	// Token: 0x06001372 RID: 4978 RVA: 0x00078310 File Offset: 0x00076510
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began) || FastGamepad.ActivateButtonPressed())
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06001373 RID: 4979 RVA: 0x0007836C File Offset: 0x0007656C
	private void FadeInLogo(int index)
	{
		if (index != 0)
		{
			if (index == 1)
			{
				this._logoKabam.SetActive(true);
				this._logoKabam.GetComponent<TweenColor>().Play(true);
			}
		}
		else
		{
			this._logoNbc.SetActive(true);
			this._logoNbc.GetComponent<TweenColor>().Play(true);
		}
	}

	// Token: 0x06001374 RID: 4980 RVA: 0x000783D4 File Offset: 0x000765D4
	private void FadeOutLogo(int index)
	{
		if (index != 0)
		{
			if (index == 1)
			{
				this._logoKabam.GetComponent<TweenColor>().Play(false);
			}
		}
		else
		{
			this._logoNbc.GetComponent<TweenColor>().Play(false);
		}
	}

	// Token: 0x06001375 RID: 4981 RVA: 0x00078424 File Offset: 0x00076624
	private void FadeOutLogoImmediate(int index)
	{
		if (index != 0)
		{
			if (index == 1)
			{
				this._logoKabam.SetActive(false);
				global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeOutComplete", typeof(SequenceEvent_GameEvent));
			}
		}
		else
		{
			this._logoNbc.SetActive(false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeOutComplete", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06001376 RID: 4982 RVA: 0x0007849C File Offset: 0x0007669C
	private void OnFadeComplete(UITweener tweener)
	{
		if (Mathf.Approximately(tweener.GetComponent<UITexture>().color.a, 1f))
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeInComplete", typeof(SequenceEvent_GameEvent));
		}
		else if (Mathf.Approximately(tweener.GetComponent<UITexture>().color.a, 0f))
		{
			tweener.gameObject.SetActive(false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeOutComplete", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x0400138A RID: 5002
	private int _currentLogoIndex = -1;

	// Token: 0x0400138B RID: 5003
	private GameObject _logoNbc;

	// Token: 0x0400138C RID: 5004
	private GameObject _logoKabam;
}
