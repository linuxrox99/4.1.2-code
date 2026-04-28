using System;

// Token: 0x020001F0 RID: 496
public abstract class PopupShowConditions
{
	// Token: 0x170001F5 RID: 501
	// (get) Token: 0x06000C1F RID: 3103 RVA: 0x000488C0 File Offset: 0x00046AC0
	// (set) Token: 0x06000C20 RID: 3104 RVA: 0x000488C8 File Offset: 0x00046AC8
	public string PopupName { get; protected set; }

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x06000C21 RID: 3105 RVA: 0x000488D4 File Offset: 0x00046AD4
	// (set) Token: 0x06000C22 RID: 3106 RVA: 0x000488DC File Offset: 0x00046ADC
	public string ShowDurringScreen { get; protected set; }

	// Token: 0x170001F7 RID: 503
	// (get) Token: 0x06000C23 RID: 3107 RVA: 0x000488E8 File Offset: 0x00046AE8
	// (set) Token: 0x06000C24 RID: 3108 RVA: 0x000488F0 File Offset: 0x00046AF0
	public bool ShowOnce { get; protected set; }

	// Token: 0x170001F8 RID: 504
	// (get) Token: 0x06000C25 RID: 3109 RVA: 0x000488FC File Offset: 0x00046AFC
	// (set) Token: 0x06000C26 RID: 3110 RVA: 0x00048904 File Offset: 0x00046B04
	public bool SkipThisPopup { get; protected set; }

	// Token: 0x06000C27 RID: 3111 RVA: 0x00048910 File Offset: 0x00046B10
	public void SetConditions(string name, string showDurring, bool showOnce)
	{
		this.PopupName = name;
		this.ShowDurringScreen = showDurring;
		this.ShowOnce = showOnce;
	}

	// Token: 0x06000C28 RID: 3112 RVA: 0x00048928 File Offset: 0x00046B28
	public virtual bool CheckShowConditions()
	{
		bool flag = false;
		if (!TutorialManager.Instance.IsTutorialCompleted())
		{
			return false;
		}
		if (!string.IsNullOrEmpty(this.ShowDurringScreen) && ScreenManager.Instance.GetActiveScreen() != null && ScreenManager.Instance.GetActiveScreen().name == this.ShowDurringScreen)
		{
			flag = true;
		}
		if (PopupSequenceManager.PopupsShown.Contains(this.PopupName) && this.ShowOnce)
		{
			flag = false;
		}
		return flag;
	}
}
