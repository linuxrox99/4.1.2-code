using System;
using System.Collections;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000131 RID: 305
[MenuItem(Path = "Actions/Visual Scroll to Rims")]
public class SequenceAction_VisualUpgradeScrollToRims : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060006ED RID: 1773 RVA: 0x0002A06C File Offset: 0x0002826C
	[Entry]
	public void Start()
	{
		GameObject screen = ScreenManager.Instance.GetScreen("VisualUpgradeUI");
		if (screen != null)
		{
			this._dragPanel = screen.GetComponentInChildren<UIDraggablePanel>();
			if (this._dragPanel != null)
			{
				Coroutines.Run(this.ScrollToRims());
			}
			else
			{
				this.FailedToStart.Invoke();
			}
		}
		else
		{
			this.FailedToStart.Invoke();
		}
	}

	// Token: 0x060006EE RID: 1774 RVA: 0x0002A0E0 File Offset: 0x000282E0
	private IEnumerator ScrollToRims()
	{
		this.Started.Invoke();
		while (this._displacement > 0f)
		{
			float delta = global::UnityEngine.Time.deltaTime * this._speed;
			this._displacement -= delta;
			this._dragPanel.MoveRelative(Vector3.left * delta);
			yield return null;
		}
		this.Completed.Invoke();
		yield break;
	}

	// Token: 0x04000690 RID: 1680
	[Trigger]
	public Trigger Completed = new Trigger();

	// Token: 0x04000691 RID: 1681
	[Trigger]
	public Trigger Started = new Trigger();

	// Token: 0x04000692 RID: 1682
	[Trigger]
	public Trigger FailedToStart = new Trigger();

	// Token: 0x04000693 RID: 1683
	[Property]
	public float _speed = 1f;

	// Token: 0x04000694 RID: 1684
	private float _displacement = 500f;

	// Token: 0x04000695 RID: 1685
	private UIDraggablePanel _dragPanel;
}
