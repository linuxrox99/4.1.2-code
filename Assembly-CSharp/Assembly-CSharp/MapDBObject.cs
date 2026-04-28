using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001BF RID: 447
public class MapDBObject : MonoBehaviour
{
	// Token: 0x06000AB3 RID: 2739 RVA: 0x0004287C File Offset: 0x00040A7C
	private void Awake()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapInfoList)
		{
			if (mapInfo.mapId.Contains("\r"))
			{
				global::EB.Debug.LogWarning("bad character in mapId", new object[0]);
				mapInfo.mapId = RaceDB.SanitizeRaceId(mapInfo.mapId);
			}
		}
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x00042914 File Offset: 0x00040B14
	public void RefreshMapInfo()
	{
		List<MapDBObject.MapInfo> list = new List<MapDBObject.MapInfo>(this._mapInfoList);
		this.positions.Clear();
		int count = this._mapInfoList.Count;
		for (int i = 0; i < count; i++)
		{
			this.positions.Add(this._mapInfoList[0].mapId, this._mapInfoList[0].mapElement.transform.rotation);
			this.RemoveMapInfo(this._mapInfoList[0]);
		}
		foreach (MapDBObject.MapInfo mapInfo in list)
		{
			this.AddMapInfo(mapInfo);
		}
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x000429FC File Offset: 0x00040BFC
	public bool AddMapInfo(MapDBObject.MapInfo mapInfoTmp)
	{
		int hash = mapInfoTmp.Hash;
		if (!this.DBContainsKey(hash))
		{
			GameObject gameObject = (GameObject)Assets.Load("Map/MapElement");
			global::EB.Debug.LogIf(gameObject == null, "MapDBObject: Didnt load MapElement", new object[0]);
			GameObject gameObject2;
			if (this.positions.ContainsKey(mapInfoTmp.mapId))
			{
				gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(gameObject, mapInfoTmp.coordinates, (Quaternion)this.positions[mapInfoTmp.mapId]);
			}
			else
			{
				gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(gameObject, mapInfoTmp.coordinates, Quaternion.identity);
			}
			global::EB.Debug.LogIf(gameObject2 == null, "MapDBObject: mapElement didnt instantiate!", new object[0]);
			gameObject2.GetComponent<MapElement>()._mapId = mapInfoTmp.mapId;
			gameObject2.transform.parent = base.transform;
			gameObject2.name = mapInfoTmp.mapId;
			gameObject2.GetComponent<MapElement>().CountsForProgress = mapInfoTmp.countsForProgress;
			mapInfoTmp.mapElement = gameObject2;
			this._mapInfoList.Add(mapInfoTmp);
			this.UpdateIcon(mapInfoTmp.icon, mapInfoTmp.mapId);
			return true;
		}
		return false;
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x00042B20 File Offset: 0x00040D20
	public bool RemoveMapInfo(MapDBObject.MapInfo mapInfoTmp)
	{
		bool flag;
		try
		{
			int hash = mapInfoTmp.Hash;
			global::UnityEngine.Object.Destroy(this.GetMapInfoByHash(hash).mapElement);
			this._mapInfoList.Remove(mapInfoTmp);
			flag = true;
		}
		catch
		{
			global::EB.Debug.LogError("Trying to Remove MapInfo which is not in the DB", new object[0]);
			flag = false;
		}
		return flag;
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x00042B98 File Offset: 0x00040D98
	public void UpdateIcon(GameObject icon, string mId)
	{
		int num = MapDBObject.MapInfo.CalculateHash(mId);
		global::EB.Debug.LogIf(!this.DBContainsKey(num), "Trying to update an ICON on a MapInfo which doesnt Exist!", new object[0]);
		MapDBObject.MapInfo mapInfoByHash = this.GetMapInfoByHash(num);
		if (mapInfoByHash == null)
		{
			global::EB.Debug.LogError(mId, new object[0]);
		}
		global::EB.Debug.LogIf(mapInfoByHash.mapElement.transform.childCount > 1, "Map Element can have only 1 child. Do not add children manually!", new object[0]);
		foreach (object obj in mapInfoByHash.mapElement.transform)
		{
			Transform transform = (Transform)obj;
			global::UnityEngine.Object.Destroy(transform.gameObject);
		}
		if (icon == null)
		{
			icon = (GameObject)Assets.Load("Map/MapSphere");
			global::EB.Debug.LogIf(icon == null, "Couldn't find prefab for default Icon Map/MapSphere", new object[0]);
			mapInfoByHash.icon = icon;
		}
		GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(icon, mapInfoByHash.mapElement.transform.position, Quaternion.identity);
		global::EB.Debug.LogIf(gameObject == null, "Icon in MapDBObject is null", new object[0]);
		gameObject.transform.parent = mapInfoByHash.mapElement.transform;
	}

	// Token: 0x06000AB8 RID: 2744 RVA: 0x00042D00 File Offset: 0x00040F00
	public MapDBObject.MapInfo GetMapInfo(string mapId)
	{
		int num = MapDBObject.MapInfo.CalculateHash(mapId);
		return this.GetMapInfoByHash(num);
	}

	// Token: 0x06000AB9 RID: 2745 RVA: 0x00042D1C File Offset: 0x00040F1C
	public MapDBObject.MapInfo GetMapInfoByHash(int hash)
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapInfoList)
		{
			if (hash == mapInfo.Hash)
			{
				return mapInfo;
			}
		}
		return null;
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x00042D94 File Offset: 0x00040F94
	public bool DBContainsKey(int hash)
	{
		return this.GetMapInfoByHash(hash) != null;
	}

	// Token: 0x04000A9A RID: 2714
	private const string _mapElementPath = "Map/MapElement";

	// Token: 0x04000A9B RID: 2715
	private Hashtable positions = new Hashtable();

	// Token: 0x04000A9C RID: 2716
	[HideInInspector]
	public List<MapDBObject.MapInfo> _mapInfoList = new List<MapDBObject.MapInfo>();

	// Token: 0x020001C0 RID: 448
	[global::EB.Serializable]
	[global::System.Serializable]
	public enum RaceType
	{
		// Token: 0x04000A9E RID: 2718
		Ladder,
		// Token: 0x04000A9F RID: 2719
		Story,
		// Token: 0x04000AA0 RID: 2720
		Challenge,
		// Token: 0x04000AA1 RID: 2721
		LimitedTime,
		// Token: 0x04000AA2 RID: 2722
		DailyRace,
		// Token: 0x04000AA3 RID: 2723
		Manufacturer,
		// Token: 0x04000AA4 RID: 2724
		K_UNKNOWN,
		// Token: 0x04000AA5 RID: 2725
		OnlineRace,
		// Token: 0x04000AA6 RID: 2726
		NonRaceExternalLink,
		// Token: 0x04000AA7 RID: 2727
		TestTrack,
		// Token: 0x04000AA8 RID: 2728
		RaceWars,
		// Token: 0x04000AA9 RID: 2729
		Underground
	}

	// Token: 0x020001C1 RID: 449
	[global::EB.Serializable]
	[global::System.Serializable]
	public class MapInfo
	{
		// Token: 0x06000ABB RID: 2747 RVA: 0x00042DA4 File Offset: 0x00040FA4
		public MapInfo()
		{
			this.Init();
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00042DB4 File Offset: 0x00040FB4
		public void Init()
		{
			this.mapId = string.Empty;
			this.description = string.Empty;
			this.coordinates = Vector3.zero;
			this.raceType = MapDBObject.RaceType.K_UNKNOWN;
			this.raceIDList = new List<string>();
			this._hash = 0;
			this._unparsedRaceList = "\n";
			this.countsForProgress = true;
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00042E10 File Offset: 0x00041010
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = MapDBObject.MapInfo.CalculateHash(this.mapId);
				}
				return this._hash;
			}
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00042E40 File Offset: 0x00041040
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00042E48 File Offset: 0x00041048
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00042E58 File Offset: 0x00041058
		public void ResetMapId()
		{
			this.mapId = string.Empty;
			this._hash = 0;
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00042E6C File Offset: 0x0004106C
		public static int CalculateHash(string id)
		{
			return global::EB.Hash.StringHash(id);
		}

		// Token: 0x04000AAA RID: 2730
		public string mapId;

		// Token: 0x04000AAB RID: 2731
		public string description;

		// Token: 0x04000AAC RID: 2732
		public Vector3 coordinates;

		// Token: 0x04000AAD RID: 2733
		public GameObject icon;

		// Token: 0x04000AAE RID: 2734
		public MapDBObject.RaceType raceType;

		// Token: 0x04000AAF RID: 2735
		public List<string> raceIDList;

		// Token: 0x04000AB0 RID: 2736
		public bool countsForProgress;

		// Token: 0x04000AB1 RID: 2737
		public GameObject mapElement;

		// Token: 0x04000AB2 RID: 2738
		[SerializeField]
		private int _hash;

		// Token: 0x04000AB3 RID: 2739
		[SerializeField]
		public string _unparsedRaceList;
	}
}
