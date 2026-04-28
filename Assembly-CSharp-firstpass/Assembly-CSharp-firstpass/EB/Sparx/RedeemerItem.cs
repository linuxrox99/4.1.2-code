using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000186 RID: 390
	public class RedeemerItem : Dot.IDotListItem
	{
		// Token: 0x06000BCC RID: 3020 RVA: 0x000348A4 File Offset: 0x00032AA4
		public RedeemerItem(Hashtable data = null)
		{
			this.Type = string.Empty;
			this.Data = string.Empty;
			this.Quantity = 0;
			this.Source = data;
			if (data != null)
			{
				this.Type = Dot.String("type", data, string.Empty);
				if (string.IsNullOrEmpty(this.Type))
				{
					this.Type = Dot.String("t", data, string.Empty);
				}
				this.Data = Dot.String("data", data, string.Empty);
				if (string.IsNullOrEmpty(this.Data))
				{
					this.Data = Dot.String("n", data, string.Empty);
				}
				this.Quantity = Dot.Integer("quantity", data, 0);
				if (this.Quantity == 0)
				{
					this.Quantity = Dot.Integer("q", data, 0);
				}
			}
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00034988 File Offset: 0x00032B88
		public RedeemerItem(string type, string data, int quantity)
		{
			this.Type = type;
			this.Data = data;
			this.Quantity = quantity;
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x000349B0 File Offset: 0x00032BB0
		public override string ToString()
		{
			return string.Format("Type:{0} Data:{1} Quantity:{2}", this.Type, this.Data, this.Quantity);
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x000349E0 File Offset: 0x00032BE0
		public bool IsValid
		{
			get
			{
				return this.Quantity > 0 && !string.IsNullOrEmpty(this.Type);
			}
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00034A00 File Offset: 0x00032C00
		public bool IsSameItem(RedeemerItem candidate)
		{
			return this.Type == candidate.Type && this.Data == candidate.Data;
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x00034A38 File Offset: 0x00032C38
		public override bool Equals(object obj)
		{
			RedeemerItem redeemerItem = obj as RedeemerItem;
			return redeemerItem != null && redeemerItem == this;
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00034A64 File Offset: 0x00032C64
		public override int GetHashCode()
		{
			return this.Type.GetHashCode() ^ this.Data.GetHashCode() ^ this.Quantity.GetHashCode();
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x00034A98 File Offset: 0x00032C98
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x00034AA0 File Offset: 0x00032CA0
		public string Type { get; private set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x00034AAC File Offset: 0x00032CAC
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x00034AB4 File Offset: 0x00032CB4
		public string Data { get; private set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x00034AC0 File Offset: 0x00032CC0
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00034AC8 File Offset: 0x00032CC8
		public int Quantity { get; private set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x00034AD4 File Offset: 0x00032CD4
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x00034ADC File Offset: 0x00032CDC
		public Hashtable Source { get; private set; }

		// Token: 0x06000BDB RID: 3035 RVA: 0x00034AE8 File Offset: 0x00032CE8
		public static bool operator ==(RedeemerItem lhs, RedeemerItem rhs)
		{
			if (rhs == null || lhs == null)
			{
				return rhs == null && lhs == null;
			}
			return lhs.Type == rhs.Type && lhs.Data == rhs.Data && lhs.Quantity == rhs.Quantity;
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00034B50 File Offset: 0x00032D50
		public static bool operator !=(RedeemerItem lhs, RedeemerItem rhs)
		{
			if (rhs == null || lhs == null)
			{
				return rhs != null || lhs != null;
			}
			return lhs.Type != rhs.Type || lhs.Data != rhs.Data || lhs.Quantity != rhs.Quantity;
		}
	}
}
