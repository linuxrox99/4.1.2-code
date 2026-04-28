using System;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x02000200 RID: 512
	public class PBXGroup : PBXObject
	{
		// Token: 0x06000FE9 RID: 4073 RVA: 0x00041DBC File Offset: 0x0003FFBC
		public PBXGroup(string name, string path = null, string tree = "SOURCE_ROOT")
		{
			base.Add("name", name);
			base.Add("children", new PBXList());
			if (path != null)
			{
				base.Add("path", path);
				base.Add("sourceTree", tree);
			}
			else
			{
				base.Add("sourceTree", "\"<group>\"");
			}
			this.internalNewlines = true;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x00041E28 File Offset: 0x00040028
		public PBXGroup(string guid, PBXDictionary dictionary)
			: base(guid, dictionary)
		{
			this.internalNewlines = true;
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x00041E3C File Offset: 0x0004003C
		public string name
		{
			get
			{
				if (!base.ContainsKey("name"))
				{
					return null;
				}
				return (string)this._data["name"];
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x00041E68 File Offset: 0x00040068
		public PBXList children
		{
			get
			{
				if (!base.ContainsKey("children"))
				{
					base.Add("children", new PBXList());
				}
				return (PBXList)this._data["children"];
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x00041EA0 File Offset: 0x000400A0
		public string path
		{
			get
			{
				if (!base.ContainsKey("path"))
				{
					return null;
				}
				return (string)this._data["path"];
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x00041ECC File Offset: 0x000400CC
		public string sourceTree
		{
			get
			{
				return (string)this._data["sourceTree"];
			}
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x00041EE4 File Offset: 0x000400E4
		public string AddChild(PBXObject child)
		{
			if (child is PBXFileReference || child is PBXGroup)
			{
				this.children.Add(child.guid);
				return child.guid;
			}
			return null;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x00041F24 File Offset: 0x00040124
		public void RemoveChild(string id)
		{
			if (!PBXObject.IsGuid(id))
			{
				return;
			}
			this.children.Remove(id);
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x00041F40 File Offset: 0x00040140
		public bool HasChild(string id)
		{
			if (!base.ContainsKey("children"))
			{
				base.Add("children", new PBXList());
				return false;
			}
			return PBXObject.IsGuid(id) && ((PBXList)this._data["children"]).Contains(id);
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x00041F98 File Offset: 0x00040198
		public string GetName()
		{
			return (string)this._data["name"];
		}

		// Token: 0x04000876 RID: 2166
		protected const string NAME_KEY = "name";

		// Token: 0x04000877 RID: 2167
		protected const string CHILDREN_KEY = "children";

		// Token: 0x04000878 RID: 2168
		protected const string PATH_KEY = "path";

		// Token: 0x04000879 RID: 2169
		protected const string SOURCETREE_KEY = "sourceTree";
	}
}
