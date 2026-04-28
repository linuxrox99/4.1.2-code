using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000355 RID: 853
public class ScrollListItemRaceWars : MonoBehaviour
{
	// Token: 0x06001A38 RID: 6712 RVA: 0x000B4110 File Offset: 0x000B2310
	private void Awake()
	{
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		this._uiCallback = base.gameObject.GetComponent<UICallback>();
		this._eliteBadgeTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "eliteCarTexture"));
		this._frameTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "frameTexture"));
		this._carTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "carTexture"));
		this._bonusIcon = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "Bonus_Icon"));
		this._piLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "PI_Label"));
		this._dragIcon = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "Drag_Icon"));
		this._driftIcon = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "Drift_Icon"));
		this._dragContents = Util.FindComponent<UIDragPanelContents>(base.gameObject);
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
		base.transform.localScale = new Vector3(this.imageDimensions.x, this.imageDimensions.y, 1f);
		this._boxCollider.size = this.imageDimensions;
		this._frameTexturePath = "ui_misc/Racewars_car_frame";
		TexturePoolManager.Instance.LoadTexture(this._frameTexturePath, this, new global::EB.Action<Texture2D>(this.OnFrameTexureLoaded));
		this._eliteBadgeTexturePath = "ui_misc/Elite_badge";
	}

	// Token: 0x06001A39 RID: 6713 RVA: 0x000B42A0 File Offset: 0x000B24A0
	private void Start()
	{
		this.parentScreen = ScreenManager.Instance.FindScreen("RaceWarsChallengePopupUI", true).gameObject.GetComponent<RaceWarsChallengePopupUI>();
		this.SetClickedCallback();
		if (this._piLabel != null)
		{
			this._piLabel.text = this._myPI.ToString();
		}
	}

	// Token: 0x06001A3A RID: 6714 RVA: 0x000B42FC File Offset: 0x000B24FC
	public void ToggleIcons()
	{
		if (this._myType == ScrollListItemRaceWars.ITEM_TYPE.OPPONENT && this._opponentInfo != null)
		{
			if (this._opponentInfo.doubleNOS)
			{
				NGUITools.SetActive(this._bonusIcon.gameObject, true);
			}
			if (this._opponentInfo.raceType == RaceDB.RACE_TYPE.DRAG)
			{
				NGUITools.SetActive(this._dragIcon.gameObject, true);
			}
			else if (this._opponentInfo.raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				NGUITools.SetActive(this._driftIcon.gameObject, true);
			}
		}
	}

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x06001A3B RID: 6715 RVA: 0x000B4388 File Offset: 0x000B2588
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._boxCollider.size.x, this._boxCollider.size.y);
		}
	}

	// Token: 0x06001A3C RID: 6716 RVA: 0x000B43C0 File Offset: 0x000B25C0
	public void SetParameters(ScrollListItemRaceWars.ITEM_TYPE carType, string userTexturePath, string textureName)
	{
		this._myType = carType;
		this._userTexturePath = userTexturePath;
		this._stockTexturePath = "ui_thumbnails/" + textureName;
		NGUITools.SetActive(this._eliteBadgeTexture.gameObject, false);
	}

	// Token: 0x06001A3D RID: 6717 RVA: 0x000B4400 File Offset: 0x000B2600
	public void LoadTextures()
	{
		this._eliteTexturePath = "ui_elite_thumbnails/" + this._myCarRecord.recipe.Name;
		if (this._myCarRecord.recipe.IsEliteCar())
		{
			TexturePoolManager.Instance.LoadTexture(this._eliteTexturePath, this, new global::EB.Action<Texture2D>(this.OnEliteCarTextureLoaded));
			if (this._myCarRecord.recipe.IsCurrentlyElite())
			{
				NGUITools.SetActive(this._eliteBadgeTexture.gameObject, true);
				TexturePoolManager.Instance.LoadTexture(this._eliteBadgeTexturePath, this, new global::EB.Action<Texture2D>(this.OnEliteBadgeTexureLoaded));
			}
		}
		else if (this._myType == ScrollListItemRaceWars.ITEM_TYPE.MYCAR || this._myType == ScrollListItemRaceWars.ITEM_TYPE.OPPONENT)
		{
			TexturePoolManager.Instance.LoadTexture(this._userTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserTextureLoaded));
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._stockTexturePath, this, new global::EB.Action<Texture2D>(this.OnStockTextureLoaded));
		}
	}

	// Token: 0x06001A3E RID: 6718 RVA: 0x000B4500 File Offset: 0x000B2700
	private void SetClickedCallback()
	{
		if (this._uiCallback != null)
		{
			this._uiCallback.Target = this.parentScreen;
			this._uiCallback.Method = "OnCarClicked";
		}
	}

	// Token: 0x06001A3F RID: 6719 RVA: 0x000B4540 File Offset: 0x000B2740
	private void OnDrag(Vector2 delta)
	{
		this._dragging = true;
	}

	// Token: 0x06001A40 RID: 6720 RVA: 0x000B454C File Offset: 0x000B274C
	private void OnPress(bool down)
	{
		if (!down && this._dragging)
		{
			this._dragging = false;
			this.parentScreen.SendMessage("OnDrag");
		}
	}

	// Token: 0x06001A41 RID: 6721 RVA: 0x000B4584 File Offset: 0x000B2784
	private void OnFrameTexureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._frameTexture.mainTexture = texture;
			this._frameTexture.MakePixelPerfect();
			this._loadedTextures.Add(this._frameTexturePath);
		}
	}

	// Token: 0x06001A42 RID: 6722 RVA: 0x000B45C8 File Offset: 0x000B27C8
	private void OnEliteCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._carTexture.mainTexture = texture;
			this._carTexture.MakePixelPerfect();
			this._carTexture.GetComponent<TextureFade>().SetTexture(this._carTexture);
			this._loadedTextures.Add(this._eliteTexturePath);
		}
	}

	// Token: 0x06001A43 RID: 6723 RVA: 0x000B4620 File Offset: 0x000B2820
	private void OnEliteBadgeTexureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._eliteBadgeTexture.mainTexture = texture;
			this._loadedTextures.Add(this._eliteBadgeTexturePath);
		}
	}

	// Token: 0x06001A44 RID: 6724 RVA: 0x000B464C File Offset: 0x000B284C
	private void OnUserTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._carTexture.mainTexture = texture;
			this._carTexture.GetComponent<TextureFade>().SetTexture(this._carTexture);
			this._loadedTextures.Add(this._userTexturePath);
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._stockTexturePath, this, new global::EB.Action<Texture2D>(this.OnStockTextureLoaded));
		}
	}

	// Token: 0x06001A45 RID: 6725 RVA: 0x000B46BC File Offset: 0x000B28BC
	private void OnStockTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._carTexture.mainTexture = texture;
			this._carTexture.MakePixelPerfect();
			this._carTexture.GetComponent<TextureFade>().SetTexture(this._carTexture);
			this._loadedTextures.Add(this._stockTexturePath);
		}
	}

	// Token: 0x06001A46 RID: 6726 RVA: 0x000B4714 File Offset: 0x000B2914
	private void OnDestroy()
	{
		foreach (string text in this._loadedTextures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x04001B13 RID: 6931
	private BoxCollider _boxCollider;

	// Token: 0x04001B14 RID: 6932
	private UICallback _uiCallback;

	// Token: 0x04001B15 RID: 6933
	private UITexture _carTexture;

	// Token: 0x04001B16 RID: 6934
	private UITexture _difficultyIcon;

	// Token: 0x04001B17 RID: 6935
	private UITexture _frameTexture;

	// Token: 0x04001B18 RID: 6936
	private UITexture _eliteBadgeTexture;

	// Token: 0x04001B19 RID: 6937
	private UILabel _piLabel;

	// Token: 0x04001B1A RID: 6938
	private UIDragPanelContents _dragContents;

	// Token: 0x04001B1B RID: 6939
	private UISprite _dragIcon;

	// Token: 0x04001B1C RID: 6940
	private UISprite _driftIcon;

	// Token: 0x04001B1D RID: 6941
	private UISprite _bonusIcon;

	// Token: 0x04001B1E RID: 6942
	private Vector2 imageDimensions = new Vector2(256f, 128f);

	// Token: 0x04001B1F RID: 6943
	private string _frameTexturePath;

	// Token: 0x04001B20 RID: 6944
	private string _userTexturePath;

	// Token: 0x04001B21 RID: 6945
	private string _stockTexturePath;

	// Token: 0x04001B22 RID: 6946
	private string _eliteTexturePath;

	// Token: 0x04001B23 RID: 6947
	private string _eliteBadgeTexturePath;

	// Token: 0x04001B24 RID: 6948
	public int _myPI;

	// Token: 0x04001B25 RID: 6949
	public int _myIndex;

	// Token: 0x04001B26 RID: 6950
	public string _myName = string.Empty;

	// Token: 0x04001B27 RID: 6951
	public CarManager.CarRecord _myCarRecord;

	// Token: 0x04001B28 RID: 6952
	public RaceWarsManager.RaceWarsOpponent _opponentInfo;

	// Token: 0x04001B29 RID: 6953
	public ScrollListItemRaceWars.ITEM_TYPE _myType;

	// Token: 0x04001B2A RID: 6954
	private RaceWarsChallengePopupUI parentScreen;

	// Token: 0x04001B2B RID: 6955
	private bool _dragging;

	// Token: 0x04001B2C RID: 6956
	private List<string> _loadedTextures = new List<string>();

	// Token: 0x02000356 RID: 854
	public enum ITEM_TYPE
	{
		// Token: 0x04001B2E RID: 6958
		OPPONENT,
		// Token: 0x04001B2F RID: 6959
		MYCAR
	}
}
