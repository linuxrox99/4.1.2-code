using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000160 RID: 352
[MenuItem(Path = "Conditions/Tutorial Throttle In Green Zone")]
public class SequenceCondition_TutorialThrottleInGreenZone : Condition
{
	// Token: 0x06000757 RID: 1879 RVA: 0x0002C1F8 File Offset: 0x0002A3F8
	public override bool Update()
	{
		if (this.ThrottleInGreenZone())
		{
			this.InGreenZone.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000758 RID: 1880 RVA: 0x0002C228 File Offset: 0x0002A428
	private bool ThrottleInGreenZone()
	{
		if (this._playerController == null)
		{
			this.Initialize();
			return false;
		}
		if (this._playerController.DriftThrottleInGreenZone)
		{
			this._totalTimeInGreenZone += Time.deltaTime;
			if (this._totalTimeInGreenZone >= this.TimeToStayInGreenZone)
			{
				this._totalTimeInGreenZone = 0f;
				return true;
			}
		}
		else
		{
			this._totalTimeInGreenZone = 0f;
		}
		return false;
	}

	// Token: 0x06000759 RID: 1881 RVA: 0x0002C2A0 File Offset: 0x0002A4A0
	private void Initialize()
	{
		if (this._playerController != null)
		{
			return;
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._playerController = gameObject.GetComponentInChildren<PlayerController>();
		}
	}

	// Token: 0x04000744 RID: 1860
	[Trigger(EditorName = "In Green Zone")]
	public Trigger InGreenZone = new Trigger();

	// Token: 0x04000745 RID: 1861
	[Property]
	public float TimeToStayInGreenZone;

	// Token: 0x04000746 RID: 1862
	[Property]
	public bool onlyTriggerOnce;

	// Token: 0x04000747 RID: 1863
	private PlayerController _playerController;

	// Token: 0x04000748 RID: 1864
	private float _totalTimeInGreenZone;
}
