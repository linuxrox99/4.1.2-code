using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200026C RID: 620
public class ClassUnlockUI : PopupScript
{
	// Token: 0x060010B7 RID: 4279 RVA: 0x00063904 File Offset: 0x00061B04
	private void Awake()
	{
		this.panel = Util.GetObjectExactMatch(base.gameObject, "Draggable Panel");
		this.grid = Util.GetObjectExactMatch(base.gameObject, "Grid").GetComponent<UIGrid>();
		this._repositionNow = false;
		this._draggablePanel = Util.FindComponent<UIDraggablePanel>(this.panel);
		this._panelOrigPos = this.panel.transform.localPosition;
		switch (Profile.Instance.GetLastCompletedStoryClass())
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
		}
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x000639D4 File Offset: 0x00061BD4
	protected override void OnStart()
	{
		base.OnStart();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonYes");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnYes;
		}
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x00063A20 File Offset: 0x00061C20
	public void SetParams(CarClass.CAR_CLASS carClass)
	{
		this.Init(carClass);
		this._draggablePanel.transform.localPosition += new Vector3(1000f, 0f, 0f);
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x00063A64 File Offset: 0x00061C64
	protected override void OnUpdate()
	{
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x00063A68 File Offset: 0x00061C68
	private void Update()
	{
		if (this._repositionNow)
		{
			this._repositionNow = false;
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.panel, "Label");
			NGUITools.SetActive(objectExactMatch, true);
			float y = this.InitialGridPosition.y;
			BoxCollider component = this.panel.GetComponent<BoxCollider>();
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(this.panel.transform);
			component.center = new Vector3(bounds.center.x, bounds.center.y, 0f);
			base.transform.localPosition = new Vector3(22f, 0f, 0f);
			this.EnterAnimation();
		}
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x00063B20 File Offset: 0x00061D20
	private void EnterAnimation()
	{
		this._draggablePanel.enabled = false;
		this.panel.transform.localPosition += new Vector3(1500f, 0f, 0f);
		AnimatePosition.Do(this.panel, EZAnimation.ANIM_MODE.FromTo, this._panelOrigPos, new EZAnimation.Interpolator(EZAnimation.expInOut), 1f, 0f, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._draggablePanel.enabled = true;
			this.panel.transform.localPosition = this._panelOrigPos;
		}));
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x00063BA4 File Offset: 0x00061DA4
	private void OnYes(GameObject caller)
	{
		base.ClosePopup();
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x00063BAC File Offset: 0x00061DAC
	private void OnOk(GameObject caller)
	{
		base.ClosePopup();
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x00063BB4 File Offset: 0x00061DB4
	public static int SortByPriority(MyCarsCarItem.MyCarInfo a, MyCarsCarItem.MyCarInfo b)
	{
		return a.carMetaData.sortPriority - b.carMetaData.sortPriority;
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x00063BD0 File Offset: 0x00061DD0
	public void Init(CarClass.CAR_CLASS carClass)
	{
		this.label.text = ((int)(carClass + 1)).ToString();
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
		bool showDefaultCarAsOwned = Tuning.Instance.ShowDefaultCarAsOwned;
		List<CarDB.CarMetaData> carDataForClass = CarDB.GetCarDataForClass(carClass);
		for (int i = 0; i < carDataForClass.Count; i++)
		{
			MyCarsCarItem.MyCarInfo myCarInfo = new MyCarsCarItem.MyCarInfo();
			myCarInfo.carMetaData = carDataForClass[i];
			if (!myCarInfo.carMetaData.isHidden)
			{
				if (UnlocksManager.Instance.IsUnlocked(myCarInfo.carMetaData.name))
				{
					list.Add(myCarInfo);
					num2++;
				}
			}
		}
		list.Sort(new Comparison<MyCarsCarItem.MyCarInfo>(ClassUnlockUI.SortByPriority));
		for (int j = 0; j < list.Count; j++)
		{
			this.CreateItem(j, list[j]);
		}
		this.grid.Reposition();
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
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x00063EA4 File Offset: 0x000620A4
	private void CreateItem(int counter, MyCarsCarItem.MyCarInfo info)
	{
		GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, this.carItemPrefab);
		gameObject.name = string.Format("MyCar_CarItem[{0}]", counter + 1);
		gameObject.transform.localPosition = Vector3.back * 5f;
		ClassUnlockCarItem component = gameObject.GetComponent<ClassUnlockCarItem>();
		if (component != null)
		{
			component.Init(info.carMetaData);
		}
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x00063F1C File Offset: 0x0006211C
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

	// Token: 0x040010A5 RID: 4261
	public UILabel label;

	// Token: 0x040010A6 RID: 4262
	private bool _repositionNow;

	// Token: 0x040010A7 RID: 4263
	public UIDraggablePanel _draggablePanel;

	// Token: 0x040010A8 RID: 4264
	private GameObject panel;

	// Token: 0x040010A9 RID: 4265
	private UIGrid grid;

	// Token: 0x040010AA RID: 4266
	public Vector2 InitialGridPosition = new Vector2(0f, 0f);

	// Token: 0x040010AB RID: 4267
	private Vector3 _panelOrigPos;

	// Token: 0x040010AC RID: 4268
	public GameObject carItemPrefab;
}
