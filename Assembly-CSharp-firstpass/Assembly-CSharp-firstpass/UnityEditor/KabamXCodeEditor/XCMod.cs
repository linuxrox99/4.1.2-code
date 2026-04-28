using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Kabam.MiniJSON;
using UnityEngine;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x0200020C RID: 524
	public class XCMod
	{
		// Token: 0x0600102E RID: 4142 RVA: 0x0004319C File Offset: 0x0004139C
		public XCMod(string projectPath, string filename)
		{
			FileInfo fileInfo = new FileInfo(filename);
			if (!fileInfo.Exists)
			{
				Debug.LogWarning("File does not exist.");
			}
			this.name = Path.GetFileNameWithoutExtension(filename);
			this.path = projectPath;
			string text = fileInfo.OpenText().ReadToEnd();
			Dictionary<string, object> dictionary = Json.Deserialize(text) as Dictionary<string, object>;
			this._datastore = new Hashtable(dictionary);
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x00043204 File Offset: 0x00041404
		// (set) Token: 0x06001030 RID: 4144 RVA: 0x0004320C File Offset: 0x0004140C
		public string name { get; private set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x00043218 File Offset: 0x00041418
		// (set) Token: 0x06001032 RID: 4146 RVA: 0x00043220 File Offset: 0x00041420
		public string path { get; private set; }

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x0004322C File Offset: 0x0004142C
		public string group
		{
			get
			{
				return (string)this._datastore["group"];
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x00043244 File Offset: 0x00041444
		public List<object> patches
		{
			get
			{
				return (List<object>)this._datastore["patches"];
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x0004325C File Offset: 0x0004145C
		public List<object> libs
		{
			get
			{
				if (this._libs == null)
				{
					List<object> list = (List<object>)this._datastore["libs"];
					int count = list.Count;
					this._libs = new List<object>(count);
					foreach (object obj in list)
					{
						string text = (string)obj;
						this._libs.Add(new XCModFile(text));
					}
				}
				return this._libs;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x00043308 File Offset: 0x00041508
		public List<object> librarysearchpaths
		{
			get
			{
				return (List<object>)this._datastore["librarysearchpaths"];
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x00043320 File Offset: 0x00041520
		public List<object> frameworks
		{
			get
			{
				return (List<object>)this._datastore["frameworks"];
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x00043338 File Offset: 0x00041538
		public List<object> frameworksearchpath
		{
			get
			{
				return (List<object>)this._datastore["frameworksearchpaths"];
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x00043350 File Offset: 0x00041550
		public List<object> headerpaths
		{
			get
			{
				return (List<object>)this._datastore["headerpaths"];
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x00043368 File Offset: 0x00041568
		public List<object> files
		{
			get
			{
				return (List<object>)this._datastore["files"];
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x00043380 File Offset: 0x00041580
		public List<object> folders
		{
			get
			{
				return (List<object>)this._datastore["folders"];
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00043398 File Offset: 0x00041598
		public List<object> excludes
		{
			get
			{
				return (List<object>)this._datastore["excludes"];
			}
		}

		// Token: 0x0400089E RID: 2206
		private Hashtable _datastore;

		// Token: 0x0400089F RID: 2207
		private List<object> _libs;
	}
}
