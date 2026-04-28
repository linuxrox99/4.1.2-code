using System;
using EB;
using UnityEngine;

// Token: 0x020002A9 RID: 681
public class KeyboardControlsUI : PopupScript
{
	// Token: 0x06001325 RID: 4901 RVA: 0x00074FEC File Offset: 0x000731EC
	private void Awake()
	{
		base.OnAwake();
		this._fullscreenLbl = Util.GetObjectExactMatch(base.gameObject, "FullScreen").GetComponentInChildren<UILabel>();
		if (this._fullscreenLbl != null)
		{
			RuntimePlatform platform = Application.platform;
			if (platform == RuntimePlatform.OSXWebPlayer || platform == RuntimePlatform.OSXEditor || platform == RuntimePlatform.OSXPlayer || platform == RuntimePlatform.OSXDashboardPlayer)
			{
				this._fullscreenLbl.text = "F8";
			}
			else
			{
				this._fullscreenLbl.text = "F11";
			}
		}
	}

	// Token: 0x04001313 RID: 4883
	private UILabel _fullscreenLbl;
}
