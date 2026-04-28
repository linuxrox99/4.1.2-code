using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000180 RID: 384
	public class ObjectiveItem
	{
		// Token: 0x06000B7A RID: 2938 RVA: 0x00033B10 File Offset: 0x00031D10
		public ObjectiveItem(Hashtable data = null)
		{
			if (data != null)
			{
				this.Id = Dot.String("_id", data, string.Empty);
				this.Category = Dot.String("category", data, string.Empty);
				this.Description = Dot.String("description", data, string.Empty);
				this.Name = Dot.String("name", data, string.Empty);
				this.Data = Dot.Array("data", data, new ArrayList());
				this.Current = Dot.Integer("current", data, 0);
				this.Target = Dot.Integer("target", data, 0);
				this.CompleteTime = Dot.Integer("complete", data, 0);
				this.NextTime = Dot.Integer("next", data, 0);
				this.ObjectiveType = Dot.String("type", data, "rw");
				this.Rewarded = Dot.Bool("rewarded", data, false);
				this.IsNew = Dot.Bool("isNew", data, false);
				ArrayList arrayList = Dot.Array("rewards", data, null);
				List<RedeemerItem> list = new List<RedeemerItem>();
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = (Hashtable)obj;
						if (hashtable != null)
						{
							RedeemerItem redeemerItem = new RedeemerItem(hashtable);
							if (redeemerItem.IsValid)
							{
								list.Add(redeemerItem);
							}
						}
					}
				}
				this.Rewards = list.ToArray();
				this.IsNew = Dot.Bool("first", data, false);
			}
			else
			{
				this.Id = string.Empty;
				this.Category = string.Empty;
				this.Description = string.Empty;
				this.Name = string.Empty;
				this.Data = new ArrayList();
				this.Current = 0;
				this.Target = 0;
				this.Rewards = new List<RedeemerItem>().ToArray();
				this.ObjectiveType = string.Empty;
				this.IsNew = false;
			}
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x00033D38 File Offset: 0x00031F38
		public override string ToString()
		{
			return string.Format("Category:{0} Description:{1} Name:{2}", this.Category, this.Description, this.Name);
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x00033D64 File Offset: 0x00031F64
		public int SecondsUntilNext
		{
			get
			{
				return this.NextTime - Time.Now;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x00033D74 File Offset: 0x00031F74
		// (set) Token: 0x06000B7E RID: 2942 RVA: 0x00033D7C File Offset: 0x00031F7C
		public string Id { get; private set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00033D88 File Offset: 0x00031F88
		// (set) Token: 0x06000B80 RID: 2944 RVA: 0x00033D90 File Offset: 0x00031F90
		public string Category { get; private set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x00033D9C File Offset: 0x00031F9C
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x00033DA4 File Offset: 0x00031FA4
		public string Description { get; private set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x00033DB0 File Offset: 0x00031FB0
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x00033DB8 File Offset: 0x00031FB8
		public string Name { get; private set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00033DC4 File Offset: 0x00031FC4
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x00033DCC File Offset: 0x00031FCC
		public ArrayList Data { get; private set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00033DD8 File Offset: 0x00031FD8
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x00033DE0 File Offset: 0x00031FE0
		public int Current { get; private set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00033DEC File Offset: 0x00031FEC
		// (set) Token: 0x06000B8A RID: 2954 RVA: 0x00033DF4 File Offset: 0x00031FF4
		public int Target { get; private set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x00033E00 File Offset: 0x00032000
		// (set) Token: 0x06000B8C RID: 2956 RVA: 0x00033E08 File Offset: 0x00032008
		public RedeemerItem[] Rewards { get; private set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x00033E14 File Offset: 0x00032014
		// (set) Token: 0x06000B8E RID: 2958 RVA: 0x00033E1C File Offset: 0x0003201C
		public bool IsNew { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x00033E28 File Offset: 0x00032028
		// (set) Token: 0x06000B90 RID: 2960 RVA: 0x00033E30 File Offset: 0x00032030
		public int CompleteTime { get; private set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x00033E3C File Offset: 0x0003203C
		// (set) Token: 0x06000B92 RID: 2962 RVA: 0x00033E44 File Offset: 0x00032044
		public int NextTime { get; private set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x00033E50 File Offset: 0x00032050
		// (set) Token: 0x06000B94 RID: 2964 RVA: 0x00033E58 File Offset: 0x00032058
		public string ObjectiveType { get; private set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x00033E64 File Offset: 0x00032064
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x00033E6C File Offset: 0x0003206C
		public bool Rewarded { get; private set; }

		// Token: 0x06000B97 RID: 2967 RVA: 0x00033E78 File Offset: 0x00032078
		public void IncrementProgress(int progress)
		{
			this.Current += progress;
			this.Current = Mathf.Min(this.Current, this.Target);
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00033EAC File Offset: 0x000320AC
		public bool IsComplete
		{
			get
			{
				return this.Current >= this.Target;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x00033EC0 File Offset: 0x000320C0
		public bool IsValid
		{
			get
			{
				return this.Target > 0;
			}
		}
	}
}
