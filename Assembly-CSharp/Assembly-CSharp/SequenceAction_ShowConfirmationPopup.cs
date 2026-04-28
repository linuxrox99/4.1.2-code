using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000163 RID: 355
[MenuItem(Path = "Actions/Show Confirmation Popup")]
public class SequenceAction_ShowConfirmationPopup : EB.Sequence.Runtime.Action
{
	// Token: 0x06000765 RID: 1893 RVA: 0x0002C640 File Offset: 0x0002A840
	[Entry]
	public void Open()
	{
		if (string.IsNullOrEmpty(this.TextureName))
		{
			this._useTexture = false;
		}
		this._opened = false;
		if (this._useTexture)
		{
			this._screenInfo = ScreenManager.Instance.QueuePopup("ConfirmationWithTexutreUI", true, null);
		}
		else
		{
			this._screenInfo = ScreenManager.Instance.QueuePopup("ConfirmationUI", true, null);
		}
		this.SetupScreen();
		this.Activate();
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x0002C6B8 File Offset: 0x0002A8B8
	public override bool Update()
	{
		if (this._opened)
		{
			return false;
		}
		if (this._screenInfo.screenObj == null)
		{
			return true;
		}
		this.SetupScreen();
		return false;
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x0002C6F4 File Offset: 0x0002A8F4
	private void SetupScreen()
	{
		if (this._screenInfo.screenObj == null)
		{
			return;
		}
		string text = this.Description;
		if (this._description.Value != null && !string.IsNullOrEmpty(this._description.Value.ToString()))
		{
			text = this._description.Value.ToString();
		}
		if (this._useTexture)
		{
			ConfirmationWithTexutreUI component = this._screenInfo.screenObj.GetComponent<ConfirmationWithTexutreUI>();
			if (component != null)
			{
				component.SetParameters(this.Title, this.SubTitle, text, this.TextureName, 0, this.DisableBackButton, (PopupScript.POPUP_TYPE)this.PopupType, this.OkLabel, this.CancelLabel, delegate(PopupScript.CALLBACK_BUTTON pressedButton)
				{
					if (pressedButton == PopupScript.CALLBACK_BUTTON.OK)
					{
						this.Ok.Invoke();
					}
					else if (pressedButton == PopupScript.CALLBACK_BUTTON.CANCEL)
					{
						this.Cancel.Invoke();
					}
				});
			}
		}
		else
		{
			ConfirmationUI component2 = this._screenInfo.screenObj.GetComponent<ConfirmationUI>();
			if (component2 != null)
			{
				component2.SetParameters(this.Title, text, (PopupScript.POPUP_TYPE)this.PopupType, this.OkLabel, this.CancelLabel, delegate(PopupScript.CALLBACK_BUTTON pressedButton)
				{
					if (pressedButton == PopupScript.CALLBACK_BUTTON.OK)
					{
						this.Ok.Invoke();
					}
					else if (pressedButton == PopupScript.CALLBACK_BUTTON.CANCEL)
					{
						this.Cancel.Invoke();
					}
				});
			}
		}
		this._opened = true;
		this.Opened.Invoke();
	}

	// Token: 0x06000768 RID: 1896 RVA: 0x0002C820 File Offset: 0x0002AA20
	[Entry]
	public void Close()
	{
		if (this._useTexture)
		{
			ScreenManager.Instance.ClosePopup("ConfirmationWithTexutreUI");
		}
		else
		{
			ScreenManager.Instance.ClosePopup("ConfirmationUI");
		}
		this.Cancel.Invoke();
	}

	// Token: 0x04000754 RID: 1876
	[Property(MapTo = typeof(PopupScript.POPUP_TYPE))]
	public int PopupType;

	// Token: 0x04000755 RID: 1877
	[Property]
	public string Title = string.Empty;

	// Token: 0x04000756 RID: 1878
	[Property]
	public string SubTitle = string.Empty;

	// Token: 0x04000757 RID: 1879
	[Property]
	public string Description = string.Empty;

	// Token: 0x04000758 RID: 1880
	[Property]
	public string TextureName = string.Empty;

	// Token: 0x04000759 RID: 1881
	[Property]
	public string OkLabel = string.Empty;

	// Token: 0x0400075A RID: 1882
	[Property]
	public string CancelLabel = string.Empty;

	// Token: 0x0400075B RID: 1883
	[Property]
	public bool DisableBackButton;

	// Token: 0x0400075C RID: 1884
	[Trigger]
	public Trigger Opened = new Trigger();

	// Token: 0x0400075D RID: 1885
	[Trigger]
	public Trigger Ok = new Trigger();

	// Token: 0x0400075E RID: 1886
	[Trigger]
	public Trigger Cancel = new Trigger();

	// Token: 0x0400075F RID: 1887
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable _description = Variable.Null;

	// Token: 0x04000760 RID: 1888
	private ScreenManager.ScreenInfo _screenInfo;

	// Token: 0x04000761 RID: 1889
	private bool _opened;

	// Token: 0x04000762 RID: 1890
	private bool _useTexture = true;
}
