using System;

namespace CrankcaseAudio
{
	// Token: 0x020002ED RID: 749
	public class States
	{
		// Token: 0x0600160C RID: 5644 RVA: 0x0006863C File Offset: 0x0006683C
		public States(EngineSimulator sim)
		{
			this.mDrivingState = new DrivingState(sim);
			this.mShiftingState = new ShiftingState(sim);
			this.mGearClutchState = new FirstGearClutch(sim);
		}

		// Token: 0x04000E60 RID: 3680
		public DrivingState mDrivingState;

		// Token: 0x04000E61 RID: 3681
		public ShiftingState mShiftingState;

		// Token: 0x04000E62 RID: 3682
		public FirstGearClutch mGearClutchState;
	}
}
