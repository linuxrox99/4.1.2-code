using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200034B RID: 843
public class NOSButton : MonoBehaviour
{
	// Token: 0x060019E8 RID: 6632 RVA: 0x000B2A90 File Offset: 0x000B0C90
	private void Awake()
	{
		NGUITools.SetActive(this.NOSSprite.gameObject, false);
		NGUITools.SetActive(this.DoubleNOSSprite.gameObject, false);
		NGUITools.SetActive(this.SuperNOSSprite.gameObject, false);
		if (this.NOSFillBar != null)
		{
			NGUITools.SetActive(this.NOSFillBar, false);
		}
		if (this.SuperNOSFillBar != null)
		{
			NGUITools.SetActive(this.SuperNOSFillBar, false);
		}
		if (this.SuperFlames != null)
		{
			foreach (GameObject gameObject in this.SuperFlames)
			{
				gameObject.renderer.material.SetColor("_Color", new Color(1f, 1f, 1f, 0f));
			}
		}
		if (this.SuperNOSFillBar != null && this.NOSFillBar != null)
		{
			if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
			{
				this._currentFillBar = this.SuperNOSFillBar;
			}
			else
			{
				this._currentFillBar = this.NOSFillBar;
			}
			NGUITools.SetActive(this._currentFillBar, true);
		}
		this.ShowProperNOSIcon();
	}

	// Token: 0x060019E9 RID: 6633 RVA: 0x000B2C00 File Offset: 0x000B0E00
	private void ShowProperNOSIcon()
	{
		if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS() && !this.IsDoubleNOS)
		{
			NGUITools.SetActive(this.SuperNOSSprite.gameObject, true);
		}
		else if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseDoubleNOS() && !RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
		{
			NGUITools.SetActive(this.DoubleNOSSprite.gameObject, true);
		}
		else if (!this.IsDoubleNOS)
		{
			NGUITools.SetActive(this.NOSSprite.gameObject, true);
		}
	}

	// Token: 0x060019EA RID: 6634 RVA: 0x000B2CAC File Offset: 0x000B0EAC
	public void ToggleNOSButton(bool enabled)
	{
		if (enabled)
		{
			if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.HasNOS() || RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
			{
				if (this.IsDoubleNOS && (!RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseDoubleNOS() || RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS()))
				{
					return;
				}
				NGUITools.SetActive(base.gameObject, true);
			}
		}
		else
		{
			NGUITools.SetActive(base.gameObject, false);
		}
	}

	// Token: 0x060019EB RID: 6635 RVA: 0x000B2D4C File Offset: 0x000B0F4C
	public void ShowSuperFlames()
	{
		if (this.SuperFlames != null)
		{
			base.StartCoroutine("RunFlameAnimation");
		}
	}

	// Token: 0x060019EC RID: 6636 RVA: 0x000B2D68 File Offset: 0x000B0F68
	public void SetFillBarAmount(float amount)
	{
		if (this._currentFillBar != null)
		{
			UIFilledSprite component = this._currentFillBar.GetComponent<UIFilledSprite>();
			if (!RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
			{
				component.fillAmount = 0.88f * (1f - amount);
			}
			else
			{
				component.fillAmount = 0.9f * (1f - amount);
			}
		}
	}

	// Token: 0x060019ED RID: 6637 RVA: 0x000B2DD8 File Offset: 0x000B0FD8
	private IEnumerator RunFlameAnimation()
	{
		foreach (GameObject go in this.SuperFlames)
		{
			FadeRenderer.Do(go, new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.5f), 0.5f, 0.1f);
		}
		float flameSeconds = RaceManager.Instance.LocalPlayerCarEngine.CarNOS.GetTotalDuration();
		yield return new WaitForSeconds(flameSeconds);
		foreach (GameObject go2 in this.SuperFlames)
		{
			FadeRenderer.Do(go2, new Color(1f, 1f, 1f, 0.5f), new Color(1f, 1f, 1f, 0f), 0.5f, 0.1f);
		}
		yield break;
	}

	// Token: 0x04001AC5 RID: 6853
	public UISprite NOSSprite;

	// Token: 0x04001AC6 RID: 6854
	public UISprite DoubleNOSSprite;

	// Token: 0x04001AC7 RID: 6855
	public UISprite SuperNOSSprite;

	// Token: 0x04001AC8 RID: 6856
	public List<GameObject> SuperFlames = new List<GameObject>();

	// Token: 0x04001AC9 RID: 6857
	public GameObject NOSFillBar;

	// Token: 0x04001ACA RID: 6858
	public GameObject SuperNOSFillBar;

	// Token: 0x04001ACB RID: 6859
	public bool IsDoubleNOS;

	// Token: 0x04001ACC RID: 6860
	private GameObject _currentFillBar;
}
