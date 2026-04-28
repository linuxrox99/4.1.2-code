using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001B0 RID: 432
public class TrackGenerator : MonoBehaviour
{
	// Token: 0x060009DD RID: 2525 RVA: 0x0003972C File Offset: 0x0003792C
	public void Start()
	{
		RaceManager.Instance.TrackGenerator = this;
		DirectorInformation.Paused = false;
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (raceDB != null && raceDB.RaceType != RaceDB.RACE_TYPE.SPEED_TRAP && raceDB.RaceType != RaceDB.RACE_TYPE.LAP)
		{
			foreach (TrackPieceData trackPieceData in this._trackPieces)
			{
				if (trackPieceData.gameObject != null)
				{
					GameObject @object = Util.GetObject(trackPieceData.gameObject, "VFX");
					if (@object != null)
					{
						bool flag = raceDB.RaceType != RaceDB.RACE_TYPE.HEIST;
						foreach (object obj in @object.transform)
						{
							Transform transform = (Transform)obj;
							if (transform.name.Contains("crowd"))
							{
								Util.SetActiveRecursive(transform.gameObject, flag);
							}
						}
					}
				}
			}
		}
		this._heistGateTimeList = new List<float>(raceDB.heistGateTimes);
		this._startLocatorObj = GameObject.Find(this.startLocatorTarget);
		if (this._startLocatorObj == null)
		{
			this._startLocatorObj = new GameObject();
		}
		this._startTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._buildTrack = true;
		this._locator = this._startLocatorObj;
		if (this._otherObjectsThatNeedLightmaps.Length > 0)
		{
			foreach (GameObject gameObject in this._otherObjectsThatNeedLightmaps)
			{
				LightmapController.Instance.GetLightmapsFor(gameObject);
			}
		}
		this._totalTrackLength = 0f;
		this._totalTrackLengthAI = 0f;
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x00039940 File Offset: 0x00037B40
	public void OnDestroy()
	{
		RaceManager.Instance.TrackGenerator = null;
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x00039950 File Offset: 0x00037B50
	public void SetupAllTrackPieces()
	{
		this.InstantiateTrackCurves();
		this.SetUpNextTrackPiece();
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x00039960 File Offset: 0x00037B60
	public void DestroyTrack()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("TrackPiece");
		foreach (GameObject gameObject in array)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnTrackDestroyed", typeof(SequenceEvent_GameEvent));
		GameObject.Find("DC").camera.GetComponent<BlockCull>().TrackUnloaded();
	}

	// Token: 0x060009E1 RID: 2529 RVA: 0x000399CC File Offset: 0x00037BCC
	private void InstantiateTrackCurves()
	{
		if (this._cornerAnimationCurves != null)
		{
			return;
		}
		global::EB.Debug.Log("INSTANTIATING TRACK CURVES", new object[0]);
		GameObject gameObject = global::UnityEngine.Object.Instantiate(Assets.Load("Bundles/environments/Misc/CornerCurves")) as GameObject;
		this._cornerAnimationCurves = gameObject.GetComponent<CornerAnimationCurves>();
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x00039A1C File Offset: 0x00037C1C
	private void SetUpNextTrackPiece()
	{
		bool flag = false;
		TrackPieceData trackPieceData = this._trackPieces[this._index];
		GameObject gameObject = trackPieceData.gameObject;
		switch (trackPieceData.PieceType)
		{
		case TrackPieceData.TRACK_PIECE_TYPE.MID_R90:
		case TrackPieceData.TRACK_PIECE_TYPE.MID_L90:
		case TrackPieceData.TRACK_PIECE_TYPE.MID_R180:
		{
			TJunctionDrift component = gameObject.GetComponent<TJunctionDrift>();
			component.CornerCurves = this._cornerAnimationCurves;
			this._locator = component._exitLocator.gameObject;
			if (this._index + 2 >= this._trackPieces.Count || !this._trackPieces[this._index + 1].gameObject.name.ToLower().Contains("middle") || this._trackPieces[this._index + 2].gameObject.name.ToLower().Contains("turn"))
			{
			}
			bool flag2 = true;
			for (int i = this._index + 1; i < this._trackPieces.Count; i++)
			{
				if (this._trackPieces[i].gameObject.name.ToLower().Contains("turn") || this._trackPieces[i].gameObject.name.ToLower().Contains("180"))
				{
					flag2 = false;
				}
			}
			if (flag2)
			{
				component.IsLastCorner = true;
			}
			goto IL_03B7;
		}
		case TrackPieceData.TRACK_PIECE_TYPE.TIRE_SPIKE:
		case TrackPieceData.TRACK_PIECE_TYPE.BOLLARD:
		case TrackPieceData.TRACK_PIECE_TYPE.FLIP_CAR:
		{
			global::EB.Debug.Log(trackPieceData.PieceType + " TIME: " + this._heistGateTimeList[this._gateHeistList.Count], new object[0]);
			GateHeist component2 = gameObject.GetComponent<GateHeist>();
			component2.TimeToBeat = this._heistGateTimeList[this._gateHeistList.Count];
			component2.DistanceFromStartLine = this._totalTrackLength + component2.GateDistance;
			this._gateHeistList.Add(component2);
			this._locator = gameObject.transform.GetChild(0).gameObject;
			goto IL_03B7;
		}
		}
		if (gameObject.transform.GetChildCount() > 0)
		{
			this._locator = gameObject.transform.GetChild(0).gameObject;
		}
		else
		{
			global::EB.Debug.LogError("Missing locator on block " + gameObject.name, new object[0]);
		}
		if (flag)
		{
			Transform transform = gameObject.transform.FindChild("OnBlockEnter");
			if (transform != null)
			{
				transform.transform.position += -25f * transform.transform.forward;
				transform.gameObject.name = "OnBetweenDrift";
			}
		}
		else if (this._index + 1 < this._trackPieces.Count)
		{
			string text = this._trackPieces[this._index + 1].gameObject.name.ToLower();
			if (text.Contains("turn"))
			{
				Transform transform2 = gameObject.transform.FindChild("OnBlockEnter");
				if (transform2 != null)
				{
					transform2.collider.enabled = false;
				}
			}
			else if (text.Contains("finish"))
			{
				Transform transform3 = gameObject.transform.FindChild("OnBlockEnter");
				if (transform3 != null)
				{
					transform3.gameObject.name = "OnHomestretch";
					transform3.transform.Translate(new Vector3(0f, 0f, 30f));
				}
			}
		}
		IL_03B7:
		this._totalTrackLength += trackPieceData.Length;
		this._totalTrackLengthAI += trackPieceData.AILength;
		this._index++;
		GameObject.Find("DC").camera.GetComponent<BlockCull>().AddBlock(gameObject);
		if (this._index >= this._trackPieces.Count)
		{
			this.FinishedSettingUpTrack();
		}
		else
		{
			this.SetUpNextTrackPiece();
		}
	}

	// Token: 0x060009E3 RID: 2531 RVA: 0x00039E58 File Offset: 0x00038058
	private void FinishedSettingUpTrack()
	{
		this._buildTrack = false;
		this._trackComplete = true;
		SequenceVariable_RaceTrack.RaceTrackInfo raceTrackInfo = new SequenceVariable_RaceTrack.RaceTrackInfo();
		raceTrackInfo._heistGateTimeList = this._heistGateTimeList;
		raceTrackInfo._totalTrackLength = this._totalTrackLength;
		raceTrackInfo._totalTrackLengthAI = this._totalTrackLengthAI;
		this._playerLocator = GameObject.Find("LOCATOR_PLAYER");
		this._aiLocator = GameObject.Find("LOCATOR_AI");
		this._playerLocator.transform.parent = this._startLocatorObj.transform;
		this._playerLocator.transform.localPosition = new Vector3(2.2f, 0f, -2.1f);
		this._playerLocator.transform.parent = null;
		this._playerLocator.transform.eulerAngles = this._startLocatorObj.transform.eulerAngles;
		this._aiLocator.transform.parent = this._startLocatorObj.transform;
		this._aiLocator.transform.localPosition = new Vector3(-1f, 0f, -2.1f);
		this._aiLocator.transform.parent = null;
		this._aiLocator.transform.eulerAngles = this._startLocatorObj.transform.eulerAngles;
		RaceManager.Instance.RaceTrackInfo = raceTrackInfo;
		RaceManager.Instance.GateHeistList = this._gateHeistList;
		RaceManager.Instance.RaceData = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		global::EB.Debug.Log("PLAYER TRACK LENGTH: " + RaceManager.Instance.RaceTrackInfo._totalTrackLength, new object[0]);
		global::EB.Debug.Log("AI TRACK LENGTH: " + RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI, new object[0]);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnTrackGenerated", typeof(SequenceEvent_GameEvent));
		GameObject.Find("DC").camera.GetComponent<BlockCull>().WorldLoaded();
		GameObject.Find("DC").camera.GetComponent<PartitionCull>().WorldLoaded();
	}

	// Token: 0x04000936 RID: 2358
	public List<TrackPieceData> _trackPieces = new List<TrackPieceData>();

	// Token: 0x04000937 RID: 2359
	public string startLocatorTarget;

	// Token: 0x04000938 RID: 2360
	public GameObject[] _otherObjectsThatNeedLightmaps;

	// Token: 0x04000939 RID: 2361
	private List<float> _heistGateTimeList;

	// Token: 0x0400093A RID: 2362
	private List<float> _heistGateDistanceList;

	// Token: 0x0400093B RID: 2363
	private List<GateHeist> _gateHeistList = new List<GateHeist>();

	// Token: 0x0400093C RID: 2364
	private GameObject _startLocatorObj;

	// Token: 0x0400093D RID: 2365
	private float _totalTrackLength;

	// Token: 0x0400093E RID: 2366
	private float _totalTrackLengthAI;

	// Token: 0x0400093F RID: 2367
	private GameObject _playerLocator;

	// Token: 0x04000940 RID: 2368
	private GameObject _aiLocator;

	// Token: 0x04000941 RID: 2369
	private bool _buildTrack;

	// Token: 0x04000942 RID: 2370
	private bool _trackComplete;

	// Token: 0x04000943 RID: 2371
	private float _startTime;

	// Token: 0x04000944 RID: 2372
	private float _waitTime = 0.25f;

	// Token: 0x04000945 RID: 2373
	private GameObject _locator;

	// Token: 0x04000946 RID: 2374
	private int _index;

	// Token: 0x04000947 RID: 2375
	private bool _readyForNewTrackPiece = true;

	// Token: 0x04000948 RID: 2376
	private float _cameraProgress;

	// Token: 0x04000949 RID: 2377
	private CornerAnimationCurves _cornerAnimationCurves;
}
