using System;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000152 RID: 338
[MenuItem(Path = "Conditions/Load Main Scene In Tutorial")]
public class SequenceCondition_LoadMainSceneInTutorial : Condition
{
	// Token: 0x0600073B RID: 1851 RVA: 0x0002B79C File Offset: 0x0002999C
	public override bool Update()
	{
		if (this._tutorialList.Count == 0)
		{
			string[] array = this.TutorialsToLoadMainScene.Split(new char[] { ',' });
			foreach (string text in array)
			{
				this._tutorialList.Add(Convert.ToInt32(text));
			}
		}
		if (this._tutorialList.Contains(TutorialManager.Instance.CurrentTutorialId))
		{
			this.LoadMainScene.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.DonotLoadMainScene.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000707 RID: 1799
	[Trigger(EditorName = "Load Main Scene")]
	public Trigger LoadMainScene = new Trigger();

	// Token: 0x04000708 RID: 1800
	[Trigger(EditorName = "Do Not Load Main Scene")]
	public Trigger DonotLoadMainScene = new Trigger();

	// Token: 0x04000709 RID: 1801
	[Property]
	public string TutorialsToLoadMainScene = string.Empty;

	// Token: 0x0400070A RID: 1802
	[Property]
	public bool onlyTriggerOnce;

	// Token: 0x0400070B RID: 1803
	private List<int> _tutorialList = new List<int>();
}
