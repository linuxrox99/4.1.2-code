using System;
using EB;
using UnityEngine;

// Token: 0x02000040 RID: 64
public class AiDriftDriver : MonoBehaviour
{
	// Token: 0x06000216 RID: 534 RVA: 0x0000CE10 File Offset: 0x0000B010
	private void Start()
	{
		this.Initialize();
	}

	// Token: 0x17000045 RID: 69
	// (get) Token: 0x06000217 RID: 535 RVA: 0x0000CE18 File Offset: 0x0000B018
	// (set) Token: 0x06000218 RID: 536 RVA: 0x0000CE20 File Offset: 0x0000B020
	public UserSettings.DIFFICULTY Difficulty
	{
		get
		{
			return this._difficulty;
		}
		set
		{
			this._difficulty = value;
			switch (this._difficulty)
			{
			case UserSettings.DIFFICULTY.NOVICE:
				this._driftEntranceValue = Tuning.Instance.DifficultyNoviceDrift;
				break;
			case UserSettings.DIFFICULTY.EASY:
				this._driftEntranceValue = Tuning.Instance.DifficultyEasyDrift;
				break;
			case UserSettings.DIFFICULTY.MEDIUM:
				this._driftEntranceValue = Tuning.Instance.DifficultyMediumDrift;
				break;
			case UserSettings.DIFFICULTY.HARD:
			case UserSettings.DIFFICULTY.EXPERT:
				this._driftEntranceValue = Tuning.Instance.DifficultyHardDrift;
				break;
			}
		}
	}

	// Token: 0x06000219 RID: 537 RVA: 0x0000CEB0 File Offset: 0x0000B0B0
	private void Update()
	{
		if (this._playerController.DriftState == PlayerController.DRIFT_STATE.EXITING_HIGHLIGHTED_ZONE)
		{
			this._playerController.CurrentDriftEntryPercent = this._driftEntranceValue;
			this._playerController.DriftValue = 1f;
		}
	}

	// Token: 0x0600021A RID: 538 RVA: 0x0000CEF0 File Offset: 0x0000B0F0
	public void Initialize()
	{
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this._playerController = base.gameObject.GetComponent<PlayerController>();
		GameObject @object = Util.GetObject(base.gameObject, "Collider", true);
		if (@object == null)
		{
			global::EB.Debug.LogError(base.gameObject.name + " does not have Collider on it!", new object[0]);
		}
		@object.tag = "AI";
		this.Difficulty = this._difficulty;
	}

	// Token: 0x04000151 RID: 337
	private CarEngine _carEngine;

	// Token: 0x04000152 RID: 338
	private PlayerController _playerController;

	// Token: 0x04000153 RID: 339
	private UserSettings.DIFFICULTY _difficulty = UserSettings.DIFFICULTY.HARD;

	// Token: 0x04000154 RID: 340
	private float _driftEntranceValue;
}
