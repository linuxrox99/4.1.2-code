using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001B1 RID: 433
public class TutorialManager : MonoBehaviour
{
	// Token: 0x170001A1 RID: 417
	// (get) Token: 0x060009E6 RID: 2534 RVA: 0x0003A0B0 File Offset: 0x000382B0
	// (set) Token: 0x060009E7 RID: 2535 RVA: 0x0003A0B8 File Offset: 0x000382B8
	public static TutorialManager Instance { get; set; }

	// Token: 0x170001A2 RID: 418
	// (get) Token: 0x060009E8 RID: 2536 RVA: 0x0003A0C0 File Offset: 0x000382C0
	// (set) Token: 0x060009E9 RID: 2537 RVA: 0x0003A0C8 File Offset: 0x000382C8
	public bool GamePadSkippingAllowed
	{
		get
		{
			return this._gamepadSkippingAllowed;
		}
		set
		{
			this._gamepadSkippingAllowed = value;
		}
	}

	// Token: 0x170001A3 RID: 419
	// (get) Token: 0x060009EA RID: 2538 RVA: 0x0003A0D4 File Offset: 0x000382D4
	public int CurrentTutorialId
	{
		get
		{
			return this._currentActiveTutorial;
		}
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x0003A0DC File Offset: 0x000382DC
	private void Awake()
	{
		TutorialManager.Instance = this;
		base.useGUILayout = false;
		global::UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x0003A0F4 File Offset: 0x000382F4
	public void ActivateNextAvailableTutorial(int tutorialID)
	{
		if (tutorialID > 17)
		{
			this._currentActiveTutorial = 0;
			return;
		}
		this._currentActiveTutorial = tutorialID;
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x0003A110 File Offset: 0x00038310
	public bool IsTutorialCompleted()
	{
		return Profile.Instance.LastCompletedTutorialId >= 17;
	}

	// Token: 0x060009EE RID: 2542 RVA: 0x0003A124 File Offset: 0x00038324
	public bool IsTutorialInGarage()
	{
		switch (Profile.Instance.LastCompletedTutorialId)
		{
		case 7:
		case 8:
		case 9:
		case 14:
		case 15:
		case 16:
			return true;
		}
		return false;
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x0003A174 File Offset: 0x00038374
	private void Update()
	{
	}

	// Token: 0x060009F0 RID: 2544 RVA: 0x0003A178 File Offset: 0x00038378
	public static string GetTutorialRaceId(int tutorialID)
	{
		switch (tutorialID)
		{
		case 1:
		case 2:
		case 3:
			return "tutorial_01";
		case 4:
		case 5:
			return "tutorial_02";
		case 10:
			return "e_drift_ladder_01";
		}
		return string.Empty;
	}

	// Token: 0x060009F1 RID: 2545 RVA: 0x0003A1D4 File Offset: 0x000383D4
	public static int GetCorrectedLastCompletedTutorialID(int tutorialID)
	{
		switch (tutorialID)
		{
		case 1:
		case 2:
			return 0;
		case 4:
		case 5:
			return 3;
		case 9:
			return 8;
		case 10:
			return 9;
		case 12:
			return 11;
		}
		return tutorialID;
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x0003A230 File Offset: 0x00038430
	public bool IsArrowEnabled(string id)
	{
		return this.arrowsRequested.Contains(id);
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x0003A240 File Offset: 0x00038440
	public void EnableArrow(string id, bool bState)
	{
		if (bState)
		{
			if (!this.arrowsRequested.Contains(id))
			{
				this.arrowsRequested.Add(id);
			}
		}
		else
		{
			this.arrowsRequested.Remove(id);
		}
		this.ProcessArrow(id);
	}

	// Token: 0x060009F4 RID: 2548 RVA: 0x0003A28C File Offset: 0x0003848C
	private List<UITutorialArrow> GetList(string id)
	{
		List<UITutorialArrow> list = null;
		if (!this.activeIds.TryGetValue(id, out list))
		{
			list = new List<UITutorialArrow>();
			this.activeIds[id] = list;
		}
		return list;
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x0003A2C4 File Offset: 0x000384C4
	public void RegisterArrow(string id, UITutorialArrow arrow)
	{
		if (string.IsNullOrEmpty(id))
		{
			return;
		}
		List<UITutorialArrow> list = this.GetList(id);
		if (!list.Contains(arrow))
		{
			list.Add(arrow);
		}
		this.ProcessArrow(id);
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x0003A300 File Offset: 0x00038500
	public void UnRegisterArrow(string id, UITutorialArrow arrow)
	{
		List<UITutorialArrow> list = this.GetList(id);
		list.Remove(arrow);
		if (list.Count == 0)
		{
			this.activeIds.Remove(id);
		}
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x0003A338 File Offset: 0x00038538
	public void ProcessArrow(string id)
	{
		List<UITutorialArrow> list = this.GetList(id);
		bool flag = this.arrowsRequested.Contains(id);
		foreach (UITutorialArrow uitutorialArrow in list)
		{
			if (uitutorialArrow != null)
			{
				if (flag)
				{
					uitutorialArrow.ShowArrow();
				}
				else
				{
					uitutorialArrow.HideArrow();
				}
			}
		}
	}

	// Token: 0x0400094A RID: 2378
	public const int TOTAL_TUTORIALS = 17;

	// Token: 0x0400094B RID: 2379
	public static int[] TutorialIdsToSkip = new int[] { 12, 13 };

	// Token: 0x0400094C RID: 2380
	private int _currentActiveTutorial;

	// Token: 0x0400094D RID: 2381
	private Dictionary<string, List<UITutorialArrow>> activeIds = new Dictionary<string, List<UITutorialArrow>>();

	// Token: 0x0400094E RID: 2382
	private List<string> arrowsRequested = new List<string>();

	// Token: 0x0400094F RID: 2383
	private bool _gamepadSkippingAllowed = true;

	// Token: 0x020001B2 RID: 434
	public enum TUTORIAL_UI_ELEMENTS
	{
		// Token: 0x04000952 RID: 2386
		None,
		// Token: 0x04000953 RID: 2387
		BG,
		// Token: 0x04000954 RID: 2388
		PERFECT_RPM_ARROW,
		// Token: 0x04000955 RID: 2389
		PERFECT_SHIFT_RPM_ARROW,
		// Token: 0x04000956 RID: 2390
		MESSAGE,
		// Token: 0x04000957 RID: 2391
		GEAR_ARROW,
		// Token: 0x04000958 RID: 2392
		NOS_ARROW,
		// Token: 0x04000959 RID: 2393
		PROMPT,
		// Token: 0x0400095A RID: 2394
		WELCOME,
		// Token: 0x0400095B RID: 2395
		INSTRUCTION,
		// Token: 0x0400095C RID: 2396
		BLOCKER_BG
	}
}
