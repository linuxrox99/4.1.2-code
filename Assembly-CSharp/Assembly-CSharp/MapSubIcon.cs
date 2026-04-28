using System;
using EB;
using UnityEngine;

// Token: 0x020002BB RID: 699
public class MapSubIcon : MonoBehaviour
{
	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x06001407 RID: 5127 RVA: 0x0007CA88 File Offset: 0x0007AC88
	public bool IsSelected
	{
		get
		{
			return this._isSelected;
		}
	}

	// Token: 0x170002D9 RID: 729
	// (get) Token: 0x06001408 RID: 5128 RVA: 0x0007CA90 File Offset: 0x0007AC90
	// (set) Token: 0x06001409 RID: 5129 RVA: 0x0007CA98 File Offset: 0x0007AC98
	public bool ToggleEnabled
	{
		get
		{
			return this._enabled;
		}
		set
		{
			this._enabled = value;
			base.collider.enabled = this._enabled;
			this.ToggleColors(this._enabled);
		}
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x0007CACC File Offset: 0x0007ACCC
	private void Awake()
	{
		this._parentMapIcon = Util.FindComponent<MapIcon>(base.transform.parent.gameObject);
		this._panel = base.gameObject.GetComponent<UIPanel>();
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x0007CB08 File Offset: 0x0007AD08
	private void Start()
	{
		this.Setup();
	}

	// Token: 0x0600140C RID: 5132 RVA: 0x0007CB10 File Offset: 0x0007AD10
	private void Setup()
	{
		this._raceInfo = MapManager.Instance.MapDB.GetMapInfo(this._parentMapIcon.Parent._mapId);
		this._raceTypeLbl.text = ((this._raceType != RaceDB.RACE_TYPE.DRAG) ? "ID_UI_MAP_TITLE_DRIFT" : "ID_UI_MAP_TITLE_DRAG");
		this._positionAnim = Util.FindComponent<TweenPosition>(base.gameObject);
		this._raceTypeAlphaAnim = Util.FindComponent<TweenAlpha>(this._raceTypeLbl.gameObject);
		this._raceProgressAlphaAnim = Util.FindComponent<TweenAlpha>(this._raceProgressLbl.gameObject);
		if (this._raceInfo.raceType == MapDBObject.RaceType.Ladder)
		{
			this.SetProgress();
		}
		else
		{
			NGUITools.SetActive(this._raceProgressLbl.gameObject, false);
		}
		this.ToggleColors(this._isSelected);
		this._setupDone = true;
	}

	// Token: 0x0600140D RID: 5133 RVA: 0x0007CBE4 File Offset: 0x0007ADE4
	public void SetClassColor(Color color)
	{
		this._classColor = color;
		this._raceTypeLbl.color = this._classColor;
		this._progressBar.color = this._classColor;
		this._glow.color = this._classColor;
	}

	// Token: 0x0600140E RID: 5134 RVA: 0x0007CC2C File Offset: 0x0007AE2C
	public void ToggleColors(bool selected)
	{
		this._background.color = ((!selected) ? this._defaultBackgroundColor : this._classColor);
		this._icon.color = ((!selected) ? this._classColor : Color.black);
		this._glow.alpha = ((!selected) ? 0f : 1f);
		float num = ((!selected) ? 0.5f : 1f);
		if (this._panel != null)
		{
			this._panel.alpha = num;
		}
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x0007CCD0 File Offset: 0x0007AED0
	public void DoAnimations(bool isOpening)
	{
		if (!this._setupDone)
		{
			this.Setup();
		}
		this._positionAnim.Play(isOpening);
		this._raceTypeAlphaAnim.Play(isOpening);
		this._raceProgressAlphaAnim.Play(isOpening);
	}

	// Token: 0x06001410 RID: 5136 RVA: 0x0007CD14 File Offset: 0x0007AF14
	public void SetProgress()
	{
		float num = 0f;
		float num2 = 0f;
		foreach (string text in this._raceInfo.raceIDList)
		{
			if (text.Contains(this._raceType.ToString().ToLower()))
			{
				if (Profile.Instance.IsRaceWon(text))
				{
					num2 += 1f;
				}
				num += 1f;
			}
		}
		float num3 = ((num != 0f) ? (num2 / num) : 0f);
		this._progressBar.fillAmount = num3;
		this._raceProgressLbl.text = Localizer.Format("ID_UI_MAP_REGION_PROGRESS", new object[] { Mathf.RoundToInt(num3 * 100f) });
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x0007CE20 File Offset: 0x0007B020
	public bool IsUnlocked()
	{
		string text = string.Empty;
		if (this._parentMapIcon._thisRaceMode == RaceDB.RACE_MODE.LADDER)
		{
			text = "tutorial_" + this._raceType.ToString().ToLower() + "_ladder";
		}
		else if (this._parentMapIcon._thisRaceMode == RaceDB.RACE_MODE.CHALLENGE)
		{
			text = "tutorial_challenges";
		}
		return !string.IsNullOrEmpty(text) && UnlocksManager.Instance.IsUnlocked(text);
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x0007CEA0 File Offset: 0x0007B0A0
	public void OnSubIconClicked(GameObject selectedIcon, bool updateInfoPanel = true)
	{
		if (this._parentMapIcon == null || this._parentMapIcon.SubIcons == null)
		{
			return;
		}
		this._isSelected = selectedIcon == base.gameObject;
		if (TutorialManager.Instance.IsTutorialCompleted())
		{
			if (!this.IsUnlocked())
			{
				this.ToggleEnabled = false;
				return;
			}
			this.ToggleEnabled = true;
		}
		else
		{
			this.ToggleColors(this._isSelected);
		}
		if (this._isSelected)
		{
			if (updateInfoPanel)
			{
				MapUI.Instance.UpdateInfoPanel(this._raceInfo, this);
			}
			foreach (MapSubIcon mapSubIcon in this._parentMapIcon.SubIcons)
			{
				if (mapSubIcon != this)
				{
					mapSubIcon.ToggleColors(false);
				}
			}
		}
	}

	// Token: 0x04001436 RID: 5174
	public RaceDB.RACE_TYPE _raceType;

	// Token: 0x04001437 RID: 5175
	public Color _classColor;

	// Token: 0x04001438 RID: 5176
	public Color _defaultBackgroundColor;

	// Token: 0x04001439 RID: 5177
	private MapIcon _parentMapIcon;

	// Token: 0x0400143A RID: 5178
	public UISprite _background;

	// Token: 0x0400143B RID: 5179
	public UISprite _icon;

	// Token: 0x0400143C RID: 5180
	public UISprite _glow;

	// Token: 0x0400143D RID: 5181
	public UILabel _raceTypeLbl;

	// Token: 0x0400143E RID: 5182
	public UILabel _raceProgressLbl;

	// Token: 0x0400143F RID: 5183
	public UIFilledSprite _progressBar;

	// Token: 0x04001440 RID: 5184
	private UIPanel _panel;

	// Token: 0x04001441 RID: 5185
	private TweenPosition _positionAnim;

	// Token: 0x04001442 RID: 5186
	private TweenAlpha _raceTypeAlphaAnim;

	// Token: 0x04001443 RID: 5187
	private TweenAlpha _raceProgressAlphaAnim;

	// Token: 0x04001444 RID: 5188
	private bool _isSelected;

	// Token: 0x04001445 RID: 5189
	private bool _enabled = true;

	// Token: 0x04001446 RID: 5190
	private bool _setupDone;

	// Token: 0x04001447 RID: 5191
	public MapDBObject.MapInfo _raceInfo;
}
