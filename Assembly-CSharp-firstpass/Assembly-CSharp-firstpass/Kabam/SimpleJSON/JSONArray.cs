using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Kabam.SimpleJSON
{
	// Token: 0x020001EB RID: 491
	public class JSONArray : JSONNode, IEnumerable
	{
		// Token: 0x1700027E RID: 638
		public override JSONNode this[int aIndex]
		{
			get
			{
				if (aIndex < 0 || aIndex >= this.m_List.Count)
				{
					return new JSONLazyCreator(this);
				}
				return this.m_List[aIndex];
			}
			set
			{
				if (aIndex < 0 || aIndex >= this.m_List.Count)
				{
					this.m_List.Add(value);
				}
				else
				{
					this.m_List[aIndex] = value;
				}
			}
		}

		// Token: 0x1700027F RID: 639
		public override JSONNode this[string aKey]
		{
			get
			{
				return new JSONLazyCreator(this);
			}
			set
			{
				this.m_List.Add(value);
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x0003FA20 File Offset: 0x0003DC20
		public override int Count
		{
			get
			{
				return this.m_List.Count;
			}
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x0003FA30 File Offset: 0x0003DC30
		public override void Add(string aKey, JSONNode aItem)
		{
			this.m_List.Add(aItem);
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x0003FA40 File Offset: 0x0003DC40
		public override JSONNode Remove(int aIndex)
		{
			if (aIndex < 0 || aIndex >= this.m_List.Count)
			{
				return null;
			}
			JSONNode jsonnode = this.m_List[aIndex];
			this.m_List.RemoveAt(aIndex);
			return jsonnode;
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x0003FA84 File Offset: 0x0003DC84
		public override JSONNode Remove(JSONNode aNode)
		{
			this.m_List.Remove(aNode);
			return aNode;
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000F6C RID: 3948 RVA: 0x0003FA94 File Offset: 0x0003DC94
		public override IEnumerable<JSONNode> Childs
		{
			get
			{
				foreach (JSONNode N in this.m_List)
				{
					yield return N;
				}
				yield break;
			}
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x0003FAB8 File Offset: 0x0003DCB8
		public IEnumerator GetEnumerator()
		{
			foreach (JSONNode N in this.m_List)
			{
				yield return N;
			}
			yield break;
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x0003FAD4 File Offset: 0x0003DCD4
		public override string ToString()
		{
			string text = "[ ";
			foreach (JSONNode jsonnode in this.m_List)
			{
				if (text.Length > 2)
				{
					text += ", ";
				}
				text += jsonnode.ToString();
			}
			text += " ]";
			return text;
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x0003FB6C File Offset: 0x0003DD6C
		public override string ToString(string aPrefix)
		{
			string text = "[ ";
			foreach (JSONNode jsonnode in this.m_List)
			{
				if (text.Length > 3)
				{
					text += ", ";
				}
				text = text + "\n" + aPrefix + "   ";
				text += jsonnode.ToString(aPrefix + "   ");
			}
			text = text + "\n" + aPrefix + "]";
			return text;
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x0003FC28 File Offset: 0x0003DE28
		public override void Serialize(BinaryWriter aWriter)
		{
			aWriter.Write(1);
			aWriter.Write(this.m_List.Count);
			for (int i = 0; i < this.m_List.Count; i++)
			{
				this.m_List[i].Serialize(aWriter);
			}
		}

		// Token: 0x04000840 RID: 2112
		private List<JSONNode> m_List = new List<JSONNode>();
	}
}
