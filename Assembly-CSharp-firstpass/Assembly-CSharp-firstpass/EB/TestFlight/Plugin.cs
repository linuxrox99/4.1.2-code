using System;

namespace EB.TestFlight
{
	// Token: 0x020001C1 RID: 449
	public static class Plugin
	{
		// Token: 0x06000DF2 RID: 3570 RVA: 0x0003A66C File Offset: 0x0003886C
		private static void TestFlight_TakeOff(string apiToken)
		{
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0003A670 File Offset: 0x00038870
		private static void TestFlight_SetUDID()
		{
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x0003A674 File Offset: 0x00038874
		private static void TestFlight_Log(string l)
		{
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0003A678 File Offset: 0x00038878
		private static void TestFlight_Checkpoint(string l)
		{
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0003A67C File Offset: 0x0003887C
		public static void TakeOff(string apiToken)
		{
			Plugin.TestFlight_TakeOff(apiToken);
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x0003A684 File Offset: 0x00038884
		public static void SetUDID()
		{
			Plugin.TestFlight_SetUDID();
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0003A68C File Offset: 0x0003888C
		public static void Log(string message)
		{
			Plugin.TestFlight_Log(message);
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x0003A694 File Offset: 0x00038894
		public static void Checkpoint(string message)
		{
			Plugin.TestFlight_Checkpoint(message);
		}
	}
}
