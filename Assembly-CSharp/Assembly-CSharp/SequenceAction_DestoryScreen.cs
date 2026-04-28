using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000B3 RID: 179
[MenuItem(Path = "Actions/Destroy Screen")]
public class SequenceAction_DestoryScreen : EB.Sequence.Runtime.Action
{
	// Token: 0x06000557 RID: 1367 RVA: 0x00021F2C File Offset: 0x0002012C
	[Entry]
	public void DestoryAll()
	{
		ScreenManager.Instance.CloseAllScreens();
		ScreenManager.Instance.CloseAllPopups();
		ScreenManager.Instance.ClearPersistentScreens();
		this.Out.Invoke();
	}

	// Token: 0x06000558 RID: 1368 RVA: 0x00021F64 File Offset: 0x00020164
	[Entry]
	public void Destroy()
	{
		switch (this._screenType)
		{
		case 0:
			ScreenManager.Instance.CloseScreen(this.UIScreenName);
			break;
		case 1:
			ScreenManager.Instance.RmvPersistentScreen(this.UIScreenName);
			break;
		case 2:
			ScreenManager.Instance.ClosePopup(this.UIScreenName);
			break;
		case 3:
			ScreenManager.Instance.CloseSocial();
			break;
		}
		this.Out.Invoke();
	}

	// Token: 0x040004EE RID: 1262
	[Property]
	public string UIScreenName;

	// Token: 0x040004EF RID: 1263
	[Property(MapTo = typeof(ScreenManager.SCREEN_TYPE))]
	public int _screenType;

	// Token: 0x040004F0 RID: 1264
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
