using System;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x020000C0 RID: 192
[MenuItem(Path = "Actions/Get Gacha Token Count")]
public class SequenceAction_GetGachaTokenCount : EB.Sequence.Runtime.Action
{
	// Token: 0x0600057C RID: 1404 RVA: 0x00022788 File Offset: 0x00020988
	[Entry]
	public void Sync()
	{
		if (!string.IsNullOrEmpty(this.tokenName))
		{
			ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
			Hub.Instance.GachaManager.SyncTokens(delegate(Dictionary<string, int> tokens)
			{
				if (!this.Count.IsNull)
				{
					int num = 0;
					tokens.TryGetValue(this.tokenName, out num);
					this.Count.Value = (float)num;
				}
				ScreenManager.Instance.HideBlockingOperationUI();
				this.Out.Invoke();
			});
		}
		else
		{
			if (!this.Count.IsNull)
			{
				this.Count.Value = 0f;
			}
			this.Out.Invoke();
		}
	}

	// Token: 0x04000511 RID: 1297
	[Variable(ExpectedType = typeof(float))]
	public Variable Count = Variable.Null;

	// Token: 0x04000512 RID: 1298
	[Property]
	public string tokenName = string.Empty;

	// Token: 0x04000513 RID: 1299
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
