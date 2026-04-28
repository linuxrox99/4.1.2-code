using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Kabam.MiniJSON
{
	// Token: 0x020001F1 RID: 497
	public static class Json
	{
		// Token: 0x06000FB6 RID: 4022 RVA: 0x000406E4 File Offset: 0x0003E8E4
		public static object Deserialize(string json)
		{
			if (json == null)
			{
				return null;
			}
			return Json.Parser.Parse(json);
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x000406F4 File Offset: 0x0003E8F4
		public static string Serialize(object obj)
		{
			return Json.Serializer.Serialize(obj);
		}

		// Token: 0x020001F2 RID: 498
		private sealed class Parser : IDisposable
		{
			// Token: 0x06000FB8 RID: 4024 RVA: 0x000406FC File Offset: 0x0003E8FC
			private Parser(string jsonString)
			{
				this.json = new StringReader(jsonString);
			}

			// Token: 0x06000FB9 RID: 4025 RVA: 0x00040710 File Offset: 0x0003E910
			public static bool IsWordBreak(char c)
			{
				return char.IsWhiteSpace(c) || "{}[],:\"".IndexOf(c) != -1;
			}

			// Token: 0x06000FBA RID: 4026 RVA: 0x00040734 File Offset: 0x0003E934
			public static object Parse(string jsonString)
			{
				object obj;
				using (Json.Parser parser = new Json.Parser(jsonString))
				{
					obj = parser.ParseValue();
				}
				return obj;
			}

			// Token: 0x06000FBB RID: 4027 RVA: 0x00040784 File Offset: 0x0003E984
			public void Dispose()
			{
				this.json.Dispose();
				this.json = null;
			}

			// Token: 0x06000FBC RID: 4028 RVA: 0x00040798 File Offset: 0x0003E998
			private Dictionary<string, object> ParseObject()
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				this.json.Read();
				for (;;)
				{
					Json.Parser.TOKEN nextToken = this.NextToken;
					switch (nextToken)
					{
					case Json.Parser.TOKEN.NONE:
						goto IL_0037;
					default:
						if (nextToken != Json.Parser.TOKEN.COMMA)
						{
							string text = this.ParseString();
							if (text == null)
							{
								goto Block_2;
							}
							if (this.NextToken != Json.Parser.TOKEN.COLON)
							{
								goto Block_3;
							}
							this.json.Read();
							dictionary[text] = this.ParseValue();
						}
						break;
					case Json.Parser.TOKEN.CURLY_CLOSE:
						return dictionary;
					}
				}
				IL_0037:
				return null;
				Block_2:
				return null;
				Block_3:
				return null;
			}

			// Token: 0x06000FBD RID: 4029 RVA: 0x00040824 File Offset: 0x0003EA24
			private List<object> ParseArray()
			{
				List<object> list = new List<object>();
				this.json.Read();
				bool flag = true;
				while (flag)
				{
					Json.Parser.TOKEN nextToken = this.NextToken;
					Json.Parser.TOKEN token = nextToken;
					switch (token)
					{
					case Json.Parser.TOKEN.SQUARED_CLOSE:
						flag = false;
						break;
					default:
					{
						if (token == Json.Parser.TOKEN.NONE)
						{
							return null;
						}
						object obj = this.ParseByToken(nextToken);
						list.Add(obj);
						break;
					}
					case Json.Parser.TOKEN.COMMA:
						break;
					}
				}
				return list;
			}

			// Token: 0x06000FBE RID: 4030 RVA: 0x000408A0 File Offset: 0x0003EAA0
			private object ParseValue()
			{
				Json.Parser.TOKEN nextToken = this.NextToken;
				return this.ParseByToken(nextToken);
			}

			// Token: 0x06000FBF RID: 4031 RVA: 0x000408BC File Offset: 0x0003EABC
			private object ParseByToken(Json.Parser.TOKEN token)
			{
				switch (token)
				{
				case Json.Parser.TOKEN.CURLY_OPEN:
					return this.ParseObject();
				case Json.Parser.TOKEN.SQUARED_OPEN:
					return this.ParseArray();
				case Json.Parser.TOKEN.STRING:
					return this.ParseString();
				case Json.Parser.TOKEN.NUMBER:
					return this.ParseNumber();
				case Json.Parser.TOKEN.TRUE:
					return true;
				case Json.Parser.TOKEN.FALSE:
					return false;
				case Json.Parser.TOKEN.NULL:
					return null;
				}
				return null;
			}

			// Token: 0x06000FC0 RID: 4032 RVA: 0x00040934 File Offset: 0x0003EB34
			private string ParseString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				this.json.Read();
				bool flag = true;
				while (flag)
				{
					if (this.json.Peek() == -1)
					{
						break;
					}
					char c = this.NextChar;
					char c2 = c;
					if (c2 != '"')
					{
						if (c2 != '\\')
						{
							stringBuilder.Append(c);
						}
						else if (this.json.Peek() == -1)
						{
							flag = false;
						}
						else
						{
							c = this.NextChar;
							char c3 = c;
							switch (c3)
							{
							case 'n':
								stringBuilder.Append('\n');
								break;
							default:
								if (c3 != '"' && c3 != '/' && c3 != '\\')
								{
									if (c3 != 'b')
									{
										if (c3 == 'f')
										{
											stringBuilder.Append('\f');
										}
									}
									else
									{
										stringBuilder.Append('\b');
									}
								}
								else
								{
									stringBuilder.Append(c);
								}
								break;
							case 'r':
								stringBuilder.Append('\r');
								break;
							case 't':
								stringBuilder.Append('\t');
								break;
							case 'u':
							{
								char[] array = new char[4];
								for (int i = 0; i < 4; i++)
								{
									array[i] = this.NextChar;
								}
								stringBuilder.Append((char)Convert.ToInt32(new string(array), 16));
								break;
							}
							}
						}
					}
					else
					{
						flag = false;
					}
				}
				return stringBuilder.ToString();
			}

			// Token: 0x06000FC1 RID: 4033 RVA: 0x00040ACC File Offset: 0x0003ECCC
			private object ParseNumber()
			{
				string nextWord = this.NextWord;
				if (nextWord.IndexOf('.') == -1)
				{
					long num;
					long.TryParse(nextWord, out num);
					return num;
				}
				double num2;
				double.TryParse(nextWord, out num2);
				return num2;
			}

			// Token: 0x06000FC2 RID: 4034 RVA: 0x00040B10 File Offset: 0x0003ED10
			private void EatWhitespace()
			{
				while (char.IsWhiteSpace(this.PeekChar))
				{
					this.json.Read();
					if (this.json.Peek() == -1)
					{
						break;
					}
				}
			}

			// Token: 0x17000297 RID: 663
			// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x00040B4C File Offset: 0x0003ED4C
			private char PeekChar
			{
				get
				{
					return Convert.ToChar(this.json.Peek());
				}
			}

			// Token: 0x17000298 RID: 664
			// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x00040B60 File Offset: 0x0003ED60
			private char NextChar
			{
				get
				{
					return Convert.ToChar(this.json.Read());
				}
			}

			// Token: 0x17000299 RID: 665
			// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x00040B74 File Offset: 0x0003ED74
			private string NextWord
			{
				get
				{
					StringBuilder stringBuilder = new StringBuilder();
					while (!Json.Parser.IsWordBreak(this.PeekChar))
					{
						stringBuilder.Append(this.NextChar);
						if (this.json.Peek() == -1)
						{
							break;
						}
					}
					return stringBuilder.ToString();
				}
			}

			// Token: 0x1700029A RID: 666
			// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00040BC8 File Offset: 0x0003EDC8
			private Json.Parser.TOKEN NextToken
			{
				get
				{
					this.EatWhitespace();
					if (this.json.Peek() == -1)
					{
						return Json.Parser.TOKEN.NONE;
					}
					char peekChar = this.PeekChar;
					switch (peekChar)
					{
					case '"':
						return Json.Parser.TOKEN.STRING;
					default:
						switch (peekChar)
						{
						case '[':
							return Json.Parser.TOKEN.SQUARED_OPEN;
						default:
						{
							switch (peekChar)
							{
							case '{':
								return Json.Parser.TOKEN.CURLY_OPEN;
							case '}':
								this.json.Read();
								return Json.Parser.TOKEN.CURLY_CLOSE;
							}
							string nextWord = this.NextWord;
							switch (nextWord)
							{
							case "false":
								return Json.Parser.TOKEN.FALSE;
							case "true":
								return Json.Parser.TOKEN.TRUE;
							case "null":
								return Json.Parser.TOKEN.NULL;
							}
							return Json.Parser.TOKEN.NONE;
						}
						case ']':
							this.json.Read();
							return Json.Parser.TOKEN.SQUARED_CLOSE;
						}
						break;
					case ',':
						this.json.Read();
						return Json.Parser.TOKEN.COMMA;
					case '-':
					case '0':
					case '1':
					case '2':
					case '3':
					case '4':
					case '5':
					case '6':
					case '7':
					case '8':
					case '9':
						return Json.Parser.TOKEN.NUMBER;
					case ':':
						return Json.Parser.TOKEN.COLON;
					}
				}
			}

			// Token: 0x0400084C RID: 2124
			private const string WORD_BREAK = "{}[],:\"";

			// Token: 0x0400084D RID: 2125
			private StringReader json;

			// Token: 0x020001F3 RID: 499
			private enum TOKEN
			{
				// Token: 0x04000850 RID: 2128
				NONE,
				// Token: 0x04000851 RID: 2129
				CURLY_OPEN,
				// Token: 0x04000852 RID: 2130
				CURLY_CLOSE,
				// Token: 0x04000853 RID: 2131
				SQUARED_OPEN,
				// Token: 0x04000854 RID: 2132
				SQUARED_CLOSE,
				// Token: 0x04000855 RID: 2133
				COLON,
				// Token: 0x04000856 RID: 2134
				COMMA,
				// Token: 0x04000857 RID: 2135
				STRING,
				// Token: 0x04000858 RID: 2136
				NUMBER,
				// Token: 0x04000859 RID: 2137
				TRUE,
				// Token: 0x0400085A RID: 2138
				FALSE,
				// Token: 0x0400085B RID: 2139
				NULL
			}
		}

		// Token: 0x020001F4 RID: 500
		private sealed class Serializer
		{
			// Token: 0x06000FC7 RID: 4039 RVA: 0x00040D40 File Offset: 0x0003EF40
			private Serializer()
			{
				this.builder = new StringBuilder();
			}

			// Token: 0x06000FC8 RID: 4040 RVA: 0x00040D54 File Offset: 0x0003EF54
			public static string Serialize(object obj)
			{
				Json.Serializer serializer = new Json.Serializer();
				serializer.SerializeValue(obj);
				return serializer.builder.ToString();
			}

			// Token: 0x06000FC9 RID: 4041 RVA: 0x00040D7C File Offset: 0x0003EF7C
			private void SerializeValue(object value)
			{
				string text;
				IList list;
				IDictionary dictionary;
				if (value == null)
				{
					this.builder.Append("null");
				}
				else if ((text = value as string) != null)
				{
					this.SerializeString(text);
				}
				else if (value is bool)
				{
					this.builder.Append((!(bool)value) ? "false" : "true");
				}
				else if ((list = value as IList) != null)
				{
					this.SerializeArray(list);
				}
				else if ((dictionary = value as IDictionary) != null)
				{
					this.SerializeObject(dictionary);
				}
				else if (value is char)
				{
					this.SerializeString(new string((char)value, 1));
				}
				else
				{
					this.SerializeOther(value);
				}
			}

			// Token: 0x06000FCA RID: 4042 RVA: 0x00040E50 File Offset: 0x0003F050
			private void SerializeObject(IDictionary obj)
			{
				bool flag = true;
				this.builder.Append('{');
				foreach (object obj2 in obj.Keys)
				{
					if (!flag)
					{
						this.builder.Append(',');
					}
					this.SerializeString(obj2.ToString());
					this.builder.Append(':');
					this.SerializeValue(obj[obj2]);
					flag = false;
				}
				this.builder.Append('}');
			}

			// Token: 0x06000FCB RID: 4043 RVA: 0x00040F10 File Offset: 0x0003F110
			private void SerializeArray(IList anArray)
			{
				this.builder.Append('[');
				bool flag = true;
				foreach (object obj in anArray)
				{
					if (!flag)
					{
						this.builder.Append(',');
					}
					this.SerializeValue(obj);
					flag = false;
				}
				this.builder.Append(']');
			}

			// Token: 0x06000FCC RID: 4044 RVA: 0x00040FAC File Offset: 0x0003F1AC
			private void SerializeString(string str)
			{
				this.builder.Append('"');
				char[] array = str.ToCharArray();
				foreach (char c in array)
				{
					char c2 = c;
					switch (c2)
					{
					case '\b':
						this.builder.Append("\\b");
						break;
					case '\t':
						this.builder.Append("\\t");
						break;
					case '\n':
						this.builder.Append("\\n");
						break;
					default:
						if (c2 != '"')
						{
							if (c2 != '\\')
							{
								int num = Convert.ToInt32(c);
								if (num >= 32 && num <= 126)
								{
									this.builder.Append(c);
								}
								else
								{
									this.builder.Append("\\u");
									this.builder.Append(num.ToString("x4"));
								}
							}
							else
							{
								this.builder.Append("\\\\");
							}
						}
						else
						{
							this.builder.Append("\\\"");
						}
						break;
					case '\f':
						this.builder.Append("\\f");
						break;
					case '\r':
						this.builder.Append("\\r");
						break;
					}
				}
				this.builder.Append('"');
			}

			// Token: 0x06000FCD RID: 4045 RVA: 0x00041128 File Offset: 0x0003F328
			private void SerializeOther(object value)
			{
				if (value is float)
				{
					this.builder.Append(((float)value).ToString("R"));
				}
				else if (value is int || value is uint || value is long || value is sbyte || value is byte || value is short || value is ushort || value is ulong)
				{
					this.builder.Append(value);
				}
				else if (value is double || value is decimal)
				{
					this.builder.Append(Convert.ToDouble(value).ToString("R"));
				}
				else
				{
					this.SerializeString(value.ToString());
				}
			}

			// Token: 0x0400085C RID: 2140
			private StringBuilder builder;
		}
	}
}
