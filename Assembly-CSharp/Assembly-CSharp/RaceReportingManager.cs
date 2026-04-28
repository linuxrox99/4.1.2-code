using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;

// Token: 0x020001DE RID: 478
public class RaceReportingManager : SubSystem, Updatable
{
	// Token: 0x06000BAC RID: 2988 RVA: 0x00046EC4 File Offset: 0x000450C4
	public RaceReportingManager()
	{
		RaceReportingManager.Instance = this;
	}

	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x06000BAD RID: 2989 RVA: 0x00046EF4 File Offset: 0x000450F4
	// (set) Token: 0x06000BAE RID: 2990 RVA: 0x00046EFC File Offset: 0x000450FC
	public static RaceReportingManager Instance { get; private set; }

	// Token: 0x06000BAF RID: 2991 RVA: 0x00046F04 File Offset: 0x00045104
	public void ReportRaceComplete(string raceId, bool won, bool quit, global::EB.Action<string, Hashtable> cb)
	{
		this._api.ReportRaceComplete(raceId, won, quit, delegate(string error, Hashtable data)
		{
			this.WaitingForClientError = string.Empty;
			this.WaitingForClientData = null;
			this.WaitingForClientComplete = null;
			bool flag = this.OnReportComplete(error, data);
			if (flag)
			{
				cb(error, data);
			}
			else
			{
				this.WaitingForClientError = error;
				this.WaitingForClientData = data;
				this.WaitingForClientComplete = cb;
			}
		});
	}

	// Token: 0x06000BB0 RID: 2992 RVA: 0x00046F40 File Offset: 0x00045140
	public void Update()
	{
		if (this.WaitingForClientComplete != null)
		{
			bool flag = true;
			foreach (IRaceReporingClient raceReporingClient in this.ReportingClients)
			{
				if (raceReporingClient != null)
				{
					flag &= raceReporingClient.IsReportingComplete;
				}
			}
			if (flag)
			{
				this.WaitingForClientComplete(this.WaitingForClientError, this.WaitingForClientData);
				this.WaitingForClientError = string.Empty;
				this.WaitingForClientData = null;
				this.WaitingForClientComplete = null;
			}
		}
	}

	// Token: 0x06000BB1 RID: 2993 RVA: 0x00046FF4 File Offset: 0x000451F4
	private bool OnReportComplete(string error, Hashtable data)
	{
		bool flag = true;
		if (data != null)
		{
			foreach (IRaceReporingClient raceReporingClient in this.ReportingClients)
			{
				if (raceReporingClient != null)
				{
					string dataLookup = raceReporingClient.DataLookup;
					if (!string.IsNullOrEmpty(dataLookup))
					{
						Hashtable hashtable = Dot.Object(dataLookup, data, null);
						if (hashtable != null)
						{
							raceReporingClient.OnReportingData(error, hashtable);
							flag &= raceReporingClient.IsReportingComplete;
						}
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x06000BB2 RID: 2994 RVA: 0x00047098 File Offset: 0x00045298
	public void AddReportingClient(IRaceReporingClient client)
	{
		if (client != null)
		{
			this.ReportingClients.Add(client);
		}
	}

	// Token: 0x06000BB3 RID: 2995 RVA: 0x000470AC File Offset: 0x000452AC
	public override void Initialize(Config config)
	{
		this._api = new RaceReportingAPI(base.Hub.ApiEndPoint);
	}

	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x000470C4 File Offset: 0x000452C4
	public bool UpdateOffline
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x000470C8 File Offset: 0x000452C8
	public override void Connect()
	{
		base.State = SubSystemState.Connected;
	}

	// Token: 0x06000BB6 RID: 2998 RVA: 0x000470D4 File Offset: 0x000452D4
	public override void Disconnect(bool isLogout)
	{
	}

	// Token: 0x04000B39 RID: 2873
	private List<IRaceReporingClient> ReportingClients = new List<IRaceReporingClient>();

	// Token: 0x04000B3A RID: 2874
	private RaceReportingAPI _api;

	// Token: 0x04000B3B RID: 2875
	private string WaitingForClientError = string.Empty;

	// Token: 0x04000B3C RID: 2876
	private Hashtable WaitingForClientData;

	// Token: 0x04000B3D RID: 2877
	private global::EB.Action<string, Hashtable> WaitingForClientComplete;
}
