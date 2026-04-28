using System;
using UnityEngine;

// Token: 0x02000086 RID: 134
public class CarBrake : MonoBehaviour
{
	// Token: 0x060003BC RID: 956 RVA: 0x00016018 File Offset: 0x00014218
	public void CopyFrom(CarBrake fromData)
	{
		this._breakTorque = fromData._breakTorque;
		this._eBreakTorque = fromData._eBreakTorque;
	}

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x060003BD RID: 957 RVA: 0x00016034 File Offset: 0x00014234
	public float BrakeTorqueInNm
	{
		get
		{
			return this._breakTorque * 1.356f;
		}
	}

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x060003BE RID: 958 RVA: 0x00016044 File Offset: 0x00014244
	public float BrakeTorqueInLbFt
	{
		get
		{
			return this._breakTorque;
		}
	}

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x060003BF RID: 959 RVA: 0x0001604C File Offset: 0x0001424C
	public float EBrakeTorqueInNm
	{
		get
		{
			return this._eBreakTorque * 1.356f;
		}
	}

	// Token: 0x1700008C RID: 140
	// (get) Token: 0x060003C0 RID: 960 RVA: 0x0001605C File Offset: 0x0001425C
	public float EBrakeTorqueInLbFt
	{
		get
		{
			return this._eBreakTorque;
		}
	}

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x060003C1 RID: 961 RVA: 0x00016064 File Offset: 0x00014264
	public float EBrakeMultiplierPercentageDecrease
	{
		get
		{
			return this._eBrakeMultiplierPercentageDecrease;
		}
	}

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x060003C2 RID: 962 RVA: 0x0001606C File Offset: 0x0001426C
	public float DriftGreenWindowPercentageIncrease
	{
		get
		{
			return this._driftGreenWindowPercentageIncrease;
		}
	}

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x060003C3 RID: 963 RVA: 0x00016074 File Offset: 0x00014274
	public float DriftEBrakeDecPercentage
	{
		get
		{
			return this._driftEBrakeDecPercentage;
		}
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x060003C4 RID: 964 RVA: 0x0001607C File Offset: 0x0001427C
	public float LaunchBrakingForceDecPercentage
	{
		get
		{
			return this._launchBrakingForceDecPercentage;
		}
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x00016084 File Offset: 0x00014284
	public void UpgradeEBrakeMultiplier(float eBrakeMultiplierPercentageDecrease)
	{
		this._eBrakeMultiplierPercentageDecrease = eBrakeMultiplierPercentageDecrease;
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x00016090 File Offset: 0x00014290
	public void UpgradeDriftGreenWindow(float driftGreenWindowPercentageIncrease)
	{
		this._driftGreenWindowPercentageIncrease = driftGreenWindowPercentageIncrease;
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x0001609C File Offset: 0x0001429C
	public void UpgradeDriftEBrakeDecPercentage(float driftEBrakeDecPercentage)
	{
		this._driftEBrakeDecPercentage = driftEBrakeDecPercentage;
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x000160A8 File Offset: 0x000142A8
	public void UpgradeLaunchBrakingForceDecPercentage(float launchBrakingForceDecPercentage)
	{
		this._launchBrakingForceDecPercentage = launchBrakingForceDecPercentage;
	}

	// Token: 0x04000340 RID: 832
	public float _breakTorque;

	// Token: 0x04000341 RID: 833
	public float _eBreakTorque;

	// Token: 0x04000342 RID: 834
	private float _eBrakeMultiplierPercentageDecrease;

	// Token: 0x04000343 RID: 835
	private float _driftGreenWindowPercentageIncrease;

	// Token: 0x04000344 RID: 836
	private float _driftEBrakeDecPercentage;

	// Token: 0x04000345 RID: 837
	private float _launchBrakingForceDecPercentage;
}
