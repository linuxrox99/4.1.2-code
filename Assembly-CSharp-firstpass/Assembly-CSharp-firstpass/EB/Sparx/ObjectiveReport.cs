using System;

namespace EB.Sparx
{
	// Token: 0x0200017F RID: 383
	public class ObjectiveReport
	{
		// Token: 0x06000B71 RID: 2929 RVA: 0x00033A60 File Offset: 0x00031C60
		public ObjectiveReport(string category, string id, int increment)
		{
			this.Category = category;
			this.Id = id;
			this.Increment = increment;
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00033A88 File Offset: 0x00031C88
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Category) && !string.IsNullOrEmpty(this.Id) && this.Increment > 0;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x00033AC4 File Offset: 0x00031CC4
		// (set) Token: 0x06000B74 RID: 2932 RVA: 0x00033ACC File Offset: 0x00031CCC
		public string Category { get; private set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x00033AD8 File Offset: 0x00031CD8
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x00033AE0 File Offset: 0x00031CE0
		public string Id { get; private set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x00033AEC File Offset: 0x00031CEC
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x00033AF4 File Offset: 0x00031CF4
		public int Increment { get; private set; }

		// Token: 0x06000B79 RID: 2937 RVA: 0x00033B00 File Offset: 0x00031D00
		public void IncrementCount()
		{
			this.Increment++;
		}
	}
}
