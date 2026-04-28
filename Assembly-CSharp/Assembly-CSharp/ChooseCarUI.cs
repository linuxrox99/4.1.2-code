using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200026B RID: 619
public class ChooseCarUI : PopupScript
{
	// Token: 0x060010A4 RID: 4260 RVA: 0x00062B60 File Offset: 0x00060D60
	protected override void OnAwake()
	{
		base.OnAwake();
		this._panel = Util.GetObjectExactMatch(base.gameObject, "Draggable Panel");
		this._grid = Util.GetObjectExactMatch(base.gameObject, "Grid").GetComponent<UIGrid>();
		this._draggablePanel = Util.FindComponent<UIDraggablePanel>(this._panel);
		this._okButtonActiveBg = Util.GetObjectExactMatch(this._okGameObject, "bg_active");
		this._okActiveCollider = Util.FindComponent<BoxCollider>(this._okButtonActiveBg);
		this._okButtonInactiveBg = Util.GetObjectExactMatch(this._okGameObject, "bg_inactive");
		this._okInactiveCollider = Util.FindComponent<BoxCollider>(this._okButtonInactiveBg);
		this._okButtonLabelObj = Util.GetObjectExactMatch(this._okGameObject, "LabelBtnOk");
		this._okButtonWarningObj = Util.GetObjectExactMatch(this._okGameObject, "LabelBtnOkWarning");
		this._panelOrigPos = this._panel.transform.localPosition;
		this._repositionNow = false;
		this._selectedCarItem = null;
		this._mapClass = Profile.Instance.GetLastCompletedStoryClass();
		this._carItemInstances = new List<GameObject>();
		this._descLabel.text = Localizer.Format("ID_UI_CAR_REWARD_DESCRIPTION", new object[] { (int)(this._mapClass + 1) });
		UILabel uilabel = Util.FindComponent<UILabel>(this._okButtonWarningObj);
		uilabel.text = "*" + Localizer.GetString("ID_UI_CAR_REWARD_SUBTITLE");
		switch (this._mapClass)
		{
		case MapManager.Class.ONE:
			this.SetParams(CarClass.CAR_CLASS.TWO);
			break;
		case MapManager.Class.TWO:
			this.SetParams(CarClass.CAR_CLASS.THREE);
			break;
		case MapManager.Class.THREE:
			this.SetParams(CarClass.CAR_CLASS.FOUR);
			break;
		case MapManager.Class.FOUR:
			this.SetParams(CarClass.CAR_CLASS.FIVE);
			break;
		default:
			this.SetParams(CarClass.CAR_CLASS.ONE);
			break;
		}
	}

	// Token: 0x060010A5 RID: 4261 RVA: 0x00062D20 File Offset: 0x00060F20
	protected override void OnStart()
	{
		base.OnStart();
		this.ToggleOkButton(false);
	}

	// Token: 0x060010A6 RID: 4262 RVA: 0x00062D30 File Offset: 0x00060F30
	public void SetParams(CarClass.CAR_CLASS carClass)
	{
		this.Init(carClass);
		this._draggablePanel.transform.localPosition += new Vector3(1000f, 0f, 0f);
	}

	// Token: 0x060010A7 RID: 4263 RVA: 0x00062D74 File Offset: 0x00060F74
	private void Update()
	{
		if (this._repositionNow)
		{
			this._repositionNow = false;
			GameObject objectExactMatch = Util.GetObjectExactMatch(this._panel, "Label");
			NGUITools.SetActive(objectExactMatch, true);
			BoxCollider component = this._panel.GetComponent<BoxCollider>();
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(this._panel.transform);
			component.center = new Vector3(bounds.center.x, bounds.center.y, 0f);
			base.transform.localPosition = new Vector3(22f, 0f, 0f);
			this.EnterAnimation();
		}
	}

	// Token: 0x060010A8 RID: 4264 RVA: 0x00062E1C File Offset: 0x0006101C
	private void EnterAnimation()
	{
		this._draggablePanel.enabled = false;
		this._panel.transform.localPosition += new Vector3(1500f, 0f, 0f);
		AnimatePosition.Do(this._panel, EZAnimation.ANIM_MODE.FromTo, this._panelOrigPos, new EZAnimation.Interpolator(EZAnimation.expInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._draggablePanel.enabled = true;
			this._panel.transform.localPosition = this._panelOrigPos;
		}));
	}

	// Token: 0x060010A9 RID: 4265 RVA: 0x00062EA0 File Offset: 0x000610A0
	private void OnOk(GameObject caller)
	{
		if (!this._allowInput)
		{
			return;
		}
		if (this._selectedCarItem != null)
		{
			this._allowInput = false;
			base.ClosePopup();
		}
		else
		{
			TweenAlpha tweenAlpha = Util.FindComponent<TweenAlpha>(this._okButtonWarningObj);
			UILabel uilabel = Util.FindComponent<UILabel>(this._okButtonWarningObj);
			uilabel.alpha = tweenAlpha.from;
			tweenAlpha.enabled = false;
			tweenAlpha.Reset();
			tweenAlpha.Play(true);
		}
	}

	// Token: 0x060010AA RID: 4266 RVA: 0x00062F14 File Offset: 0x00061114
	private void OnCarItemSelected(GameObject caller)
	{
		ChooseCarCarItem component = caller.GetComponent<ChooseCarCarItem>();
		if (component != null && component != this._selectedCarItem)
		{
			if (this._selectedCarItem == null)
			{
				this.ToggleOkButton(true);
			}
			else
			{
				this._selectedCarItem.Deselect();
			}
			component.Select();
			this._selectedCarItem = component;
		}
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x00062F7C File Offset: 0x0006117C
	public static int SortByPriority(MyCarsCarItem.MyCarInfo a, MyCarsCarItem.MyCarInfo b)
	{
		return a.carMetaData.sortPriority - b.carMetaData.sortPriority;
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x00062F98 File Offset: 0x00061198
	public void Init(CarClass.CAR_CLASS carClass)
	{
		this._flagTitleLabel.text = ((int)(carClass + 1)).ToString();
		int num = Mathf.Clamp((int)carClass, 0, Tuning.Instance.TierColors.Length - 1);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Flag_icon");
		if (objectExactMatch != null)
		{
			UISprite component = objectExactMatch.GetComponent<UISprite>();
			component.color = Tuning.Instance.TierColors[num];
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Flag_Glow");
		if (objectExactMatch2 != null)
		{
			UISprite component2 = objectExactMatch2.GetComponent<UISprite>();
			component2.color = Tuning.Instance.TierColors[num];
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "Class_title");
		if (objectExactMatch3 != null)
		{
			UILabel component3 = objectExactMatch3.GetComponent<UILabel>();
			component3.color = Tuning.Instance.TierColors[num];
		}
		int num2 = 0;
		List<MyCarsCarItem.MyCarInfo> list = new List<MyCarsCarItem.MyCarInfo>();
		List<CarDB.CarMetaData> carDataForClass = CarDB.GetCarDataForClass(carClass);
		for (int i = 0; i < carDataForClass.Count; i++)
		{
			MyCarsCarItem.MyCarInfo myCarInfo = new MyCarsCarItem.MyCarInfo();
			myCarInfo.carMetaData = carDataForClass[i];
			if (myCarInfo.carMetaData.isUsed)
			{
				list.Add(myCarInfo);
				num2++;
			}
		}
		if (list.Count == 0)
		{
			global::EB.Debug.LogWarning("ChooseCarUI: No valid cars may be chosen at this time. Opening ClassUnlockUI instead", new object[0]);
			base.ClosePopup();
			ScreenManager.Instance.OpenPopup("ClassUnlockUI", true);
			return;
		}
		list.Sort(new Comparison<MyCarsCarItem.MyCarInfo>(ChooseCarUI.SortByPriority));
		for (int j = 0; j < list.Count; j++)
		{
			this.CreateItem(j, list[j]);
		}
		this._grid.Reposition();
		if (num2 < 4)
		{
			AnimatePosition.Do(this._draggablePanel.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-300f, this._draggablePanel.transform.localPosition.y, this._draggablePanel.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 1f, 0.75f, null, null);
			this._draggablePanel.enabled = false;
		}
		else
		{
			AnimatePosition.Do(this._draggablePanel.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(-300f, this._draggablePanel.transform.localPosition.y, this._draggablePanel.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusOut), 1f, 0.75f, null, null);
			this._draggablePanel.enabled = true;
		}
		UIPanel component4 = this._panel.GetComponent<UIPanel>();
		component4.clipRange = new Vector4(component4.clipRange.x, component4.clipRange.y, component4.clipRange.z + (float)this._carItemInstances.Count * 256f, component4.clipRange.w);
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x000632E0 File Offset: 0x000614E0
	private void CreateItem(int counter, MyCarsCarItem.MyCarInfo info)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._carItemPrefab);
		gameObject.name = string.Format("MyCar_CarItem[{0}]", counter + 1);
		gameObject.transform.localPosition = Vector3.back * 5f;
		this._carItemInstances.Add(gameObject);
		ChooseCarCarItem component = gameObject.GetComponent<ChooseCarCarItem>();
		if (component != null)
		{
			component.Init(info.carMetaData, -1);
		}
		UICallback componentInChildren = gameObject.GetComponentInChildren<UICallback>();
		if (componentInChildren != null)
		{
			componentInChildren.Target = this;
		}
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x0006337C File Offset: 0x0006157C
	private void OnCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
			}
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TopGlow");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "BottomGlow");
			if (objectExactMatch2 != null)
			{
				AnimatePosition.Do(objectExactMatch2, EZAnimation.ANIM_MODE.By, new Vector3(-2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
			if (objectExactMatch3 != null)
			{
				AnimatePosition.Do(objectExactMatch3, EZAnimation.ANIM_MODE.By, new Vector3(2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
		}
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x00063464 File Offset: 0x00061664
	private void ToggleOkButton(bool enable)
	{
		this._okActiveCollider.enabled = enable;
		this._okInactiveCollider.enabled = !enable;
		if (enable)
		{
			float num = 0.5f;
			UITweener.Begin<TweenAlpha>(this._okButtonActiveBg, num);
			UITweener.Begin<TweenAlpha>(this._okButtonInactiveBg, num);
			UITweener.Begin<TweenAlpha>(this._okButtonLabelObj, num);
			base.StartCoroutine(this.AddOkButton(num));
		}
		else
		{
			this._okButtonActiveBg.GetComponent<UISlicedSprite>().alpha = this._okButtonActiveBg.GetComponent<TweenAlpha>().from;
			this._okButtonLabelObj.GetComponent<UILabel>().alpha = this._okButtonLabelObj.GetComponent<TweenAlpha>().from;
		}
	}

	// Token: 0x060010B0 RID: 4272 RVA: 0x00063514 File Offset: 0x00061714
	private IEnumerator AddOkButton(float duration)
	{
		yield return new WaitForSeconds(duration);
		this._okButtonActiveBg.AddComponent<UIButton>();
		yield break;
	}

	// Token: 0x060010B1 RID: 4273 RVA: 0x00063540 File Offset: 0x00061740
	protected override void OnClose()
	{
		if (this._selectedCarItem != null)
		{
			this.DoAwardCar();
		}
		else
		{
			base.OnClose();
		}
	}

	// Token: 0x060010B2 RID: 4274 RVA: 0x00063570 File Offset: 0x00061770
	private void DoAwardCar()
	{
		MyCarsCarItem.MyCarInfo myCarInfo = new MyCarsCarItem.MyCarInfo();
		myCarInfo.carMetaData = this._selectedCarItem.CarMetaData;
		myCarInfo.record = new CarManager.CarRecord();
		myCarInfo.record.recipe = CarDB.GetRecipe(myCarInfo.carMetaData);
		this.AwardCar(myCarInfo, new Callback(base.OnClose));
	}

	// Token: 0x060010B3 RID: 4275 RVA: 0x000635C8 File Offset: 0x000617C8
	private void AwardCar(MyCarsCarItem.MyCarInfo carInfo, Callback onComplete)
	{
		carInfo.record.recipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData(carInfo.record.recipe.Name, CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
		carInfo.record.quartermile = carInfo.record.recipe.quartermile;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER", true, true);
		CarManager.Instance.SaveCar(carInfo.record, SafeAction.Wrap<bool>(this, delegate(bool success)
		{
			if (success)
			{
				this.SwapCar(carInfo.record.recipe);
				Profile.Instance.SetActiveRecipe(carInfo.carMetaData.hash, carInfo.record.carId);
				if (ScreenManager.Instance.IsScreenOpen("MapUI"))
				{
					ScreenManager.Instance.CloseScreen("MapUI");
				}
				UICameraController.Instance.SelectionMade("HOME");
				for (int j = 0; j < this._carItemInstances.Count; j++)
				{
					NGUITools.SetActive(this._carItemInstances[j], false);
				}
				this._carItemInstances.Clear();
				onComplete();
				GameObject gameObject = ScreenManager.Instance.OpenPopup("CarAwardedUI", true);
				if (gameObject != null)
				{
					CarAwardedUI component = gameObject.GetComponent<CarAwardedUI>();
					if (component != null)
					{
						component.SetParams(carInfo.carMetaData);
					}
				}
				global::EB.Sequence.Component.Activate(this.gameObject, "OnCarRewardConfirmed", typeof(SequenceEvent_GameEvent));
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = carInfo.record.recipe.Name.Replace("car_attribute_", string.Empty);
				Telemetry.Event("custom/car_awarded", 1, hashtable);
			}
			ScreenManager.Instance.HideBlockingOperationUI();
		}));
		for (int i = 0; i <= (int)this._mapClass; i++)
		{
			string text = "class_" + (i + 1).ToString();
			global::EB.Debug.Log("unlocking " + text, new object[0]);
			UnlocksManager.Instance.Unlock(text);
		}
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x000636DC File Offset: 0x000618DC
	private void SwapCar(CarDB.Recipe recipe)
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		GameObject gameObject2 = gameObject.GetComponentInChildren<CarEngine>().gameObject;
		CarCreator carCreator = gameObject2.GetComponent<CarCreator>();
		global::UnityEngine.Object @object = Assets.Load(recipe.PrefabPath);
		global::UnityEngine.Object.Destroy(gameObject2);
		gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(@object, gameObject.transform.position, gameObject.transform.rotation);
		gameObject2.transform.parent = gameObject.transform;
		global::EB.Debug.LogWarning("Instantiating new car " + gameObject2.name, new object[0]);
		foreach (MonoBehaviour monoBehaviour in gameObject2.GetComponents<MonoBehaviour>())
		{
			monoBehaviour.enabled = false;
		}
		foreach (MonoBehaviour monoBehaviour2 in gameObject2.GetComponentsInChildren<MonoBehaviour>())
		{
			monoBehaviour2.enabled = false;
		}
		foreach (Renderer renderer in gameObject2.GetComponentsInChildren<Renderer>())
		{
			if (renderer.name.Contains("blur"))
			{
				renderer.enabled = false;
			}
		}
		carCreator = gameObject2.GetComponent<CarCreator>();
		carCreator.BuildVisualUpgrade(recipe, gameObject2, CarDB.ENVIRONMENT_TYPE.GARAGE, false, false);
		gameObject2.GetComponent<CarEngine>().TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
		if (!string.IsNullOrEmpty(recipe.PrestigeCar))
		{
			gameObject2.GetComponent<CarEngineUpgrade>().LoadPrestigeUpgrade(recipe);
		}
		else
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag("Prestige");
			foreach (GameObject gameObject3 in array)
			{
				global::UnityEngine.Object.Destroy(gameObject3);
			}
			gameObject2.GetComponent<CarEngine>().SetupEngineUpgrades(recipe, true);
		}
		LightProbeAnchor.Instance.UpdateLightProbes(gameObject2);
		global::UnityEngine.Object.Destroy(GameObject.Find("Headlight"));
	}

	// Token: 0x04001092 RID: 4242
	public UILabel _flagTitleLabel;

	// Token: 0x04001093 RID: 4243
	public UILabel _descLabel;

	// Token: 0x04001094 RID: 4244
	public GameObject _carItemPrefab;

	// Token: 0x04001095 RID: 4245
	private UIGrid _grid;

	// Token: 0x04001096 RID: 4246
	private UIDraggablePanel _draggablePanel;

	// Token: 0x04001097 RID: 4247
	private GameObject _panel;

	// Token: 0x04001098 RID: 4248
	private Vector3 _panelOrigPos;

	// Token: 0x04001099 RID: 4249
	private bool _repositionNow;

	// Token: 0x0400109A RID: 4250
	private ChooseCarCarItem _selectedCarItem;

	// Token: 0x0400109B RID: 4251
	private Texture2D _checkmarkTexture;

	// Token: 0x0400109C RID: 4252
	private MapManager.Class _mapClass;

	// Token: 0x0400109D RID: 4253
	private BoxCollider _okActiveCollider;

	// Token: 0x0400109E RID: 4254
	private BoxCollider _okInactiveCollider;

	// Token: 0x0400109F RID: 4255
	private GameObject _okButtonActiveBg;

	// Token: 0x040010A0 RID: 4256
	private GameObject _okButtonInactiveBg;

	// Token: 0x040010A1 RID: 4257
	private GameObject _okButtonLabelObj;

	// Token: 0x040010A2 RID: 4258
	private GameObject _okButtonWarningObj;

	// Token: 0x040010A3 RID: 4259
	private List<GameObject> _carItemInstances;

	// Token: 0x040010A4 RID: 4260
	private bool _allowInput = true;
}
