using System;

// Token: 0x020001EC RID: 492
public class ShowKeyboardControlUI : ShowControlUI
{
	// Token: 0x170001F2 RID: 498
	// (get) Token: 0x06000C11 RID: 3089 RVA: 0x00048608 File Offset: 0x00046808
	public override EBGamepad.GAMEPAD_TYPE controlType
	{
		get
		{
			return EBGamepad.GAMEPAD_TYPE.KEYBOARD;
		}
	}

	// Token: 0x06000C12 RID: 3090 RVA: 0x0004860C File Offset: 0x0004680C
	public override bool CheckShowConditions()
	{
		return base.CheckShowConditions();
	}
}
