using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F3 RID: 243
[MenuItem(Path = "Actions/Timer")]
public class SequenceAction_Timer : EB.Sequence.Runtime.Action
{
	// Token: 0x06000732 RID: 1842 RVA: 0x00024FF0 File Offset: 0x000231F0
	[Entry]
	public void Start()
	{
		this.Activate();
		this._remaining = this.Interval.GetValue<float>();
		this._running = true;
		this._pause = false;
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x00025024 File Offset: 0x00023224
	[Entry]
	public void Stop()
	{
		this._running = false;
	}

	// Token: 0x06000734 RID: 1844 RVA: 0x00025030 File Offset: 0x00023230
	[Entry]
	public void Pause()
	{
		this._pause = true;
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x0002503C File Offset: 0x0002323C
	[Entry]
	public void Continue()
	{
		this._running = true;
		this._pause = false;
		this.Activate();
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x00025054 File Offset: 0x00023254
	public override void Dispose()
	{
		this.Stop();
		base.Dispose();
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x00025064 File Offset: 0x00023264
	public override bool Update()
	{
		if (!this._running)
		{
			return false;
		}
		if (this._pause)
		{
			return true;
		}
		this._remaining -= Time.deltaTime;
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

	// Token: 0x04000483 RID: 1155
	[Variable(ExpectedType = typeof(float))]
	public Variable Interval = Variable.Null;

	// Token: 0x04000484 RID: 1156
	[Variable(ExpectedType = typeof(float))]
	public Variable RemainingTime = Variable.Null;

	// Token: 0x04000485 RID: 1157
	[Property]
	public bool OneShot;

	// Token: 0x04000486 RID: 1158
	private float _remaining;

	// Token: 0x04000487 RID: 1159
	private bool _running;

	// Token: 0x04000488 RID: 1160
	private bool _pause;

	// Token: 0x04000489 RID: 1161
	[Trigger]
	public Trigger OnTimer = new Trigger();
}
