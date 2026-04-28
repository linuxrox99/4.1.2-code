using System;
using System.IO;

namespace EB
{
	// Token: 0x02000061 RID: 97
	public class DebugFileReport
	{
		// Token: 0x06000397 RID: 919 RVA: 0x00011674 File Offset: 0x0000F874
		private DebugFileReport()
		{
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00011698 File Offset: 0x0000F898
		public static DebugFileReport Instance
		{
			get
			{
				return DebugFileReport.singleton;
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x000116A0 File Offset: 0x0000F8A0
		public static void PushToLogFile(string log, DebugFileReport.Type logType)
		{
		}

		// Token: 0x040001F2 RID: 498
		private const string Filename = "EB-Editor.log";

		// Token: 0x040001F3 RID: 499
		private const string FilenamePrev = "EB-Editor-prev.log";

		// Token: 0x040001F4 RID: 500
		private static DebugFileReport singleton = new DebugFileReport();

		// Token: 0x040001F5 RID: 501
		private StreamWriter stream;

		// Token: 0x040001F6 RID: 502
		private static char[] splits = Environment.NewLine.ToCharArray();

		// Token: 0x02000062 RID: 98
		public enum Type
		{
			// Token: 0x040001F8 RID: 504
			Log,
			// Token: 0x040001F9 RID: 505
			Warning,
			// Token: 0x040001FA RID: 506
			Error
		}
	}
}
