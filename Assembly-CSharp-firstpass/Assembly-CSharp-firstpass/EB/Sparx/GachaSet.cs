using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EB.Sparx
{
	// Token: 0x0200012E RID: 302
	public class GachaSet : Dot.IDotListItem
	{
		// Token: 0x0600088E RID: 2190 RVA: 0x0002996C File Offset: 0x00027B6C
		public GachaSet(Hashtable data = null)
		{
			this.Version = string.Empty;
			this.Name = string.Empty;
			this.AttractImages = new List<string>();
			this.PossiblePrizes = null;
			this.Boxes = new List<GachaBox>();
			if (data != null)
			{
				this.Version = Dot.String("version", data, string.Empty);
				this.Name = Dot.String("name", data, string.Empty);
				ArrayList arrayList = Dot.Array("attracts", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						if (obj is string)
						{
							this.AttractImages.Add(obj as string);
						}
					}
					this.AttractImages.Reverse();
				}
				this.PossiblePrizes = Dot.List<RedeemerItem>("possiblePrizes", data, null);
				ArrayList arrayList2 = Dot.Array("boxes", data, null);
				if (arrayList2 != null)
				{
					for (int i = 0; i < arrayList2.Count; i++)
					{
						GachaBox gachaBox = new GachaBox(i, arrayList2[i] as Hashtable);
						if (gachaBox.IsValid)
						{
							this.Boxes.Add(gachaBox);
						}
					}
				}
			}
			if (this.PossiblePrizes == null)
			{
				this.PossiblePrizes = new List<RedeemerItem>();
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x00029AF8 File Offset: 0x00027CF8
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name) && !string.IsNullOrEmpty(this.Version);
			}
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00029B28 File Offset: 0x00027D28
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (RedeemerItem redeemerItem in this.PossiblePrizes)
			{
				stringBuilder.Append(redeemerItem.Type);
				stringBuilder.Append("->");
				stringBuilder.Append(redeemerItem.Data);
				stringBuilder.Append(",");
			}
			return string.Format("Name:{0} IsValid:{4}, Boxes:{3} Attracts:{1} PossiblePrizes:{2}", new object[]
			{
				this.Name,
				string.Join(",", this.AttractImages.ToArray()),
				stringBuilder,
				this.Boxes.Count,
				this.IsValid
			});
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x00029C18 File Offset: 0x00027E18
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x00029C20 File Offset: 0x00027E20
		public string Version { get; private set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x00029C2C File Offset: 0x00027E2C
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x00029C34 File Offset: 0x00027E34
		public string Name { get; private set; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x00029C40 File Offset: 0x00027E40
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x00029C48 File Offset: 0x00027E48
		public List<string> AttractImages { get; private set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x00029C54 File Offset: 0x00027E54
		// (set) Token: 0x06000898 RID: 2200 RVA: 0x00029C5C File Offset: 0x00027E5C
		public List<RedeemerItem> PossiblePrizes { get; private set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x00029C68 File Offset: 0x00027E68
		// (set) Token: 0x0600089A RID: 2202 RVA: 0x00029C70 File Offset: 0x00027E70
		public List<GachaBox> Boxes { get; private set; }
	}
}
