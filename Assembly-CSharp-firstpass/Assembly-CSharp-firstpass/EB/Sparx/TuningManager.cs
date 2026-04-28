using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace EB.Sparx
{
	// Token: 0x0200019B RID: 411
	public class TuningManager : SubSystem
	{
		// Token: 0x06000C5E RID: 3166 RVA: 0x00036194 File Offset: 0x00034394
		public override void Initialize(Config config)
		{
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x00036198 File Offset: 0x00034398
		public override void Connect()
		{
			this.Refresh();
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x000361A0 File Offset: 0x000343A0
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x000361A4 File Offset: 0x000343A4
		public void Refresh()
		{
			Request request = base.Hub.ApiEndPoint.Get("/tuning");
			base.Hub.ApiEndPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					this.OnRefresh(string.Empty, res.arrayList);
				}
				else
				{
					this.OnRefresh(res.localizedError, null);
				}
			});
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x000361E8 File Offset: 0x000343E8
		private void OnRefresh(string error, ArrayList data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				base.FatalError(error);
				return;
			}
			base.State = SubSystemState.Connected;
			this._data.Clear();
			foreach (object obj in data)
			{
				Hashtable hashtable = (Hashtable)obj;
				Dot.DeepCopy(hashtable, this._data);
			}
			Debug.Log("Got data: " + JSON.Stringify(this._data), new object[0]);
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x000362A0 File Offset: 0x000344A0
		public void Apply(object instance, FieldInfo field, string name)
		{
			if (field.FieldType.IsPrimitive || field.FieldType == typeof(string))
			{
				object obj = Dot.Find(name, this._data);
				if (obj != null)
				{
					obj = Convert.ChangeType(obj, field.FieldType);
					if (obj != null)
					{
						field.SetValue(instance, obj);
					}
				}
			}
			else if (field.FieldType.IsEnum)
			{
				object obj2 = Dot.Find(name, this._data);
				if (obj2 != null)
				{
					obj2 = Enum.Parse(field.FieldType, obj2.ToString(), true);
					if (obj2 != null)
					{
						field.SetValue(instance, obj2);
					}
				}
			}
			else if (field.FieldType.IsArray || field.FieldType.IsSubclassOf(typeof(IList)))
			{
				IList list = (IList)field.GetValue(instance);
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						string text = name + '.' + i;
						object obj3 = Dot.Find(text, this._data);
						if (obj3 != null)
						{
							object obj4 = list[i];
							if (obj4 != null)
							{
								if (obj4.GetType() == typeof(string))
								{
									list[i] = obj3.ToString();
								}
								else if (obj4.GetType().IsPrimitive)
								{
									obj3 = Convert.ChangeType(obj3, obj4.GetType());
									if (obj3 != null)
									{
										list[i] = obj3;
									}
								}
								else
								{
									this.Apply(obj4, text);
								}
							}
						}
					}
				}
			}
			else if (field.FieldType.IsClass)
			{
				Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(field.FieldType);
				if (classInfo != null)
				{
					object value = field.GetValue(instance);
					if (value != null)
					{
						this.Apply(value, name + "." + StringUtil.SafeKey(field.Name));
					}
				}
			}
			else if (instance != null)
			{
				Serialization.CachedClassInfo classInfo2 = Serialization.GetClassInfo(instance.GetType());
				if (classInfo2 != null)
				{
					this.Apply(instance, name);
				}
			}
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x000364CC File Offset: 0x000346CC
		public void Apply(object instance, string name)
		{
			if (instance == null)
			{
				return;
			}
			Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(instance.GetType());
			if (classInfo != null)
			{
				foreach (KeyValuePair<string, FieldInfo> keyValuePair in classInfo.fields)
				{
					string text = name + "." + StringUtil.SafeKey(keyValuePair.Key);
					this.Apply(instance, keyValuePair.Value, text);
				}
			}
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x0003656C File Offset: 0x0003476C
		public string GetString(string name, string defaultValue)
		{
			return Dot.String(name, this._data, defaultValue);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0003657C File Offset: 0x0003477C
		public int GetInt(string name, int defaultValue)
		{
			return Dot.Integer(name, this._data, defaultValue);
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x0003658C File Offset: 0x0003478C
		public bool GetBool(string name, bool defaultValue)
		{
			return Dot.Bool(name, this._data, defaultValue);
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0003659C File Offset: 0x0003479C
		public float GetFloat(string name, float defaultValue)
		{
			return Dot.Single(name, this._data, defaultValue);
		}

		// Token: 0x04000708 RID: 1800
		private Hashtable _data = new Hashtable();
	}
}
