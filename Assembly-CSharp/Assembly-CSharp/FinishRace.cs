using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000199 RID: 409
public class FinishRace : MonoBehaviour
{
	// Token: 0x060008BA RID: 2234 RVA: 0x000350F4 File Offset: 0x000332F4
	private void Start()
	{
		if (this._isPlayerCollider)
		{
			base.StartCoroutine("SetUpNeckColllider");
		}
		this._raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		this._frameCountOfLastContactPlayer = 0;
		this._frameCountOfLastContactAI = 0;
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x00035140 File Offset: 0x00033340
	private IEnumerator SetUpNeckColllider()
	{
		GameObject onNeckCollider = Util.GetObjectExactMatch(base.transform.root.gameObject, "OnNeckAndNeck");
		CarDB.Recipe playerRecipe = null;
		while (playerRecipe == null)
		{
			playerRecipe = RaceManager.Instance.PlayerCarRecipe;
			yield return new WaitForEndOfFrame();
		}
		int carClass = (int)playerRecipe.CarClass;
		onNeckCollider.transform.localPosition += new Vector3(0f, 0f, (float)(-(float)carClass));
		yield break;
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x0003515C File Offset: 0x0003335C
	private void OnTriggerEnter(Collider collider)
	{
		global::EB.Debug.Log("On Trigger Enter! Last contact happened --> " + (global::UnityEngine.Time.frameCount - this._frameCountOfLastContactPlayer) + " <-- frames ago", new object[0]);
		if (this._isPlayerCollider && collider.tag == "Player")
		{
			if (global::UnityEngine.Time.frameCount - this._frameCountOfLastContactPlayer > 60)
			{
				this._frameCountOfLastContactPlayer = global::UnityEngine.Time.frameCount;
				if (this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					base.SendMessageUpwards("PlayerLapComplete");
				}
				else
				{
					if (RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
					{
						base.SendMessageUpwards("PlayerLapComplete");
						global::EB.Sequence.Component.Activate(collider.transform.root.GetComponentInChildren<CarEngine>().gameObject, "OnTerminalVelocityFinishLine", typeof(SequenceEvent_GameEvent));
					}
					collider.transform.root.GetComponentInChildren<PlayerController>().SetFinishTime();
					collider.transform.root.GetComponentInChildren<CarEngine>().AutoShift = false;
					global::EB.Sequence.Component.Activate(collider.transform.root.GetComponentInChildren<CarEngine>().gameObject, "PlayerFinishedRace", typeof(SequenceEvent_GameEvent));
				}
			}
		}
		else if (!this._isPlayerCollider && collider.tag == "AI")
		{
			if (global::UnityEngine.Time.frameCount - this._frameCountOfLastContactAI > 60)
			{
				this._frameCountOfLastContactAI = global::UnityEngine.Time.frameCount;
				if (this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
				{
					base.SendMessageUpwards("AiLapComplete");
				}
				else
				{
					collider.transform.root.GetComponentInChildren<PlayerController>().SetFinishTime();
					collider.transform.root.GetComponentInChildren<CarEngine>().AutoShift = false;
					global::EB.Sequence.Component.Activate(collider.transform.root.GetComponentInChildren<CarEngine>().gameObject, "AIFinishedRace", typeof(SequenceEvent_GameEvent));
				}
			}
			else
			{
				global::EB.Debug.LogWarning(string.Concat(new object[]
				{
					"Collider triggered for second time! First AI contact at frame ",
					this._frameCountOfLastContactAI,
					", current frame is ",
					global::UnityEngine.Time.frameCount
				}), new object[0]);
			}
		}
	}

	// Token: 0x0400086F RID: 2159
	public bool _isPlayerCollider;

	// Token: 0x04000870 RID: 2160
	private RaceDB.RACE_TYPE _raceType;

	// Token: 0x04000871 RID: 2161
	private int _frameCountOfLastContactPlayer;

	// Token: 0x04000872 RID: 2162
	private int _frameCountOfLastContactAI;
}
