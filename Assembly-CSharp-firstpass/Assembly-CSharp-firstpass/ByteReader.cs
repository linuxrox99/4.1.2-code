using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000273 RID: 627
public class ByteReader
{
	// Token: 0x0600126B RID: 4715 RVA: 0x00050B24 File Offset: 0x0004ED24
	public ByteReader(byte[] bytes)
	{
		this.mBuffer = bytes;
	}

	// Token: 0x0600126C RID: 4716 RVA: 0x00050B34 File Offset: 0x0004ED34
	public ByteReader(TextAsset asset)
	{
		this.mBuffer = asset.bytes;
	}

	// Token: 0x170002F9 RID: 761
	// (get) Token: 0x0600126D RID: 4717 RVA: 0x00050B48 File Offset: 0x0004ED48
	public bool canRead
	{
		get
		{
			return this.mBuffer != null && this.mOffset < this.mBuffer.Length;
		}
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x00050B68 File Offset: 0x0004ED68
	private static string ReadLine(byte[] buffer, int start, int count)
	{
		return Encoding.UTF8.GetString(buffer, start, count);
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x00050B78 File Offset: 0x0004ED78
	public string ReadLine()
	{
		int num = this.mBuffer.Length;
		while (this.mOffset < num && this.mBuffer[this.mOffset] < 32)
		{
			this.mOffset++;
		}
		int i = this.mOffset;
		if (i < num)
		{
			while (i < num)
			{
				int num2 = (int)this.mBuffer[i++];
				if (num2 == 10 || num2 == 13)
				{
					IL_0081:
					string text = ByteReader.ReadLine(this.mBuffer, this.mOffset, i - this.mOffset - 1);
					this.mOffset = i;
					return text;
				}
			}
			i++;
			goto IL_0081;
		}
		this.mOffset = num;
		return null;
	}

	// Token: 0x06001270 RID: 4720 RVA: 0x00050C38 File Offset: 0x0004EE38
	public Dictionary<string, string> ReadDictionary()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		char[] array = new char[] { '=' };
		while (this.canRead)
		{
			string text = this.ReadLine();
			if (text == null)
			{
				break;
			}
			string[] array2 = text.Split(array, 2, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length == 2)
			{
				string text2 = array2[0].Trim();
				string text3 = array2[1].Trim();
				dictionary[text2] = text3;
			}
		}
		return dictionary;
	}

	// Token: 0x04000AE6 RID: 2790
	private byte[] mBuffer;

	// Token: 0x04000AE7 RID: 2791
	private int mOffset;
}
