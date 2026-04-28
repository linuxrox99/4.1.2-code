using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000B2 RID: 178
[MenuItem(Path = "Actions/Debug Log")]
public class SequenceAction_DebugLog : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000553 RID: 1363 RVA: 0x00021EB8 File Offset: 0x000200B8
	[Entry]
	public void Log()
	{
		Debug.Log(this._debugMessage, new object[0]);
		this.Out.Invoke();
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x00021ED8 File Offset: 0x000200D8
	[Entry]
	public void LogWarning()
	{
		Debug.LogWarning(this._debugMessage, new object[0]);
		this.Out.Invoke();
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x00021EF8 File Offset: 0x000200F8
	[Entry]
	public void LogError()
	{
		Debug.LogError(this._debugMessage, new object[0]);
		this.Out.Invoke();
	}

	// Token: 0x040004EC RID: 1260
	[Property]
	public string _debugMessage = string.Empty;

	// Token: 0x040004ED RID: 1261
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
