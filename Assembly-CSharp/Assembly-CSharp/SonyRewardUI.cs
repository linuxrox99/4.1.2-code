using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000305 RID: 773
public class SonyRewardUI : MonoBehaviour
{
	// Token: 0x0600178E RID: 6030 RVA: 0x000A062C File Offset: 0x0009E82C
	private void Start()
	{
		UILabel component = Util.GetObjectExactMatch(base.gameObject, "Description").GetComponent<UILabel>();
		if (SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SonyDeviceKeyName.ToUpper()))
		{
			component.text = "ID_UI_SONY_REWARD";
			UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "GoldLabel").GetComponent<UILabel>();
			UILabel component3 = Util.GetObjectExactMatch(base.gameObject, "SonyLabel").GetComponent<UILabel>();
			UILabel component4 = Util.GetObjectExactMatch(base.gameObject, "SoftCurrencyLabel").GetComponent<UILabel>();
			component2.text = Localizer.FormatNumber(10f, true);
			component4.text = Localizer.FormatNumber(10000f, true);
			component3.text = "ID_UI_SONY_VINYL";
			this._coinCentTexture = Util.GetObjectExactMatch(base.gameObject, "CoinTexture").GetComponent<UITexture>();
			this._goldBarTexture = Util.GetObjectExactMatch(base.gameObject, "GoldTexture").GetComponent<UITexture>();
			this._sonyVinylTexture = Util.GetObjectExactMatch(base.gameObject, "VinylTexture").GetComponent<UITexture>();
			TexturePoolManager.Instance.LoadTexture("ui_samsungreward/coin_cent", this, new global::EB.Action<Texture2D>(this.OnCoinCent));
			TexturePoolManager.Instance.LoadTexture("ui_samsungreward/gold_bars", this, new global::EB.Action<Texture2D>(this.OnGoldsBar));
			TexturePoolManager.Instance.LoadTexture("ui_sonyreward/sony_vinyl", this, new global::EB.Action<Texture2D>(this.OnSonyVinyl));
			this.Reward();
			return;
		}
		global::EB.Debug.LogWarning("SONY reward screen is displayed on a non-sony device", new object[0]);
		this.OnOk();
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x000A07B4 File Offset: 0x0009E9B4
	private void Reward()
	{
		if (!Profile.Instance.SonyRewarded)
		{
			Hub.Instance.WalletManager.Credit(10, "sony_reward");
			Profile.Instance.AddSoftCurrency(10000);
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-35668094));
			Profile.Instance.SamsungRewarded = true;
			Profile.Instance.Save();
		}
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x000A082C File Offset: 0x0009EA2C
	private void OnOk()
	{
		global::EB.Debug.LogError("On OK!", new object[0]);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnCloseRewardUI", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x06001791 RID: 6033 RVA: 0x000A0870 File Offset: 0x0009EA70
	private void OnBackClicked()
	{
		this.OnOk();
	}

	// Token: 0x06001792 RID: 6034 RVA: 0x000A0878 File Offset: 0x0009EA78
	private void OnCoinCent(Texture2D texture)
	{
		if (texture != null)
		{
			this._coinCentTexture.mainTexture = texture;
			this._coinCentTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001793 RID: 6035 RVA: 0x000A08A0 File Offset: 0x0009EAA0
	private void OnGoldsBar(Texture2D texture)
	{
		if (texture != null)
		{
			this._goldBarTexture.mainTexture = texture;
			this._goldBarTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001794 RID: 6036 RVA: 0x000A08C8 File Offset: 0x0009EAC8
	private void OnSonyVinyl(Texture2D texture)
	{
		if (texture != null)
		{
			this._sonyVinylTexture.mainTexture = texture;
			this._sonyVinylTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001795 RID: 6037 RVA: 0x000A08F0 File Offset: 0x0009EAF0
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x06001796 RID: 6038 RVA: 0x000A08F8 File Offset: 0x0009EAF8
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/coin_cent");
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/gold_bars");
		TexturePoolManager.Instance.ReleaseTexture("ui_sonyreward/sony_vinyl");
	}

	// Token: 0x040017E8 RID: 6120
	private const int SONY_VINYL_VISUAL_UPGRADE_HASH = -35668094;

	// Token: 0x040017E9 RID: 6121
	private UITexture _coinCentTexture;

	// Token: 0x040017EA RID: 6122
	private UITexture _goldBarTexture;

	// Token: 0x040017EB RID: 6123
	private UITexture _sonyVinylTexture;
}
