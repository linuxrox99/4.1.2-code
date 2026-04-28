using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x020000D7 RID: 215
[MenuItem(Path = "Actions/Login")]
public class SequenceAction_Login : EB.Sequence.Runtime.Action
{
	// Token: 0x060005EE RID: 1518 RVA: 0x00024BD4 File Offset: 0x00022DD4
	[Entry]
	public void Login()
	{
		this.Activate();
		if (Hub.Instance.State == HubState.Idle)
		{
			Setup.Instance.Login(false);
		}
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x00024C04 File Offset: 0x00022E04
	public override bool Update()
	{
		if (Hub.Instance.State == HubState.Connected)
		{
			this.Out.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x04000569 RID: 1385
	[Property]
	public bool Silent = true;

	// Token: 0x0400056A RID: 1386
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
