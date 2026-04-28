using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000106 RID: 262
	public class Node : IDisposable
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00025CC8 File Offset: 0x00023EC8
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x00025CD0 File Offset: 0x00023ED0
		public Component Parent { get; set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00025CDC File Offset: 0x00023EDC
		// (set) Token: 0x06000770 RID: 1904 RVA: 0x00025CE4 File Offset: 0x00023EE4
		public int Id { get; set; }

		// Token: 0x06000771 RID: 1905 RVA: 0x00025CF0 File Offset: 0x00023EF0
		public virtual void Init()
		{
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00025CF4 File Offset: 0x00023EF4
		public virtual void Dispose()
		{
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00025CF8 File Offset: 0x00023EF8
		public virtual void OnInputChanged()
		{
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00025CFC File Offset: 0x00023EFC
		public virtual void GlobalValueChanged()
		{
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00025D00 File Offset: 0x00023F00
		public virtual void Serialize(BitStream bs)
		{
		}

		// Token: 0x040004BD RID: 1213
		public static string kAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
	}
}
