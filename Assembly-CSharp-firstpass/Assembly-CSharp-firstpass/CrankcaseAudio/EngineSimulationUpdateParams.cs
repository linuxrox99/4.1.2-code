using System;

namespace CrankcaseAudio
{
	// Token: 0x020002E6 RID: 742
	public struct EngineSimulationUpdateParams
	{
		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x00067AAC File Offset: 0x00065CAC
		public static EngineSimulationUpdateParams Default
		{
			get
			{
				return new EngineSimulationUpdateParams
				{
					Volume = 1f,
					Gear = 1
				};
			}
		}

		// Token: 0x04000E40 RID: 3648
		public float Volume;

		// Token: 0x04000E41 RID: 3649
		public float Rpm;

		// Token: 0x04000E42 RID: 3650
		public float Throttle;

		// Token: 0x04000E43 RID: 3651
		public int Gear;

		// Token: 0x04000E44 RID: 3652
		public float Velocity;
	}
}
