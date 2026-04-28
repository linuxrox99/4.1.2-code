using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200027F RID: 639
public class DownloadingUI : MonoBehaviour
{
	// Token: 0x170002C2 RID: 706
	// (get) Token: 0x06001173 RID: 4467 RVA: 0x00068CE8 File Offset: 0x00066EE8
	// (set) Token: 0x06001174 RID: 4468 RVA: 0x00068CF0 File Offset: 0x00066EF0
	public bool DisableSetAlphaBackOnDisable { get; set; }

	// Token: 0x06001175 RID: 4469 RVA: 0x00068CFC File Offset: 0x00066EFC
	private void Awake()
	{
		this.DisableSetAlphaBackOnDisable = false;
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x00068D08 File Offset: 0x00066F08
	private void Start()
	{
		this._loadingLabel = base.gameObject.GetComponentInChildren<UILabel>();
		this._loadingBar = Util.GetObjectExactMatch(base.gameObject, "LoadingAnimated");
		this._kabamLogo = Util.GetObjectExactMatch(base.gameObject, "Texture_Kabam");
		this._bg = Util.GetObjectExactMatch(base.gameObject, "wheel_bg");
		this.startTime = global::UnityEngine.Time.time;
		this.doClose = false;
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x00068D7C File Offset: 0x00066F7C
	private void OnEnable()
	{
		base.StartCoroutine("GlowAnimation");
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x00068D8C File Offset: 0x00066F8C
	private void OnDisable()
	{
		base.StopCoroutine("GlowAnimation");
		if (!this.DisableSetAlphaBackOnDisable)
		{
			this.SetAlphaBack();
		}
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x00068DAC File Offset: 0x00066FAC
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

	// Token: 0x0600117A RID: 4474 RVA: 0x00068E24 File Offset: 0x00067024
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

	// Token: 0x0600117B RID: 4475 RVA: 0x00068E40 File Offset: 0x00067040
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

	// Token: 0x0600117C RID: 4476 RVA: 0x00068F2C File Offset: 0x0006712C
	private void Update()
	{
		if (this.doClose && global::UnityEngine.Time.time - this.startTime > Tuning.Instance.MinLoadingScreenTime)
		{
			this.doClose = false;
			NGUITools.SetActive(base.gameObject, false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLoadScreenClosed", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x04001142 RID: 4418
	private float startTime;

	// Token: 0x04001143 RID: 4419
	private bool doClose;

	// Token: 0x04001144 RID: 4420
	public TweenColor[] tweenColorItems = new TweenColor[8];

	// Token: 0x04001145 RID: 4421
	private UILabel _loadingLabel;

	// Token: 0x04001146 RID: 4422
	private GameObject _loadingBar;

	// Token: 0x04001147 RID: 4423
	private GameObject _kabamLogo;

	// Token: 0x04001148 RID: 4424
	private GameObject _bg;

	// Token: 0x04001149 RID: 4425
	private Vector3 _loadingBarMiddleLocation = new Vector3(0f, 0f, -1f);

	// Token: 0x0400114A RID: 4426
	public float TimeBetweenAnimation = 0.3f;
}
