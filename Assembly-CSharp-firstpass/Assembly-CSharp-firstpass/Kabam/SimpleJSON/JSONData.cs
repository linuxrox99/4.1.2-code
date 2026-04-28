using System;
using System.IO;

namespace Kabam.SimpleJSON
{
	// Token: 0x020001ED RID: 493
	public class JSONData : JSONNode
	{
		// Token: 0x06000F80 RID: 3968 RVA: 0x0004019C File Offset: 0x0003E39C
		public JSONData(string aData)
		{
			this.m_Data = aData;
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x000401AC File Offset: 0x0003E3AC
		public JSONData(float aData)
		{
			this.AsFloat = aData;
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x000401BC File Offset: 0x0003E3BC
		public JSONData(double aData)
		{
			this.AsDouble = aData;
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x000401CC File Offset: 0x0003E3CC
		public JSONData(bool aData)
		{
			this.AsBool = aData;
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x000401DC File Offset: 0x0003E3DC
		public JSONData(int aData)
		{
			this.AsInt = aData;
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x000401EC File Offset: 0x0003E3EC
		public JSONData(long aData)
		{
			this.AsLong = aData;
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000F86 RID: 3974 RVA: 0x000401FC File Offset: 0x0003E3FC
		// (set) Token: 0x06000F87 RID: 3975 RVA: 0x00040204 File Offset: 0x0003E404
		public override string Value
		{
			get
			{
				return this.m_Data;
			}
			set
			{
				this.m_Data = value;
			}
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00040210 File Offset: 0x0003E410
		public override string ToString()
		{
			return "\"" + JSONNode.Escape(this.m_Data) + "\"";
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x0004022C File Offset: 0x0003E42C
		public override string ToString(string aPrefix)
		{
			return "\"" + JSONNode.Escape(this.m_Data) + "\"";
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00040248 File Offset: 0x0003E448
		public override void Serialize(BinaryWriter aWriter)
		{
			JSONData jsondata = new JSONData(string.Empty);
			jsondata.AsInt = this.AsInt;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(4);
				aWriter.Write(this.AsInt);
				return;
			}
			jsondata.AsLong = this.AsLong;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(8);
				aWriter.Write(this.AsLong);
				return;
			}
			jsondata.AsFloat = this.AsFloat;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(7);
				aWriter.Write(this.AsFloat);
				return;
			}
			jsondata.AsDouble = this.AsDouble;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(5);
				aWriter.Write(this.AsDouble);
				return;
			}
			jsondata.AsBool = this.AsBool;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(6);
				aWriter.Write(this.AsBool);
				return;
			}
			aWriter.Write(3);
			aWriter.Write(this.m_Data);
		}

		// Token: 0x04000842 RID: 2114
		private string m_Data;
	}
}
