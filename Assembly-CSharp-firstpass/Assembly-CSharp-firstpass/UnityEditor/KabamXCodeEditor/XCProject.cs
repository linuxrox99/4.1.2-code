using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x0200020E RID: 526
	public class XCProject : IDisposable
	{
		// Token: 0x06001044 RID: 4164 RVA: 0x0004348C File Offset: 0x0004168C
		public XCProject()
		{
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x00043494 File Offset: 0x00041694
		public XCProject(string filePath)
			: this()
		{
			if (!Directory.Exists(filePath))
			{
				Debug.LogWarning("Path does not exists.");
				return;
			}
			if (filePath.EndsWith(".xcodeproj"))
			{
				this.projectRootPath = Path.GetDirectoryName(filePath);
				this.filePath = filePath;
			}
			else
			{
				string[] directories = Directory.GetDirectories(filePath, "*.xcodeproj");
				if (directories.Length == 0)
				{
					Debug.LogWarning("Error: missing xcodeproj file");
					return;
				}
				this.projectRootPath = filePath;
				this.filePath = directories[0];
			}
			this.projectFileInfo = new FileInfo(Path.Combine(this.filePath, "project.pbxproj"));
			string text = this.projectFileInfo.OpenText().ReadToEnd();
			PBXParser pbxparser = new PBXParser();
			this._datastore = pbxparser.Decode(text);
			if (this._datastore == null)
			{
				throw new Exception("Project file not found at file path " + filePath);
			}
			if (!this._datastore.ContainsKey("objects"))
			{
				Debug.Log("Errore " + this._datastore.Count);
				return;
			}
			this._objects = (PBXDictionary)this._datastore["objects"];
			this.modified = false;
			this._rootObjectKey = (string)this._datastore["rootObject"];
			if (!string.IsNullOrEmpty(this._rootObjectKey))
			{
				this._project = new PBXProject(this._rootObjectKey, (PBXDictionary)this._objects[this._rootObjectKey]);
				this._rootGroup = new PBXGroup(this._rootObjectKey, (PBXDictionary)this._objects[this._project.mainGroupID]);
			}
			else
			{
				Debug.LogWarning("Error: project has no root object");
				this._project = null;
				this._rootGroup = null;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x00043664 File Offset: 0x00041864
		// (set) Token: 0x06001047 RID: 4167 RVA: 0x0004366C File Offset: 0x0004186C
		public string projectRootPath { get; private set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x00043678 File Offset: 0x00041878
		// (set) Token: 0x06001049 RID: 4169 RVA: 0x00043680 File Offset: 0x00041880
		public string filePath { get; private set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x0004368C File Offset: 0x0004188C
		public PBXProject project
		{
			get
			{
				return this._project;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x00043694 File Offset: 0x00041894
		public PBXGroup rootGroup
		{
			get
			{
				return this._rootGroup;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x0004369C File Offset: 0x0004189C
		public PBXDictionary<PBXBuildFile> buildFiles
		{
			get
			{
				if (this._buildFiles == null)
				{
					this._buildFiles = new PBXDictionary<PBXBuildFile>(this._objects);
				}
				return this._buildFiles;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x000436CC File Offset: 0x000418CC
		public PBXDictionary<PBXGroup> groups
		{
			get
			{
				if (this._groups == null)
				{
					this._groups = new PBXDictionary<PBXGroup>(this._objects);
				}
				return this._groups;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x000436FC File Offset: 0x000418FC
		public PBXDictionary<PBXFileReference> fileReferences
		{
			get
			{
				if (this._fileReferences == null)
				{
					this._fileReferences = new PBXDictionary<PBXFileReference>(this._objects);
				}
				return this._fileReferences;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x0004372C File Offset: 0x0004192C
		public PBXDictionary<PBXNativeTarget> nativeTargets
		{
			get
			{
				if (this._nativeTargets == null)
				{
					this._nativeTargets = new PBXDictionary<PBXNativeTarget>(this._objects);
				}
				return this._nativeTargets;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x0004375C File Offset: 0x0004195C
		public PBXDictionary<XCBuildConfiguration> buildConfigurations
		{
			get
			{
				if (this._buildConfigurations == null)
				{
					this._buildConfigurations = new PBXDictionary<XCBuildConfiguration>(this._objects);
				}
				return this._buildConfigurations;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x0004378C File Offset: 0x0004198C
		public PBXDictionary<XCConfigurationList> configurationLists
		{
			get
			{
				if (this._configurationLists == null)
				{
					this._configurationLists = new PBXDictionary<XCConfigurationList>(this._objects);
				}
				return this._configurationLists;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x000437BC File Offset: 0x000419BC
		public PBXDictionary<PBXFrameworksBuildPhase> frameworkBuildPhases
		{
			get
			{
				if (this._frameworkBuildPhases == null)
				{
					this._frameworkBuildPhases = new PBXDictionary<PBXFrameworksBuildPhase>(this._objects);
				}
				return this._frameworkBuildPhases;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x000437EC File Offset: 0x000419EC
		public PBXDictionary<PBXResourcesBuildPhase> resourcesBuildPhases
		{
			get
			{
				if (this._resourcesBuildPhases == null)
				{
					this._resourcesBuildPhases = new PBXDictionary<PBXResourcesBuildPhase>(this._objects);
				}
				return this._resourcesBuildPhases;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x0004381C File Offset: 0x00041A1C
		public PBXDictionary<PBXShellScriptBuildPhase> shellScriptBuildPhases
		{
			get
			{
				if (this._shellScriptBuildPhases == null)
				{
					this._shellScriptBuildPhases = new PBXDictionary<PBXShellScriptBuildPhase>(this._objects);
				}
				return this._shellScriptBuildPhases;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x0004384C File Offset: 0x00041A4C
		public PBXDictionary<PBXSourcesBuildPhase> sourcesBuildPhases
		{
			get
			{
				if (this._sourcesBuildPhases == null)
				{
					this._sourcesBuildPhases = new PBXDictionary<PBXSourcesBuildPhase>(this._objects);
				}
				return this._sourcesBuildPhases;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x0004387C File Offset: 0x00041A7C
		public PBXDictionary<PBXCopyFilesBuildPhase> copyBuildPhases
		{
			get
			{
				if (this._copyBuildPhases == null)
				{
					this._copyBuildPhases = new PBXDictionary<PBXCopyFilesBuildPhase>(this._objects);
				}
				return this._copyBuildPhases;
			}
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x000438AC File Offset: 0x00041AAC
		public bool AddOtherCFlags(string flag)
		{
			return this.AddOtherCFlags(new PBXList(flag));
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x000438BC File Offset: 0x00041ABC
		public bool AddOtherCFlags(PBXList flags)
		{
			foreach (KeyValuePair<string, XCBuildConfiguration> keyValuePair in this.buildConfigurations)
			{
				keyValuePair.Value.AddOtherCFlags(flags);
			}
			this.modified = true;
			return this.modified;
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x00043938 File Offset: 0x00041B38
		public bool AddLibrarySearchPaths(string path)
		{
			return this.AddLibrarySearchPaths(new PBXList(path));
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x00043948 File Offset: 0x00041B48
		public bool AddLibrarySearchPaths(PBXList paths)
		{
			foreach (KeyValuePair<string, XCBuildConfiguration> keyValuePair in this.buildConfigurations)
			{
				keyValuePair.Value.AddLibrarySearchPaths(paths, false);
			}
			this.modified = true;
			return this.modified;
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x000439C4 File Offset: 0x00041BC4
		public bool AddHeaderSearchPaths(string path)
		{
			return this.AddHeaderSearchPaths(new PBXList(path));
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x000439D4 File Offset: 0x00041BD4
		public bool AddHeaderSearchPaths(PBXList paths)
		{
			foreach (KeyValuePair<string, XCBuildConfiguration> keyValuePair in this.buildConfigurations)
			{
				keyValuePair.Value.AddHeaderSearchPaths(paths, false);
			}
			this.modified = true;
			return this.modified;
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x00043A50 File Offset: 0x00041C50
		public bool AddFrameworkSearchPaths(string path)
		{
			return this.AddFrameworkSearchPaths(new PBXList(path));
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x00043A60 File Offset: 0x00041C60
		public bool AddFrameworkSearchPaths(PBXList paths)
		{
			foreach (KeyValuePair<string, XCBuildConfiguration> keyValuePair in this.buildConfigurations)
			{
				keyValuePair.Value.AddFrameworkSearchPaths(paths, false);
			}
			this.modified = true;
			return this.modified;
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x00043ADC File Offset: 0x00041CDC
		public object GetObject(string guid)
		{
			return this._objects[guid];
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x00043AEC File Offset: 0x00041CEC
		public PBXDictionary AddFile(string filePath, PBXGroup parent = null, string tree = "SOURCE_ROOT", bool createBuildFiles = true, bool weak = false)
		{
			PBXDictionary pbxdictionary = new PBXDictionary();
			string text = string.Empty;
			if (Path.IsPathRooted(filePath))
			{
				text = filePath;
			}
			else if (tree.CompareTo("SDKROOT") != 0)
			{
				text = Path.Combine(Application.dataPath, filePath);
			}
			if (tree.CompareTo("SOURCE_ROOT") == 0)
			{
				Uri uri = new Uri(text);
				Uri uri2 = new Uri(this.projectRootPath + "/.");
				filePath = uri2.MakeRelativeUri(uri).ToString();
			}
			if (parent == null)
			{
				parent = this._rootGroup;
			}
			PBXFileReference pbxfileReference = this.GetFile(Path.GetFileName(filePath));
			if (pbxfileReference != null)
			{
				return null;
			}
			pbxfileReference = new PBXFileReference(filePath, (TreeEnum)((int)Enum.Parse(typeof(TreeEnum), tree)));
			parent.AddChild(pbxfileReference);
			this.fileReferences.Add(pbxfileReference);
			pbxdictionary.Add(pbxfileReference.guid, pbxfileReference);
			if (!string.IsNullOrEmpty(pbxfileReference.buildPhase) && createBuildFiles)
			{
				string buildPhase = pbxfileReference.buildPhase;
				switch (buildPhase)
				{
				case "PBXFrameworksBuildPhase":
					foreach (KeyValuePair<string, PBXFrameworksBuildPhase> keyValuePair in this.frameworkBuildPhases)
					{
						PBXBuildFile pbxbuildFile = new PBXBuildFile(pbxfileReference, weak);
						this.buildFiles.Add(pbxbuildFile);
						keyValuePair.Value.AddBuildFile(pbxbuildFile);
					}
					if (!string.IsNullOrEmpty(text) && tree.CompareTo("SOURCE_ROOT") == 0 && File.Exists(text))
					{
						string text2 = Path.Combine("$(SRCROOT)", Path.GetDirectoryName(filePath));
						this.AddLibrarySearchPaths(new PBXList(text2));
					}
					return pbxdictionary;
				case "PBXResourcesBuildPhase":
					foreach (KeyValuePair<string, PBXResourcesBuildPhase> keyValuePair2 in this.resourcesBuildPhases)
					{
						PBXBuildFile pbxbuildFile = new PBXBuildFile(pbxfileReference, weak);
						this.buildFiles.Add(pbxbuildFile);
						keyValuePair2.Value.AddBuildFile(pbxbuildFile);
					}
					return pbxdictionary;
				case "PBXShellScriptBuildPhase":
					foreach (KeyValuePair<string, PBXShellScriptBuildPhase> keyValuePair3 in this.shellScriptBuildPhases)
					{
						PBXBuildFile pbxbuildFile = new PBXBuildFile(pbxfileReference, weak);
						this.buildFiles.Add(pbxbuildFile);
						keyValuePair3.Value.AddBuildFile(pbxbuildFile);
					}
					return pbxdictionary;
				case "PBXSourcesBuildPhase":
					foreach (KeyValuePair<string, PBXSourcesBuildPhase> keyValuePair4 in this.sourcesBuildPhases)
					{
						PBXBuildFile pbxbuildFile = new PBXBuildFile(pbxfileReference, weak);
						this.buildFiles.Add(pbxbuildFile);
						keyValuePair4.Value.AddBuildFile(pbxbuildFile);
					}
					return pbxdictionary;
				case "PBXCopyFilesBuildPhase":
					foreach (KeyValuePair<string, PBXCopyFilesBuildPhase> keyValuePair5 in this.copyBuildPhases)
					{
						PBXBuildFile pbxbuildFile = new PBXBuildFile(pbxfileReference, weak);
						this.buildFiles.Add(pbxbuildFile);
						keyValuePair5.Value.AddBuildFile(pbxbuildFile);
					}
					return pbxdictionary;
				case null:
					break;
				default:
					Debug.LogWarning("fase non supportata def");
					return null;
					break;
				}
				Debug.LogWarning("fase non supportata null");
			}
			return pbxdictionary;
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x00043F64 File Offset: 0x00042164
		public bool AddFolder(string folderPath, PBXGroup parent = null, string[] exclude = null, bool recursive = true, bool createBuildFile = true)
		{
			if (!Directory.Exists(folderPath))
			{
				return false;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(folderPath);
			if (exclude == null)
			{
				exclude = new string[0];
			}
			if (parent == null)
			{
				parent = this.rootGroup;
			}
			PBXGroup group = this.GetGroup(directoryInfo.Name, null, parent);
			foreach (string text in Directory.GetDirectories(folderPath))
			{
				Debug.Log("DIR: " + text);
				if (text.EndsWith(".bundle"))
				{
					Debug.LogWarning("This is a special folder: " + text);
					this.AddFile(text, group, "SOURCE_ROOT", createBuildFile, false);
					Debug.Log("fatto");
				}
				else if (recursive)
				{
					Debug.Log("recursive");
					this.AddFolder(text, group, exclude, recursive, createBuildFile);
				}
			}
			string text2 = string.Format("{0}", string.Join("|", exclude));
			foreach (string text3 in Directory.GetFiles(folderPath))
			{
				if (!Regex.IsMatch(text3, text2))
				{
					this.AddFile(text3, group, "SOURCE_ROOT", createBuildFile, false);
				}
			}
			this.modified = true;
			return this.modified;
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x000440B4 File Offset: 0x000422B4
		public PBXFileReference GetFile(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			foreach (KeyValuePair<string, PBXFileReference> keyValuePair in this.fileReferences)
			{
				if (!string.IsNullOrEmpty(keyValuePair.Value.name) && keyValuePair.Value.name.CompareTo(name) == 0)
				{
					return keyValuePair.Value;
				}
			}
			return null;
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x00044160 File Offset: 0x00042360
		public PBXGroup GetGroup(string name, string path = null, PBXGroup parent = null)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			if (parent == null)
			{
				parent = this.rootGroup;
			}
			foreach (KeyValuePair<string, PBXGroup> keyValuePair in this.groups)
			{
				if (string.IsNullOrEmpty(keyValuePair.Value.name))
				{
					if (keyValuePair.Value.path.CompareTo(name) == 0)
					{
						return keyValuePair.Value;
					}
				}
				else if (keyValuePair.Value.name.CompareTo(name) == 0)
				{
					return keyValuePair.Value;
				}
			}
			PBXGroup pbxgroup = new PBXGroup(name, path, "SOURCE_ROOT");
			this.groups.Add(pbxgroup);
			parent.AddChild(pbxgroup);
			this.modified = true;
			return pbxgroup;
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x00044268 File Offset: 0x00042468
		public void ApplyMod(string rootPath, string pbxmod)
		{
			XCMod xcmod = new XCMod(rootPath, pbxmod);
			this.ApplyMod(xcmod);
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x00044284 File Offset: 0x00042484
		internal static string AddXcodeQuotes(string path)
		{
			return "\"\\\"" + path + "\\\"\"";
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x00044298 File Offset: 0x00042498
		public void ApplyMod(XCMod mod)
		{
			PBXGroup group = this.GetGroup(mod.group, null, null);
			foreach (object obj in mod.libs)
			{
				XCModFile xcmodFile = (XCModFile)obj;
				string text;
				if (xcmodFile.sourceTree.Equals("SDKROOT"))
				{
					text = Path.Combine("usr/lib", xcmodFile.filePath);
				}
				else
				{
					text = Path.Combine(mod.path, xcmodFile.filePath);
				}
				this.AddFile(text, group, xcmodFile.sourceTree, true, xcmodFile.isWeak);
			}
			PBXGroup group2 = this.GetGroup("Frameworks", null, null);
			foreach (object obj2 in mod.frameworks)
			{
				string text2 = (string)obj2;
				string[] array = text2.Split(new char[] { ':' });
				bool flag = array.Length > 1;
				string text3 = Path.Combine("System/Library/Frameworks", array[0]);
				this.AddFile(text3, group2, "SDKROOT", true, flag);
			}
			foreach (object obj3 in mod.files)
			{
				string text4 = (string)obj3;
				string text5 = Path.Combine(mod.path, text4);
				this.AddFile(text5, group, "SOURCE_ROOT", true, false);
			}
			foreach (object obj4 in mod.folders)
			{
				string text6 = (string)obj4;
				string text7 = XCProject.AddXcodeQuotes(Path.Combine(mod.path, text6));
				this.AddFolder(text7, group, (string[])mod.excludes.ToArray(), true, true);
			}
			foreach (object obj5 in mod.headerpaths)
			{
				string text8 = (string)obj5;
				string text9 = XCProject.AddXcodeQuotes(Path.Combine(mod.path, text8));
				this.AddHeaderSearchPaths(text9);
			}
			foreach (object obj6 in mod.librarysearchpaths)
			{
				string text10 = (string)obj6;
				string text11 = XCProject.AddXcodeQuotes(Path.Combine(mod.path, text10));
				this.AddLibrarySearchPaths(text11);
			}
			if (mod.frameworksearchpath != null)
			{
				foreach (object obj7 in mod.frameworksearchpath)
				{
					string text12 = (string)obj7;
					string text13 = XCProject.AddXcodeQuotes(Path.Combine(mod.path, text12));
					this.AddFrameworkSearchPaths(text13);
				}
			}
			this.Consolidate();
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x00044674 File Offset: 0x00042874
		public void Consolidate()
		{
			PBXDictionary pbxdictionary = new PBXDictionary();
			pbxdictionary.internalNewlines = true;
			pbxdictionary.Append<PBXBuildFile>(this.buildFiles);
			pbxdictionary.Append<PBXCopyFilesBuildPhase>(this.copyBuildPhases);
			pbxdictionary.Append<PBXFileReference>(this.fileReferences);
			pbxdictionary.Append<PBXFrameworksBuildPhase>(this.frameworkBuildPhases);
			pbxdictionary.Append<PBXGroup>(this.groups);
			pbxdictionary.Append<PBXNativeTarget>(this.nativeTargets);
			pbxdictionary.Add(this.project.guid, this.project.data);
			pbxdictionary.Append<PBXResourcesBuildPhase>(this.resourcesBuildPhases);
			pbxdictionary.Append<PBXShellScriptBuildPhase>(this.shellScriptBuildPhases);
			pbxdictionary.Append<PBXSourcesBuildPhase>(this.sourcesBuildPhases);
			pbxdictionary.Append<XCBuildConfiguration>(this.buildConfigurations);
			pbxdictionary.Append<XCConfigurationList>(this.configurationLists);
			this._objects = pbxdictionary;
		}

		// Token: 0x06001068 RID: 4200 RVA: 0x00044738 File Offset: 0x00042938
		public void Backup()
		{
			string text = Path.Combine(this.filePath, "project.backup.pbxproj");
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			File.Copy(Path.Combine(this.filePath, "project.pbxproj"), text);
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x00044780 File Offset: 0x00042980
		public void Save()
		{
			PBXDictionary pbxdictionary = new PBXDictionary();
			pbxdictionary.internalNewlines = true;
			pbxdictionary.Add("archiveVersion", 1);
			pbxdictionary.Add("classes", new PBXDictionary());
			pbxdictionary.Add("objectVersion", 46);
			this.Consolidate();
			pbxdictionary.Add("objects", this._objects);
			pbxdictionary.Add("rootObject", this._rootObjectKey);
			this.Backup();
			PBXParser pbxparser = new PBXParser();
			StreamWriter streamWriter = File.CreateText(Path.Combine(this.filePath, "project.pbxproj"));
			streamWriter.Write(pbxparser.Encode(pbxdictionary));
			streamWriter.Close();
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x0004482C File Offset: 0x00042A2C
		public Dictionary<string, object> objects
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x00044830 File Offset: 0x00042A30
		public void Dispose()
		{
		}

		// Token: 0x040008A5 RID: 2213
		private PBXDictionary _datastore;

		// Token: 0x040008A6 RID: 2214
		public PBXDictionary _objects;

		// Token: 0x040008A7 RID: 2215
		private PBXDictionary _configurations;

		// Token: 0x040008A8 RID: 2216
		private PBXGroup _rootGroup;

		// Token: 0x040008A9 RID: 2217
		private string _defaultConfigurationName;

		// Token: 0x040008AA RID: 2218
		private string _rootObjectKey;

		// Token: 0x040008AB RID: 2219
		private FileInfo projectFileInfo;

		// Token: 0x040008AC RID: 2220
		private string sourcePathRoot;

		// Token: 0x040008AD RID: 2221
		private bool modified;

		// Token: 0x040008AE RID: 2222
		private PBXDictionary<PBXBuildFile> _buildFiles;

		// Token: 0x040008AF RID: 2223
		private PBXDictionary<PBXGroup> _groups;

		// Token: 0x040008B0 RID: 2224
		private PBXDictionary<PBXFileReference> _fileReferences;

		// Token: 0x040008B1 RID: 2225
		private PBXDictionary<PBXNativeTarget> _nativeTargets;

		// Token: 0x040008B2 RID: 2226
		private PBXDictionary<PBXFrameworksBuildPhase> _frameworkBuildPhases;

		// Token: 0x040008B3 RID: 2227
		private PBXDictionary<PBXResourcesBuildPhase> _resourcesBuildPhases;

		// Token: 0x040008B4 RID: 2228
		private PBXDictionary<PBXShellScriptBuildPhase> _shellScriptBuildPhases;

		// Token: 0x040008B5 RID: 2229
		private PBXDictionary<PBXSourcesBuildPhase> _sourcesBuildPhases;

		// Token: 0x040008B6 RID: 2230
		private PBXDictionary<PBXCopyFilesBuildPhase> _copyBuildPhases;

		// Token: 0x040008B7 RID: 2231
		private PBXDictionary<XCBuildConfiguration> _buildConfigurations;

		// Token: 0x040008B8 RID: 2232
		private PBXDictionary<XCConfigurationList> _configurationLists;

		// Token: 0x040008B9 RID: 2233
		private PBXProject _project;
	}
}
