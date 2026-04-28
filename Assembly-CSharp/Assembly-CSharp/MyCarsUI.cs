using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002CD RID: 717
public class MyCarsUI : MonoBehaviour
{
	// Token: 0x06001507 RID: 5383 RVA: 0x0008661C File Offset: 0x0008481C
	private void Awake()
	{
		this.panel = Util.GetObjectExactMatch(base.gameObject, "Draggable Panel");
		this._arrowObj = Util.GetObjectExactMatch(base.gameObject, "Arrow");
		ButtonScript buttonScript = Util.FindComponent<ButtonScript>(this._arrowObj);
		if (this._arrowObj != null)
		{
			buttonScript.onButtonPress += this.OnArrowPress;
		}
		this._classItems = new List<GameObject>();
		this._repositionNow = false;
		this._draggablePanel = Util.FindComponent<UIDraggablePanel>(this.panel);
		this._panelOrigPos = this.panel.transform.localPosition;
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.panel, "Label");
		NGUITools.SetActive(objectExactMatch, false);
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton1");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton2");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton3");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton4");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton5");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		gameObject = Util.GetObjectExactMatch(base.gameObject, "tierButton6");
		this._tabButtons.Add(gameObject.GetComponent<MyCarsTabButton>());
		this._panel = this.panel.GetComponent<UIPanel>();
		this._panelClipRange = this._panel.clipRange;
		this._carTier = (TutorialManager.Instance.IsTutorialCompleted() ? Profile.Instance.Recipe.CarClass : CarClass.CAR_CLASS.ONE);
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x000867F0 File Offset: 0x000849F0
	private bool DoesClassHaveSale(CarClass.CAR_CLASS cc)
	{
		List<CarDB.CarMetaData> carDataForClass = CarDB.GetCarDataForClass(cc);
		foreach (CarDB.CarMetaData carMetaData in carDataForClass)
		{
			bool flag = carMetaData.softCostSale > 0 || carMetaData.hardCostSale > 0;
			bool flag2 = carMetaData.carTokenSaleExpiryTime > 0 && carMetaData.carTokenOnSalePrice > 0;
			if (flag || flag2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x000868A0 File Offset: 0x00084AA0
	private bool DoesClassHaveNew(CarClass.CAR_CLASS cc)
	{
		List<CarDB.CarMetaData> carDataForClass = CarDB.GetCarDataForClass(cc);
		foreach (CarDB.CarMetaData carMetaData in carDataForClass)
		{
			bool flag = carMetaData.IsGachaOnly();
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x0008691C File Offset: 0x00084B1C
	private void Start()
	{
		ScreenManager.Instance.AddPersistentScreen("TopBarUI", 0f);
		this.InitializePlayerCar();
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_LOADING", true, true);
		CarTokenManager.Instance.Refresh(SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			CarClass.CAR_CLASS[] enumValues = Util.GetEnumValues<CarClass.CAR_CLASS>();
			int num = 0;
			while (num < enumValues.Length && num < this._tabButtons.Count)
			{
				bool flag = this.DoesClassHaveSale(enumValues[num]);
				bool flag2 = !flag && this.DoesClassHaveNew(enumValues[num]);
				GameObject gameObject = this._tabButtons[num].gameObject;
				if (gameObject)
				{
					GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "SaleBanner");
					if (objectExactMatch != null)
					{
						NGUITools.SetActive(objectExactMatch, flag);
					}
					GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "NewBanner");
					if (objectExactMatch2 != null)
					{
						NGUITools.SetActive(objectExactMatch2, flag2);
					}
				}
				num++;
			}
			this.OnSelectTier(this._carTier);
			if (!TutorialManager.Instance.IsTutorialCompleted() && this._tabButtons.Count > 1)
			{
				for (int i = 1; i < this._tabButtons.Count; i++)
				{
					MyCarsTabButton myCarsTabButton = this._tabButtons[i];
					myCarsTabButton.Disable();
				}
			}
			global::EB.Sequence.Component.Activate(base.gameObject, "MyCarsUIOpened", typeof(SequenceEvent_GameEvent));
		}));
	}

	// Token: 0x0600150B RID: 5387 RVA: 0x00086978 File Offset: 0x00084B78
	private void InitializePlayerCar()
	{
		this._playerCarLocator = GameObject.Find("LOCATOR_PLAYER");
		this._playerCar = this._playerCarLocator.GetComponentInChildren<CarEngine>().gameObject;
		this._carCreator = this._playerCar.GetComponent<CarCreator>();
	}

	// Token: 0x0600150C RID: 5388 RVA: 0x000869BC File Offset: 0x00084BBC
	private void OnOpenScreen()
	{
		if (this._playerCarLocator != null)
		{
			this.SwapCar(Profile.Instance.Recipe, false);
		}
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("DisableInput");
			Camera.mainCamera.SendMessage("DisableRender");
		}
	}

	// Token: 0x0600150D RID: 5389 RVA: 0x00086A1C File Offset: 0x00084C1C
	private void OnBackClicked()
	{
		bool flag = ScreenManager.Instance.IsScreenOpen("GarageUI");
		if (flag)
		{
			if (Camera.mainCamera != null)
			{
				Camera.mainCamera.SendMessage("EnableRender");
				Camera.mainCamera.SendMessage("EnableInput");
			}
			ScreenManager.Instance.CloseScreen();
			UICameraController.Instance.SendMessage("BackSelected");
		}
	}

	// Token: 0x0600150E RID: 5390 RVA: 0x00086A88 File Offset: 0x00084C88
	private void OnArrowPress(GameObject go, bool isPressed)
	{
		this.isArrowPressed = isPressed;
	}

	// Token: 0x0600150F RID: 5391 RVA: 0x00086A94 File Offset: 0x00084C94
	public void OnTier1Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.ONE);
	}

	// Token: 0x06001510 RID: 5392 RVA: 0x00086AA0 File Offset: 0x00084CA0
	public void OnTier2Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.TWO);
	}

	// Token: 0x06001511 RID: 5393 RVA: 0x00086AAC File Offset: 0x00084CAC
	public void OnTier3Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.THREE);
	}

	// Token: 0x06001512 RID: 5394 RVA: 0x00086AB8 File Offset: 0x00084CB8
	public void OnTier4Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.FOUR);
	}

	// Token: 0x06001513 RID: 5395 RVA: 0x00086AC4 File Offset: 0x00084CC4
	public void OnTier5Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.FIVE);
	}

	// Token: 0x06001514 RID: 5396 RVA: 0x00086AD0 File Offset: 0x00084CD0
	public void OnTier6Clicked()
	{
		this.OnSelectTier(CarClass.CAR_CLASS.SIX);
	}

	// Token: 0x06001515 RID: 5397 RVA: 0x00086ADC File Offset: 0x00084CDC
	private void OnSelectTier(CarClass.CAR_CLASS tier)
	{
		foreach (GameObject gameObject in this._classItems)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this._classItems.Clear();
		this.hideArrow = false;
		this._draggablePanel.currentMomentum = Vector3.zero;
		this._draggablePanel.ResetPosition();
		this._panel.clipRange = this._panelClipRange;
		this.panel.transform.localPosition = this._panelOrigPos;
		this.InitGrid(tier);
		foreach (MyCarsTabButton myCarsTabButton in this._tabButtons)
		{
			myCarsTabButton.Deselect();
		}
		if (tier < (CarClass.CAR_CLASS)this._tabButtons.Count)
		{
			this._tabButtons[(int)tier].Select();
		}
		this._repositionNow = true;
	}

	// Token: 0x06001516 RID: 5398 RVA: 0x00086C1C File Offset: 0x00084E1C
	public void SetInitialCarTier(CarClass.CAR_CLASS tier)
	{
		global::EB.Debug.LogWarning("Setting Initial Car Tier to " + tier, new object[0]);
		this._carTier = tier;
	}

	// Token: 0x06001517 RID: 5399 RVA: 0x00086C4C File Offset: 0x00084E4C
	private void InitGrid(CarClass.CAR_CLASS carClass)
	{
		GameObject gameObject = NGUITools.AddChild(this.panel, this.classPrefab);
		gameObject.transform.localPosition = new Vector3(10000f, 10000f, 1f);
		MyCarsClassItem component = gameObject.GetComponent<MyCarsClassItem>();
		component.Init(this, carClass, true);
		this._classItems.Add(gameObject);
		this._repositionNow = true;
	}

	// Token: 0x06001518 RID: 5400 RVA: 0x00086CB0 File Offset: 0x00084EB0
	private void Update()
	{
		if (this._repositionNow)
		{
			this._repositionNow = false;
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.panel, "Label");
			NGUITools.SetActive(objectExactMatch, true);
			float num = this.InitialGridPosition.y;
			foreach (GameObject gameObject in this._classItems)
			{
				Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(gameObject.transform);
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "Label");
				Bounds bounds2 = NGUIMath.CalculateRelativeWidgetBounds(objectExactMatch2.transform);
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject, "Grid");
				Bounds bounds3 = NGUIMath.CalculateRelativeWidgetBounds(objectExactMatch3.transform);
				gameObject.transform.localPosition = new Vector3(this.InitialGridPosition.x, num, -1f);
				num -= bounds.size.y + this.spaceBetweenTiers;
			}
			BoxCollider component = this.panel.GetComponent<BoxCollider>();
			Bounds bounds4 = NGUIMath.CalculateRelativeWidgetBounds(this.panel.transform);
			component.center = new Vector3(bounds4.center.x, bounds4.center.y, 0f);
			component.size = new Vector3(bounds4.size.x, bounds4.size.y, 0f);
			base.transform.localPosition = new Vector3(22f, 0f, 0f);
			this.EnterAnimation();
		}
		if (this.isArrowPressed && !this.isAnimating)
		{
			this.AnimateToSelected();
		}
		else if (!this.isAnimating)
		{
		}
		this.ManageArrow();
	}

	// Token: 0x06001519 RID: 5401 RVA: 0x00086E9C File Offset: 0x0008509C
	private void ManageArrow()
	{
		if (this.hideArrow)
		{
			return;
		}
		if (TutorialManager.Instance.IsTutorialCompleted())
		{
			float num = 0f;
			bool flag = false;
			if (this._classItems.Count > 0)
			{
				MyCarsClassItem component = this._classItems[0].GetComponent<MyCarsClassItem>();
				if (component != null)
				{
					int selectedIndex = component.GetSelectedIndex();
					UIGrid componentInChildren = this._classItems[0].GetComponentInChildren<UIGrid>();
					if (componentInChildren != null)
					{
						num = (float)Mathf.Max(0, selectedIndex / componentInChildren.maxPerLine - 1) * componentInChildren.cellHeight;
					}
				}
				if (num > 0f && this.panel.transform.localPosition.y < this._panelOrigPos.y + num)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				NGUITools.SetActive(this._arrowObj, false);
				this.isArrowPressed = false;
				this.hideArrow = true;
			}
			else
			{
				NGUITools.SetActive(this._arrowObj, true);
			}
		}
		else
		{
			NGUITools.SetActive(this._arrowObj, false);
		}
	}

	// Token: 0x0600151A RID: 5402 RVA: 0x00086FB8 File Offset: 0x000851B8
	private void EnterAnimation()
	{
		this._draggablePanel.enabled = false;
		this.isAnimating = true;
		this.panel.transform.localPosition += new Vector3(0f, -650f, 0f);
		AnimatePosition.Do(this.panel, EZAnimation.ANIM_MODE.FromTo, this._panelOrigPos, new EZAnimation.Interpolator(EZAnimation.expInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this.isAnimating = false;
			this._draggablePanel.enabled = true;
			this.panel.transform.localPosition = this._panelOrigPos;
		}));
	}

	// Token: 0x0600151B RID: 5403 RVA: 0x00087044 File Offset: 0x00085244
	private void AnimateToSelected()
	{
		float yOffset = 0f;
		if (this._classItems.Count > 0)
		{
			MyCarsClassItem component = this._classItems[0].GetComponent<MyCarsClassItem>();
			if (component != null)
			{
				int num = Mathf.Min(component.GetSelectedIndex(), component.GetCurrentlyLoadedIndex());
				UIGrid componentInChildren = this._classItems[0].GetComponentInChildren<UIGrid>();
				if (componentInChildren != null)
				{
					yOffset = (float)Mathf.Max(0, num / componentInChildren.maxPerLine - 1) * componentInChildren.cellHeight;
				}
			}
		}
		Vector3 vector = new Vector3(this._panelOrigPos.x, this._panelOrigPos.y + yOffset, this._panelOrigPos.z);
		this.isAnimating = true;
		AnimatePosition.Do(this.panel, EZAnimation.ANIM_MODE.To, vector, new EZAnimation.Interpolator(EZAnimation.expInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this.isAnimating = false;
			this._draggablePanel.enabled = true;
			this._panel.clipRange = new Vector4(this._panelClipRange.x, this._panelClipRange.y - yOffset, this._panelClipRange.z, this._panelClipRange.w);
		}));
	}

	// Token: 0x0600151C RID: 5404 RVA: 0x0008715C File Offset: 0x0008535C
	public void SwapCar(CarDB.Recipe recipe, bool waitOneFrame = false)
	{
		if (this._playerCarLocator == null)
		{
			global::EB.Debug.LogError("car locator is null", new object[0]);
			return;
		}
		if (this._playerCar == null)
		{
			this.InitializePlayerCar();
		}
		global::UnityEngine.Object @object = Assets.Load(recipe.PrefabPath);
		global::UnityEngine.Object.Destroy(this._playerCar);
		this._playerCar = (GameObject)global::UnityEngine.Object.Instantiate(@object, this._playerCarLocator.transform.position, this._playerCarLocator.transform.rotation);
		this._playerCar.transform.parent = this._playerCarLocator.transform;
		global::EB.Debug.LogWarning("Instantiating new car " + this._playerCar.name, new object[0]);
		foreach (MonoBehaviour monoBehaviour in this._playerCar.GetComponents<MonoBehaviour>())
		{
			monoBehaviour.enabled = false;
		}
		foreach (MonoBehaviour monoBehaviour2 in this._playerCar.GetComponentsInChildren<MonoBehaviour>())
		{
			monoBehaviour2.enabled = false;
		}
		foreach (Renderer renderer in this._playerCar.GetComponentsInChildren<Renderer>())
		{
			if (renderer.name.Contains("blur"))
			{
				renderer.enabled = false;
			}
		}
		this._carCreator = this._playerCar.GetComponent<CarCreator>();
		this._carCreator.BuildVisualUpgrade(recipe, this._playerCar, CarDB.ENVIRONMENT_TYPE.GARAGE, false, waitOneFrame);
		this._playerCar.GetComponent<CarEngine>().TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
		if (!string.IsNullOrEmpty(recipe.PrestigeCar))
		{
			this._playerCar.GetComponent<CarEngineUpgrade>().LoadPrestigeUpgrade(recipe);
		}
		else
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag("Prestige");
			foreach (GameObject gameObject in array)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
			this._playerCar.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
		}
		LightProbeAnchor.Instance.UpdateLightProbes(this._playerCar);
		global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
	}

	// Token: 0x0400150A RID: 5386
	public GameObject classPrefab;

	// Token: 0x0400150B RID: 5387
	private GameObject panel;

	// Token: 0x0400150C RID: 5388
	private bool _repositionNow;

	// Token: 0x0400150D RID: 5389
	private List<GameObject> _classItems;

	// Token: 0x0400150E RID: 5390
	private GameObject _playerCarLocator;

	// Token: 0x0400150F RID: 5391
	private GameObject _playerCar;

	// Token: 0x04001510 RID: 5392
	private CarCreator _carCreator;

	// Token: 0x04001511 RID: 5393
	public float spaceBetweenTiers = 80f;

	// Token: 0x04001512 RID: 5394
	public Vector2 InitialGridPosition = new Vector2(30f, -40f);

	// Token: 0x04001513 RID: 5395
	private Vector3 _panelOrigPos;

	// Token: 0x04001514 RID: 5396
	private UIDraggablePanel _draggablePanel;

	// Token: 0x04001515 RID: 5397
	public float _scrollDampFactor = 0.01f;

	// Token: 0x04001516 RID: 5398
	private GameObject _arrowObj;

	// Token: 0x04001517 RID: 5399
	private List<MyCarsTabButton> _tabButtons = new List<MyCarsTabButton>();

	// Token: 0x04001518 RID: 5400
	private UIPanel _panel;

	// Token: 0x04001519 RID: 5401
	private Vector4 _panelClipRange;

	// Token: 0x0400151A RID: 5402
	private bool isAnimating;

	// Token: 0x0400151B RID: 5403
	private bool isArrowPressed;

	// Token: 0x0400151C RID: 5404
	private bool hideArrow;

	// Token: 0x0400151D RID: 5405
	private CarClass.CAR_CLASS _carTier;
}
