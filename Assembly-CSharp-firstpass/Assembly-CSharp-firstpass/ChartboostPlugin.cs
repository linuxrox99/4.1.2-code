using System;
using EB;
using UnityEngine;

// Token: 0x02000042 RID: 66
public class ChartboostPlugin : MonoBehaviour
{
	// Token: 0x1700002B RID: 43
	// (get) Token: 0x06000269 RID: 617 RVA: 0x0000D48C File Offset: 0x0000B68C
	// (set) Token: 0x0600026A RID: 618 RVA: 0x0000D494 File Offset: 0x0000B694
	public static ChartboostPlugin Instance { get; private set; }

	// Token: 0x0600026B RID: 619 RVA: 0x0000D49C File Offset: 0x0000B69C
	private void Start()
	{
		ChartboostPlugin.Instance = this;
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (string.IsNullOrEmpty(this.appId) || !string.IsNullOrEmpty(this.appSignature))
		{
		}
	}

	// Token: 0x0600026C RID: 620 RVA: 0x0000D4D0 File Offset: 0x0000B6D0
	public void CacheInterstitial()
	{
	}

	// Token: 0x0600026D RID: 621 RVA: 0x0000D4D4 File Offset: 0x0000B6D4
	public void ShowInterstitial(string location)
	{
		global::EB.Debug.Log("ShowInterstitial: " + location, new object[0]);
		if (!string.IsNullOrEmpty(location))
		{
		}
	}

	// Token: 0x0600026E RID: 622 RVA: 0x0000D508 File Offset: 0x0000B708
	public void ShowMoreApps()
	{
	}

	// Token: 0x0600026F RID: 623 RVA: 0x0000D50C File Offset: 0x0000B70C
	public void CacheMoreApps()
	{
	}

	// Token: 0x06000270 RID: 624 RVA: 0x0000D510 File Offset: 0x0000B710
	private void OnApplicationPause(bool pause)
	{
		if (!pause && this._paused)
		{
			this.Start();
		}
		this._paused = pause;
	}

	// Token: 0x0400019A RID: 410
	public string appId = string.Empty;

	// Token: 0x0400019B RID: 411
	public string appSignature = string.Empty;

	// Token: 0x0400019C RID: 412
	public bool showInterstitial;

	// Token: 0x0400019D RID: 413
	private bool _paused;
}
