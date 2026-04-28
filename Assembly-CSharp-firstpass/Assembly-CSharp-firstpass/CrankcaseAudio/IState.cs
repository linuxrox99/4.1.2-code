using System;

namespace CrankcaseAudio
{
	// Token: 0x020002E7 RID: 743
	public interface IState
	{
		// Token: 0x06001602 RID: 5634
		void Update(EngineSimulationUpdateParams updateParams, float dT);
	}
}
