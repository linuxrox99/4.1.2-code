using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200011E RID: 286
[MenuItem(Path = "Actions/Toggle Tutorial Screen")]
public class SequenceAction_ToggleTutorialScreen : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060006B4 RID: 1716 RVA: 0x00028B70 File Offset: 0x00026D70
	[Entry]
	public void Open()
	{
		this._isReady = false;
		this._inProgress = false;
		if (Profile.Instance.NumOfLevelUpPopups == 0)
		{
			this._isReady = true;
		}
		this.Activate();
		AudioControl.Pause(true);
	}

	// Token: 0x060006B5 RID: 1717 RVA: 0x00028BA4 File Offset: 0x00026DA4
	private void DoOpen()
	{
		if (!ScreenManager.Instance.IsPopupOpen("TutorialUI"))
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("TutorialUI", false);
			this._tutorialUI = gameObject.GetComponent<TutorialUI>();
			this._tutorialUI._enableInputOnDestroy = this._enableInputOnClose;
		}
		else
		{
			this._tutorialUI = ScreenManager.Instance.GetPopup("TutorialUI").GetComponent<TutorialUI>();
		}
		this._tutorialUI.ToggleTutorialElement((TutorialManager.TUTORIAL_UI_ELEMENTS)this._tutorialUIElement, this._offset, this._parentName, true);
		this._tutorialUI.SetMessage(this._messageStringId);
		this.Opened.Invoke();
	}

	// Token: 0x060006B6 RID: 1718 RVA: 0x00028C4C File Offset: 0x00026E4C
	public override bool Update()
	{
		if (!this._isReady && Profile.Instance.NumOfLevelUpPopups == 0)
		{
			this._isReady = true;
		}
		if (this._isReady && !this._inProgress)
		{
			this._inProgress = true;
			this.DoOpen();
			return false;
		}
		return true;
	}

	// Token: 0x060006B7 RID: 1719 RVA: 0x00028CA0 File Offset: 0x00026EA0
	[Entry]
	public void Close()
	{
		string text = "TutorialUI";
		if (ScreenManager.Instance.IsPopupOpen(text))
		{
			global::EB.Debug.Log("Closing: TutorialUI, in : " + this.ToString() + " in sequence: " + base.Parent.name, new object[0]);
			ScreenManager.Instance.ClosePopup("TutorialUI");
		}
		else
		{
			global::EB.Debug.LogWarning("Screen " + text + " is already closed! Trying to close again in sequence: " + base.Parent.name, new object[0]);
		}
		AudioControl.Pause(false);
		this.Closed.Invoke();
	}

	// Token: 0x04000641 RID: 1601
	private bool _isReady;

	// Token: 0x04000642 RID: 1602
	private bool _inProgress;

	// Token: 0x04000643 RID: 1603
	[Property(MapTo = typeof(TutorialManager.TUTORIAL_UI_ELEMENTS))]
	public int _tutorialUIElement = 1;

	// Token: 0x04000644 RID: 1604
	[Property]
	public string _messageStringId = string.Empty;

	// Token: 0x04000645 RID: 1605
	[Property]
	public bool _enableInputOnClose = true;

	// Token: 0x04000646 RID: 1606
	[Property]
	public Vector3 _offset = Vector3.zero;

	// Token: 0x04000647 RID: 1607
	[Property]
	public string _parentName = string.Empty;

	// Token: 0x04000648 RID: 1608
	private TutorialUI _tutorialUI;

	// Token: 0x04000649 RID: 1609
	[Trigger(EditorName = "Opened")]
	public Trigger Opened = new Trigger();

	// Token: 0x0400064A RID: 1610
	[Trigger(EditorName = "Closed")]
	public Trigger Closed = new Trigger();
}
