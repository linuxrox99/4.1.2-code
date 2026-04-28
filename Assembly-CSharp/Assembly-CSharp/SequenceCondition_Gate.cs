using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000137 RID: 311
[MenuItem(Path = "Conditions/Gate")]
public class SequenceCondition_Gate : Condition
{
	// Token: 0x060006FB RID: 1787 RVA: 0x0002A3F4 File Offset: 0x000285F4
	[Entry]
	public void Open()
	{
		this._isOpen = true;
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x0002A400 File Offset: 0x00028600
	[Entry]
	public void Close()
	{
		this._isOpen = false;
	}

	// Token: 0x060006FD RID: 1789 RVA: 0x0002A40C File Offset: 0x0002860C
	public override void Init()
	{
		if (this.StartOpen)
		{
			this._isOpen = true;
		}
		base.Init();
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x0002A428 File Offset: 0x00028628
	public override bool Update()
	{
		if (this._isOpen)
		{
			this.Out.Invoke();
			if (this.CloseImmediate)
			{
				this._isOpen = false;
			}
		}
		return false;
	}

	// Token: 0x040006A5 RID: 1701
	[Property]
	public bool StartOpen;

	// Token: 0x040006A6 RID: 1702
	[Property]
	public bool CloseImmediate;

	// Token: 0x040006A7 RID: 1703
	private bool _isOpen;

	// Token: 0x040006A8 RID: 1704
	[Trigger]
	public Trigger Out = new Trigger();
}
