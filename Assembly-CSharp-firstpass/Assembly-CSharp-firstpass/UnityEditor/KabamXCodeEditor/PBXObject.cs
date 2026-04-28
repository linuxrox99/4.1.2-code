using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x02000202 RID: 514
	public class PBXObject
	{
		// Token: 0x06000FF5 RID: 4085 RVA: 0x00041FD8 File Offset: 0x000401D8
		public PBXObject()
		{
			this._data = new PBXDictionary();
			this._data["isa"] = base.GetType().Name;
			this._guid = PBXObject.GenerateGuid();
			this.internalNewlines = false;
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x00042024 File Offset: 0x00040224
		public PBXObject(string guid)
			: this()
		{
			if (PBXObject.IsGuid(guid))
			{
				this._guid = guid;
			}
		}

		// Token: 0x06000FF7 RID: 4087 RVA: 0x00042040 File Offset: 0x00040240
		public PBXObject(string guid, PBXDictionary dictionary)
			: this(guid)
		{
			if (!dictionary.ContainsKey("isa") || ((string)dictionary["isa"]).CompareTo(base.GetType().Name) != 0)
			{
				Debug.LogError("PBXDictionary is not a valid ISA object");
			}
			foreach (KeyValuePair<string, object> keyValuePair in dictionary)
			{
				this._data[keyValuePair.Key] = keyValuePair.Value;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x00042108 File Offset: 0x00040308
		public string guid
		{
			get
			{
				if (string.IsNullOrEmpty(this._guid))
				{
					this._guid = PBXObject.GenerateGuid();
				}
				return this._guid;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x0004212C File Offset: 0x0004032C
		public PBXDictionary data
		{
			get
			{
				if (this._data == null)
				{
					this._data = new PBXDictionary();
				}
				return this._data;
			}
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x0004214C File Offset: 0x0004034C
		public static bool IsGuid(string aString)
		{
			return Regex.IsMatch(aString, PBXObject.guidRegex);
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0004215C File Offset: 0x0004035C
		public static string GenerateGuid()
		{
			return Guid.NewGuid().ToString("N").Substring(8)
				.ToUpper();
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x00042188 File Offset: 0x00040388
		public void Add(string key, object obj)
		{
			this._data.Add(key, obj);
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x00042198 File Offset: 0x00040398
		public bool Remove(string key)
		{
			return this._data.Remove(key);
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x000421A8 File Offset: 0x000403A8
		public bool ContainsKey(string key)
		{
			return this._data.ContainsKey(key);
		}

		// Token: 0x0400087B RID: 2171
		protected const string ISA_KEY = "isa";

		// Token: 0x0400087C RID: 2172
		protected string _guid;

		// Token: 0x0400087D RID: 2173
		protected PBXDictionary _data;

		// Token: 0x0400087E RID: 2174
		private static string guidRegex = "[A-Fa-f0-9]{24}\\s*/\\*[^*]+\\*/";

		// Token: 0x0400087F RID: 2175
		public bool internalNewlines;
	}
}
