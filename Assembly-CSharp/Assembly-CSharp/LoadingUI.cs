using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002B2 RID: 690
public class LoadingUI : MonoBehaviour
{
	// Token: 0x0600138D RID: 5005 RVA: 0x000794A8 File Offset: 0x000776A8
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Label_Loading");
		this._loadingLabel = objectExactMatch.GetComponent<UILabel>();
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Label_Tip");
		this._tipLabel = objectExactMatch2.GetComponent<UILabel>();
		this._loadingBar = Util.GetObjectExactMatch(base.gameObject, "LoadingAnimated");
		this._kabamLogo = Util.GetObjectExactMatch(base.gameObject, "Texture_Kabam");
		this._bg = Util.GetObjectExactMatch(base.gameObject, "wheel_bg");
		this._tipBG = Util.GetObjectExactMatch(base.gameObject, "tip_bg");
		this.startTime = global::UnityEngine.Time.time;
		this.doClose = false;
		NGUITools.SetActive(base.gameObject, false);
	}

	// Token: 0x0600138E RID: 5006 RVA: 0x00079568 File Offset: 0x00077768
	public void Show(bool show)
	{
		if (show)
		{
			this._loadingLabel.text = "ID_UI_LOADING";
			this._loadingLabel.MarkAsChanged();
			this.ToggleLoadingScreenGameObjs();
			this.startTime = global::UnityEngine.Time.time;
			NGUITools.SetActive(base.gameObject, show);
			this.doClose = false;
			string randomLocalizedTip = LoadingTipDB.GetRandomLocalizedTip();
			bool flag = !string.IsNullOrEmpty(randomLocalizedTip) && Setup.Instance.FirstLoadingScreenDisplayed;
			this._tipLabel.text = ((!flag) ? string.Empty : randomLocalizedTip);
			this._tipBG.SetActive(flag);
			Setup.Instance.FirstLoadingScreenDisplayed = true;
		}
		else
		{
			this.doClose = true;
		}
	}

	// Token: 0x0600138F RID: 5007 RVA: 0x00079618 File Offset: 0x00077818
	private void OnEnable()
	{
		base.StartCoroutine("GlowAnimation");
	}

	// Token: 0x06001390 RID: 5008 RVA: 0x00079628 File Offset: 0x00077828
	private void OnDisable()
	{
		base.StopCoroutine("GlowAnimation");
		this.SetAlphaBack();
	}

	// Token: 0x06001391 RID: 5009 RVA: 0x0007963C File Offset: 0x0007783C
	private void SetAlphaBack()
	{
		foreach (TweenColor tweenColor in this.tweenColorItems)
		{
			tweenColor.enabled = false;
			if (tweenColor.gameObject != null)
			{
				UISprite uisprite = Util.FindComponent<UISprite>(tweenColor.gameObject);
				if (uisprite != null)
				{
					Color color = uisprite.color;
					color.a = 0f;
					uisprite.color = color;
				}
			}
		}
	}

	// Token: 0x06001392 RID: 5010 RVA: 0x000796B4 File Offset: 0x000778B4
	private IEnumerator GlowAnimation()
	{
		for (;;)
		{
			foreach (TweenColor tween in this.tweenColorItems)
			{
				if (!tween.enabled)
				{
					tween.enabled = true;
				}
				tween.Play(true);
				yield return new WaitForSeconds(this.TimeBetweenAnimation);
			}
			foreach (TweenColor tween2 in this.tweenColorItems)
			{
				tween2.Play(false);
				yield return new WaitForSeconds(this.TimeBetweenAnimation);
			}
		}
		yield break;
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x000796D0 File Offset: 0x000778D0
	private void ToggleLoadingScreenGameObjs()
	{
		if (!Setup.Instance.FirstLoadingScreenDisplayed)
		{
			this._loadingBar.GetComponent<UIAnchor>().enabled = true;
			this._loadingBar.GetComponent<UIAnchor>().relativeOffset = new Vector2(-75f, 75f);
			this._loadingBar.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
			NGUITools.SetActive(this._loadingLabel.gameObject, false);
			NGUITools.SetActive(this._kabamLogo, true);
		}
		else
		{
			this._loadingBar.transform.localScale = Vector3.one;
			this._loadingBar.GetComponent<UIAnchor>().enabled = false;
			this._loadingBar.transform.localPosition = this._loadingBarMiddleLocation;
			NGUITools.SetActive(this._loadingLabel.gameObject, true);
			NGUITools.SetActive(this._kabamLogo, false);
		}
	}

	// Token: 0x06001394 RID: 5012 RVA: 0x000797BC File Offset: 0x000779BC
	private void Update()
	{
		if (this.doClose && global::UnityEngine.Time.time - this.startTime > Tuning.Instance.MinLoadingScreenTime)
		{
			this.doClose = false;
			NGUITools.SetActive(base.gameObject, false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLoadScreenClosed", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x040013BC RID: 5052
	private float startTime;

	// Token: 0x040013BD RID: 5053
	private bool doClose;

	// Token: 0x040013BE RID: 5054
	public TweenColor[] tweenColorItems = new TweenColor[8];

	// Token: 0x040013BF RID: 5055
	private UILabel _loadingLabel;

	// Token: 0x040013C0 RID: 5056
	private UILabel _tipLabel;

	// Token: 0x040013C1 RID: 5057
	private GameObject _loadingBar;

	// Token: 0x040013C2 RID: 5058
	private GameObject _kabamLogo;

	// Token: 0x040013C3 RID: 5059
	private GameObject _bg;

	// Token: 0x040013C4 RID: 5060
	private GameObject _tipBG;

	// Token: 0x040013C5 RID: 5061
	private Vector3 _loadingBarMiddleLocation = new Vector3(0f, 0f, -1f);

	// Token: 0x040013C6 RID: 5062
	public float TimeBetweenAnimation = 0.3f;
}
