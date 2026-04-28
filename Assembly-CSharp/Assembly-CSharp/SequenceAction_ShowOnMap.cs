using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000102 RID: 258
[MenuItem(Path = "Actions/Show On Map")]
public class SequenceAction_ShowOnMap : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000660 RID: 1632 RVA: 0x00027404 File Offset: 0x00025604
	[Entry]
	public void ShowOnMap()
	{
		if (this.MapID == null)
		{
			Debug.LogError("MapID: " + this.MapID + " not found.", new object[0]);
		}
		else
		{
			Tuning.MapIconToggle[] mapIconToggles = Tuning.Instance.MapIconToggles;
			int i = 0;
			while (i < mapIconToggles.Length)
			{
				Tuning.MapIconToggle mapIconToggle = mapIconToggles[i];
				if (this.MapID.Equals(mapIconToggle.MapID))
				{
					if (mapIconToggle.USA_Only && !global::EB.Version.IsCountryUS())
					{
						this.ToggleMapIcon(this.MapID, false);
						this.Finished.Invoke();
						return;
					}
					if (mapIconToggle.IsActive)
					{
						this.ToggleMapIcon(this.MapID, true);
						this.Finished.Invoke();
						return;
					}
					this.ToggleMapIcon(this.MapID, false);
					this.Finished.Invoke();
					return;
				}
				else
				{
					i++;
				}
			}
			if (RaceDB.GetRaceMode(this.MapID) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
			{
				MapDBObject.MapInfo mapInfo = null;
				if (MapManager.Instance != null)
				{
					mapInfo = MapManager.Instance.MapDB.GetMapInfo(this.MapID);
				}
				if (mapInfo != null && mapInfo.raceIDList.Count > 0 && RaceDB.GetRaceMode(mapInfo.raceIDList[0]) == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
				{
					if (mapInfo.raceIDList.Count > 1)
					{
						Debug.LogError("More than one pink slip race exist for the race class: " + MapManager.GetClass(this.MapID), new object[0]);
						return;
					}
					MapManager.Class @class = MapManager.GetClass(this.MapID);
					if (!Profile.Instance.IsRaceWon(mapInfo.raceIDList[0]) && Time.Now < Profile.Instance.GetBossPinkSlipExpiryTime(@class))
					{
						this.ToggleMapIcon(this.MapID, true);
					}
					else
					{
						this.ToggleMapIcon(this.MapID, false);
					}
				}
			}
			else if (RaceDB.GetRaceMode(this.MapID) == RaceDB.RACE_MODE.DAILY)
			{
				MapDBObject.MapInfo mapInfo2 = null;
				if (MapManager.Instance != null)
				{
					mapInfo2 = MapManager.Instance.MapDB.GetMapInfo(this.MapID);
				}
				if (mapInfo2 != null && mapInfo2.raceIDList.Count > 0 && RaceDB.GetRaceMode(mapInfo2.raceIDList[0]) == RaceDB.RACE_MODE.DAILY)
				{
					this.ToggleMapIcon(this.MapID, DailyRaceManager.Instance.ShowDailyRaceIcon(this.MapID));
				}
			}
			else if (MapManager.Instance != null && MapManager.Instance.IsMapIDComplete(this.MapID))
			{
				this.ToggleMapIcon(this.MapID, true);
			}
			else
			{
				this.ToggleMapIcon(this.MapID, true);
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x000276C4 File Offset: 0x000258C4
	private void ToggleMapIcon(string mapId, bool enable)
	{
		if (MapManager.Instance != null)
		{
			MapManager.Instance.EnableMapID(mapId, enable);
			if (enable)
			{
				MapManager.Instance.ShowOnMap(mapId);
			}
			else
			{
				MapManager.Instance.HideOnMap(mapId);
			}
		}
	}

	// Token: 0x040005E8 RID: 1512
	[Property]
	public string MapID = string.Empty;

	// Token: 0x040005E9 RID: 1513
	[Trigger]
	public Trigger Finished = new Trigger();
}
