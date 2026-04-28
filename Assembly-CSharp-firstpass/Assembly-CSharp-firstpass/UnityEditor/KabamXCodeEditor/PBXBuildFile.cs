using System;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x020001F5 RID: 501
	public class PBXBuildFile : PBXObject
	{
		// Token: 0x06000FCE RID: 4046 RVA: 0x00041214 File Offset: 0x0003F414
		public PBXBuildFile(PBXFileReference fileRef, bool weak = false)
		{
			base.Add("fileRef", fileRef.guid);
			this.SetWeakLink(weak);
			this.name = fileRef.name;
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0004124C File Offset: 0x0003F44C
		public PBXBuildFile(string guid, PBXDictionary dictionary)
			: base(guid, dictionary)
		{
			if (!base.data.ContainsKey("settings"))
			{
				return;
			}
			object obj = base.data["settings"];
			if (!(obj is PBXDictionary))
			{
				return;
			}
			PBXDictionary pbxdictionary = (PBXDictionary)obj;
			pbxdictionary.internalNewlines = false;
			if (!pbxdictionary.ContainsKey("ATTRIBUTES"))
			{
				return;
			}
			object obj2 = pbxdictionary["ATTRIBUTES"];
			if (!(obj2 is PBXList))
			{
				return;
			}
			PBXList pbxlist = (PBXList)obj2;
			pbxlist.internalNewlines = false;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x000412DC File Offset: 0x0003F4DC
		public bool SetWeakLink(bool weak = false)
		{
			PBXDictionary pbxdictionary;
			if (!this._data.ContainsKey("settings"))
			{
				if (weak)
				{
					PBXList pbxlist = new PBXList();
					pbxlist.internalNewlines = false;
					pbxlist.Add("Weak");
					pbxdictionary = new PBXDictionary();
					pbxdictionary.Add("ATTRIBUTES", pbxlist);
					pbxdictionary.internalNewlines = false;
					base.Add("settings", pbxdictionary);
				}
				return true;
			}
			pbxdictionary = this._data["settings"] as PBXDictionary;
			pbxdictionary.internalNewlines = false;
			if (pbxdictionary.ContainsKey("ATTRIBUTES"))
			{
				PBXList pbxlist = pbxdictionary["ATTRIBUTES"] as PBXList;
				pbxlist.internalNewlines = false;
				if (weak)
				{
					pbxlist.Add("Weak");
				}
				else
				{
					pbxlist.Remove("Weak");
				}
				pbxdictionary.Add("ATTRIBUTES", pbxlist);
				base.Add("settings", pbxdictionary);
				return true;
			}
			if (weak)
			{
				PBXList pbxlist = new PBXList();
				pbxlist.internalNewlines = false;
				pbxlist.Add("Weak");
				pbxdictionary.Add("ATTRIBUTES", pbxlist);
				return true;
			}
			return false;
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x000413F8 File Offset: 0x0003F5F8
		public bool AddCompilerFlag(string flag)
		{
			if (!this._data.ContainsKey("settings"))
			{
				this._data["settings"] = new PBXDictionary();
			}
			if (!((PBXDictionary)this._data["settings"]).ContainsKey("COMPILER_FLAGS"))
			{
				((PBXDictionary)this._data["settings"]).Add("COMPILER_FLAGS", flag);
				return true;
			}
			string[] array = ((string)((PBXDictionary)this._data["settings"])["COMPILER_FLAGS"]).Split(new char[] { ' ' });
			foreach (string text in array)
			{
				if (text.CompareTo(flag) == 0)
				{
					return false;
				}
			}
			((PBXDictionary)this._data["settings"])["COMPILER_FLAGS"] = string.Join(" ", array) + " " + flag;
			return true;
		}

		// Token: 0x0400085D RID: 2141
		private const string FILE_REF_KEY = "fileRef";

		// Token: 0x0400085E RID: 2142
		private const string SETTINGS_KEY = "settings";

		// Token: 0x0400085F RID: 2143
		private const string ATTRIBUTES_KEY = "ATTRIBUTES";

		// Token: 0x04000860 RID: 2144
		private const string WEAK_VALUE = "Weak";

		// Token: 0x04000861 RID: 2145
		private const string COMPILER_FLAGS_KEY = "COMPILER_FLAGS";

		// Token: 0x04000862 RID: 2146
		public string name;
	}
}
