using System;
using System.Collections;

// Token: 0x020001DD RID: 477
public interface IRaceReporingClient
{
	// Token: 0x170001DE RID: 478
	// (get) Token: 0x06000BA9 RID: 2985
	string DataLookup { get; }

	// Token: 0x06000BAA RID: 2986
	void OnReportingData(string error, Hashtable data);

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x06000BAB RID: 2987
	bool IsReportingComplete { get; }
}
