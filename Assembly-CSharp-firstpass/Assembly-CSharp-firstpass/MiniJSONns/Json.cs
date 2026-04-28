using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MiniJSONns
{
	// Token: 0x020001DD RID: 477
	public static class Json
	{
		// Token: 0x06000ED3 RID: 3795 RVA: 0x0003CFEC File Offset: 0x0003B1EC
		public static object Deserialize(string json)
		{
			if (json == null)
			{
				return null;
			}
			return Json.Parser.Parse(json);
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x0003CFFC File Offset: 0x0003B1FC
		public static string Serialize(object obj)
		{
			return Json.Serializer.Serialize(obj);
		}

		// Token: 0x020001DE RID: 478
		private sealed class Parser : IDisposable
		{
			// Token: 0x06000ED5 RID: 3797 RVA: 0x0003D004 File Offset: 0x0003B204
			private Parser(string jsonString)
			{
				this.json = new StringReader(jsonString);
			}

			// Token: 0x06000ED6 RID: 3798 RVA: 0x0003D018 File Offset: 0x0003B218
			public static object Parse(string jsonString)
			{
				object obj;
				using (Json.Parser parser = new Json.Parser(jsonString))
				{
					obj = parser.ParseValue();
				}
				return obj;
			}

			// Token: 0x06000ED7 RID: 3799 RVA: 0x0003D068 File Offset: 0x0003B268
			public void Dispose()
			{
				this.json.Dispose();
				this.json = null;
			}

			// Token: 0x06000ED8 RID: 3800 RVA: 0x0003D07C File Offset: 0x0003B27C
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

			// Token: 0x06000ED9 RID: 3801 RVA: 0x0003D108 File Offset: 0x0003B308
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

			// Token: 0x06000EDA RID: 3802 RVA: 0x0003D184 File Offset: 0x0003B384
			private object ParseValue()
			{
				Json.Parser.TOKEN nextToken = this.NextToken;
				return this.ParseByToken(nextToken);
			}

			// Token: 0x06000EDB RID: 3803 RVA: 0x0003D1A0 File Offset: 0x0003B3A0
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

			// Token: 0x06000EDC RID: 3804 RVA: 0x0003D218 File Offset: 0x0003B418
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
								StringBuilder stringBuilder2 = new StringBuilder();
								for (int i = 0; i < 4; i++)
								{
									stringBuilder2.Append(this.NextChar);
								}
								stringBuilder.Append((char)Convert.ToInt32(stringBuilder2.ToString(), 16));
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

			// Token: 0x06000EDD RID: 3805 RVA: 0x0003D3B0 File Offset: 0x0003B5B0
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

			// Token: 0x06000EDE RID: 3806 RVA: 0x0003D3F4 File Offset: 0x0003B5F4
			private void EatWhitespace()
			{
				while (" \t\n\r".IndexOf(this.PeekChar) != -1)
				{
					this.json.Read();
					if (this.json.Peek() == -1)
					{
						break;
					}
				}
			}

			// Token: 0x1700025E RID: 606
			// (get) Token: 0x06000EDF RID: 3807 RVA: 0x0003D440 File Offset: 0x0003B640
			private char PeekChar
			{
				get
				{
					return Convert.ToChar(this.json.Peek());
				}
			}

			// Token: 0x1700025F RID: 607
			// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x0003D454 File Offset: 0x0003B654
			private char NextChar
			{
				get
				{
					return Convert.ToChar(this.json.Read());
				}
			}

			// Token: 0x17000260 RID: 608
			// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x0003D468 File Offset: 0x0003B668
			private string NextWord
			{
				get
				{
					StringBuilder stringBuilder = new StringBuilder();
					while (" \t\n\r{}[],:\"".IndexOf(this.PeekChar) == -1)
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

			// Token: 0x17000261 RID: 609
			// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x0003D4C0 File Offset: 0x0003B6C0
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
					char c = peekChar;
					switch (c)
					{
					case '"':
						return Json.Parser.TOKEN.STRING;
					default:
						switch (c)
						{
						case '[':
							return Json.Parser.TOKEN.SQUARED_OPEN;
						default:
						{
							switch (c)
							{
							case '{':
								return Json.Parser.TOKEN.CURLY_OPEN;
							case '}':
								this.json.Read();
								return Json.Parser.TOKEN.CURLY_CLOSE;
							}
							string nextWord = this.NextWord;
							string text = nextWord;
							switch (text)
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

			// Token: 0x04000809 RID: 2057
			private const string WHITE_SPACE = " \t\n\r";

			// Token: 0x0400080A RID: 2058
			private const string WORD_BREAK = " \t\n\r{}[],:\"";

			// Token: 0x0400080B RID: 2059
			private StringReader json;

			// Token: 0x020001DF RID: 479
			private enum TOKEN
			{
				// Token: 0x0400080E RID: 2062
				NONE,
				// Token: 0x0400080F RID: 2063
				CURLY_OPEN,
				// Token: 0x04000810 RID: 2064
				CURLY_CLOSE,
				// Token: 0x04000811 RID: 2065
				SQUARED_OPEN,
				// Token: 0x04000812 RID: 2066
				SQUARED_CLOSE,
				// Token: 0x04000813 RID: 2067
				COLON,
				// Token: 0x04000814 RID: 2068
				COMMA,
				// Token: 0x04000815 RID: 2069
				STRING,
				// Token: 0x04000816 RID: 2070
				NUMBER,
				// Token: 0x04000817 RID: 2071
				TRUE,
				// Token: 0x04000818 RID: 2072
				FALSE,
				// Token: 0x04000819 RID: 2073
				NULL
			}
		}

		// Token: 0x020001E0 RID: 480
		private sealed class Serializer
		{
			// Token: 0x06000EE3 RID: 3811 RVA: 0x0003D644 File Offset: 0x0003B844
			private Serializer()
			{
				this.builder = new StringBuilder();
			}

			// Token: 0x06000EE4 RID: 3812 RVA: 0x0003D658 File Offset: 0x0003B858
			public static string Serialize(object obj)
			{
				Json.Serializer serializer = new Json.Serializer();
				serializer.SerializeValue(obj);
				return serializer.builder.ToString();
			}

			// Token: 0x06000EE5 RID: 3813 RVA: 0x0003D680 File Offset: 0x0003B880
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
					this.builder.Append(value.ToString().ToLower());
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
					this.SerializeString(value.ToString());
				}
				else
				{
					this.SerializeOther(value);
				}
			}

			// Token: 0x06000EE6 RID: 3814 RVA: 0x0003D740 File Offset: 0x0003B940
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

			// Token: 0x06000EE7 RID: 3815 RVA: 0x0003D800 File Offset: 0x0003BA00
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

			// Token: 0x06000EE8 RID: 3816 RVA: 0x0003D89C File Offset: 0x0003BA9C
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
									this.builder.Append("\\u" + Convert.ToString(num, 16).PadLeft(4, '0'));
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

			// Token: 0x06000EE9 RID: 3817 RVA: 0x0003DA14 File Offset: 0x0003BC14
			private void SerializeOther(object value)
			{
				if (value is float || value is int || value is uint || value is long || value is double || value is sbyte || value is byte || value is short || value is ushort || value is ulong || value is decimal)
				{
					this.builder.Append(value.ToString());
				}
				else
				{
					this.SerializeString(value.ToString());
				}
			}

			// Token: 0x0400081A RID: 2074
			private StringBuilder builder;
		}
	}
}
