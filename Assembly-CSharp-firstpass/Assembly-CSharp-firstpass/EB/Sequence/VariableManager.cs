using System;
using System.Collections;
using EB.Sequence.Runtime;
using UnityEngine;

namespace EB.Sequence
{
	// Token: 0x020000E0 RID: 224
	public class VariableManager : MonoBehaviour
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x00023EFC File Offset: 0x000220FC
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x00023F04 File Offset: 0x00022104
		public static VariableManager Instance { get; private set; }

		// Token: 0x060006F8 RID: 1784 RVA: 0x00023F0C File Offset: 0x0002210C
		public void AddNode(Node node, string name)
		{
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				this._listeners[name] = arrayList;
			}
			arrayList.Remove(node);
			arrayList.Add(node);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00023F54 File Offset: 0x00022154
		public void RmvNode(Node node, string name)
		{
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList != null)
			{
				arrayList.Remove(node);
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00023F80 File Offset: 0x00022180
		public void Awake()
		{
			VariableManager.Instance = this;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00023F88 File Offset: 0x00022188
		public double GetNumber(string name, double defaultV)
		{
			object variable = this.GetVariable(name);
			double num;
			if (variable != null && double.TryParse(variable.ToString(), out num))
			{
				return num;
			}
			this.SetVariable(name, defaultV);
			return defaultV;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00023FC8 File Offset: 0x000221C8
		public string GetString(string name, string defaultV)
		{
			object variable = this.GetVariable(name);
			if (variable != null)
			{
				return variable.ToString();
			}
			this.SetVariable(name, defaultV);
			return defaultV;
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00023FF4 File Offset: 0x000221F4
		public virtual object GetVariable(string name)
		{
			return this._values[name];
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00024004 File Offset: 0x00022204
		public void RemoveVariable(string name)
		{
			this._values.Remove(name);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00024014 File Offset: 0x00022214
		public void SetVariable(string name, object value)
		{
			this._values[name] = value;
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					Node node = (Node)obj;
					node.GlobalValueChanged();
				}
			}
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000240A4 File Offset: 0x000222A4
		public void Save(Hashtable data)
		{
			foreach (object obj in this._values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				data[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00024120 File Offset: 0x00022320
		public void Load(Hashtable data)
		{
			this._values = new Hashtable(data);
		}

		// Token: 0x04000437 RID: 1079
		private Hashtable _values = new Hashtable();

		// Token: 0x04000438 RID: 1080
		private Hashtable _listeners = new Hashtable();
	}
}
