using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x020000AE RID: 174
[MenuItem(Path = "Actions/Change Name")]
public class SequenceAction_ChangeName : EB.Sequence.Runtime.Action
{
	// Token: 0x06000549 RID: 1353 RVA: 0x00021A24 File Offset: 0x0001FC24
	[Entry]
	public void Login()
	{
		if (Hub.Instance.LoginManager.LocalUser.HasName)
		{
			this.Out.Invoke();
		}
		else
		{
			if (Profile.Instance.NumOfLevelUpPopups == 0)
			{
				this._isReady = true;
			}
			this.Activate();
		}
	}

	// Token: 0x0600054A RID: 1354 RVA: 0x00021A78 File Offset: 0x0001FC78
	public override bool Update()
	{
		if (!this._isReady && Profile.Instance.NumOfLevelUpPopups == 0)
		{
			this._isReady = true;
		}
		if (this._isReady && !this._inProgress)
		{
			this._inProgress = true;
			Hub.Instance.LoginManager.ChangeName();
		}
		if (Hub.Instance.LoginManager.LocalUser.HasName)
		{
			this.Out.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x040004DD RID: 1245
	private bool _isReady;

	// Token: 0x040004DE RID: 1246
	private bool _inProgress;

	// Token: 0x040004DF RID: 1247
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
