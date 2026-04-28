using System;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x0200020D RID: 525
	public class XCModFile
	{
		// Token: 0x0600103D RID: 4157 RVA: 0x000433B0 File Offset: 0x000415B0
		public XCModFile(string inputString)
		{
			this.isWeak = false;
			this.sourceTree = "SDKROOT";
			if (inputString.Contains(":"))
			{
				string[] array = inputString.Split(new char[] { ':' });
				this.filePath = array[0];
				this.isWeak = Array.IndexOf<string>(array, "weak", 1) > 0;
				if (Array.IndexOf<string>(array, "<group>", 1) > 0)
				{
					this.sourceTree = "GROUP";
				}
				else
				{
					this.sourceTree = "SDKROOT";
				}
			}
			else
			{
				this.filePath = inputString;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x00043450 File Offset: 0x00041650
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x00043458 File Offset: 0x00041658
		public string filePath { get; private set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x00043464 File Offset: 0x00041664
		// (set) Token: 0x06001041 RID: 4161 RVA: 0x0004346C File Offset: 0x0004166C
		public bool isWeak { get; private set; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x00043478 File Offset: 0x00041678
		// (set) Token: 0x06001043 RID: 4163 RVA: 0x00043480 File Offset: 0x00041680
		public string sourceTree { get; private set; }
	}
}
