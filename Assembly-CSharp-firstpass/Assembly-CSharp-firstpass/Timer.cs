using System;
using UnityEngine;

// Token: 0x02000040 RID: 64
public class Timer
{
	// Token: 0x06000255 RID: 597 RVA: 0x0000D248 File Offset: 0x0000B448
	public Timer(float Length, bool BeginElapsed)
	{
		this.m_Length = Mathf.Max(Length, 0f);
		if (BeginElapsed)
		{
			this.Elapse();
		}
		else
		{
			this.Reset();
		}
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0000D284 File Offset: 0x0000B484
	public float GetLength()
	{
		return this.m_Length;
	}

	// Token: 0x06000257 RID: 599 RVA: 0x0000D28C File Offset: 0x0000B48C
	public void SetLength(float Length)
	{
		this.m_Length = Mathf.Max(Length, 0f);
	}

	// Token: 0x06000258 RID: 600 RVA: 0x0000D2A0 File Offset: 0x0000B4A0
	public float GetRemaining()
	{
		return this.m_Remaining;
	}

	// Token: 0x06000259 RID: 601 RVA: 0x0000D2A8 File Offset: 0x0000B4A8
	public float GetRemainingRatio()
	{
		if (Utilities.AreFloatsEqual(0f, this.m_Length))
		{
			return float.PositiveInfinity;
		}
		return this.GetRemaining() / this.GetLength();
	}

	// Token: 0x0600025A RID: 602 RVA: 0x0000D2E0 File Offset: 0x0000B4E0
	public float GetElapsed()
	{
		return this.m_Length - this.m_Remaining;
	}

	// Token: 0x0600025B RID: 603 RVA: 0x0000D2F0 File Offset: 0x0000B4F0
	public float GetElapsedRatio()
	{
		if (Utilities.AreFloatsEqual(0f, this.m_Length))
		{
			return float.PositiveInfinity;
		}
		return this.GetElapsed() / this.GetLength();
	}

	// Token: 0x0600025C RID: 604 RVA: 0x0000D328 File Offset: 0x0000B528
	public void SetRemaining(float Remaining)
	{
		this.m_Remaining = Mathf.Max(Remaining, 0f);
	}

	// Token: 0x0600025D RID: 605 RVA: 0x0000D33C File Offset: 0x0000B53C
	public bool GetIsElapsed()
	{
		return this.m_Remaining <= 0f;
	}

	// Token: 0x0600025E RID: 606 RVA: 0x0000D350 File Offset: 0x0000B550
	public bool GetIsRunning()
	{
		return !this.GetIsElapsed();
	}

	// Token: 0x0600025F RID: 607 RVA: 0x0000D35C File Offset: 0x0000B55C
	public void Reset()
	{
		this.m_Remaining = this.m_Length;
	}

	// Token: 0x06000260 RID: 608 RVA: 0x0000D36C File Offset: 0x0000B56C
	public void Elapse()
	{
		this.m_Remaining = 0f;
	}

	// Token: 0x06000261 RID: 609 RVA: 0x0000D37C File Offset: 0x0000B57C
	public void Update(float Delta)
	{
		if (!this.GetIsElapsed())
		{
			this.m_Remaining = Mathf.Max(this.m_Remaining - Delta, 0f);
		}
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000D3A4 File Offset: 0x0000B5A4
	public void Update()
	{
		this.Update(Time.deltaTime);
	}

	// Token: 0x04000198 RID: 408
	private float m_Length;

	// Token: 0x04000199 RID: 409
	private float m_Remaining;
}
