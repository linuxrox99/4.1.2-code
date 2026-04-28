using System;
using System.Collections;
using System.Reflection;
using System.Text;

namespace EB.Sparx
{
	// Token: 0x020001BB RID: 443
	public class Response
	{
		// Token: 0x06000DA3 RID: 3491 RVA: 0x00039E10 File Offset: 0x00038010
		public Response(Request r)
		{
			this.request = r;
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x00039E20 File Offset: 0x00038020
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x00039E28 File Offset: 0x00038028
		public Request request { get; set; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x00039E34 File Offset: 0x00038034
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x00039E3C File Offset: 0x0003803C
		public bool sucessful { get; set; }

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x00039E48 File Offset: 0x00038048
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x00039E50 File Offset: 0x00038050
		public int timeTaken { get; set; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00039E5C File Offset: 0x0003805C
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x00039E64 File Offset: 0x00038064
		public string text { get; set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x00039E70 File Offset: 0x00038070
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x00039E78 File Offset: 0x00038078
		public object result { get; set; }

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x00039E84 File Offset: 0x00038084
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x00039E8C File Offset: 0x0003808C
		public object error { get; set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x00039E98 File Offset: 0x00038098
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x00039EA0 File Offset: 0x000380A0
		public bool fatal { get; set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00039EAC File Offset: 0x000380AC
		// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x00039EB4 File Offset: 0x000380B4
		public bool sessionError { get; set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x00039EC0 File Offset: 0x000380C0
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x00039EC8 File Offset: 0x000380C8
		public Hashtable hashtable { get; set; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x00039ED4 File Offset: 0x000380D4
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x00039EDC File Offset: 0x000380DC
		public ArrayList arrayList { get; set; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x00039EE8 File Offset: 0x000380E8
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x00039EF0 File Offset: 0x000380F0
		public double number { get; set; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x00039EFC File Offset: 0x000380FC
		// (set) Token: 0x06000DBB RID: 3515 RVA: 0x00039F04 File Offset: 0x00038104
		public string str { get; set; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x00039F10 File Offset: 0x00038110
		public string localizedError
		{
			get
			{
				if (this.error == null)
				{
					return string.Empty;
				}
				string text = this.error.ToString();
				string empty = string.Empty;
				if (Localizer.GetString(text, out empty))
				{
					return empty;
				}
				if (text.StartsWith("^"))
				{
					return text.Substring(1);
				}
				return Localizer.GetString("ID_SPARX_ERROR_UNKNOWN");
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x00039F74 File Offset: 0x00038174
		public int id
		{
			get
			{
				return this.request.id;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x00039F84 File Offset: 0x00038184
		public string url
		{
			get
			{
				return this.request.url;
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00039F94 File Offset: 0x00038194
		public new string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			Type type = base.GetType();
			stringBuilder.Append("{");
			foreach (PropertyInfo propertyInfo in type.GetProperties())
			{
				object value = propertyInfo.GetValue(this, null);
				stringBuilder.AppendFormat("{0} : {1},", propertyInfo.Name, JSON.Stringify(value));
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
