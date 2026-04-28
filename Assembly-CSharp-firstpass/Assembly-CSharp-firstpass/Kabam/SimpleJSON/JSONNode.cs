using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Kabam.SimpleJSON
{
	// Token: 0x020001EA RID: 490
	public class JSONNode
	{
		// Token: 0x06000F31 RID: 3889 RVA: 0x0003EEB0 File Offset: 0x0003D0B0
		public virtual void Add(string aKey, JSONNode aItem)
		{
		}

		// Token: 0x17000271 RID: 625
		public virtual JSONNode this[int aIndex]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000272 RID: 626
		public virtual JSONNode this[string aKey]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x0003EEC4 File Offset: 0x0003D0C4
		// (set) Token: 0x06000F37 RID: 3895 RVA: 0x0003EECC File Offset: 0x0003D0CC
		public virtual string Value
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x0003EED0 File Offset: 0x0003D0D0
		public virtual int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x0003EED4 File Offset: 0x0003D0D4
		public virtual void Add(JSONNode aItem)
		{
			this.Add(string.Empty, aItem);
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x0003EEE4 File Offset: 0x0003D0E4
		public virtual JSONNode Remove(string aKey)
		{
			return null;
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0003EEE8 File Offset: 0x0003D0E8
		public virtual JSONNode Remove(int aIndex)
		{
			return null;
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0003EEEC File Offset: 0x0003D0EC
		public virtual JSONNode Remove(JSONNode aNode)
		{
			return aNode;
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x0003EEF0 File Offset: 0x0003D0F0
		public virtual IEnumerable<JSONNode> Childs
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x0003EF0C File Offset: 0x0003D10C
		public IEnumerable<JSONNode> DeepChilds
		{
			get
			{
				foreach (JSONNode C in this.Childs)
				{
					foreach (JSONNode D in C.DeepChilds)
					{
						yield return D;
					}
				}
				yield break;
			}
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0003EF30 File Offset: 0x0003D130
		public override string ToString()
		{
			return "JSONNode";
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0003EF38 File Offset: 0x0003D138
		public virtual string ToString(string aPrefix)
		{
			return "JSONNode";
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x0003EF40 File Offset: 0x0003D140
		// (set) Token: 0x06000F42 RID: 3906 RVA: 0x0003EF64 File Offset: 0x0003D164
		public virtual int AsInt
		{
			get
			{
				int num = 0;
				if (int.TryParse(this.Value, out num))
				{
					return num;
				}
				return 0;
			}
			set
			{
				this.Value = value.ToString();
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000F43 RID: 3907 RVA: 0x0003EF74 File Offset: 0x0003D174
		// (set) Token: 0x06000F44 RID: 3908 RVA: 0x0003EF9C File Offset: 0x0003D19C
		public virtual long AsLong
		{
			get
			{
				long num = 0L;
				if (long.TryParse(this.Value, out num))
				{
					return num;
				}
				return 0L;
			}
			set
			{
				this.Value = value.ToString();
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000F45 RID: 3909 RVA: 0x0003EFAC File Offset: 0x0003D1AC
		// (set) Token: 0x06000F46 RID: 3910 RVA: 0x0003EFD8 File Offset: 0x0003D1D8
		public virtual float AsFloat
		{
			get
			{
				float num = 0f;
				if (float.TryParse(this.Value, out num))
				{
					return num;
				}
				return 0f;
			}
			set
			{
				this.Value = value.ToString();
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x0003EFE8 File Offset: 0x0003D1E8
		// (set) Token: 0x06000F48 RID: 3912 RVA: 0x0003F01C File Offset: 0x0003D21C
		public virtual double AsDouble
		{
			get
			{
				double num = 0.0;
				if (double.TryParse(this.Value, out num))
				{
					return num;
				}
				return 0.0;
			}
			set
			{
				this.Value = value.ToString();
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x0003F02C File Offset: 0x0003D22C
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x0003F060 File Offset: 0x0003D260
		public virtual bool AsBool
		{
			get
			{
				bool flag = false;
				if (bool.TryParse(this.Value, out flag))
				{
					return flag;
				}
				return !string.IsNullOrEmpty(this.Value);
			}
			set
			{
				this.Value = ((!value) ? "false" : "true");
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x0003F080 File Offset: 0x0003D280
		public virtual JSONArray AsArray
		{
			get
			{
				return this as JSONArray;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x0003F088 File Offset: 0x0003D288
		public virtual JSONClass AsObject
		{
			get
			{
				return this as JSONClass;
			}
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x0003F090 File Offset: 0x0003D290
		public override bool Equals(object obj)
		{
			return object.ReferenceEquals(this, obj);
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0003F09C File Offset: 0x0003D29C
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x0003F0A4 File Offset: 0x0003D2A4
		internal static string Escape(string aText)
		{
			string text = string.Empty;
			foreach (char c in aText)
			{
				char c2 = c;
				switch (c2)
				{
				case '\b':
					text += "\\b";
					break;
				case '\t':
					text += "\\t";
					break;
				case '\n':
					text += "\\n";
					break;
				default:
					if (c2 != '"')
					{
						if (c2 != '\\')
						{
							text += c;
						}
						else
						{
							text += "\\\\";
						}
					}
					else
					{
						text += "\\\"";
					}
					break;
				case '\f':
					text += "\\f";
					break;
				case '\r':
					text += "\\r";
					break;
				}
			}
			return text;
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x0003F1A0 File Offset: 0x0003D3A0
		public static JSONNode Parse(string aJSON)
		{
			Stack<JSONNode> stack = new Stack<JSONNode>();
			JSONNode jsonnode = null;
			int i = 0;
			string text = string.Empty;
			string text2 = string.Empty;
			bool flag = false;
			while (i < aJSON.Length)
			{
				char c = aJSON[i];
				switch (c)
				{
				case '\t':
					goto IL_0333;
				case '\n':
				case '\r':
					break;
				default:
					switch (c)
					{
					case ' ':
						goto IL_0333;
					default:
						switch (c)
						{
						case '[':
							if (flag)
							{
								text += aJSON[i];
								goto IL_0467;
							}
							stack.Push(new JSONArray());
							if (jsonnode != null)
							{
								text2 = text2.Trim();
								if (jsonnode is JSONArray)
								{
									jsonnode.Add(stack.Peek());
								}
								else if (text2 != string.Empty)
								{
									jsonnode.Add(text2, stack.Peek());
								}
							}
							text2 = string.Empty;
							text = string.Empty;
							jsonnode = stack.Peek();
							goto IL_0467;
						case '\\':
							i++;
							if (flag)
							{
								char c2 = aJSON[i];
								char c3 = c2;
								switch (c3)
								{
								case 'n':
									text += '\n';
									break;
								default:
									if (c3 != 'b')
									{
										if (c3 != 'f')
										{
											text += c2;
										}
										else
										{
											text += '\f';
										}
									}
									else
									{
										text += '\b';
									}
									break;
								case 'r':
									text += '\r';
									break;
								case 't':
									text += '\t';
									break;
								case 'u':
								{
									string text3 = aJSON.Substring(i + 1, 4);
									text += (char)int.Parse(text3, NumberStyles.AllowHexSpecifier);
									i += 4;
									break;
								}
								}
							}
							goto IL_0467;
						case ']':
							break;
						default:
							switch (c)
							{
							case '{':
								if (flag)
								{
									text += aJSON[i];
									goto IL_0467;
								}
								stack.Push(new JSONClass());
								if (jsonnode != null)
								{
									text2 = text2.Trim();
									if (jsonnode is JSONArray)
									{
										jsonnode.Add(stack.Peek());
									}
									else if (text2 != string.Empty)
									{
										jsonnode.Add(text2, stack.Peek());
									}
								}
								text2 = string.Empty;
								text = string.Empty;
								jsonnode = stack.Peek();
								goto IL_0467;
							default:
								if (c != ',')
								{
									if (c != ':')
									{
										text += aJSON[i];
										goto IL_0467;
									}
									if (flag)
									{
										text += aJSON[i];
										goto IL_0467;
									}
									text2 = text;
									text = string.Empty;
									goto IL_0467;
								}
								else
								{
									if (flag)
									{
										text += aJSON[i];
										goto IL_0467;
									}
									if (text != string.Empty)
									{
										if (jsonnode is JSONArray)
										{
											jsonnode.Add(text);
										}
										else if (text2 != string.Empty)
										{
											jsonnode.Add(text2, text);
										}
									}
									text2 = string.Empty;
									text = string.Empty;
									goto IL_0467;
								}
								break;
							case '}':
								break;
							}
							break;
						}
						if (flag)
						{
							text += aJSON[i];
						}
						else
						{
							if (stack.Count == 0)
							{
								throw new Exception("JSON Parse: Too many closing brackets");
							}
							stack.Pop();
							if (text != string.Empty)
							{
								text2 = text2.Trim();
								if (jsonnode is JSONArray)
								{
									jsonnode.Add(text);
								}
								else if (text2 != string.Empty)
								{
									jsonnode.Add(text2, text);
								}
							}
							text2 = string.Empty;
							text = string.Empty;
							if (stack.Count > 0)
							{
								jsonnode = stack.Peek();
							}
						}
						break;
					case '"':
						flag ^= true;
						break;
					}
					break;
				}
				IL_0467:
				i++;
				continue;
				IL_0333:
				if (flag)
				{
					text += aJSON[i];
				}
				goto IL_0467;
			}
			if (flag)
			{
				throw new Exception("JSON Parse: Quotation marks seems to be messed up.");
			}
			return jsonnode;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x0003F638 File Offset: 0x0003D838
		public virtual void Serialize(BinaryWriter aWriter)
		{
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0003F63C File Offset: 0x0003D83C
		public void SaveToStream(Stream aData)
		{
			BinaryWriter binaryWriter = new BinaryWriter(aData);
			this.Serialize(binaryWriter);
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x0003F658 File Offset: 0x0003D858
		public void SaveToCompressedStream(Stream aData)
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x0003F664 File Offset: 0x0003D864
		public void SaveToCompressedFile(string aFileName)
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0003F670 File Offset: 0x0003D870
		public string SaveToCompressedBase64()
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x0003F67C File Offset: 0x0003D87C
		public void SaveToFile(string aFileName)
		{
			Directory.CreateDirectory(new FileInfo(aFileName).Directory.FullName);
			using (FileStream fileStream = File.OpenWrite(aFileName))
			{
				this.SaveToStream(fileStream);
			}
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x0003F6DC File Offset: 0x0003D8DC
		public string SaveToBase64()
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				this.SaveToStream(memoryStream);
				memoryStream.Position = 0L;
				text = Convert.ToBase64String(memoryStream.ToArray());
			}
			return text;
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x0003F740 File Offset: 0x0003D940
		public static JSONNode Deserialize(BinaryReader aReader)
		{
			JSONBinaryTag jsonbinaryTag = (JSONBinaryTag)aReader.ReadByte();
			switch (jsonbinaryTag)
			{
			case JSONBinaryTag.Array:
			{
				int num = aReader.ReadInt32();
				JSONArray jsonarray = new JSONArray();
				for (int i = 0; i < num; i++)
				{
					jsonarray.Add(JSONNode.Deserialize(aReader));
				}
				return jsonarray;
			}
			case JSONBinaryTag.Class:
			{
				int num2 = aReader.ReadInt32();
				JSONClass jsonclass = new JSONClass();
				for (int j = 0; j < num2; j++)
				{
					string text = aReader.ReadString();
					JSONNode jsonnode = JSONNode.Deserialize(aReader);
					jsonclass.Add(text, jsonnode);
				}
				return jsonclass;
			}
			case JSONBinaryTag.Value:
				return new JSONData(aReader.ReadString());
			case JSONBinaryTag.IntValue:
				return new JSONData(aReader.ReadInt32());
			case JSONBinaryTag.DoubleValue:
				return new JSONData(aReader.ReadDouble());
			case JSONBinaryTag.BoolValue:
				return new JSONData(aReader.ReadBoolean());
			case JSONBinaryTag.FloatValue:
				return new JSONData(aReader.ReadSingle());
			default:
				throw new Exception("Error deserializing JSON. Unknown tag: " + jsonbinaryTag);
			}
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x0003F844 File Offset: 0x0003DA44
		public static JSONNode LoadFromCompressedFile(string aFileName)
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x0003F850 File Offset: 0x0003DA50
		public static JSONNode LoadFromCompressedStream(Stream aData)
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x0003F85C File Offset: 0x0003DA5C
		public static JSONNode LoadFromCompressedBase64(string aBase64)
		{
			throw new Exception("Can't use compressed functions. You need include the SharpZipLib and uncomment the define at the top of SimpleJSON");
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x0003F868 File Offset: 0x0003DA68
		public static JSONNode LoadFromStream(Stream aData)
		{
			JSONNode jsonnode;
			using (BinaryReader binaryReader = new BinaryReader(aData))
			{
				jsonnode = JSONNode.Deserialize(binaryReader);
			}
			return jsonnode;
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x0003F8B8 File Offset: 0x0003DAB8
		public static JSONNode LoadFromFile(string aFileName)
		{
			JSONNode jsonnode;
			using (FileStream fileStream = File.OpenRead(aFileName))
			{
				jsonnode = JSONNode.LoadFromStream(fileStream);
			}
			return jsonnode;
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x0003F908 File Offset: 0x0003DB08
		public static JSONNode LoadFromBase64(string aBase64)
		{
			byte[] array = Convert.FromBase64String(aBase64);
			return JSONNode.LoadFromStream(new MemoryStream(array)
			{
				Position = 0L
			});
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x0003F934 File Offset: 0x0003DB34
		public static implicit operator JSONNode(string s)
		{
			return new JSONData(s);
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x0003F93C File Offset: 0x0003DB3C
		public static implicit operator string(JSONNode d)
		{
			return (!(d == null)) ? d.Value : null;
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x0003F958 File Offset: 0x0003DB58
		public static bool operator ==(JSONNode a, object b)
		{
			return (b == null && a is JSONLazyCreator) || object.ReferenceEquals(a, b);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x0003F974 File Offset: 0x0003DB74
		public static bool operator !=(JSONNode a, object b)
		{
			return !(a == b);
		}
	}
}
