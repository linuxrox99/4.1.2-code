using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001ED RID: 493
public class PopupSequenceManager : MonoBehaviour
{
	// Token: 0x170001F3 RID: 499
	// (get) Token: 0x06000C14 RID: 3092 RVA: 0x0004861C File Offset: 0x0004681C
	// (set) Token: 0x06000C15 RID: 3093 RVA: 0x00048624 File Offset: 0x00046824
	public static PopupSequenceManager Instance { get; private set; }

	// Token: 0x170001F4 RID: 500
	// (get) Token: 0x06000C16 RID: 3094 RVA: 0x0004862C File Offset: 0x0004682C
	// (set) Token: 0x06000C17 RID: 3095 RVA: 0x00048634 File Offset: 0x00046834
	public static List<string> PopupsShown { get; private set; }

	// Token: 0x06000C18 RID: 3096 RVA: 0x0004863C File Offset: 0x0004683C
	private void Awake()
	{
		PopupSequenceManager.Instance = this;
		PopupSequenceManager.PopupsShown = new List<string>();
		this._popupSequence = Tuning.Instance.PopupSequenceData;
	}

	// Token: 0x06000C19 RID: 3097 RVA: 0x0004866C File Offset: 0x0004686C
	private void Update()
	{
		switch (this._state)
		{
		case PopupSequenceManager.PopupSequenceState.START:
			this._currentPopup = 0;
			this._state = PopupSequenceManager.PopupSequenceState.SHOW_CURRENT;
			break;
		case PopupSequenceManager.PopupSequenceState.SHOW_CURRENT:
			if (this._currentPopup >= this._popupSequence.Length)
			{
				this._state = PopupSequenceManager.PopupSequenceState.END;
			}
			else
			{
				Tuning.IntroPopupSequenceData introPopupSequenceData = this._popupSequence[this._currentPopup];
				if (this.ShouldShow(introPopupSequenceData))
				{
					ScreenManager.Instance.OpenPopup(this._currentPopupConditions.PopupName, true);
					PopupSequenceManager.PopupsShown.Add(this._currentPopupConditions.PopupName);
					this._state = PopupSequenceManager.PopupSequenceState.SHOWING;
				}
				else if (this._currentPopupConditions.SkipThisPopup)
				{
					PopupSequenceManager.PopupsShown.Add(this._currentPopupConditions.PopupName);
					this._state = PopupSequenceManager.PopupSequenceState.SHOW_NEXT;
				}
				else if (PopupSequenceManager.PopupsShown.Contains(introPopupSequenceData.PopupName))
				{
					this._state = PopupSequenceManager.PopupSequenceState.SHOW_NEXT;
				}
			}
			break;
		case PopupSequenceManager.PopupSequenceState.SHOW_NEXT:
			this._currentPopup++;
			if (this._currentPopup < this._popupSequence.Length)
			{
				this._state = PopupSequenceManager.PopupSequenceState.SHOW_CURRENT;
			}
			else
			{
				this._state = PopupSequenceManager.PopupSequenceState.END;
			}
			break;
		case PopupSequenceManager.PopupSequenceState.END:
			if (this.OnSequenceEnd != null)
			{
				this.OnSequenceEnd();
				this.OnSequenceEnd = null;
			}
			break;
		}
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x000487D8 File Offset: 0x000469D8
	private bool ShouldShow(Tuning.IntroPopupSequenceData popupData)
	{
		bool flag = false;
		if (this._currentPopupConditions == null || this._currentPopupConditions.PopupName != popupData.PopupName)
		{
			Type type = Type.GetType(popupData.ConditionClass.ToString());
			this._currentPopupConditions = (PopupShowConditions)Activator.CreateInstance(type);
		}
		if (this._currentPopupConditions != null)
		{
			this._currentPopupConditions.SetConditions(popupData.PopupName, popupData.BGScreenName, popupData.ShowOnce);
			flag = this._currentPopupConditions.CheckShowConditions();
		}
		return flag;
	}

	// Token: 0x06000C1B RID: 3099 RVA: 0x0004886C File Offset: 0x00046A6C
	public void StartSequence()
	{
		this._state = PopupSequenceManager.PopupSequenceState.START;
	}

	// Token: 0x06000C1C RID: 3100 RVA: 0x00048878 File Offset: 0x00046A78
	public void StopSequence()
	{
		this._state = PopupSequenceManager.PopupSequenceState.END;
	}

	// Token: 0x06000C1D RID: 3101 RVA: 0x00048884 File Offset: 0x00046A84
	public void OnPopupClosed(string popupName)
	{
		if (this._currentPopupConditions != null && this._currentPopupConditions.PopupName == popupName)
		{
			this._currentPopupConditions = null;
			this._state = PopupSequenceManager.PopupSequenceState.SHOW_NEXT;
		}
	}

	// Token: 0x04000B6C RID: 2924
	private Tuning.IntroPopupSequenceData[] _popupSequence;

	// Token: 0x04000B6D RID: 2925
	public global::EB.Action OnSequenceEnd;

	// Token: 0x04000B6E RID: 2926
	private string[] _currentPopupData;

	// Token: 0x04000B6F RID: 2927
	private int _currentPopup;

	// Token: 0x04000B70 RID: 2928
	private PopupShowConditions _currentPopupConditions;

	// Token: 0x04000B71 RID: 2929
	private PopupSequenceManager.PopupSequenceState _state;

	// Token: 0x020001EE RID: 494
	public enum ConditionClassName
	{
		// Token: 0x04000B75 RID: 2933
		ShowMOTD,
		// Token: 0x04000B76 RID: 2934
		ShowDailyReward,
		// Token: 0x04000B77 RID: 2935
		ShowFlashSale,
		// Token: 0x04000B78 RID: 2936
		ShowLevelUp,
		// Token: 0x04000B79 RID: 2937
		ShowTournament,
		// Token: 0x04000B7A RID: 2938
		ShowKeyboardControlUI,
		// Token: 0x04000B7B RID: 2939
		ShowControlUI
	}

	// Token: 0x020001EF RID: 495
	private enum PopupSequenceState
	{
		// Token: 0x04000B7D RID: 2941
		START,
		// Token: 0x04000B7E RID: 2942
		SHOW_CURRENT,
		// Token: 0x04000B7F RID: 2943
		SHOW_NEXT,
		// Token: 0x04000B80 RID: 2944
		SHOWING,
		// Token: 0x04000B81 RID: 2945
		END
	}
}
