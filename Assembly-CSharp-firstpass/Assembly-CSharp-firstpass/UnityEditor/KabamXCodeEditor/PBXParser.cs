using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace UnityEditor.KabamXCodeEditor
{
	// Token: 0x02000207 RID: 519
	public class PBXParser
	{
		// Token: 0x06001009 RID: 4105 RVA: 0x00042220 File Offset: 0x00040420
		public PBXDictionary Decode(string data)
		{
			if (!data.StartsWith("// !$*UTF8*$!\n"))
			{
				Debug.Log("Wrong file format.");
				return null;
			}
			data = data.Substring(13);
			this.data = data.ToCharArray();
			this.index = 0;
			return (PBXDictionary)this.ParseValue();
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x00042274 File Offset: 0x00040474
		public string Encode(PBXDictionary pbxData)
		{
			this.indent = 0;
			StringBuilder stringBuilder = new StringBuilder("// !$*UTF8*$!\n", 20000);
			bool flag = this.SerializeValue(pbxData, stringBuilder);
			return (!flag) ? null : stringBuilder.ToString();
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x000422B4 File Offset: 0x000404B4
		private char NextToken()
		{
			this.SkipWhitespaces();
			return this.StepForeward(1);
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x000422C4 File Offset: 0x000404C4
		private string Peek(int step = 1)
		{
			string text = string.Empty;
			for (int i = 1; i <= step; i++)
			{
				if (this.data.Length - 1 < this.index + i)
				{
					break;
				}
				text += this.data[this.index + i];
			}
			return text;
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x00042324 File Offset: 0x00040524
		private bool SkipWhitespaces()
		{
			bool flag = false;
			while (Regex.IsMatch(this.StepForeward(1).ToString(), "\\s"))
			{
				flag = true;
			}
			this.StepBackward(1);
			if (this.SkipComments())
			{
				flag = true;
				this.SkipWhitespaces();
			}
			return flag;
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x00042378 File Offset: 0x00040578
		private bool SkipComments()
		{
			string text = string.Empty;
			string text2 = this.Peek(2);
			string text3 = text2;
			if (text3 != null)
			{
				if (PBXParser.<>f__switch$map11 == null)
				{
					PBXParser.<>f__switch$map11 = new Dictionary<string, int>(2)
					{
						{ "/*", 0 },
						{ "//", 1 }
					};
				}
				int num;
				if (PBXParser.<>f__switch$map11.TryGetValue(text3, out num))
				{
					if (num != 0)
					{
						if (num != 1)
						{
							return false;
						}
						while (!Regex.IsMatch(this.StepForeward(1).ToString(), "\\n"))
						{
						}
					}
					else
					{
						while (this.Peek(2).CompareTo("*/") != 0)
						{
							text += this.StepForeward(1);
						}
						text += this.StepForeward(2);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x00042468 File Offset: 0x00040668
		private char StepForeward(int step = 1)
		{
			this.index = Math.Min(this.data.Length, this.index + step);
			return this.data[this.index];
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x000424A0 File Offset: 0x000406A0
		private char StepBackward(int step = 1)
		{
			this.index = Math.Max(0, this.index - step);
			return this.data[this.index];
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x000424C4 File Offset: 0x000406C4
		private object ParseValue()
		{
			char c = this.NextToken();
			if (c == '\u001a')
			{
				Debug.Log("End of file");
				return null;
			}
			if (c == '"')
			{
				return this.ParseString();
			}
			if (c == '(')
			{
				return this.ParseArray();
			}
			if (c != '{')
			{
				this.StepBackward(1);
				return this.ParseEntity();
			}
			return this.ParseDictionary();
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x0004252C File Offset: 0x0004072C
		private PBXDictionary ParseDictionary()
		{
			this.SkipWhitespaces();
			PBXDictionary pbxdictionary = new PBXDictionary();
			string text = string.Empty;
			bool flag = false;
			while (!flag)
			{
				char c = this.NextToken();
				switch (c)
				{
				case ';':
					text = string.Empty;
					break;
				default:
					if (c != '\u001a')
					{
						if (c != '}')
						{
							this.StepBackward(1);
							text = this.ParseValue() as string;
						}
						else
						{
							text = string.Empty;
							flag = true;
						}
					}
					else
					{
						Debug.Log("Error: reached end of file inside a dictionary: " + this.index);
						flag = true;
					}
					break;
				case '=':
				{
					object obj = this.ParseValue();
					pbxdictionary.Add(text, obj);
					break;
				}
				}
			}
			return pbxdictionary;
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x000425FC File Offset: 0x000407FC
		private PBXList ParseArray()
		{
			PBXList pbxlist = new PBXList();
			bool flag = false;
			while (!flag)
			{
				char c = this.NextToken();
				switch (c)
				{
				case ')':
					flag = true;
					break;
				default:
					if (c != '\u001a')
					{
						this.StepBackward(1);
						pbxlist.Add(this.ParseValue());
					}
					else
					{
						Debug.Log("Error: Reached end of file inside a list: " + pbxlist);
						flag = true;
					}
					break;
				case ',':
					break;
				}
			}
			return pbxlist;
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x00042688 File Offset: 0x00040888
		private object ParseString()
		{
			string text = string.Empty;
			text += "\"";
			for (char c = this.StepForeward(1); c != '"'; c = this.StepForeward(1))
			{
				text += c;
				if (c == '\\')
				{
					text += this.StepForeward(1);
				}
			}
			return text + "\"";
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x000426FC File Offset: 0x000408FC
		private string GetDataSubstring(int begin, int length)
		{
			string text = string.Empty;
			int num = begin;
			while (num < begin + length && num < this.data.Length)
			{
				text += this.data[num];
				num++;
			}
			return text;
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x00042748 File Offset: 0x00040948
		private int CountWhitespace(int pos)
		{
			int num = 0;
			int num2 = pos;
			while (num2 < this.data.Length && Regex.IsMatch(this.GetDataSubstring(num2, 1), "[;,\\s=]"))
			{
				num++;
				num2++;
			}
			return num;
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0004278C File Offset: 0x0004098C
		private string ParseCommentFollowingWhitespace()
		{
			int num = this.index + 1;
			int num2 = this.CountWhitespace(num);
			num += num2;
			if (num + 1 >= this.data.Length)
			{
				return string.Empty;
			}
			if (this.data[num] == '/' && this.data[num + 1] == '*')
			{
				while (!this.GetDataSubstring(num, 2).Equals("*/"))
				{
					if (num >= this.data.Length)
					{
						Debug.LogError("Unterminated comment found in .pbxproj file.  Bad things are probably going to start happening");
						return string.Empty;
					}
					num++;
				}
				return this.GetDataSubstring(this.index + 1, num - this.index + 1);
			}
			return string.Empty;
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x00042840 File Offset: 0x00040A40
		private object ParseEntity()
		{
			string text = string.Empty;
			while (!Regex.IsMatch(this.Peek(1), "[;,\\s=]"))
			{
				text += this.StepForeward(1);
			}
			string text2 = this.ParseCommentFollowingWhitespace();
			if (text2.Length > 0)
			{
				text += text2;
				this.index += text2.Length;
			}
			if (text.Length != 24 && Regex.IsMatch(text, "^\\d+$"))
			{
				return int.Parse(text);
			}
			return text;
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x000428DC File Offset: 0x00040ADC
		private void AppendNewline(StringBuilder builder)
		{
			builder.Append('\n');
			for (int i = 0; i < this.indent; i++)
			{
				builder.Append('\t');
			}
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x00042914 File Offset: 0x00040B14
		private void AppendLineDelim(StringBuilder builder, bool newline)
		{
			if (newline)
			{
				this.AppendNewline(builder);
			}
			else
			{
				builder.Append(' ');
			}
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x00042934 File Offset: 0x00040B34
		private bool SerializeValue(object value, StringBuilder builder)
		{
			bool flag = false;
			if (value is PBXObject)
			{
				flag = ((PBXObject)value).internalNewlines;
			}
			else if (value is PBXDictionary)
			{
				flag = ((PBXDictionary)value).internalNewlines;
			}
			else if (value is PBXList)
			{
				flag = ((PBXList)value).internalNewlines;
			}
			if (value == null)
			{
				builder.Append("null");
			}
			else if (value is PBXObject)
			{
				this.SerializeDictionary(((PBXObject)value).data, builder, flag);
			}
			else if (value is PBXDictionary)
			{
				this.SerializeDictionary((Dictionary<string, object>)value, builder, flag);
			}
			else if (value is Dictionary<string, object>)
			{
				this.SerializeDictionary((Dictionary<string, object>)value, builder, flag);
			}
			else if (value.GetType().IsArray)
			{
				this.SerializeArray(new ArrayList((ICollection)value), builder, flag);
			}
			else if (value is ArrayList)
			{
				this.SerializeArray((ArrayList)value, builder, flag);
			}
			else if (value is string)
			{
				this.SerializeString((string)value, builder);
			}
			else if (value is char)
			{
				this.SerializeString(Convert.ToString((char)value), builder);
			}
			else if (value is bool)
			{
				builder.Append(Convert.ToInt32(value).ToString());
			}
			else
			{
				if (!value.GetType().IsPrimitive)
				{
					Debug.LogWarning("Error: unknown object of type " + value.GetType().Name);
					return false;
				}
				builder.Append(Convert.ToString(value));
			}
			return true;
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x00042AF8 File Offset: 0x00040CF8
		private bool SerializeDictionary(Dictionary<string, object> dictionary, StringBuilder builder, bool internalNewlines)
		{
			builder.Append('{');
			if (dictionary.Count > 0)
			{
				this.indent++;
			}
			if (internalNewlines)
			{
				this.AppendNewline(builder);
			}
			int num = 0;
			foreach (KeyValuePair<string, object> keyValuePair in dictionary)
			{
				this.SerializeString(keyValuePair.Key, builder);
				builder.Append(' ');
				builder.Append('=');
				builder.Append(' ');
				this.SerializeValue(keyValuePair.Value, builder);
				builder.Append(';');
				if (num == dictionary.Count - 1)
				{
					this.indent--;
				}
				this.AppendLineDelim(builder, internalNewlines);
				num++;
			}
			builder.Append('}');
			return true;
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x00042BF8 File Offset: 0x00040DF8
		private bool SerializeArray(ArrayList anArray, StringBuilder builder, bool internalNewlines)
		{
			builder.Append('(');
			if (anArray.Count > 0)
			{
				this.indent++;
			}
			if (internalNewlines)
			{
				this.AppendNewline(builder);
			}
			for (int i = 0; i < anArray.Count; i++)
			{
				object obj = anArray[i];
				if (!this.SerializeValue(obj, builder))
				{
					return false;
				}
				builder.Append(',');
				if (i == anArray.Count - 1)
				{
					this.indent--;
				}
				this.AppendLineDelim(builder, internalNewlines);
			}
			builder.Append(')');
			return true;
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x00042C9C File Offset: 0x00040E9C
		private bool SerializeString(string aString, StringBuilder builder)
		{
			if (PBXObject.IsGuid(aString))
			{
				builder.Append(aString);
				return true;
			}
			if (string.IsNullOrEmpty(aString))
			{
				builder.Append('"');
				builder.Append('"');
				return true;
			}
			builder.Append(aString);
			return true;
		}

		// Token: 0x04000880 RID: 2176
		public const string PBX_HEADER_TOKEN = "// !$*UTF8*$!\n";

		// Token: 0x04000881 RID: 2177
		public const char WHITESPACE_SPACE = ' ';

		// Token: 0x04000882 RID: 2178
		public const char WHITESPACE_TAB = '\t';

		// Token: 0x04000883 RID: 2179
		public const char WHITESPACE_NEWLINE = '\n';

		// Token: 0x04000884 RID: 2180
		public const char WHITESPACE_CARRIAGE_RETURN = '\r';

		// Token: 0x04000885 RID: 2181
		public const char ARRAY_BEGIN_TOKEN = '(';

		// Token: 0x04000886 RID: 2182
		public const char ARRAY_END_TOKEN = ')';

		// Token: 0x04000887 RID: 2183
		public const char ARRAY_ITEM_DELIMITER_TOKEN = ',';

		// Token: 0x04000888 RID: 2184
		public const char DICTIONARY_BEGIN_TOKEN = '{';

		// Token: 0x04000889 RID: 2185
		public const char DICTIONARY_END_TOKEN = '}';

		// Token: 0x0400088A RID: 2186
		public const char DICTIONARY_ASSIGN_TOKEN = '=';

		// Token: 0x0400088B RID: 2187
		public const char DICTIONARY_ITEM_DELIMITER_TOKEN = ';';

		// Token: 0x0400088C RID: 2188
		public const char QUOTEDSTRING_BEGIN_TOKEN = '"';

		// Token: 0x0400088D RID: 2189
		public const char QUOTEDSTRING_END_TOKEN = '"';

		// Token: 0x0400088E RID: 2190
		public const char QUOTEDSTRING_ESCAPE_TOKEN = '\\';

		// Token: 0x0400088F RID: 2191
		public const char END_OF_FILE = '\u001a';

		// Token: 0x04000890 RID: 2192
		public const string COMMENT_BEGIN_TOKEN = "/*";

		// Token: 0x04000891 RID: 2193
		public const string COMMENT_END_TOKEN = "*/";

		// Token: 0x04000892 RID: 2194
		public const string COMMENT_LINE_TOKEN = "//";

		// Token: 0x04000893 RID: 2195
		private const int BUILDER_CAPACITY = 20000;

		// Token: 0x04000894 RID: 2196
		private char[] data;

		// Token: 0x04000895 RID: 2197
		private int index;

		// Token: 0x04000896 RID: 2198
		private int indent;
	}
}
