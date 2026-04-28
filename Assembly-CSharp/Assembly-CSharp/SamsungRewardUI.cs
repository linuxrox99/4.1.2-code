using System;
using EB;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000301 RID: 769
public class SamsungRewardUI : MonoBehaviour
{
	// Token: 0x06001769 RID: 5993 RVA: 0x0009FAC8 File Offset: 0x0009DCC8
	private void Start()
	{
		UILabel component = Util.GetObjectExactMatch(base.gameObject, "Description").GetComponent<UILabel>();
		if (SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper()) && this.IsGalaxyDevice())
		{
			component.text = "ID_UI_GALAXY_REWARD";
		}
		else
		{
			if (!SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper()))
			{
				global::EB.Debug.LogWarning("SAMSUNG reward screen is displayed on a non-samsung device", new object[0]);
				this.OnOk();
				return;
			}
			component.text = "ID_UI_SAMSUNG_REWARD";
		}
		UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "GoldLabel").GetComponent<UILabel>();
		UILabel component3 = Util.GetObjectExactMatch(base.gameObject, "SamsungLabel").GetComponent<UILabel>();
		UILabel component4 = Util.GetObjectExactMatch(base.gameObject, "SoftCurrencyLabel").GetComponent<UILabel>();
		component2.text = Localizer.FormatNumber(10f, true);
		component4.text = Localizer.FormatNumber(10000f, true);
		component3.text = "ID_UI_SAMSUNG_VINYL";
		this._coinCentTexture = Util.GetObjectExactMatch(base.gameObject, "CoinTexture").GetComponent<UITexture>();
		this._goldBarTexture = Util.GetObjectExactMatch(base.gameObject, "GoldTexture").GetComponent<UITexture>();
		this._samsungVinylTexture = Util.GetObjectExactMatch(base.gameObject, "VinylTexture").GetComponent<UITexture>();
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/coin_cent", this, new global::EB.Action<Texture2D>(this.OnCoinCent));
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/gold_bars", this, new global::EB.Action<Texture2D>(this.OnGoldsBar));
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/samsung_vinyl", this, new global::EB.Action<Texture2D>(this.OnSamsungVinyl));
		this.Reward();
	}

	// Token: 0x0600176A RID: 5994 RVA: 0x0009FC90 File Offset: 0x0009DE90
	private void Reward()
	{
		if (!Profile.Instance.SamsungRewarded)
		{
			Hub.Instance.WalletManager.Credit(10, "samsung_reward");
			Profile.Instance.AddSoftCurrency(10000);
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-613453778));
			Profile.Instance.SamsungRewarded = true;
			Profile.Instance.Save();
		}
	}

	// Token: 0x0600176B RID: 5995 RVA: 0x0009FD08 File Offset: 0x0009DF08
	private void OnOk()
	{
		global::EB.Sequence.Runtime.Event.Activate(null, "OnCloseRewardUI", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x0600176C RID: 5996 RVA: 0x0009FD2C File Offset: 0x0009DF2C
	private void OnBackClicked()
	{
		this.OnOk();
	}

	// Token: 0x0600176D RID: 5997 RVA: 0x0009FD34 File Offset: 0x0009DF34
	private void OnCoinCent(Texture2D texture)
	{
		if (texture != null)
		{
			this._coinCentTexture.mainTexture = texture;
			this._coinCentTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600176E RID: 5998 RVA: 0x0009FD5C File Offset: 0x0009DF5C
	private void OnGoldsBar(Texture2D texture)
	{
		if (texture != null)
		{
			this._goldBarTexture.mainTexture = texture;
			this._goldBarTexture.MakePixelPerfect();
		}
	}

	// Token: 0x0600176F RID: 5999 RVA: 0x0009FD84 File Offset: 0x0009DF84
	private void OnSamsungVinyl(Texture2D texture)
	{
		if (texture != null)
		{
			this._samsungVinylTexture.mainTexture = texture;
			this._samsungVinylTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001770 RID: 6000 RVA: 0x0009FDAC File Offset: 0x0009DFAC
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x06001771 RID: 6001 RVA: 0x0009FDB4 File Offset: 0x0009DFB4
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/coin_cent");
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/gold_bars");
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/samsung_vinyl");
	}

	// Token: 0x06001772 RID: 6002 RVA: 0x0009FDF0 File Offset: 0x0009DFF0
	private bool IsGalaxyDevice()
	{
		string[] array = Tuning.Instance.SamsungGalaxyDeviceKeyName.Split(new char[] { '&' });
		foreach (string text in array)
		{
			if (SystemInfo.deviceModel.ToUpper().Contains(text.ToUpper()))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x040017D2 RID: 6098
	private const int SAMSUNG_VINYL_VISUAL_UPGRADE_HASH = -613453778;

	// Token: 0x040017D3 RID: 6099
	private const int ANDROID_VINYL_VISUAL_UPGRADE_HASH = -172002896;

	// Token: 0x040017D4 RID: 6100
	private UITexture _coinCentTexture;

	// Token: 0x040017D5 RID: 6101
	private UITexture _goldBarTexture;

	// Token: 0x040017D6 RID: 6102
	private UITexture _samsungVinylTexture;
}
