using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.IAP;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000246 RID: 582
public class WalletListener : MonoBehaviour, global::EB.Sparx.WalletListener
{
	// Token: 0x06000F95 RID: 3989 RVA: 0x0005B2D0 File Offset: 0x000594D0
	public WalletListener()
	{
		global::WalletListener.Instance = this;
	}

	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x06000F96 RID: 3990 RVA: 0x0005B300 File Offset: 0x00059500
	// (set) Token: 0x06000F97 RID: 3991 RVA: 0x0005B308 File Offset: 0x00059508
	public static global::WalletListener Instance { get; set; }

	// Token: 0x06000F98 RID: 3992 RVA: 0x0005B310 File Offset: 0x00059510
	public void RegisterListener(FastWalletListener listener)
	{
		this.UnregisterListener(listener);
		this._listeners.Add(listener);
	}

	// Token: 0x06000F99 RID: 3993 RVA: 0x0005B328 File Offset: 0x00059528
	public void UnregisterListener(FastWalletListener listener)
	{
		this._listeners.Remove(listener);
	}

	// Token: 0x06000F9A RID: 3994 RVA: 0x0005B338 File Offset: 0x00059538
	public void Debit(int value, string reason, int xpAward, global::EB.Action<bool> cb)
	{
		value = Mathf.Max(0, value);
		if (value == 0)
		{
			cb(true);
			return;
		}
		Coroutines.Run(this.DoDebit(value, reason, xpAward, cb));
	}

	// Token: 0x06000F9B RID: 3995 RVA: 0x0005B370 File Offset: 0x00059570
	private IEnumerator DoDebit(int value, string reason, int xpAward, global::EB.Action<bool> cb)
	{
		int id = Hub.Instance.WalletManager.Debit(value, reason);
		bool result = false;
		bool done = false;
		float wait = global::UnityEngine.Time.realtimeSinceStartup + 0.6f;
		this._callbacks[id] = delegate(bool r)
		{
			result = r;
			done = true;
			if (r)
			{
				Profile.Instance.HardCurrencySpent(value, reason, xpAward);
			}
		};
		while (!done || global::UnityEngine.Time.realtimeSinceStartup < wait)
		{
			yield return 1;
		}
		cb(result);
		yield break;
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x0005B3C8 File Offset: 0x000595C8
	public void OnBalanceUpdated(int balance)
	{
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x0005B3CC File Offset: 0x000595CC
	public void OnCreditSuceeded(int id)
	{
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x0005B3D0 File Offset: 0x000595D0
	public void OnDebitFailed(int id)
	{
		global::EB.Action<bool> action;
		if (this._callbacks.TryGetValue(id, out action))
		{
			this._callbacks.Remove(id);
			action(false);
		}
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x0005B404 File Offset: 0x00059604
	public void OnDebitSuceeded(int id)
	{
		global::EB.Action<bool> action;
		if (this._callbacks.TryGetValue(id, out action))
		{
			this._callbacks.Remove(id);
			action(true);
		}
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x0005B438 File Offset: 0x00059638
	public void OnOffersFetched()
	{
		List<FastWalletListener> list = new List<FastWalletListener>(this._listeners);
		foreach (FastWalletListener fastWalletListener in list)
		{
			fastWalletListener.OnOffersFetched();
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOffersFetched", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x0005B4C0 File Offset: 0x000596C0
	public void OnOfferPurchaseFailed(string error)
	{
		List<FastWalletListener> list = new List<FastWalletListener>(this._listeners);
		foreach (FastWalletListener fastWalletListener in list)
		{
			fastWalletListener.OnOfferPurchaseFailed(error);
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOfferPurchaseFailed", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000FA2 RID: 4002 RVA: 0x0005B548 File Offset: 0x00059748
	public void OnOfferPurchaseSuceeded(Item item)
	{
		List<FastWalletListener> list = new List<FastWalletListener>(this._listeners);
		foreach (FastWalletListener fastWalletListener in list)
		{
			fastWalletListener.OnOfferPurchaseSucceeded(item);
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOfferPurchaseSucceeded", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000FA3 RID: 4003 RVA: 0x0005B5D0 File Offset: 0x000597D0
	public void OnOfferPurchaseCanceled()
	{
		List<FastWalletListener> list = new List<FastWalletListener>(this._listeners);
		foreach (FastWalletListener fastWalletListener in list)
		{
			fastWalletListener.OnOfferPurchaseCanceled();
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOfferPurchaseCanceled", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x04000E3E RID: 3646
	public const float minTime = 0.6f;

	// Token: 0x04000E3F RID: 3647
	public List<FastWalletListener> _listeners = new List<FastWalletListener>();

	// Token: 0x04000E40 RID: 3648
	private Dictionary<int, global::EB.Action<bool>> _callbacks = new Dictionary<int, global::EB.Action<bool>>();
}
