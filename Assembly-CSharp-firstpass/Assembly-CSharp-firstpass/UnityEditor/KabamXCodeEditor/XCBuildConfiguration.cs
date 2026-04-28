using System;
using UnityEngine;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x02000209 RID: 521
	public class XCBuildConfiguration : PBXObject
	{
		// Token: 0x06001022 RID: 4130 RVA: 0x00042D2C File Offset: 0x00040F2C
		public XCBuildConfiguration(string guid, PBXDictionary dictionary)
			: base(guid, dictionary)
		{
			this.internalNewlines = true;
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x00042D40 File Offset: 0x00040F40
		public PBXDictionary buildSettings
		{
			get
			{
				if (base.ContainsKey("buildSettings"))
				{
					return (PBXDictionary)this._data["buildSettings"];
				}
				return null;
			}
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x00042D6C File Offset: 0x00040F6C
		protected bool AddSearchPaths(string path, string key, bool recursive = true)
		{
			return this.AddSearchPaths(new PBXList { path }, key, recursive);
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x00042D90 File Offset: 0x00040F90
		protected bool AddSearchPaths(PBXList paths, string key, bool recursive = true)
		{
			bool flag = false;
			if (!base.ContainsKey("buildSettings"))
			{
				base.Add("buildSettings", new PBXDictionary());
			}
			foreach (object obj in paths)
			{
				string text = (string)obj;
				string text2 = text;
				if (recursive && !text.EndsWith("/**"))
				{
					text2 += "**";
				}
				if (!((PBXDictionary)this._data["buildSettings"]).ContainsKey(key))
				{
					((PBXDictionary)this._data["buildSettings"]).Add(key, new PBXList());
				}
				else if (((PBXDictionary)this._data["buildSettings"])[key] is string)
				{
					PBXList pbxlist = new PBXList();
					pbxlist.Add(((PBXDictionary)this._data["buildSettings"])[key]);
					((PBXDictionary)this._data["buildSettings"])[key] = pbxlist;
				}
				if (!((PBXList)((PBXDictionary)this._data["buildSettings"])[key]).Contains(text2))
				{
					((PBXList)((PBXDictionary)this._data["buildSettings"])[key]).Add(text2);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x00042F44 File Offset: 0x00041144
		public bool AddHeaderSearchPaths(PBXList paths, bool recursive = true)
		{
			return this.AddSearchPaths(paths, "HEADER_SEARCH_PATHS", recursive);
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x00042F54 File Offset: 0x00041154
		public bool AddLibrarySearchPaths(PBXList paths, bool recursive = true)
		{
			return this.AddSearchPaths(paths, "LIBRARY_SEARCH_PATHS", recursive);
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x00042F64 File Offset: 0x00041164
		public bool AddFrameworkSearchPaths(PBXList paths, bool recursive = true)
		{
			return this.AddSearchPaths(paths, "FRAMEWORK_SEARCH_PATHS", recursive);
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x00042F74 File Offset: 0x00041174
		public bool AddOtherCFlags(string flag)
		{
			Debug.Log("INIZIO 1");
			return this.AddOtherCFlags(new PBXList { flag });
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x00042FA0 File Offset: 0x000411A0
		public bool AddOtherCFlags(PBXList flags)
		{
			Debug.Log("INIZIO 2");
			bool flag = false;
			if (!base.ContainsKey("buildSettings"))
			{
				base.Add("buildSettings", new PBXDictionary());
			}
			foreach (object obj in flags)
			{
				string text = (string)obj;
				if (!((PBXDictionary)this._data["buildSettings"]).ContainsKey("OTHER_CFLAGS"))
				{
					((PBXDictionary)this._data["buildSettings"]).Add("OTHER_CFLAGS", new PBXList());
				}
				else if (((PBXDictionary)this._data["buildSettings"])["OTHER_CFLAGS"] is string)
				{
					string text2 = (string)((PBXDictionary)this._data["buildSettings"])["OTHER_CFLAGS"];
					((PBXDictionary)this._data["buildSettings"])["OTHER_CFLAGS"] = new PBXList();
					((PBXList)((PBXDictionary)this._data["buildSettings"])["OTHER_CFLAGS"]).Add(text2);
				}
				if (!((PBXList)((PBXDictionary)this._data["buildSettings"])["OTHER_CFLAGS"]).Contains(text))
				{
					((PBXList)((PBXDictionary)this._data["buildSettings"])["OTHER_CFLAGS"]).Add(text);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x04000899 RID: 2201
		protected const string BUILDSETTINGS_KEY = "buildSettings";

		// Token: 0x0400089A RID: 2202
		protected const string HEADER_SEARCH_PATHS_KEY = "HEADER_SEARCH_PATHS";

		// Token: 0x0400089B RID: 2203
		protected const string LIBRARY_SEARCH_PATHS_KEY = "LIBRARY_SEARCH_PATHS";

		// Token: 0x0400089C RID: 2204
		protected const string FRAMEWORK_SEARCH_PATHS_KEY = "FRAMEWORK_SEARCH_PATHS";

		// Token: 0x0400089D RID: 2205
		protected const string OTHER_C_FLAGS_KEY = "OTHER_CFLAGS";
	}
}
