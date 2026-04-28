using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200012C RID: 300
[MenuItem(Path = "Actions/Tutorial Toggle Top Bar Back Btn")]
public class SequenceAction_TutorialToggleTopBarBackBtn : EB.Sequence.Runtime.Action
{
	// Token: 0x060006E3 RID: 1763 RVA: 0x00029E74 File Offset: 0x00028074
	[Entry]
	public void EnableBackButton()
	{
		this.Initialize();
		if (this._topBarUI == null)
		{
			return;
		}
		this._topBarUI.ToggleEnableBackButton(true);
		this.Enabled.Invoke();
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x00029EA8 File Offset: 0x000280A8
	[Entry]
	public void DisableBackButton()
	{
		this.Initialize();
		if (this._topBarUI == null)
		{
			return;
		}
		this._topBarUI.ToggleEnableBackButton(false);
		this.Disabled.Invoke();
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x00029EDC File Offset: 0x000280DC
	private void Initialize()
	{
		if (this._topBarUI != null)
		{
			return;
		}
		this._topBarUI = ScreenManager.Instance.gameObject.GetComponentInChildren<TopBarUI>();
	}

	// Token: 0x04000683 RID: 1667
	[Trigger(EditorName = "Enabled")]
	public Trigger Enabled = new Trigger();

	// Token: 0x04000684 RID: 1668
	[Trigger(EditorName = "Disabled")]
	public Trigger Disabled = new Trigger();

	// Token: 0x04000685 RID: 1669
	private TopBarUI _topBarUI;
}
