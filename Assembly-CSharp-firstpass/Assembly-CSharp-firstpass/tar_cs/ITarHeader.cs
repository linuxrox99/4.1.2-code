using System;

namespace tar_cs
{
	// Token: 0x02000309 RID: 777
	public interface ITarHeader
	{
		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001663 RID: 5731
		// (set) Token: 0x06001664 RID: 5732
		string FileName { get; set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001665 RID: 5733
		// (set) Token: 0x06001666 RID: 5734
		int Mode { get; set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001667 RID: 5735
		// (set) Token: 0x06001668 RID: 5736
		int UserId { get; set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001669 RID: 5737
		// (set) Token: 0x0600166A RID: 5738
		string UserName { get; set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x0600166B RID: 5739
		// (set) Token: 0x0600166C RID: 5740
		int GroupId { get; set; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x0600166D RID: 5741
		// (set) Token: 0x0600166E RID: 5742
		string GroupName { get; set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x0600166F RID: 5743
		// (set) Token: 0x06001670 RID: 5744
		long SizeInBytes { get; set; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001671 RID: 5745
		// (set) Token: 0x06001672 RID: 5746
		DateTime LastModification { get; set; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06001673 RID: 5747
		int HeaderSize { get; }
	}
}
