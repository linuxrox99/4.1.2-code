using System;

namespace EB.Sparx
{
	// Token: 0x02000160 RID: 352
	public class GameCenterConfig
	{
		// Token: 0x04000621 RID: 1569
		public bool Enabled = true;

		// Token: 0x04000622 RID: 1570
		public string LeaderboardPrefix = string.Empty;

		// Token: 0x04000623 RID: 1571
		public string AchievementPrefix = string.Empty;

		// Token: 0x04000624 RID: 1572
		public Action<Action<bool>> PlayGamesSilentAuthenticate;
	}
}
