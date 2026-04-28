using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B7 RID: 183
[MenuItem(Path = "Actions/EnableTutorialHook")]
public class SequenceAction_EnableTutorialHook : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000562 RID: 1378 RVA: 0x00022270 File Offset: 0x00020470
	[Entry]
	public void Process()
	{
		TutorialHook.Parameters parameters = new TutorialHook.Parameters();
		parameters.tutorialId = this.TutorialId;
		parameters.alpha = this.alpha;
		parameters.toggleCollidersRecursively = this.toggleCollidersRecursively;
		GameObject @object = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
		if (this.Enable)
		{
			@object.BroadcastMessage("EnableButton", parameters, SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			@object.BroadcastMessage("DisableButton", parameters, SendMessageOptions.DontRequireReceiver);
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x000222F4 File Offset: 0x000204F4
	[Entry]
	public void Glow()
	{
		TutorialHook.Parameters parameters = new TutorialHook.Parameters();
		parameters.tutorialId = this.TutorialId;
		GameObject @object = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
		if (this.Enable)
		{
			@object.BroadcastMessage("TutorialHookEnableGlow", parameters, SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			@object.BroadcastMessage("TutorialHookDisableGlow", parameters, SendMessageOptions.DontRequireReceiver);
		}
		this.Finished.Invoke();
	}

	// Token: 0x040004F8 RID: 1272
	[Property]
	public bool Enable;

	// Token: 0x040004F9 RID: 1273
	[Property]
	public string TutorialId;

	// Token: 0x040004FA RID: 1274
	[Property]
	public float alpha;

	// Token: 0x040004FB RID: 1275
	[Property]
	public bool toggleCollidersRecursively;

	// Token: 0x040004FC RID: 1276
	[Trigger]
	public Trigger Finished = new Trigger();
}
