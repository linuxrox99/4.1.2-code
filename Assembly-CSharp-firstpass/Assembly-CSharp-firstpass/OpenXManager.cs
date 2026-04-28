using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002C4 RID: 708
public class OpenXManager : MonoBehaviour
{
	// Token: 0x17000385 RID: 901
	// (get) Token: 0x06001554 RID: 5460 RVA: 0x00063A20 File Offset: 0x00061C20
	// (set) Token: 0x06001555 RID: 5461 RVA: 0x00063A28 File Offset: 0x00061C28
	public static OpenXManager Instance { get; private set; }

	// Token: 0x17000386 RID: 902
	// (get) Token: 0x06001556 RID: 5462 RVA: 0x00063A30 File Offset: 0x00061C30
	// (set) Token: 0x06001557 RID: 5463 RVA: 0x00063A38 File Offset: 0x00061C38
	public bool AdReady { get; private set; }

	// Token: 0x17000387 RID: 903
	// (get) Token: 0x06001558 RID: 5464 RVA: 0x00063A44 File Offset: 0x00061C44
	// (set) Token: 0x06001559 RID: 5465 RVA: 0x00063A4C File Offset: 0x00061C4C
	public int UserLevel { get; set; }

	// Token: 0x17000388 RID: 904
	// (get) Token: 0x0600155A RID: 5466 RVA: 0x00063A58 File Offset: 0x00061C58
	// (set) Token: 0x0600155B RID: 5467 RVA: 0x00063A60 File Offset: 0x00061C60
	public bool TutorialComplete { get; set; }

	// Token: 0x0600155C RID: 5468 RVA: 0x00063A6C File Offset: 0x00061C6C
	public void Awake()
	{
		OpenXManager.Instance = this;
		this.Init();
		OXAndroid.onInterstitialAdDidLoad += this.OnAdReady;
		OXAndroid.onInterstitialAdFailedToLoad += this.OnAdFailedToLoad;
	}

	// Token: 0x0600155D RID: 5469 RVA: 0x00063AA8 File Offset: 0x00061CA8
	private void Init()
	{
		this.UserLevel = 0;
		this.TutorialComplete = false;
		this._pluginObj = new GameObject("OpenXPlugin", new Type[] { typeof(OXAndroid) });
		global::UnityEngine.Object.DontDestroyOnLoad(this._pluginObj);
	}

	// Token: 0x0600155E RID: 5470 RVA: 0x00063AF4 File Offset: 0x00061CF4
	private void OnAdReady()
	{
		global::EB.Debug.LogWarning("OnAdReady", new object[0]);
		this.AdReady = true;
	}

	// Token: 0x0600155F RID: 5471 RVA: 0x00063B10 File Offset: 0x00061D10
	private void OnAdFailedToLoad()
	{
		global::EB.Debug.LogWarning("OnAdFailedToLoad", new object[0]);
	}

	// Token: 0x06001560 RID: 5472 RVA: 0x00063B24 File Offset: 0x00061D24
	public void CreateInterstitial(string domain, string puid, string luid, float dimAmount, ClosePosition closePosition)
	{
		this.AdReady = false;
		User localUser = Hub.Instance.LoginManager.LocalUser;
		this.DebugPrintParameters(domain, puid, luid, dimAmount, closePosition, localUser);
		string text = "126";
		OXAndroid.createInterstitial(domain, luid, dimAmount, closePosition);
		if (localUser != null)
		{
			OXAndroid.setCustomParameter("naid", localUser.Naid);
			OXAndroid.setCustomParameter("kfid", localUser.Id.ToString());
			OXAndroid.setCustomParameter("gameid", text);
			OXAndroid.setCustomParameter("install", this.DaysSinceTime(localUser.CohortDate));
			OXAndroid.setCustomParameter("lastpayment", this.DaysSinceTime(localUser.RevenueDate));
			OXAndroid.setCustomParameter("ttlspd", localUser.Revenue.ToString());
			OXAndroid.setCustomParameter("userlevel", this.UserLevel.ToString());
			OXAndroid.setCustomParameter("tutorial", this.TutorialComplete.ToString());
		}
		OXAndroid.loadInterstitial();
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x00063C18 File Offset: 0x00061E18
	private void DebugPrintParameters(string domain, string puid, string luid, float dimAmount, ClosePosition closePosition, User localUser)
	{
		global::EB.Debug.Log(string.Concat(new object[] { "[OpenX]: domain = ", domain, ", puid = ", puid, ", luid = ", luid, ", dimAmount = ", dimAmount, " closePosition = ", closePosition }), new object[0]);
		global::EB.Debug.Log(string.Concat(new object[]
		{
			"[OpenX]: naid = ",
			localUser.Naid,
			", kfid = ",
			localUser.Id.ToString(),
			", install = ",
			this.DaysSinceTime(localUser.CohortDate),
			", lastpayment = ",
			this.DaysSinceTime(localUser.RevenueDate),
			", ttlspd = ",
			localUser.Revenue,
			", userlevel = ",
			this.UserLevel,
			", tutorial = ",
			this.TutorialComplete
		}), new object[0]);
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x00063D40 File Offset: 0x00061F40
	private string DaysSinceTime(int time)
	{
		int now = global::EB.Time.Now;
		int num = now - time;
		return (time != 0) ? (num / 86400).ToString() : "999999999";
	}

	// Token: 0x06001563 RID: 5475 RVA: 0x00063D78 File Offset: 0x00061F78
	public void ShowInterstitial()
	{
		if (this.AdReady)
		{
			OXAndroid.showInterstitial();
		}
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x00063D8C File Offset: 0x00061F8C
	private void OnDestroy()
	{
		OXAndroid.onInterstitialAdDidLoad -= this.OnAdReady;
		OXAndroid.onInterstitialAdFailedToLoad -= this.OnAdFailedToLoad;
	}

	// Token: 0x04000D38 RID: 3384
	private GameObject _pluginObj;
}
