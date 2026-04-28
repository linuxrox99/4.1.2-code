using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000111 RID: 273
[MenuItem(Path = "Actions/Toggle Game To FE Screen")]
public class SequenceAction_ToggleGameToFEScreen : EB.Sequence.Runtime.Action
{
	// Token: 0x0600068D RID: 1677 RVA: 0x0002825C File Offset: 0x0002645C
	[Entry]
	public void Open()
	{
		if (Profile.Instance.LastCompletedTutorialId >= 17)
		{
			if (UserGuideManager.Instance.MustLoadPerformanceUpgrade())
			{
				ScreenManager.Instance.OpenScreen("GarageUI", this.ShowPreviousScreen);
				ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", this.ShowPreviousScreen);
				UICameraController.Instance.SelectionMade("PERFORMANCE");
				this.screenLoaded = true;
			}
		}
		if (!this.screenLoaded)
		{
			ScreenManager.Instance.OpenScreen("GarageUI", this.ShowPreviousScreen);
		}
		this.Out.Invoke();
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x000282FC File Offset: 0x000264FC
	public override bool Update()
	{
		if (this.waitingForInfo)
		{
			if (ScreenManager.Instance.GetScreen("LoadingTokenInfo") == null)
			{
				ScreenManager.Instance.DisplayLoadingScreen(true, "LoadingTokenInfo");
			}
			if (CarTokenManager.Instance.GotTokenInfo)
			{
				ScreenManager.Instance.DisplayLoadingScreen(false, "LoadingTokenInfo");
				ScreenManager.Instance.OpenScreen("MyCarsUI", this.ShowPreviousScreen);
				this.waitingForInfo = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400061E RID: 1566
	[Property]
	public bool ShowPreviousScreen;

	// Token: 0x0400061F RID: 1567
	private bool screenLoaded;

	// Token: 0x04000620 RID: 1568
	private bool waitingForInfo;

	// Token: 0x04000621 RID: 1569
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
