using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x0200012D RID: 301
	public class GachaBox
	{
		// Token: 0x06000858 RID: 2136 RVA: 0x00028DBC File Offset: 0x00026FBC
		public GachaBox(int index, Hashtable data = null)
		{
			this.Index = index;
			this.CDN = string.Empty;
			this.Set = string.Empty;
			this.Name = string.Empty;
			this.Token = string.Empty;
			this.EndTime = -1;
			this.Multiplier = 0;
			this.MultiplierText = string.Empty;
			this.SoftCurrency = null;
			this.HardCurrency = null;
			this.Tokens = null;
			this.PossiblePrizes = null;
			this.FeaturedPrizes = null;
			this.BannerText = string.Empty;
			this.BannerColor = Color.white;
			this.Tint = Color.white;
			this.DisplayName = string.Empty;
			this.BackgroundOnCDN = false;
			this.BackgroundImage = string.Empty;
			this.OpenOnCDN = false;
			this.OpenImage = string.Empty;
			this.ClosedOnCDN = false;
			this.ClosedImage = string.Empty;
			this.TokenImageOnCDN = false;
			this.TokenImage = string.Empty;
			if (data != null)
			{
				this.CDN = Dot.String("cdn", data, string.Empty);
				this.Set = Dot.String("set", data, string.Empty);
				this.Name = Dot.String("name", data, string.Empty);
				this.Token = Dot.String("token", data, string.Empty);
				this.EndTime = Dot.Integer("end", data, -1);
				this.Multiplier = Dot.Integer("multiplier", data, 0);
				this.MultiplierText = Dot.String("multtxt", data, string.Empty);
				this.SoftCurrency = new GachaBoxSpendInfo(Dot.Object("sc", data, null));
				this.HardCurrency = new GachaBoxSpendInfo(Dot.Object("hc", data, null));
				this.Tokens = new GachaBoxSpendInfo(Dot.Object("tokenc", data, null));
				this.PossiblePrizes = Dot.List<RedeemerItem>("possiblePrizes", data, null);
				this.FeaturedPrizes = Dot.List<RedeemerItem>("featured", data, null);
				this.BannerText = Dot.String("banner", data, string.Empty);
				this.BannerColor = Dot.Colour("bannercolor", data, Color.white);
				this.Tint = Dot.Colour("tint", data, Color.white);
				this.DisplayName = Dot.String("displayname", data, string.Empty);
				this.BackgroundOnCDN = Dot.Bool("bgs3", data, false);
				this.BackgroundImage = Dot.String("bg", data, string.Empty);
				if (this.BackgroundOnCDN)
				{
					this.BackgroundImage = this.CDN + "/" + this.BackgroundImage;
				}
				this.OpenOnCDN = Dot.Bool("opens3", data, false);
				this.OpenImage = Dot.String("openimg", data, string.Empty);
				if (this.OpenOnCDN)
				{
					this.OpenImage = this.CDN + "/" + this.OpenImage;
				}
				this.ClosedOnCDN = Dot.Bool("closeds3", data, false);
				this.ClosedImage = Dot.String("closedimg", data, string.Empty);
				if (this.ClosedOnCDN)
				{
					this.ClosedImage = this.CDN + "/" + this.ClosedImage;
				}
				this.TokenImageOnCDN = Dot.Bool("tokenimgs3", data, false);
				this.TokenImage = Dot.String("tokenimg", data, string.Empty);
				if (this.TokenImageOnCDN)
				{
					this.TokenImage = this.CDN + "/" + this.TokenImage;
				}
			}
			if (this.SoftCurrency == null)
			{
				this.SoftCurrency = new GachaBoxSpendInfo(null);
			}
			if (this.HardCurrency == null)
			{
				this.HardCurrency = new GachaBoxSpendInfo(null);
			}
			if (this.Tokens == null)
			{
				this.Tokens = new GachaBoxSpendInfo(null);
			}
			if (this.PossiblePrizes == null)
			{
				this.PossiblePrizes = new List<RedeemerItem>();
			}
			if (this.FeaturedPrizes == null)
			{
				this.FeaturedPrizes = new List<RedeemerItem>();
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x000291B8 File Offset: 0x000273B8
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name) && (this.SoftCurrency.Cost != 0 || this.HardCurrency.Cost != 0 || this.Tokens.Cost != 0);
			}
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0002920C File Offset: 0x0002740C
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
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (RedeemerItem redeemerItem2 in this.FeaturedPrizes)
			{
				stringBuilder2.Append(redeemerItem2.Type);
				stringBuilder2.Append("->");
				stringBuilder2.Append(redeemerItem2.Data);
				stringBuilder2.Append(",");
			}
			string text = string.Empty;
			text = text + "Name:" + this.Name + "\n";
			string text2 = text;
			text = string.Concat(new object[] { text2, "IsValid:", this.IsValid, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "Index:", this.Index, "\n" });
			text = text + "CDN:" + this.CDN + "\n";
			text = text + "Set:" + this.Set + "\n";
			text = text + "Token:" + this.Token + "\n";
			text2 = text;
			text = string.Concat(new object[] { text2, "EndTime:", this.EndTime, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "Multiplier:", this.Multiplier, "\n" });
			text = text + "MultiplierText:" + this.MultiplierText + "\n";
			text2 = text;
			text = string.Concat(new object[] { text2, "SoftCurrency:", this.SoftCurrency, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "HardCurrency:", this.HardCurrency, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "Tokens:", this.Tokens, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "PossiblePrizes:", stringBuilder, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "FeaturedPrizes:", stringBuilder2, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "Banner:", this.Banner, "\n" });
			text = text + "BannerText:" + this.BannerText + "\n";
			text2 = text;
			text = string.Concat(new object[] { text2, "BannerColor:", this.BannerColor, "\n" });
			text2 = text;
			text = string.Concat(new object[] { text2, "Tint:", this.Tint, "\n" });
			text = text + "DisplayName:" + this.DisplayName + "\n";
			text2 = text;
			text = string.Concat(new object[] { text2, "BackgroundOnCDN:", this.BackgroundOnCDN, "\n" });
			text = text + "BackgroundImage:" + this.BackgroundImage + "\n";
			text2 = text;
			text = string.Concat(new object[] { text2, "OpenOnCDN:", this.OpenOnCDN, "\n" });
			text = text + "OpenImage:" + this.OpenImage + "\n";
			text2 = text;
			text = string.Concat(new object[] { text2, "ClosedOnCDN:", this.ClosedOnCDN, "\n" });
			text = text + "ClosedImage:" + this.ClosedImage + "\n";
			text2 = text;
			text = string.Concat(new object[] { text2, "TokenImageOnCDN:", this.TokenImageOnCDN, "\n" });
			return text + "TokenImage:" + this.TokenImage + "\n";
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x00029768 File Offset: 0x00027968
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x00029770 File Offset: 0x00027970
		public int Index { get; private set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x0002977C File Offset: 0x0002797C
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x00029784 File Offset: 0x00027984
		public string CDN { get; private set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x00029790 File Offset: 0x00027990
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x00029798 File Offset: 0x00027998
		public string Set { get; private set; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x000297A4 File Offset: 0x000279A4
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x000297AC File Offset: 0x000279AC
		public string Name { get; private set; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x000297B8 File Offset: 0x000279B8
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x000297C0 File Offset: 0x000279C0
		public string Token { get; private set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x000297CC File Offset: 0x000279CC
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x000297D4 File Offset: 0x000279D4
		public int EndTime { get; private set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x000297E0 File Offset: 0x000279E0
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x000297E8 File Offset: 0x000279E8
		public int Multiplier { get; private set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x000297F4 File Offset: 0x000279F4
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x000297FC File Offset: 0x000279FC
		public string MultiplierText { get; private set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x00029808 File Offset: 0x00027A08
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x00029810 File Offset: 0x00027A10
		public GachaBoxSpendInfo SoftCurrency { get; private set; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0002981C File Offset: 0x00027A1C
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x00029824 File Offset: 0x00027A24
		public GachaBoxSpendInfo HardCurrency { get; private set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00029830 File Offset: 0x00027A30
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x00029838 File Offset: 0x00027A38
		public GachaBoxSpendInfo Tokens { get; private set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00029844 File Offset: 0x00027A44
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x0002984C File Offset: 0x00027A4C
		public List<RedeemerItem> PossiblePrizes { get; private set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00029858 File Offset: 0x00027A58
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x00029860 File Offset: 0x00027A60
		public List<RedeemerItem> FeaturedPrizes { get; private set; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x0002986C File Offset: 0x00027A6C
		public bool Banner
		{
			get
			{
				return !string.IsNullOrEmpty(this.BannerText);
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x0002987C File Offset: 0x00027A7C
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x00029884 File Offset: 0x00027A84
		public string BannerText { get; private set; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x00029890 File Offset: 0x00027A90
		// (set) Token: 0x06000879 RID: 2169 RVA: 0x00029898 File Offset: 0x00027A98
		public Color BannerColor { get; private set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600087A RID: 2170 RVA: 0x000298A4 File Offset: 0x00027AA4
		// (set) Token: 0x0600087B RID: 2171 RVA: 0x000298AC File Offset: 0x00027AAC
		public Color Tint { get; private set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600087C RID: 2172 RVA: 0x000298B8 File Offset: 0x00027AB8
		// (set) Token: 0x0600087D RID: 2173 RVA: 0x000298C0 File Offset: 0x00027AC0
		public string DisplayName { get; private set; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x000298CC File Offset: 0x00027ACC
		// (set) Token: 0x0600087F RID: 2175 RVA: 0x000298D4 File Offset: 0x00027AD4
		public bool BackgroundOnCDN { get; private set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x000298E0 File Offset: 0x00027AE0
		// (set) Token: 0x06000881 RID: 2177 RVA: 0x000298E8 File Offset: 0x00027AE8
		public string BackgroundImage { get; private set; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x000298F4 File Offset: 0x00027AF4
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x000298FC File Offset: 0x00027AFC
		public bool OpenOnCDN { get; private set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x00029908 File Offset: 0x00027B08
		// (set) Token: 0x06000885 RID: 2181 RVA: 0x00029910 File Offset: 0x00027B10
		public string OpenImage { get; private set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x0002991C File Offset: 0x00027B1C
		// (set) Token: 0x06000887 RID: 2183 RVA: 0x00029924 File Offset: 0x00027B24
		public bool ClosedOnCDN { get; private set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00029930 File Offset: 0x00027B30
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x00029938 File Offset: 0x00027B38
		public string ClosedImage { get; private set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00029944 File Offset: 0x00027B44
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x0002994C File Offset: 0x00027B4C
		public bool TokenImageOnCDN { get; private set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00029958 File Offset: 0x00027B58
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x00029960 File Offset: 0x00027B60
		public string TokenImage { get; private set; }
	}
}
