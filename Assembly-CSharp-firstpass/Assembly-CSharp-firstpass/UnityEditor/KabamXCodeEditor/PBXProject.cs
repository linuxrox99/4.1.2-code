using System;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x02000208 RID: 520
	public class PBXProject : PBXObject
	{
		// Token: 0x0600101F RID: 4127 RVA: 0x00042CE8 File Offset: 0x00040EE8
		public PBXProject()
		{
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x00042CFC File Offset: 0x00040EFC
		public PBXProject(string guid, PBXDictionary dictionary)
			: base(guid, dictionary)
		{
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x00042D14 File Offset: 0x00040F14
		public string mainGroupID
		{
			get
			{
				return (string)this._data[this.MAINGROUP_KEY];
			}
		}

		// Token: 0x04000898 RID: 2200
		protected string MAINGROUP_KEY = "mainGroup";
	}
}
