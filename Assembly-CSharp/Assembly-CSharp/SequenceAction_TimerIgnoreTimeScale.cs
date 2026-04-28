using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200010D RID: 269
[MenuItem(Path = "Actions/Timer Ignore Time Scale")]
public class SequenceAction_TimerIgnoreTimeScale : EB.Sequence.Runtime.Action
{
	// Token: 0x0600067C RID: 1660 RVA: 0x00027F9C File Offset: 0x0002619C
	[Entry]
	public void Start()
	{
		this.Activate();
		this._remaining = this.Interval.GetValue<float>();
		this._running = true;
	}

	// Token: 0x0600067D RID: 1661 RVA: 0x00027FC0 File Offset: 0x000261C0
	[Entry]
	public void Stop()
	{
		this._running = false;
	}

	// Token: 0x0600067E RID: 1662 RVA: 0x00027FCC File Offset: 0x000261CC
	[Entry]
	public void Continue()
	{
		this._running = true;
		this.Activate();
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x00027FDC File Offset: 0x000261DC
	public override void Dispose()
	{
		this.Stop();
		base.Dispose();
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x00027FEC File Offset: 0x000261EC
	public override bool Update()
	{
		if (!this._running)
		{
			return false;
		}
		this._remaining -= Time.deltaTime * (1f / Time.timeScale);
		this.RemainingTime.Value = this._remaining;
		if (this._remaining > 0f)
		{
			return true;
		}
		this.OnTimer.Invoke();
		if (this.OneShot)
		{
			return false;
		}
		this.Start();
		return true;
	}

	// Token: 0x04000611 RID: 1553
	[Variable(ExpectedType = typeof(float))]
	public Variable Interval = Variable.Null;

	// Token: 0x04000612 RID: 1554
	[Variable(ExpectedType = typeof(float))]
	public Variable RemainingTime = Variable.Null;

	// Token: 0x04000613 RID: 1555
	[Property]
	public bool OneShot;

	// Token: 0x04000614 RID: 1556
	private float _remaining;

	// Token: 0x04000615 RID: 1557
	private bool _running;

	// Token: 0x04000616 RID: 1558
	[Trigger]
	public Trigger OnTimer = new Trigger();
}
