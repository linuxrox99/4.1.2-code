using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000158 RID: 344
	public class Data
	{
		// Token: 0x06000A0C RID: 2572 RVA: 0x0002ED00 File Offset: 0x0002CF00
		public Data(Id id)
		{
			this.userId = id;
			this.data = new Hashtable();
			this.fragments = new Hashtable();
			this.fullFetch = false;
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x0002ED38 File Offset: 0x0002CF38
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x0002ED40 File Offset: 0x0002CF40
		public Id userId { get; private set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x0002ED4C File Offset: 0x0002CF4C
		// (set) Token: 0x06000A10 RID: 2576 RVA: 0x0002ED54 File Offset: 0x0002CF54
		public Hashtable data { get; private set; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0002ED60 File Offset: 0x0002CF60
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0002ED68 File Offset: 0x0002CF68
		public Hashtable fragments { get; private set; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0002ED74 File Offset: 0x0002CF74
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x0002ED7C File Offset: 0x0002CF7C
		public bool fullFetch { get; private set; }

		// Token: 0x06000A15 RID: 2581 RVA: 0x0002ED88 File Offset: 0x0002CF88
		public void Load(string key)
		{
			object json = SecurePrefs.GetJSON(key);
			if (json != null && json is Hashtable)
			{
				this.StoreResult((Hashtable)json, true);
			}
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0002EDBC File Offset: 0x0002CFBC
		public void Save(string key)
		{
			SecurePrefs.SetJSON(key, this.fragments);
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0002EDCC File Offset: 0x0002CFCC
		public void StoreResult(Hashtable obj, bool full)
		{
			if (obj == null)
			{
				return;
			}
			if (full)
			{
				this.fullFetch = true;
			}
			foreach (object obj2 in obj)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				string text = dictionaryEntry.Key.ToString();
				this.data[text] = dictionaryEntry.Value;
				this.fragments[text] = new JSON.Fragment(JSON.Stringify(dictionaryEntry.Value));
			}
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0002EE80 File Offset: 0x0002D080
		public Hashtable Delta(Hashtable obj)
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj2 in obj)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				object obj3 = this.fragments[dictionaryEntry.Key];
				JSON.Fragment fragment = new JSON.Fragment(JSON.Stringify(dictionaryEntry.Value));
				if (obj3 == null || !this.Equal(obj3, fragment))
				{
					hashtable.Add(dictionaryEntry.Key, fragment);
				}
				else
				{
					Debug.Log("skipping save for key: " + dictionaryEntry.Key, new object[0]);
				}
			}
			return hashtable;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0002EF58 File Offset: 0x0002D158
		private bool Equal(object o1, object o2)
		{
			return JSON.Stringify(o1) == JSON.Stringify(o2);
		}
	}
}
