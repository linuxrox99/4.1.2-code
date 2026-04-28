using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200011C RID: 284
[MenuItem(Path = "Actions/Toggle Tutorial Element")]
public class SequenceAction_ToggleTutorialElement : EB.Sequence.Runtime.Action
{
	// Token: 0x060006AD RID: 1709 RVA: 0x000289EC File Offset: 0x00026BEC
	[Entry]
	public void TurnOn()
	{
		this.Initialize();
		if (this._tutorialUI == null)
		{
			return;
		}
		this._tutorialUI.ToggleTutorialElement((TutorialManager.TUTORIAL_UI_ELEMENTS)this._tutorialUIElement, this._offset, this._parentName, true);
		this._tutorialUI.SetMessage(this._messageStringId);
		this.TurnedOn.Invoke();
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x00028A4C File Offset: 0x00026C4C
	[Entry]
	public void TurnOff()
	{
		this.Initialize();
		if (this._tutorialUI == null)
		{
			return;
		}
		this._tutorialUI.ToggleTutorialElement((TutorialManager.TUTORIAL_UI_ELEMENTS)this._tutorialUIElement, this._offset, this._parentName, false);
		this.TurnedOff.Invoke();
	}

	// Token: 0x060006AF RID: 1711 RVA: 0x00028A9C File Offset: 0x00026C9C
	private void Initialize()
	{
		GameObject popup = ScreenManager.Instance.GetPopup("TutorialUI");
		if (popup == null)
		{
			return;
		}
		this._tutorialUI = popup.GetComponent<TutorialUI>();
	}

	// Token: 0x04000639 RID: 1593
	private TutorialUI _tutorialUI;

	// Token: 0x0400063A RID: 1594
	[Property(MapTo = typeof(TutorialManager.TUTORIAL_UI_ELEMENTS))]
	public int _tutorialUIElement = 1;

	// Token: 0x0400063B RID: 1595
	[Property]
	public string _messageStringId = string.Empty;

	// Token: 0x0400063C RID: 1596
	[Property]
	public Vector3 _offset = Vector3.zero;

	// Token: 0x0400063D RID: 1597
	[Property]
	public string _parentName = string.Empty;

	// Token: 0x0400063E RID: 1598
	[Trigger(EditorName = "Turned On")]
	public Trigger TurnedOn = new Trigger();

	// Token: 0x0400063F RID: 1599
	[Trigger(EditorName = "Turned Off")]
	public Trigger TurnedOff = new Trigger();
}
