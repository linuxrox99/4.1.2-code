using System;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x020001F6 RID: 502
	public class PBXBuildPhase : PBXObject
	{
		// Token: 0x06000FD2 RID: 4050 RVA: 0x00041508 File Offset: 0x0003F708
		public PBXBuildPhase()
		{
			this.internalNewlines = true;
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x00041518 File Offset: 0x0003F718
		public PBXBuildPhase(string guid, PBXDictionary dictionary)
			: base(guid, dictionary)
		{
			this.internalNewlines = true;
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0004152C File Offset: 0x0003F72C
		public bool AddBuildFile(PBXBuildFile file)
		{
			if (!base.ContainsKey("files"))
			{
				base.Add("files", new PBXList());
			}
			((PBXList)this._data["files"]).Add(file.guid);
			return true;
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0004157C File Offset: 0x0003F77C
		public void RemoveBuildFile(string id)
		{
			if (!base.ContainsKey("files"))
			{
				base.Add("files", new PBXList());
				return;
			}
			((PBXList)this._data["files"]).Remove(id);
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x000415C8 File Offset: 0x0003F7C8
		public bool HasBuildFile(string id)
		{
			if (!base.ContainsKey("files"))
			{
				base.Add("files", new PBXList());
				return false;
			}
			return PBXObject.IsGuid(id) && ((PBXList)this._data["files"]).Contains(id);
		}

		// Token: 0x04000863 RID: 2147
		protected const string FILES_KEY = "files";
	}
}
