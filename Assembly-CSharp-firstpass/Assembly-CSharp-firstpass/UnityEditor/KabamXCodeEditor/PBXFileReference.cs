using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x020001FE RID: 510
	public class PBXFileReference : PBXObject
	{
		// Token: 0x06000FE3 RID: 4067 RVA: 0x000418B8 File Offset: 0x0003FAB8
		public PBXFileReference(string guid, PBXDictionary dictionary)
			: base(guid, dictionary)
		{
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x00041924 File Offset: 0x0003FB24
		public PBXFileReference(string filePath, TreeEnum tree = TreeEnum.SOURCE_ROOT)
		{
			string text = "\"" + filePath + "\"";
			base.Add("path", text);
			base.Add("name", Path.GetFileName(filePath));
			base.Add("sourceTree", (!Path.IsPathRooted(filePath)) ? this.trees[tree] : this.trees[TreeEnum.ABSOLUTE]);
			this.GuessFileType();
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x00041CCC File Offset: 0x0003FECC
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

		// Token: 0x06000FE7 RID: 4071 RVA: 0x00041CF8 File Offset: 0x0003FEF8
		private void GuessFileType()
		{
			base.Remove("explicitFileType");
			base.Remove("lastKnownFileType");
			string extension = Path.GetExtension((string)this._data["name"]);
			if (!PBXFileReference.typeNames.ContainsKey(extension))
			{
				Debug.LogWarning("Unknown file extension: " + extension + "\nPlease add extension and Xcode type to PBXFileReference.types");
				return;
			}
			base.Add("lastKnownFileType", PBXFileReference.typeNames[extension]);
			this.buildPhase = PBXFileReference.typePhases[extension];
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x00041D88 File Offset: 0x0003FF88
		private void SetFileType(string fileType)
		{
			base.Remove("explicitFileType");
			base.Remove("lastKnownFileType");
			base.Add("explicitFileType", fileType);
		}

		// Token: 0x04000865 RID: 2149
		protected const string PATH_KEY = "path";

		// Token: 0x04000866 RID: 2150
		protected const string NAME_KEY = "name";

		// Token: 0x04000867 RID: 2151
		protected const string SOURCETREE_KEY = "sourceTree";

		// Token: 0x04000868 RID: 2152
		protected const string EXPLICIT_FILE_TYPE_KEY = "explicitFileType";

		// Token: 0x04000869 RID: 2153
		protected const string LASTKNOWN_FILE_TYPE_KEY = "lastKnownFileType";

		// Token: 0x0400086A RID: 2154
		protected const string ENCODING_KEY = "fileEncoding";

		// Token: 0x0400086B RID: 2155
		public string buildPhase;

		// Token: 0x0400086C RID: 2156
		public readonly Dictionary<TreeEnum, string> trees = new Dictionary<TreeEnum, string>
		{
			{
				TreeEnum.ABSOLUTE,
				"\"<absolute>\""
			},
			{
				TreeEnum.GROUP,
				"\"<group>\""
			},
			{
				TreeEnum.BUILT_PRODUCTS_DIR,
				"BUILT_PRODUCTS_DIR"
			},
			{
				TreeEnum.DEVELOPER_DIR,
				"DEVELOPER_DIR"
			},
			{
				TreeEnum.SDKROOT,
				"SDKROOT"
			},
			{
				TreeEnum.SOURCE_ROOT,
				"SOURCE_ROOT"
			}
		};

		// Token: 0x0400086D RID: 2157
		public static readonly Dictionary<string, string> typeNames = new Dictionary<string, string>
		{
			{ ".a", "archive.ar" },
			{ ".app", "wrapper.application" },
			{ ".s", "sourcecode.asm" },
			{ ".c", "sourcecode.c.c" },
			{ ".cpp", "sourcecode.cpp.cpp" },
			{ ".cs", "sourcecode.cpp.cpp" },
			{ ".framework", "wrapper.framework" },
			{ ".h", "sourcecode.c.h" },
			{ ".icns", "image.icns" },
			{ ".m", "sourcecode.c.objc" },
			{ ".mm", "sourcecode.cpp.objcpp" },
			{ ".nib", "wrapper.nib" },
			{ ".plist", "text.plist.xml" },
			{ ".png", "image.png" },
			{ ".rtf", "text.rtf" },
			{ ".tiff", "image.tiff" },
			{ ".txt", "text" },
			{ ".xcodeproj", "wrapper.pb-project" },
			{ ".xib", "file.xib" },
			{ ".strings", "text.plist.strings" },
			{ ".bundle", "wrapper.plug-in" },
			{ ".dylib", "compiled.mach-o.dylib" }
		};

		// Token: 0x0400086E RID: 2158
		public static readonly Dictionary<string, string> typePhases = new Dictionary<string, string>
		{
			{ ".a", "PBXFrameworksBuildPhase" },
			{ ".app", null },
			{ ".s", "PBXSourcesBuildPhase" },
			{ ".c", "PBXSourcesBuildPhase" },
			{ ".cpp", "PBXSourcesBuildPhase" },
			{ ".cs", null },
			{ ".framework", "PBXFrameworksBuildPhase" },
			{ ".h", null },
			{ ".icns", "PBXResourcesBuildPhase" },
			{ ".m", "PBXSourcesBuildPhase" },
			{ ".mm", "PBXSourcesBuildPhase" },
			{ ".nib", "PBXResourcesBuildPhase" },
			{ ".plist", "PBXResourcesBuildPhase" },
			{ ".png", "PBXResourcesBuildPhase" },
			{ ".rtf", "PBXResourcesBuildPhase" },
			{ ".tiff", "PBXResourcesBuildPhase" },
			{ ".txt", "PBXResourcesBuildPhase" },
			{ ".xcodeproj", null },
			{ ".xib", "PBXResourcesBuildPhase" },
			{ ".strings", "PBXResourcesBuildPhase" },
			{ ".bundle", "PBXResourcesBuildPhase" },
			{ ".dylib", "PBXFrameworksBuildPhase" }
		};
	}
}
