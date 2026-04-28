using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x02000173 RID: 371
[MenuItem(Path = "Variables/Boss PinkSlip Popup Message", VariableType = typeof(string))]
public class SequenceVariable_BossPinkSlipPopupMessage : Variable
{
	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x0600078A RID: 1930 RVA: 0x0002CC9C File Offset: 0x0002AE9C
	// (set) Token: 0x0600078B RID: 1931 RVA: 0x0002CCE8 File Offset: 0x0002AEE8
	public override object Value
	{
		get
		{
			return Localizer.Format("ID_UI_PINK_SLIP_CLASS_" + ((int)Profile.Instance.GetLastCompletedStoryClass()).ToString(), new object[] { Hub.Instance.LoginManager.LocalUser.Name });
		}
		set
		{
			throw new global::EB.Sequence.Runtime.Exception(this, "Invalid Operation");
		}
	}
}
