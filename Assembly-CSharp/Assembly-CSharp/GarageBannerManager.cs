using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.IAP;
using UnityEngine;

// Token: 0x0200025D RID: 605
public class GarageBannerManager : MonoBehaviour, FastWalletListener
{
	// Token: 0x0600102D RID: 4141 RVA: 0x0006073C File Offset: 0x0005E93C
	private void Awake()
	{
		Setup.Instance.WalletListener.RegisterListener(this);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "BannerPremiumAccount");
		if (gameObject != null)
		{
			this._vipBanner = gameObject.GetComponent<GaragePremiumAccountBanner>();
			if (this._vipBanner != null)
			{
				this._banners.Add(this._vipBanner);
			}
			this._origPos = gameObject.transform.localPosition;
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "BannerSale");
		if (gameObject != null)
		{
			this._saleBanner = gameObject.GetComponent<GarageSaleBanner>();
			if (this._saleBanner != null)
			{
				this._banners.Add(this._saleBanner);
			}
			this._origPos = gameObject.transform.localPosition;
			this._hidePos = this._origPos + Vector3.up * this._hideOffset;
		}
		gameObject = Util.GetObjectExactMatch(base.gameObject, "BannerFacebook");
		if (gameObject != null)
		{
			this._fbBanner = gameObject.GetComponent<GarageFacebookBanner>();
			if (this._saleBanner != null)
			{
				this._banners.Add(this._fbBanner);
			}
		}
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x00060880 File Offset: 0x0005EA80
	private void Start()
	{
		this.InitializeBanner();
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x00060888 File Offset: 0x0005EA88
	private void Update()
	{
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x0006088C File Offset: 0x0005EA8C
	private void OnDestroy()
	{
		Setup.Instance.WalletListener.UnregisterListener(this);
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x000608A0 File Offset: 0x0005EAA0
	private void InitializeBanner()
	{
		base.StopAllCoroutines();
		bool isSaleAvailable = SaleManager.Instance.IsSaleAvailable;
		bool flag = Profile.Instance.LastCompletedTutorialId == 17 && Tuning.Instance.PremiumAccountOn;
		bool flag2 = false;
		bool flag3 = ((!isSaleAvailable) ? (flag && flag2) : (flag || flag2));
		if (this._saleBanner != null)
		{
			this._saleBanner.Enable(isSaleAvailable);
			this._saleBanner.EnableTabs(flag3);
			if (!isSaleAvailable)
			{
				this._banners.Remove(this._saleBanner);
			}
		}
		if (this._vipBanner != null)
		{
			this._vipBanner.Enable(flag);
			this._vipBanner.EnableTabs(flag3);
			if (!flag)
			{
				this._banners.Remove(this._vipBanner);
			}
		}
		if (this._fbBanner != null)
		{
			this._fbBanner.EnableBanner(flag2);
			this._fbBanner.EnableTabs(flag3);
			if (!flag2)
			{
				this._banners.Remove(this._fbBanner);
			}
		}
		if (flag3)
		{
			this._saleBanner.transform.localPosition = this._hidePos;
			this._vipBanner.transform.localPosition = this._hidePos;
			this._fbBanner.transform.localPosition = this._hidePos;
			this._saleBanner.EnableCollider(false);
			this._vipBanner.EnableCollider(false);
			this._fbBanner.EnableCollider(false);
			base.StartCoroutine("AnimateBanner");
		}
		else
		{
			this._saleBanner.transform.localPosition = this._origPos;
			this._vipBanner.transform.localPosition = this._origPos;
			this._fbBanner.transform.localPosition = this._origPos;
			this._saleBanner.EnableCollider(true);
			this._vipBanner.EnableCollider(true);
			this._fbBanner.EnableCollider(true);
		}
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x00060AA8 File Offset: 0x0005ECA8
	private IEnumerator AnimateBanner()
	{
		int counter = 0;
		for (;;)
		{
			this._isAnimating = true;
			AnimatePosition.Do(this._banners[counter].GetGameObject(), EZAnimation.ANIM_MODE.FromTo, this._hidePos, this._origPos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), this._animationDuration, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation animation)
			{
				this._isAnimating = false;
			}));
			while (this._isAnimating)
			{
				yield return new WaitForEndOfFrame();
			}
			this._banners[counter].EnableCollider(true);
			yield return new WaitForSeconds(this._holdTime);
			this._banners[counter].EnableCollider(false);
			this._isAnimating = true;
			AnimatePosition.Do(this._banners[counter].GetGameObject(), EZAnimation.ANIM_MODE.FromTo, this._origPos, this._hidePos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), this._animationDuration, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation animation)
			{
				this._isAnimating = false;
			}));
			while (this._isAnimating)
			{
				yield return new WaitForEndOfFrame();
			}
			counter++;
			if (counter >= this._banners.Count)
			{
				counter = 0;
			}
		}
		yield break;
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x00060AC4 File Offset: 0x0005ECC4
	private void OnBannerStateChange()
	{
		this.InitializeBanner();
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x00060ACC File Offset: 0x0005ECCC
	public void OnOffersFetched()
	{
		this.InitializeBanner();
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x00060AD4 File Offset: 0x0005ECD4
	public void OnOfferPurchaseFailed(string error)
	{
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x00060AD8 File Offset: 0x0005ECD8
	public void OnOfferPurchaseSucceeded(Item item)
	{
	}

	// Token: 0x06001037 RID: 4151 RVA: 0x00060ADC File Offset: 0x0005ECDC
	public void OnOfferPurchaseCanceled()
	{
	}

	// Token: 0x04001032 RID: 4146
	private GarageSaleBanner _saleBanner;

	// Token: 0x04001033 RID: 4147
	private GaragePremiumAccountBanner _vipBanner;

	// Token: 0x04001034 RID: 4148
	private GarageFacebookBanner _fbBanner;

	// Token: 0x04001035 RID: 4149
	private List<GarageBannerManager.IGarageBanner> _banners = new List<GarageBannerManager.IGarageBanner>();

	// Token: 0x04001036 RID: 4150
	private Vector3 _origPos = Vector3.zero;

	// Token: 0x04001037 RID: 4151
	private Vector3 _hidePos = Vector3.zero;

	// Token: 0x04001038 RID: 4152
	private bool _isAnimating;

	// Token: 0x04001039 RID: 4153
	public float _hideOffset = 100f;

	// Token: 0x0400103A RID: 4154
	public float _holdTime = 5f;

	// Token: 0x0400103B RID: 4155
	public float _animationDuration = 1f;

	// Token: 0x0200025E RID: 606
	public interface IGarageBanner
	{
		// Token: 0x06001038 RID: 4152
		void EnableBanner(bool enabled);

		// Token: 0x06001039 RID: 4153
		void EnableCollider(bool enabled);

		// Token: 0x0600103A RID: 4154
		void EnableTabs(bool enabled);

		// Token: 0x0600103B RID: 4155
		GameObject GetGameObject();
	}
}
