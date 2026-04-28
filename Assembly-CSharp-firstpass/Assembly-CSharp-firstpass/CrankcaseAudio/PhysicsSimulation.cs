using System;
using CrankcaseAudio.IO;

namespace CrankcaseAudio
{
	// Token: 0x020002F8 RID: 760
	public class PhysicsSimulation
	{
		// Token: 0x0600162F RID: 5679 RVA: 0x00069238 File Offset: 0x00067438
		public PhysicsSimulation(VehiclePhysicsControlData data)
		{
			this.mVehiclePhysicsControlData = data;
		}

		// Token: 0x06001630 RID: 5680 RVA: 0x00069254 File Offset: 0x00067454
		public EngineSimulationUpdateParams Update(PhysicsUpdateParams param, float deltaTime)
		{
			this.mUpdateParams = param;
			this.mElapsedTime += deltaTime;
			this.ApplyForces(deltaTime);
			return this.mPhysicsParams;
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x00069284 File Offset: 0x00067484
		private float GetDownShiftRPM(float velocity, int gear)
		{
			float num = 0f;
			if (this.mPhysicsParams.Gear > 1)
			{
				num = velocity * this.mVehiclePhysicsControlData.GearRatios[gear - 2] / 50f;
			}
			return num;
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x000692C4 File Offset: 0x000674C4
		private void ApplyForces(float deltaTime)
		{
			float num = this.mUpdateParams.Throttle * (1f - this.mUpdateParams.Brake);
			float brake = this.mUpdateParams.Brake;
			this.mPhysicsParams.Throttle = num;
			float num2 = this.mVehiclePhysicsControlData.EngineTorque * num * this.mVehiclePhysicsControlData.GearRatios[this.mPhysicsParams.Gear - 1];
			float num3 = brake * this.mVehiclePhysicsControlData.BrakingHorsePower;
			float num4 = 0.015f * this.mPhysicsParams.Velocity * this.mPhysicsParams.Velocity;
			float num5 = 1f * this.mVehiclePhysicsControlData.Weight;
			float num6 = num2 - num3 - num4 - num5;
			float num7 = this.mPhysicsParams.Velocity + num6 / this.mVehiclePhysicsControlData.Weight * deltaTime;
			if (num7 < 0f)
			{
				num7 = 0f;
			}
			float num8 = num7 * this.mVehiclePhysicsControlData.GearRatios[this.mPhysicsParams.Gear - 1] / 50f;
			if (num8 > 0.97f && this.mPhysicsParams.Gear != 5)
			{
				this.mPhysicsParams.Gear = this.mPhysicsParams.Gear + 1;
				num8 = num7 * this.mVehiclePhysicsControlData.GearRatios[this.mPhysicsParams.Gear - 1] / 50f;
			}
			if (this.mPhysicsParams.Gear >= 2 && 0.94f > this.GetDownShiftRPM(num7, this.mPhysicsParams.Gear))
			{
				this.mPhysicsParams.Gear = this.mPhysicsParams.Gear - 1;
				num8 = num7 * this.mVehiclePhysicsControlData.GearRatios[this.mPhysicsParams.Gear - 1] / 50f;
			}
			if (num8 <= 1f || this.mPhysicsParams.Gear != 5)
			{
				this.mPhysicsParams.Velocity = num7;
				this.mPhysicsParams.Rpm = num8;
			}
		}

		// Token: 0x04000E9C RID: 3740
		private const float KEngineGearRatio = 50f;

		// Token: 0x04000E9D RID: 3741
		private const float kWindResistancePerVelocity = 0.015f;

		// Token: 0x04000E9E RID: 3742
		private const float kFrictionResistance = 1f;

		// Token: 0x04000E9F RID: 3743
		private const float KUpShiftingRPM = 0.97f;

		// Token: 0x04000EA0 RID: 3744
		private const float KDownShiftRPM = 0.94f;

		// Token: 0x04000EA1 RID: 3745
		private const float KThrottleInterpolationTime = 0.05f;

		// Token: 0x04000EA2 RID: 3746
		private PhysicsUpdateParams mUpdateParams;

		// Token: 0x04000EA3 RID: 3747
		private EngineSimulationUpdateParams mPhysicsParams = EngineSimulationUpdateParams.Default;

		// Token: 0x04000EA4 RID: 3748
		private VehiclePhysicsControlData mVehiclePhysicsControlData;

		// Token: 0x04000EA5 RID: 3749
		private float mElapsedTime;
	}
}
