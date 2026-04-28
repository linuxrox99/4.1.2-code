using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001AE RID: 430
public class TaxiCarController : MonoBehaviour
{
	// Token: 0x060009D5 RID: 2517 RVA: 0x00039384 File Offset: 0x00037584
	private void Start()
	{
		this._taxiCarColliderOffset = base.gameObject.GetComponentInChildren<BoxCollider>().size.y * 0.5f;
	}

	// Token: 0x060009D6 RID: 2518 RVA: 0x000393B8 File Offset: 0x000375B8
	private void Update()
	{
		if (!this._moveCar)
		{
			return;
		}
		this.UpdateTaxiCarSpeed(global::UnityEngine.Time.deltaTime);
		this.UpdateCarPosition(global::UnityEngine.Time.deltaTime);
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x000393E8 File Offset: 0x000375E8
	private void UpdateTaxiCarSpeed(float deltaTime)
	{
		if (!this._updateSpeed)
		{
			return;
		}
		float num = Vector3.Distance(this._playerCarGameObj.transform.position, this._taxiCarCollisionPoint.transform.position);
		float num2 = num / this._playerCarEngine.Speed;
		float num3 = 0f;
		if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR)
		{
			num3 = this._taxiCarColliderOffset;
		}
		float num4 = Vector3.Distance(base.transform.position, this._taxiCarCollisionPoint.transform.position) - num3;
		if (num4 > this.TAXI_SPEED_CALCULATION_CUT_OFF_DISTANCE)
		{
			this._taxiCarSpeed = num4 / num2;
		}
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x00039488 File Offset: 0x00037688
	private void UpdateCarPosition(float deltaTime)
	{
		float num = this._taxiCarSpeed;
		if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_TAXI && this._playerController.CurrentSwerveType == PlayerController.SWERVE_TYPE.LEFT)
		{
			num = this._taxiCarSpeed * this.TAXI_CAR_SPEED_UP_MULTIPLIER;
			this._updateSpeed = false;
		}
		else if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR && this._playerController.CurrentSwerveType == PlayerController.SWERVE_TYPE.RIGHT)
		{
			num = this._taxiCarSpeed * this.TAXI_CAR_SLOW_DOWN_MULTIPLIER;
			this._updateSpeed = false;
		}
		base.gameObject.transform.Translate(deltaTime * num * base.transform.forward, Space.World);
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x00039528 File Offset: 0x00037728
	private void OnPlayerCarHit(GameObject carObj)
	{
		if (carObj.tag == "AI")
		{
			return;
		}
		global::EB.Debug.Log("Firing Game Event: " + this._collisionType.ToString(), new object[0]);
		Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "AnimNode").animation.Play("tbone_player_car");
		global::EB.Sequence.Component.Activate(base.gameObject, this._collisionType.ToString(), typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x000395BC File Offset: 0x000377BC
	private void OnTrafficEnter(GameObject carObj)
	{
		if (carObj.tag == "AI")
		{
			return;
		}
		this._playerCarGameObj = carObj;
		this._playerController = carObj.transform.root.GetComponentInChildren<PlayerController>();
		this._playerCarEngine = carObj.transform.root.GetComponentInChildren<CarEngine>();
		this._collisionType = TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR;
		if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR)
		{
			base.transform.Translate(new Vector3(4.5f, 0f, 0f));
			this._taxiCarCollisionPoint.transform.Translate(new Vector3(2f, 0f, -4.5f));
			this._playerController.CollisionType = TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR;
		}
		else
		{
			this._playerController.CollisionType = TaxiCarController.COLLISION_TYPE.T_BONE_TAXI;
			this._taxiCarCollisionPoint.transform.Translate(new Vector3(7f, 0f, 0f));
		}
		this._moveCar = true;
		this._updateSpeed = true;
	}

	// Token: 0x060009DB RID: 2523 RVA: 0x000396B8 File Offset: 0x000378B8
	private void OnTrafficExit(GameObject carObj)
	{
		if (carObj.tag == "AI")
		{
			return;
		}
		this._updateSpeed = false;
		this._taxiCarSpeed = 20f;
	}

	// Token: 0x04000926 RID: 2342
	private float TAXI_CAR_SLOW_DOWN_MULTIPLIER = 0.75f;

	// Token: 0x04000927 RID: 2343
	private float TAXI_CAR_SPEED_UP_MULTIPLIER = 1f;

	// Token: 0x04000928 RID: 2344
	private float TAXI_SPEED_CALCULATION_CUT_OFF_DISTANCE;

	// Token: 0x04000929 RID: 2345
	public GameObject _taxiCarCollisionPoint;

	// Token: 0x0400092A RID: 2346
	private CarEngine _playerCarEngine;

	// Token: 0x0400092B RID: 2347
	private PlayerController _playerController;

	// Token: 0x0400092C RID: 2348
	private GameObject _playerCarGameObj;

	// Token: 0x0400092D RID: 2349
	private bool _moveCar;

	// Token: 0x0400092E RID: 2350
	private bool _updateSpeed;

	// Token: 0x0400092F RID: 2351
	private float _taxiCarSpeed;

	// Token: 0x04000930 RID: 2352
	private float _taxiCarColliderOffset;

	// Token: 0x04000931 RID: 2353
	private int _playerCarInitialGear;

	// Token: 0x04000932 RID: 2354
	private TaxiCarController.COLLISION_TYPE _collisionType;

	// Token: 0x020001AF RID: 431
	public enum COLLISION_TYPE
	{
		// Token: 0x04000934 RID: 2356
		T_BONE_TAXI,
		// Token: 0x04000935 RID: 2357
		T_BONE_PLAYER_CAR
	}
}
