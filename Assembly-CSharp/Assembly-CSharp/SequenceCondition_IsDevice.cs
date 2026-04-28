using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200013C RID: 316
[MenuItem(Path = "Conditions/Is Device")]
public class SequenceCondition_IsDevice : Condition
{
	// Token: 0x06000708 RID: 1800 RVA: 0x0002A68C File Offset: 0x0002888C
	public override bool Update()
	{
		switch (this._device)
		{
		case 0:
			this.IsDevice.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
			return true;
		case 1:
			if (SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper()))
			{
				this.IsDevice.Invoke();
				if (this.OnlyCheckOnce)
				{
					return false;
				}
			}
			else
			{
				this.IsNotDevice.Invoke();
				if (this.OnlyCheckOnce)
				{
					return false;
				}
			}
			return true;
		case 2:
			this.IsDevice.Invoke();
			return !this.OnlyCheckOnce;
		case 4:
			if (SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SonyDeviceKeyName.ToUpper()))
			{
				this.IsDevice.Invoke();
				if (this.OnlyCheckOnce)
				{
					return false;
				}
			}
			else
			{
				this.IsNotDevice.Invoke();
				if (this.OnlyCheckOnce)
				{
					return false;
				}
			}
			return true;
		}
		this.IsNotDevice.Invoke();
		if (this.OnlyCheckOnce)
		{
			return false;
		}
		return true;
	}

	// Token: 0x040006B6 RID: 1718
	[Property(MapTo = typeof(CarDB.VISUAL_UPGRADE_DEVICE_TYPE))]
	public int _device;

	// Token: 0x040006B7 RID: 1719
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x040006B8 RID: 1720
	[Trigger]
	public Trigger IsDevice = new Trigger();

	// Token: 0x040006B9 RID: 1721
	[Trigger]
	public Trigger IsNotDevice = new Trigger();
}
