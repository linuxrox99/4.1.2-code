using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200022E RID: 558
public class ScreenManager : MonoBehaviour, ApplicationPauseListener
{
	// Token: 0x1700025E RID: 606
	// (get) Token: 0x06000E5B RID: 3675 RVA: 0x00055230 File Offset: 0x00053430
	public static ScreenManager Instance
	{
		get
		{
			return ScreenManager._this;
		}
	}

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x06000E5C RID: 3676 RVA: 0x00055238 File Offset: 0x00053438
	// (set) Token: 0x06000E5D RID: 3677 RVA: 0x00055240 File Offset: 0x00053440
	public bool BlockingOperationUIIsOpen { get; private set; }

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x06000E5E RID: 3678 RVA: 0x0005524C File Offset: 0x0005344C
	// (set) Token: 0x06000E5F RID: 3679 RVA: 0x00055254 File Offset: 0x00053454
	public bool DisplayLoadingScreenCallers { get; set; }

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x06000E60 RID: 3680 RVA: 0x00055260 File Offset: 0x00053460
	// (set) Token: 0x06000E61 RID: 3681 RVA: 0x00055268 File Offset: 0x00053468
	public bool IsApplicationFocused { get; private set; }

	// Token: 0x06000E62 RID: 3682 RVA: 0x00055274 File Offset: 0x00053474
	private void Awake()
	{
		ScreenManager._this = this;
		base.useGUILayout = false;
		this._persistent = new Dictionary<string, GameObject>();
		this.uiPanel = Util.GetObject(base.gameObject, "Panel");
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		this.IsApplicationFocused = true;
		this.EnableQueue = true;
	}

	// Token: 0x06000E63 RID: 3683 RVA: 0x000552C8 File Offset: 0x000534C8
	private IEnumerator Start()
	{
		base.transform.position = new Vector3(1000f, 1000f, 1000f);
		this.blockingUI = this.FindScreen("BlockingUI", true);
		this.blockingUI.transform.localScale = new Vector3(2000f, 2000f, 1f);
		NGUITools.SetActive(this.blockingUI, false);
		GameObject loadingScreen = this.FindScreen("LoadingUI", true);
		loadingScreen.transform.localPosition = Vector3.forward * -300f;
		this._loadingUI = loadingScreen.GetComponent<LoadingUI>();
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		yield break;
	}

	// Token: 0x06000E64 RID: 3684 RVA: 0x000552E4 File Offset: 0x000534E4
	public GameObject AddPersistentScreen(string name, float screenZDepth = 0f)
	{
		GameObject gameObject = this.FindScreen(name, true);
		this._persistent[name] = gameObject;
		if (gameObject != null)
		{
			float num = ((screenZDepth != 0f) ? screenZDepth : (-200f - (float)this._persistent.Count * 10f));
			gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, num);
			gameObject.BroadcastMessage("OnOpenScreen", SendMessageOptions.DontRequireReceiver);
		}
		return gameObject;
	}

	// Token: 0x06000E65 RID: 3685 RVA: 0x00055384 File Offset: 0x00053584
	public void RmvPersistentScreen(string name)
	{
		foreach (GameObject gameObject in this._persistent.Values)
		{
			if (gameObject.name == name)
			{
				gameObject.transform.parent = null;
				global::UnityEngine.Object.Destroy(gameObject);
				this._persistent.Remove(name);
				break;
			}
		}
	}

	// Token: 0x06000E66 RID: 3686 RVA: 0x00055420 File Offset: 0x00053620
	public void ClearPersistentScreens()
	{
		foreach (GameObject gameObject in this._persistent.Values)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this._persistent.Clear();
		this.BlockingOperationUIIsOpen = false;
	}

	// Token: 0x06000E67 RID: 3687 RVA: 0x0005549C File Offset: 0x0005369C
	private GameObject AddScreen(GameObject prefab)
	{
		if (prefab == null)
		{
			return null;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate(prefab) as GameObject;
		gameObject.transform.parent = this.uiPanel.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.name = prefab.name;
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		return gameObject;
	}

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x06000E68 RID: 3688 RVA: 0x0005550C File Offset: 0x0005370C
	// (set) Token: 0x06000E69 RID: 3689 RVA: 0x00055514 File Offset: 0x00053714
	public bool EnableQueue { get; set; }

	// Token: 0x06000E6A RID: 3690 RVA: 0x00055520 File Offset: 0x00053720
	public bool CanOpenQueuePopup()
	{
		return this._popups.Count <= 0 && this.EnableQueue && (this._queuedPopups[0].openOnScreen == null || this._queuedPopups[0].openOnScreen.Count <= 0);
	}

	// Token: 0x06000E6B RID: 3691 RVA: 0x00055580 File Offset: 0x00053780
	public ScreenManager.ScreenInfo QueuePopup(string name, bool enableBlocker, List<string> openOnScreens)
	{
		ScreenManager.ScreenInfo screenInfo = new ScreenManager.ScreenInfo();
		screenInfo.name = name;
		screenInfo.enableBlocker = enableBlocker;
		screenInfo.openOnScreen = openOnScreens;
		screenInfo.showPrevious = false;
		this._queuedPopups.Enqueue(screenInfo);
		return screenInfo;
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x000555BC File Offset: 0x000537BC
	public GameObject FindScreen(string name, bool addIfNull = true)
	{
		if (this.uiPanel != null)
		{
			GameObject gameObject = Util.GetObjectExactMatch(this.uiPanel, name);
			if (gameObject == null && addIfNull)
			{
				GameObject gameObject2 = Resources.Load("UI/" + name) as GameObject;
				gameObject = this.AddScreen(gameObject2);
			}
			return gameObject;
		}
		return null;
	}

	// Token: 0x06000E6D RID: 3693 RVA: 0x0005561C File Offset: 0x0005381C
	public bool RemoveScreen(string name)
	{
		global::EB.Debug.Log("REMOVING " + name, new object[0]);
		for (int i = 0; i < this._screens.Count; i++)
		{
			if (name == this._screens[i].name)
			{
				global::EB.Debug.Log("REMOVED!", new object[0]);
				this._screens.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000E6E RID: 3694 RVA: 0x00055698 File Offset: 0x00053898
	private GameObject OpenInternal(string name, global::EB.Collections.Stack<ScreenManager.ScreenInfo> stack, float zDepth, bool enableBlocker)
	{
		GameObject gameObject = Resources.Load("UI/" + name) as GameObject;
		GameObject gameObject2 = this.AddScreen(gameObject);
		if (gameObject2 != null)
		{
			if (stack.Count > 0 && !stack.Peek().name.Equals(name))
			{
				GameObject screenObj = stack.Peek().screenObj;
				if (screenObj != null && screenObj.active)
				{
					Util.SetLayerRecursive(screenObj, 0);
				}
			}
			Vector3 localPosition = gameObject2.transform.localPosition;
			localPosition.z = zDepth;
			gameObject2.transform.localPosition = localPosition;
			stack.Push(new ScreenManager.ScreenInfo
			{
				name = name,
				screenObj = gameObject2,
				enableBlocker = enableBlocker,
				showPrevious = false
			});
			Camera camera = NGUITools.FindCameraForLayer(base.gameObject.layer);
			UIAnchor[] componentsInChildren = gameObject2.GetComponentsInChildren<UIAnchor>();
			foreach (UIAnchor uianchor in componentsInChildren)
			{
				uianchor.uiCamera = camera;
			}
			UIStretch[] componentsInChildren2 = gameObject2.GetComponentsInChildren<UIStretch>();
			foreach (UIStretch uistretch in componentsInChildren2)
			{
				uistretch.uiCamera = camera;
			}
			gameObject2.BroadcastMessage("OnOpenScreen", SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			global::EB.Debug.LogError("Failed to open screen " + name, new object[0]);
		}
		return gameObject2;
	}

	// Token: 0x06000E6F RID: 3695 RVA: 0x00055810 File Offset: 0x00053A10
	public GameObject OpenSocial(string name)
	{
		global::EB.Debug.Log("OpenSocial(" + name + ")", new object[0]);
		if (this.blockingUI != null)
		{
			if (!this.blockingUI.activeInHierarchy)
			{
				Vector3 localPosition = this.blockingUI.transform.localPosition;
				localPosition.z = -100f;
				this.blockingUI.transform.localPosition = localPosition;
				NGUITools.SetActive(this.blockingUI, true);
			}
		}
		float num = -100f - 10f * (float)this._social.Count;
		return this.OpenInternal(name, this._social, num, true);
	}

	// Token: 0x06000E70 RID: 3696 RVA: 0x000558C0 File Offset: 0x00053AC0
	public GameObject OpenPopup(string name, bool enableBlocker)
	{
		global::EB.Debug.Log("OpenPopup(" + name + ")", new object[0]);
		if (this.blockingUI != null)
		{
			if (enableBlocker)
			{
				Vector3 localPosition = this.blockingUI.transform.localPosition;
				localPosition.z = -300f;
				this.blockingUI.transform.localPosition = localPosition;
				NGUITools.SetActive(this.blockingUI, true);
			}
			else
			{
				NGUITools.SetActive(this.blockingUI, false);
			}
		}
		float num = -300f - 10f * (float)(this._popups.Count + 1);
		return this.OpenInternal(name, this._popups, num, enableBlocker);
	}

	// Token: 0x06000E71 RID: 3697 RVA: 0x00055974 File Offset: 0x00053B74
	public GameObject OpenScreen(string name, bool showPrevious = false)
	{
		global::EB.Debug.Log(string.Concat(new object[] { "OpenScreen(", name, ", ", showPrevious, ")" }), new object[0]);
		GameObject gameObject = this.FindScreen(name, true);
		if (gameObject != null)
		{
			ControllerCursor.Enable(true, false);
			if (!showPrevious && this._screens.Count > 0)
			{
				GameObject screenObj = this._screens.Peek().screenObj;
				if (screenObj != null && screenObj.active && !this._screens.Peek().showPrevious)
				{
					Util.SetLayerRecursive(screenObj, 0);
				}
			}
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.z = -10f * (float)this._screens.Count;
			gameObject.transform.localPosition = localPosition;
			ScreenManager.ScreenInfo screenInfo = new ScreenManager.ScreenInfo();
			screenInfo.name = name;
			screenInfo.screenObj = gameObject;
			screenInfo.showPrevious = showPrevious;
			this._screens.Push(screenInfo);
			global::EB.Debug.Log("Pushed screen to stack. _screens.Count = " + this._screens.Count, new object[0]);
			Camera camera = NGUITools.FindCameraForLayer(base.gameObject.layer);
			UIAnchor[] componentsInChildren = gameObject.GetComponentsInChildren<UIAnchor>();
			foreach (UIAnchor uianchor in componentsInChildren)
			{
				uianchor.uiCamera = camera;
			}
			UIStretch[] componentsInChildren2 = gameObject.GetComponentsInChildren<UIStretch>();
			foreach (UIStretch uistretch in componentsInChildren2)
			{
				uistretch.uiCamera = camera;
			}
			gameObject.BroadcastMessage("OnOpenScreen", SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			global::EB.Debug.LogError("Failed to open screen " + name, new object[0]);
		}
		if (this._queuedPopups.Count > 0)
		{
			List<string> openOnScreen = this._queuedPopups[0].openOnScreen;
			if (openOnScreen != null && openOnScreen.Contains(name))
			{
				ScreenManager.ScreenInfo screenInfo2 = this._queuedPopups.Dequeue();
				screenInfo2.screenObj = this.OpenPopup(screenInfo2.name, screenInfo2.enableBlocker);
			}
		}
		return gameObject;
	}

	// Token: 0x06000E72 RID: 3698 RVA: 0x00055BB4 File Offset: 0x00053DB4
	public void DisplayLoadingScreen(bool show, string name)
	{
		if (show)
		{
			if (this._loading.Count == 0)
			{
				this._loadingUI.Show(show);
			}
			if (!this._loading.Contains(name))
			{
				this._loading.Add(name);
			}
		}
		else
		{
			this._loading.Remove(name);
			if (this._loading.Count == 0)
			{
				this._loadingUI.Show(show);
			}
		}
	}

	// Token: 0x06000E73 RID: 3699 RVA: 0x00055C30 File Offset: 0x00053E30
	public bool IsLoadingScreenOn()
	{
		return this._loading.Count > 0;
	}

	// Token: 0x06000E74 RID: 3700 RVA: 0x00055C40 File Offset: 0x00053E40
	public bool IsLoadingScreenOn(string name)
	{
		return this._loading.Contains(name);
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x06000E75 RID: 3701 RVA: 0x00055C50 File Offset: 0x00053E50
	public bool ScreenOpen
	{
		get
		{
			return this._screens.Count > 0;
		}
	}

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x06000E76 RID: 3702 RVA: 0x00055C60 File Offset: 0x00053E60
	public bool PopupOpen
	{
		get
		{
			return this._popups.Count > 0;
		}
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x06000E77 RID: 3703 RVA: 0x00055C70 File Offset: 0x00053E70
	public bool PopupQueued
	{
		get
		{
			return this._queuedPopups.Count > 0;
		}
	}

	// Token: 0x06000E78 RID: 3704 RVA: 0x00055C80 File Offset: 0x00053E80
	public bool IsScreenOpen(string name)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._screens)
		{
			if (screenInfo.name.Equals(name))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x00055CFC File Offset: 0x00053EFC
	public bool IsPopupOpen(string name)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._popups)
		{
			if (screenInfo.name.Equals(name))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x00055D78 File Offset: 0x00053F78
	public void CloseScreen()
	{
		global::EB.Debug.Log("CloseScreen", new object[0]);
		if (this._screens.Count > 0)
		{
			GameObject screenObj = this._screens.Pop().screenObj;
			screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
			global::UnityEngine.Object.Destroy(screenObj);
		}
		if (this._screens.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._screens.Peek();
			if (screenInfo.screenObj.layer == 0)
			{
				this._screens.Pop();
				Util.SetLayerRecursive(screenInfo.screenObj, base.gameObject.layer);
				this.OpenScreen(screenInfo.name, screenInfo.showPrevious);
			}
		}
	}

	// Token: 0x06000E7B RID: 3707 RVA: 0x00055E2C File Offset: 0x0005402C
	public void CloseSocial()
	{
		global::EB.Debug.Log("CloseSocial", new object[0]);
		if (this._social.Count > 0)
		{
			GameObject screenObj = this._social.Pop().screenObj;
			if (screenObj != null)
			{
				screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
				global::UnityEngine.Object.Destroy(screenObj);
			}
		}
		if (this._social.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._social.Peek();
			if (screenInfo.screenObj.layer == 0)
			{
				this._social.Pop();
				Util.SetLayerRecursive(screenInfo.screenObj, base.gameObject.layer);
				this.OpenSocial(screenInfo.name);
			}
		}
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000E7C RID: 3708 RVA: 0x00055EEC File Offset: 0x000540EC
	private void UnBlockUiIfNeeded()
	{
		if (this._popups.Count == 0 && this._social.Count == 0)
		{
			NGUITools.SetActive(this.blockingUI, false);
		}
	}

	// Token: 0x06000E7D RID: 3709 RVA: 0x00055F28 File Offset: 0x00054128
	public void ClosePopup()
	{
		global::EB.Debug.Log("ClosePopup", new object[0]);
		if (this._popups.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._popups.Pop();
			GameObject screenObj = screenInfo.screenObj;
			screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
			PopupSequenceManager.Instance.OnPopupClosed(screenInfo.name);
			global::UnityEngine.Object.Destroy(screenObj);
		}
		if (this._popups.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo2 = this._popups.Peek();
			if (screenInfo2.screenObj.layer == 0)
			{
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"Setting layer for screen ",
					screenInfo2.name,
					" to ",
					base.gameObject.layer
				}), new object[0]);
				Util.SetLayerRecursive(screenInfo2.screenObj, base.gameObject.layer);
				screenInfo2.screenObj.BroadcastMessage("OnOpenScreen", SendMessageOptions.DontRequireReceiver);
			}
			if ((this._popups.Count == 0 || !this._popups.Peek().enableBlocker) && this._social.Count > 0)
			{
				Vector3 localPosition = this.blockingUI.transform.localPosition;
				localPosition.z = -100f;
				this.blockingUI.transform.localPosition = localPosition;
			}
		}
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000E7E RID: 3710 RVA: 0x0005608C File Offset: 0x0005428C
	public void CloseAllScreens()
	{
		global::EB.Debug.Log("CloseAllScreens", new object[0]);
		while (this._screens.Count > 0)
		{
			GameObject screenObj = this._screens.Pop().screenObj;
			if (screenObj != null)
			{
				screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
				global::UnityEngine.Object.Destroy(screenObj);
			}
		}
		if (this._screens.Count == 0)
		{
			ControllerCursor.Enable(false, true);
		}
	}

	// Token: 0x06000E7F RID: 3711 RVA: 0x00056108 File Offset: 0x00054308
	public void CloseScreen(string name)
	{
		global::EB.Debug.Log("Close Screen: " + name, new object[0]);
		if (this.GetScreen(name) == null)
		{
			global::UnityEngine.Debug.LogError("Cannot close " + name + " because it does not exist");
			return;
		}
		while (this._screens.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._screens.Pop();
			global::EB.Debug.Log("Popped screen from stack. _screens.Count = " + this._screens.Count, new object[0]);
			global::UnityEngine.Object.Destroy(screenInfo.screenObj);
			if (screenInfo.name.Equals(name))
			{
				if (this._screens.Count > 0)
				{
					ScreenManager.ScreenInfo screenInfo2 = this._screens.Pop();
					global::EB.Debug.Log("Popped screen from stack. _screens.Count = " + this._screens.Count, new object[0]);
					Util.SetLayerRecursive(screenInfo2.screenObj, base.gameObject.layer);
					this.OpenScreen(screenInfo2.name, screenInfo2.showPrevious);
				}
				return;
			}
		}
		if (this._screens.Count == 0)
		{
			ControllerCursor.Enable(false, true);
		}
		global::EB.Debug.LogWarning("Warning: screen " + name + " is not in the stack!!!!", new object[0]);
	}

	// Token: 0x06000E80 RID: 3712 RVA: 0x00056254 File Offset: 0x00054454
	public void CloseAllPopups()
	{
		global::EB.Debug.Log("CloseAllPopups", new object[0]);
		while (this._popups.Count > 0)
		{
			GameObject screenObj = this._popups.Pop().screenObj;
			if (screenObj != null)
			{
				screenObj.SendMessage("OnClosePopup", SendMessageOptions.DontRequireReceiver);
				global::UnityEngine.Object.Destroy(screenObj);
			}
		}
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000E81 RID: 3713 RVA: 0x000562BC File Offset: 0x000544BC
	public void ClosePopup(string name)
	{
		global::EB.Debug.Log("Close Popup: " + name, new object[0]);
		while (this._popups.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._popups.Pop();
			global::EB.Debug.Log("Popped popup from stack. _screens.Count = " + this._popups.Count, new object[0]);
			global::UnityEngine.Object.Destroy(screenInfo.screenObj);
			if (PopupSequenceManager.Instance != null)
			{
				PopupSequenceManager.Instance.OnPopupClosed(screenInfo.name);
			}
			if (screenInfo.name.Equals(name))
			{
				if (this._popups.Count > 0)
				{
					ScreenManager.ScreenInfo screenInfo2 = this._popups.Peek();
					global::EB.Debug.Log("Popped popup from stack. _screens.Count = " + this._popups.Count, new object[0]);
					Util.SetLayerRecursive(screenInfo2.screenObj, base.gameObject.layer);
					screenInfo2.screenObj.BroadcastMessage("OnOpenScreen", SendMessageOptions.DontRequireReceiver);
				}
				else if (this._popups.Count == 0 && this._social.Count > 0)
				{
					Vector3 localPosition = this.blockingUI.transform.localPosition;
					localPosition.z = -100f;
					this.blockingUI.transform.localPosition = localPosition;
				}
				this.UnBlockUiIfNeeded();
				return;
			}
		}
		global::EB.Debug.LogWarning("Warning: popup " + name + " is not in the stack!!!!", new object[0]);
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000E82 RID: 3714 RVA: 0x00056448 File Offset: 0x00054648
	private void Update()
	{
		if (this._queuedPopups.Count > 0 && this.CanOpenQueuePopup())
		{
			ScreenManager.ScreenInfo screenInfo = this._queuedPopups.Dequeue();
			screenInfo.screenObj = this.OpenPopup(screenInfo.name, screenInfo.enableBlocker);
		}
		GameObject gameObject = this.FindScreen("TopBarUI", false);
		bool flag;
		if (gameObject != null)
		{
			TopBarUI component = gameObject.GetComponent<TopBarUI>();
			flag = component.BackButtonEnabled;
		}
		else
		{
			flag = true;
		}
		bool flag2 = Input.GetKeyDown(KeyCode.Escape) && (flag || this.GetActiveScreen().name == "GarageUI" || this.GetActiveScreen().name == "DailyGoalUI");
		if (flag2)
		{
			if (!this.BlockingOperationUIIsOpen)
			{
				if (!this.PopupOpen)
				{
					GameObject activeScreen = this.GetActiveScreen();
					if (activeScreen != null)
					{
						global::EB.Debug.Log(activeScreen.name, new object[0]);
						activeScreen.SendMessage("OnBackClicked", SendMessageOptions.DontRequireReceiver);
					}
				}
				else
				{
					GameObject activePopup = this.GetActivePopup();
					if (activePopup != null)
					{
						global::EB.Debug.Log(activePopup.name, new object[0]);
						string name = activePopup.name;
						switch (name)
						{
						case "StoryPopupUI":
						case "TutorialUI":
							activePopup.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
							return;
						case "PurchaseConfirmUI":
							activePopup.SendMessage("OnOk", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "ConfirmationUI":
							activePopup.SendMessage("OnCancel", SendMessageOptions.DontRequireReceiver);
							return;
						case "PinkSlipUI":
						case "RaceWarsSuperNosPopupUI":
						case "ConfirmationWithTexutreUI":
						case "OnlineRaceWhileAwayUI":
							activePopup.SendMessage("OnBackClicked", SendMessageOptions.DontRequireReceiver);
							return;
						case "GachaResultsUI":
							activePopup.SendMessage("OnDoneClicked", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "LevelUpUI":
							activePopup.SendMessage("Claim", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "ErrorUI":
							activePopup.SendMessage("ClosePopup", SendMessageOptions.DontRequireReceiver);
							return;
						case "CarPurchasedUI":
						case "CarAwardedUI":
							activePopup.SendMessage("OnYes", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "DownloadingUI":
						case "LoginTosUI":
							return;
						case "ChooseCarUI":
							return;
						case "ConfirmationPerformanceUI":
						case "SplashUI":
						case "StreakEndedUI":
						case "GachaRewardsUI":
							activePopup.SendMessage("OnBackClicked", SendMessageOptions.DontRequireReceiver);
							return;
						case "VisualPurchaseConfirmUI":
							activePopup.SendMessage("OnLeave", SendMessageOptions.DontRequireReceiver);
							return;
						}
						this.ClosePopup();
					}
				}
			}
		}
	}

	// Token: 0x06000E83 RID: 3715 RVA: 0x00056804 File Offset: 0x00054A04
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireCube(base.transform.position, new Vector3(1024f, 786f, 0.1f));
	}

	// Token: 0x06000E84 RID: 3716 RVA: 0x00056838 File Offset: 0x00054A38
	public GameObject GetActiveScreen()
	{
		return (this._screens.Count == 0) ? null : this._screens.Peek().screenObj;
	}

	// Token: 0x06000E85 RID: 3717 RVA: 0x0005686C File Offset: 0x00054A6C
	public GameObject GetActivePopup()
	{
		return (this._popups.Count == 0) ? null : this._popups.Peek().screenObj;
	}

	// Token: 0x06000E86 RID: 3718 RVA: 0x000568A0 File Offset: 0x00054AA0
	public GameObject GetScreen(string screenName)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._screens)
		{
			if (screenInfo.name.Equals(screenName))
			{
				return screenInfo.screenObj;
			}
		}
		return null;
	}

	// Token: 0x06000E87 RID: 3719 RVA: 0x00056920 File Offset: 0x00054B20
	public GameObject GetPopup(string popupName)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._popups)
		{
			if (screenInfo.name.Equals(popupName))
			{
				return screenInfo.screenObj;
			}
		}
		return null;
	}

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x06000E88 RID: 3720 RVA: 0x000569A0 File Offset: 0x00054BA0
	public int TotalScreensOnStack
	{
		get
		{
			return this._screens.Count;
		}
	}

	// Token: 0x06000E89 RID: 3721 RVA: 0x000569B0 File Offset: 0x00054BB0
	public void ShowError(string text, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.ShowError(text, callback, true, -1f);
	}

	// Token: 0x06000E8A RID: 3722 RVA: 0x000569C0 File Offset: 0x00054BC0
	public void ShowError(string text, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback, bool showOops, float bgAlpha)
	{
		GameObject gameObject = this.OpenPopup("ErrorUI", true);
		if (gameObject != null)
		{
			gameObject.GetComponent<ErrorUI>().ShowError(text, callback);
			gameObject.GetComponent<ErrorUI>().ShowOopsTitle(showOops);
			if (bgAlpha > -1f)
			{
				gameObject.GetComponent<ErrorUI>().SetBGAlpha(bgAlpha);
			}
		}
	}

	// Token: 0x06000E8B RID: 3723 RVA: 0x00056A18 File Offset: 0x00054C18
	public void ShowComingSoon(bool enableBlocker, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.ShowConfirmation("ID_UI_COMINGSOON_TITLE", "ID_UI_COMINGSOON_DESC", enableBlocker, callback);
	}

	// Token: 0x06000E8C RID: 3724 RVA: 0x00056A2C File Offset: 0x00054C2C
	public void ShowConfirmation(string title, string desc, bool enableBlocker, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		GameObject gameObject = this.OpenPopup("ConfirmationUI", enableBlocker);
		if (gameObject != null)
		{
			ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
			if (component != null)
			{
				component.SetParameters(title, desc, PopupScript.POPUP_TYPE.OK, callback);
			}
		}
	}

	// Token: 0x06000E8D RID: 3725 RVA: 0x00056A70 File Offset: 0x00054C70
	public void ShowConfirmationOkCancel(string title, string desc, bool enableBlocker, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		GameObject gameObject = this.OpenPopup("ConfirmationUI", enableBlocker);
		if (gameObject != null)
		{
			ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
			if (component != null)
			{
				component.SetParameters(title, desc, PopupScript.POPUP_TYPE.OK_CANCEL, callback);
			}
		}
	}

	// Token: 0x06000E8E RID: 3726 RVA: 0x00056AB4 File Offset: 0x00054CB4
	public void ShowConfirmationPerformance(CarDB.ENGINE_UPGRADE_CATEGORY upgradeCategory, string title, string desc, bool enableBlocker, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		GameObject gameObject = this.OpenPopup("ConfirmationPerformanceUI", enableBlocker);
		if (gameObject != null)
		{
			ConfirmationPerformanceUI component = gameObject.GetComponent<ConfirmationPerformanceUI>();
			if (component != null)
			{
				component.SetParameters(upgradeCategory, title, desc, PopupScript.POPUP_TYPE.OK_CANCEL, callback);
			}
		}
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x00056AFC File Offset: 0x00054CFC
	public void ShowBlockingOperationUI(string title, string body, bool displayFader = true, bool displayInfo = true)
	{
		global::EB.Debug.Log(string.Format("Showing BlockingOperationUI [{0}/{1}]", title, body), new object[0]);
		GameObject gameObject = this.AddPersistentScreen("BlockingOperationUI", 0f);
		gameObject.transform.localPosition = new Vector3(0f, 0f, -500f);
		BlockingOperationUI component = gameObject.GetComponent<BlockingOperationUI>();
		component.SetParameters(title, body, displayFader, displayInfo);
		this.BlockingOperationUIIsOpen = true;
	}

	// Token: 0x06000E90 RID: 3728 RVA: 0x00056B6C File Offset: 0x00054D6C
	public void HideBlockingOperationUI()
	{
		global::EB.Debug.Log("Hiding BlockingOperationUI", new object[0]);
		this.RmvPersistentScreen("BlockingOperationUI");
		this.BlockingOperationUIIsOpen = false;
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x00056B9C File Offset: 0x00054D9C
	public void DebugStacks()
	{
		string text = "\n--------------------------- DebugStacks ---------------------------\n";
		text += "Popup stack:\n";
		for (int i = 0; i < this._popups.Count; i++)
		{
			text += string.Format("[{0}] {1}\n", i, this._popups[i].name);
		}
		text += "\nScreen stack:\n";
		for (int j = 0; j < this._screens.Count; j++)
		{
			text += string.Format("[{0}] {1}\n", j, this._screens[j].name);
		}
		text += "\n--------------------------- DebugStacks ---------------------------\n";
		global::EB.Debug.Log(text, new object[0]);
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x00056C68 File Offset: 0x00054E68
	private static string GenerateWebViewUrl(int page, bool debug = false)
	{
		string text3;
		if (!debug)
		{
			string text = Hub.Instance.ApiEndPoint.Url.Replace("https://", "http://");
			string text2 = Hub.Instance.ApiEndPoint.GetData("stoken") ?? string.Empty;
			text3 = string.Format("{0}/web?page={1}&stoken={2}&width={3}&height={4}", new object[]
			{
				text,
				page,
				text2,
				Screen.width,
				Screen.height
			});
		}
		else
		{
			switch (page)
			{
			case 0:
				text3 = "http://www.example.com";
				break;
			case 1:
				text3 = "http://www.iana.org/domains/reserved";
				break;
			case 2:
				text3 = "http://www.iana.org/numbers";
				break;
			default:
				text3 = "http://www.iana.org/protocols";
				break;
			}
		}
		return text3;
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x00056D44 File Offset: 0x00054F44
	public static void FixWebViewTabs(Hashtable webViewTabs)
	{
		ArrayList arrayList = Dot.Array("tabs", webViewTabs, null);
		foreach (object obj in arrayList)
		{
			Hashtable hashtable = (Hashtable)obj;
			int num = Dot.Integer("UrlId", hashtable, 0);
			hashtable["Url"] = ScreenManager.GenerateWebViewUrl(num, false);
		}
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x00056DD8 File Offset: 0x00054FD8
	public static void GetWebviewTabsFromServer(global::EB.Action<Hashtable> cb)
	{
		Request request = Hub.Instance.ApiEndPoint.Get("/web/webViewTabs");
		Hub.Instance.ApiEndPoint.Service(request, delegate(Response result)
		{
			if (result.sucessful)
			{
				Hashtable hashtable = result.hashtable;
				if (hashtable.Count == 0)
				{
					cb(null);
				}
				else
				{
					ScreenManager.FixWebViewTabs(hashtable);
					cb(hashtable);
				}
			}
			else
			{
				cb(null);
			}
		});
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x00056E24 File Offset: 0x00055024
	public static void GetWebviewTabs(global::EB.Action<Hashtable> cb)
	{
		Hashtable hashtable = Dot.Object("webViewTabs", Hub.Instance.LoginManager.LoginData, null);
		if (hashtable != null)
		{
			ScreenManager.FixWebViewTabs(hashtable);
			cb(hashtable);
		}
		else
		{
			ScreenManager.GetWebviewTabsFromServer(delegate(Hashtable hash)
			{
				cb(hash);
			});
		}
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x00056E88 File Offset: 0x00055088
	public static void OpenWebView(ScreenManager.PageType page, bool debug = false)
	{
		ScreenManager.GetWebviewTabs(delegate(Hashtable config)
		{
			if (config == null)
			{
				global::EB.Debug.LogWarning("Couldn't get web view tab config from server, can't open web view", new object[0]);
				return;
			}
			string text = ScreenManager.GenerateWebViewUrl((int)page, debug);
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass != null)
			{
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				if (@static != null)
				{
					bool flag = @static.Call<bool>("WebViewShowFullscreen", new object[]
					{
						text,
						JSON.Stringify(config)
					});
					if (flag)
					{
						global::EB.Debug.Log("!*!*!*OpenWebView: Success", new object[0]);
					}
					else
					{
						global::EB.Debug.LogError("!*!*!*OpenWebView Failed - OpenWebView returned false. Check FacebookIAP stream for more info", new object[0]);
					}
				}
				else
				{
					global::EB.Debug.LogError("!*!*!*OpenWebView Init: Failed - Could not get the currentActivity", new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogError("!*!*!*OpenWebView Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
			}
		});
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x00056EBC File Offset: 0x000550BC
	public void OpenWebPopup(ScreenManager.PopupType popup)
	{
		this.OpenWebPopup(popup, 0f, 0f, 1f, 1f, string.Empty);
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x00056EEC File Offset: 0x000550EC
	private static string GenerateWebViewPopupUrl(ScreenManager.PopupType popup, string customurl, bool debug = false)
	{
		string text3;
		if (!debug)
		{
			string text = Hub.Instance.ApiEndPoint.Url.Replace("https://", "http://");
			string text2 = Hub.Instance.ApiEndPoint.GetData("stoken") ?? string.Empty;
			if (customurl.Equals(string.Empty))
			{
				text3 = string.Format("{0}/web?page={1}&stoken={2}&width={3}&height={4}", new object[]
				{
					text,
					(int)popup,
					text2,
					Screen.width,
					Screen.height
				});
			}
			else
			{
				text3 = string.Format("{0}{1}?stoken={2}&width={3}&height={4}", new object[]
				{
					text,
					customurl,
					text2,
					Screen.width,
					Screen.height
				});
			}
		}
		else
		{
			switch (popup)
			{
			case ScreenManager.PopupType.TournamentStarted:
				text3 = "http://www.example.com";
				break;
			case ScreenManager.PopupType.TournamentEnded:
				text3 = "http://www.iana.org/domains/reserved";
				break;
			case ScreenManager.PopupType.Message:
				text3 = "http://www.iana.org/protocols";
				break;
			default:
				text3 = "http://www.iana.org/numbers";
				break;
			}
		}
		return text3;
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x00057018 File Offset: 0x00055218
	public void OnWaitingForPing()
	{
		this.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x0005702C File Offset: 0x0005522C
	public void OnPingReceived()
	{
		this.HideBlockingOperationUI();
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x00057034 File Offset: 0x00055234
	public void OpenWebPopup(ScreenManager.PopupType popup, float x, float y, float width, float height, string customurl = "")
	{
		global::EB.Debug.Log("OpenWebPopup " + global::UnityEngine.Time.frameCount, new object[0]);
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		if (androidJavaClass != null)
		{
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (@static != null)
			{
				string text = ScreenManager.GenerateWebViewPopupUrl(popup, customurl, false);
				bool flag = @static.Call<bool>("WebViewPopup", new object[] { text, 1024, x, y, width, height });
				if (flag)
				{
					global::EB.Debug.Log("!*!*!*WebViewPopup: Success", new object[0]);
				}
				else
				{
					global::EB.Debug.LogError("!*!*!*WebViewPopup Failed - WebViewPopup returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogError("!*!*!*WebViewPopup Init: Failed - Could not get the currentActivity", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogError("!*!*!*WebViewPopup Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
		}
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x0005712C File Offset: 0x0005532C
	public void CloseWebPopup()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		if (androidJavaClass != null)
		{
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (@static != null)
			{
				bool flag = @static.Call<bool>("WebViewPopupClose", new object[0]);
				if (flag)
				{
					global::EB.Debug.Log("!*!*!*WebViewClose: Success", new object[0]);
				}
				else
				{
					global::EB.Debug.LogError("!*!*!*WebViewClose Failed - WebViewClose returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogError("!*!*!*WebViewClose Init: Failed - Could not get the currentActivity", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogError("!*!*!*WebViewClose Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
		}
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x000571C4 File Offset: 0x000553C4
	private void OnApplicationFocus(bool focus)
	{
		this.IsApplicationFocused = focus;
		global::EB.Debug.Log("IsApplicationFocused = " + this.IsApplicationFocused, new object[0]);
	}

	// Token: 0x04000D9D RID: 3485
	public const float ZDepthPerLayer = 10f;

	// Token: 0x04000D9E RID: 3486
	public const int MaxScreensPerLayer = 10;

	// Token: 0x04000D9F RID: 3487
	public const float PersistentLayerZDepth = -200f;

	// Token: 0x04000DA0 RID: 3488
	public const float SocialLayerZDepth = -100f;

	// Token: 0x04000DA1 RID: 3489
	public const float PopupLayerZDepth = -300f;

	// Token: 0x04000DA2 RID: 3490
	private static ScreenManager _this;

	// Token: 0x04000DA3 RID: 3491
	private global::EB.Collections.Stack<ScreenManager.ScreenInfo> _screens = new global::EB.Collections.Stack<ScreenManager.ScreenInfo>();

	// Token: 0x04000DA4 RID: 3492
	private global::EB.Collections.Stack<ScreenManager.ScreenInfo> _social = new global::EB.Collections.Stack<ScreenManager.ScreenInfo>();

	// Token: 0x04000DA5 RID: 3493
	private global::EB.Collections.Stack<ScreenManager.ScreenInfo> _popups = new global::EB.Collections.Stack<ScreenManager.ScreenInfo>();

	// Token: 0x04000DA6 RID: 3494
	private global::EB.Collections.Queue<ScreenManager.ScreenInfo> _queuedPopups = new global::EB.Collections.Queue<ScreenManager.ScreenInfo>();

	// Token: 0x04000DA7 RID: 3495
	private Dictionary<string, GameObject> _persistent;

	// Token: 0x04000DA8 RID: 3496
	private GameObject uiPanel;

	// Token: 0x04000DA9 RID: 3497
	private GameObject blockingUI;

	// Token: 0x04000DAA RID: 3498
	private LoadingUI _loadingUI;

	// Token: 0x04000DAB RID: 3499
	private List<string> _loading = new List<string>();

	// Token: 0x0200022F RID: 559
	public enum SCREEN_TYPE
	{
		// Token: 0x04000DB2 RID: 3506
		SCREEN,
		// Token: 0x04000DB3 RID: 3507
		PERSISTENT_SCREEN,
		// Token: 0x04000DB4 RID: 3508
		POPUP,
		// Token: 0x04000DB5 RID: 3509
		SOCIAL
	}

	// Token: 0x02000230 RID: 560
	public class ScreenInfo
	{
		// Token: 0x04000DB6 RID: 3510
		public string name;

		// Token: 0x04000DB7 RID: 3511
		public GameObject screenObj;

		// Token: 0x04000DB8 RID: 3512
		public bool enableBlocker;

		// Token: 0x04000DB9 RID: 3513
		public List<string> openOnScreen = new List<string>();

		// Token: 0x04000DBA RID: 3514
		public bool showPrevious;
	}

	// Token: 0x02000231 RID: 561
	public enum PageType
	{
		// Token: 0x04000DBC RID: 3516
		RaceWarsLeaderboard,
		// Token: 0x04000DBD RID: 3517
		TournamentInfo,
		// Token: 0x04000DBE RID: 3518
		TournamentLeaderboard,
		// Token: 0x04000DBF RID: 3519
		Prizes,
		// Token: 0x04000DC0 RID: 3520
		Messages
	}

	// Token: 0x02000232 RID: 562
	public enum PopupType
	{
		// Token: 0x04000DC2 RID: 3522
		TournamentStarted = 100,
		// Token: 0x04000DC3 RID: 3523
		TournamentEnded,
		// Token: 0x04000DC4 RID: 3524
		Message
	}
}
