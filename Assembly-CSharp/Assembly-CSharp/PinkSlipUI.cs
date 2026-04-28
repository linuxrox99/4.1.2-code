using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002E4 RID: 740
public class PinkSlipUI : PopupScript
{
	// Token: 0x06001618 RID: 5656 RVA: 0x000905F4 File Offset: 0x0008E7F4
	protected override void OnStart()
	{
		base.OnStart();
		this._timeLabel = Util.GetObjectExactMatch(base.gameObject, "LabelTime").GetComponent<UILabel>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonYes");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnYes;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnNo;
		}
		this._raceId = PinkSlipUI.GetNextPinkSlipRaceId();
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(RaceDB.GetRaceDB(this._raceId).AiCarPrefabName);
		int num = CarStatsDisplayHelper.Instance.GetPI(carMetaData.name, string.Empty, carMetaData.hash);
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(this._raceId);
		if (raceDB.AiCarType == RaceDB.CAR_TYPE.PINK_SLIP_MATCHED)
		{
			this._playerQuarterMileTime = Profile.Instance.Recipe.quartermile;
			int pifromRecipe = CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
			this._bossRecipe = CarDB.GetRecipeForQuarterMile(RaceDB.GetRaceDB(this._raceId).AiCarPrefabName, this._playerQuarterMileTime - 0.5f, this._playerQuarterMileTime - 0.3f, this._playerQuarterMileTime - 0.7f, pifromRecipe + 1);
			num = CarStatsDisplayHelper.Instance.GetPIFromRecipe(this._bossRecipe);
		}
		if (carMetaData != null)
		{
			string text = Localizer.Format("ID_UI_PINK_SLIP_CLASS_" + ((int)RaceDB.GetClass(Profile.Instance.CurrentMapId)).ToString(), new object[] { Hub.Instance.LoginManager.LocalUser.Name });
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text);
			UIUtils.SetLabelContents(base.gameObject, "LabelCarName", carMetaData.friendlyName);
			UIUtils.SetLabelContents(base.gameObject, "PI", num.ToString());
			string text2 = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
		}
		this._raceClass = RaceDB.GetClass(this._raceId);
	}

	// Token: 0x06001619 RID: 5657 RVA: 0x0009083C File Offset: 0x0008EA3C
	protected override void OnUpdate()
	{
		int num = Profile.Instance.GetBossPinkSlipExpiryTime(this._raceClass) - global::EB.Time.Now;
		if (num < 0)
		{
			num = 0;
		}
		string text = Localizer.FormatTime(num, true);
		this._timeLabel.text = text;
	}

	// Token: 0x0600161A RID: 5658 RVA: 0x00090880 File Offset: 0x0008EA80
	private void OnYes(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnPinkSlipOkHit", typeof(SequenceEvent_GameEvent));
		base.ClosePopup();
	}

	// Token: 0x0600161B RID: 5659 RVA: 0x000908B0 File Offset: 0x0008EAB0
	private void OnNo(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnPinkSlipCancelHit", typeof(SequenceEvent_GameEvent));
		base.ClosePopup();
	}

	// Token: 0x0600161C RID: 5660 RVA: 0x000908E0 File Offset: 0x0008EAE0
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
		}
	}

	// Token: 0x0600161D RID: 5661 RVA: 0x00090924 File Offset: 0x0008EB24
	protected override void OnBackClicked()
	{
		if (!this._disableBackButton)
		{
			this.OnNo(null);
		}
	}

	// Token: 0x0600161E RID: 5662 RVA: 0x00090938 File Offset: 0x0008EB38
	protected override void OnClose()
	{
		if (ScreenManager.Instance.IsScreenOpen("MapUI"))
		{
			MapManager.Class @class = MapManager.GetClass(this._raceId);
			if (!Profile.Instance.IsRaceWon(this._raceId) && global::EB.Time.Now < Profile.Instance.GetBossPinkSlipExpiryTime(@class) && !MapManager.Instance.IsMapIDEnabled(this._raceId))
			{
				MapDBObject.MapInfo currentMapInfo = MapUI.Instance.CurrentMapInfo;
				MapManager.Instance.EnableMapID(this._raceId, true);
				MapManager.Instance.ShowOnMap(this._raceId);
				MapIcon componentInChildren = MapManager.Instance.FindChild(this._raceId).GetComponentInChildren<MapIcon>();
				componentInChildren.Initialize();
				MapUI.Instance.GetCurrentRace(currentMapInfo, null);
			}
		}
		base.OnClose();
	}

	// Token: 0x0600161F RID: 5663 RVA: 0x00090A00 File Offset: 0x0008EC00
	public static string GetNextPinkSlipRaceId()
	{
		string text = string.Empty;
		if (Profile.Instance != null && TutorialManager.Instance != null)
		{
			if (Profile.Instance.IsRaceWon("a_story_09"))
			{
				text = "a_boss_pink_slip_02";
			}
			else if (Profile.Instance.IsRaceWon("b_story_09"))
			{
				text = "a_boss_pink_slip_01";
			}
			else if (Profile.Instance.IsRaceWon("c_story_09"))
			{
				text = "b_boss_pink_slip_01";
			}
			else if (Profile.Instance.IsRaceWon("d_story_09"))
			{
				text = "c_boss_pink_slip_01";
			}
			else if (Profile.Instance.IsRaceWon("e_story_09"))
			{
				text = "d_boss_pink_slip_01";
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			global::EB.Debug.LogWarning("Next Pink Slip RaceID is not defined.", new object[0]);
		}
		return text;
	}

	// Token: 0x0400160E RID: 5646
	private UILabel _timeLabel;

	// Token: 0x0400160F RID: 5647
	private MapManager.Class _raceClass;

	// Token: 0x04001610 RID: 5648
	private string _raceId;

	// Token: 0x04001611 RID: 5649
	private CarDB.Recipe _bossRecipe;

	// Token: 0x04001612 RID: 5650
	private float _playerQuarterMileTime;
}
