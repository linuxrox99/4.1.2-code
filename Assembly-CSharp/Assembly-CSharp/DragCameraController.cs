using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000054 RID: 84
public class DragCameraController : MonoBehaviour
{
	// Token: 0x1700004C RID: 76
	// (get) Token: 0x06000278 RID: 632 RVA: 0x0000ECF4 File Offset: 0x0000CEF4
	public static DragCameraController Instance
	{
		get
		{
			return DragCameraController._instance;
		}
	}

	// Token: 0x06000279 RID: 633 RVA: 0x0000ECFC File Offset: 0x0000CEFC
	private void Awake()
	{
		DragCameraController._instance = this;
		this.layerMaskToggled = 1 << LayerMask.NameToLayer("blur");
	}

	// Token: 0x0600027A RID: 634 RVA: 0x0000ED1C File Offset: 0x0000CF1C
	private void SetupPlayer(GameObject newPlayerCar)
	{
		global::EB.Debug.Log("SETTING UP THE PLAYER", new object[0]);
		this._playerCar = newPlayerCar;
		this._playerCarEngine = this._playerCar.GetComponentInChildren<CarEngine>();
		this._directorGO = GameObject.Find("Director Camera");
		this._directorCam = this._directorGO.GetComponentInChildren<Camera>();
		this._directorCam.enabled = true;
		this._directorCam.fov = this._startingFOV;
		this._directorCam.far = this._startingFAR;
		if (!this.ignoreDirectors)
		{
			this._directorGO.transform.parent = this._playerCar.transform;
			this._directorCam.enabled = true;
		}
		this._playerStartPos = this._playerCar.transform.position;
		this._playerSet = true;
		this._directorCam.SendMessage("Initialize", this);
	}

	// Token: 0x0600027B RID: 635 RVA: 0x0000EE00 File Offset: 0x0000D000
	private void SetupAI(GameObject newAICar)
	{
		if (newAICar.name == "NullAICar")
		{
			global::UnityEngine.Object.Destroy(newAICar);
			return;
		}
		this._aiCar = newAICar;
		this._aiStartPos = this._aiCar.transform.position;
		this._aiSet = true;
	}

	// Token: 0x0600027C RID: 636 RVA: 0x0000EE50 File Offset: 0x0000D050
	private void FixedUpdate()
	{
		if (!(this._directorCam != null) || this._directorGO != null)
		{
		}
	}

	// Token: 0x0600027D RID: 637 RVA: 0x0000EE80 File Offset: 0x0000D080
	public void OnDirectorControl()
	{
		if (!this.ignoreDirectors && this._directorGO != null)
		{
			this._directorGO.transform.parent = GameObject.Find("LOCATOR_PLAYER").transform.GetComponentInChildren<CarEngine>().transform;
			this._lookAtCar = false;
			this.controlledByDirector = true;
			this._directorGO.gameObject.active = true;
			this._directorCam.fov = 45f;
			this._directorCam.far = this._startingFAR;
			this.controlledByDirector = true;
		}
		this._directorCam.far = 175f;
	}

	// Token: 0x0600027E RID: 638 RVA: 0x0000EF2C File Offset: 0x0000D12C
	public void OnDirectorRelease()
	{
		if (!this.ignoreDirectors)
		{
			if (this._directorCam != null)
			{
				this._directorGO.gameObject.active = false;
			}
			this.controlledByDirector = false;
		}
	}

	// Token: 0x0600027F RID: 639 RVA: 0x0000EF70 File Offset: 0x0000D170
	public void DirectorLookAtCar()
	{
		if (!this.ignoreDirectors)
		{
			this._lookAtCar = true;
			this._directorGO.transform.LookAt(this._carFocus.position);
			this._lookAtPosition = this._directorGO.transform.position;
		}
	}

	// Token: 0x06000280 RID: 640 RVA: 0x0000EFC0 File Offset: 0x0000D1C0
	public void DirectorNoLookAt()
	{
		this._lookAtCar = false;
	}

	// Token: 0x06000281 RID: 641 RVA: 0x0000EFCC File Offset: 0x0000D1CC
	public void UpdateDirectorLookAt()
	{
		if (this._lookAtCar && !this.ignoreDirectors)
		{
			this._directorGO.transform.LookAt(this._carFocus.position);
		}
	}

	// Token: 0x06000282 RID: 642 RVA: 0x0000F000 File Offset: 0x0000D200
	public void ShiftEffect()
	{
	}

	// Token: 0x06000283 RID: 643 RVA: 0x0000F004 File Offset: 0x0000D204
	private IEnumerator WaitForShiftEnd()
	{
		yield return new WaitForSeconds(0.1f);
		yield break;
	}

	// Token: 0x040001DD RID: 477
	public bool ignoreDirectors;

	// Token: 0x040001DE RID: 478
	public GameObject _playerCar;

	// Token: 0x040001DF RID: 479
	public GameObject _aiCar;

	// Token: 0x040001E0 RID: 480
	public CarEngine _playerCarEngine;

	// Token: 0x040001E1 RID: 481
	public GameObject _cameraLocs;

	// Token: 0x040001E2 RID: 482
	private float _playerDist;

	// Token: 0x040001E3 RID: 483
	private Vector3 _playerStartPos = Vector3.zero;

	// Token: 0x040001E4 RID: 484
	private float _aiDist;

	// Token: 0x040001E5 RID: 485
	private Vector3 _aiStartPos = Vector3.zero;

	// Token: 0x040001E6 RID: 486
	private bool _playerSet;

	// Token: 0x040001E7 RID: 487
	private bool _aiSet;

	// Token: 0x040001E8 RID: 488
	private GameObject _directorGO;

	// Token: 0x040001E9 RID: 489
	private Camera _directorCam;

	// Token: 0x040001EA RID: 490
	private float _startingFOV = 45f;

	// Token: 0x040001EB RID: 491
	private float _startingFAR = 150f;

	// Token: 0x040001EC RID: 492
	private bool _lookAtCar;

	// Token: 0x040001ED RID: 493
	public float _lookAtDamping = 10f;

	// Token: 0x040001EE RID: 494
	public float _positionDamping = 0.25f;

	// Token: 0x040001EF RID: 495
	private float _amt;

	// Token: 0x040001F0 RID: 496
	private float percent;

	// Token: 0x040001F1 RID: 497
	private Vector3 _newPosition = Vector3.zero;

	// Token: 0x040001F2 RID: 498
	private Vector3 _previousPosition = Vector3.zero;

	// Token: 0x040001F3 RID: 499
	private Transform _carFocus;

	// Token: 0x040001F4 RID: 500
	private Vector3 _targetFocus = Vector3.zero;

	// Token: 0x040001F5 RID: 501
	public Vector3 LastPosition = Vector3.zero;

	// Token: 0x040001F6 RID: 502
	public Quaternion LastRotation = Quaternion.identity;

	// Token: 0x040001F7 RID: 503
	private bool _shifting;

	// Token: 0x040001F8 RID: 504
	private static DragCameraController _instance;

	// Token: 0x040001F9 RID: 505
	public bool controlledByDirector;

	// Token: 0x040001FA RID: 506
	private int layerMaskToggled;

	// Token: 0x040001FB RID: 507
	public DragCameraController.State CurrentState;

	// Token: 0x040001FC RID: 508
	private Vector3 camPositionLerped;

	// Token: 0x040001FD RID: 509
	private Vector3 newCamPosition;

	// Token: 0x040001FE RID: 510
	private Vector3 _lookAtPosition = Vector3.zero;

	// Token: 0x02000055 RID: 85
	public enum State
	{
		// Token: 0x04000200 RID: 512
		Start,
		// Token: 0x04000201 RID: 513
		Drag,
		// Token: 0x04000202 RID: 514
		Drift,
		// Token: 0x04000203 RID: 515
		PostDrift,
		// Token: 0x04000204 RID: 516
		Finish
	}
}
