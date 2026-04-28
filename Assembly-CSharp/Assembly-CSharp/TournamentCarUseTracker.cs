using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001DF RID: 479
public class TournamentCarUseTracker : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x000470EC File Offset: 0x000452EC
	// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x000470F4 File Offset: 0x000452F4
	public static TournamentCarUseTracker Instance { get; private set; }

	// Token: 0x06000BBA RID: 3002 RVA: 0x000470FC File Offset: 0x000452FC
	public bool IsSetCarProgressInProgress(string carId)
	{
		bool flag = false;
		TournamentCarUseTracker.CarUseInfo carUseInfo = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
		if (carUseInfo != null)
		{
			flag = carUseInfo.waitingForServer;
		}
		return flag;
	}

	// Token: 0x06000BBB RID: 3003 RVA: 0x00047140 File Offset: 0x00045340
	public string GetPrizeForCarProgress(string carId, bool clearPrize = true)
	{
		string text = string.Empty;
		TournamentCarUseTracker.CarUseInfo carUseInfo = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
		if (carUseInfo != null)
		{
			text = carUseInfo.prize;
			if (clearPrize)
			{
				carUseInfo.prize = string.Empty;
			}
		}
		return text;
	}

	// Token: 0x06000BBC RID: 3004 RVA: 0x00047198 File Offset: 0x00045398
	public void SetCarProgress(string carId, int progress)
	{
		CarManager.CarRecord car2 = CarManager.Instance.GetCar(carId, 0);
		if (car2 != null)
		{
			TournamentCarUseTracker.CarUseInfo carUse = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
			if (carUse == null)
			{
				carUse = new TournamentCarUseTracker.CarUseInfo(carId, progress);
				this.carUseInfo.Add(carUse);
			}
			carUse.progress = progress;
			Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
			Request request = Hub.Instance.ApiEndPoint.Get("/trials/setCarProgress");
			request.AddData("car", car2.ToJson());
			request.AddData("tournament", TournamentManager.Instance.Latest.id);
			request.AddData("progress", progress);
			request.AddData("nonce", Nonce.Generate());
			carUse.waitingForServer = true;
			Hub.Instance.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
			{
				carUse.waitingForServer = false;
				if (response.sucessful)
				{
					carUse.prize = response.str;
				}
				else
				{
					global::EB.Debug.LogError("Problem setting the car progress on the server", new object[0]);
				}
			}));
		}
		else
		{
			global::EB.Debug.LogError("Couldn't find the car {0}", new object[] { carId });
		}
	}

	// Token: 0x06000BBD RID: 3005 RVA: 0x000472FC File Offset: 0x000454FC
	public int GetCarProgress(string carId)
	{
		TournamentCarUseTracker.CarUseInfo carUseInfo = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
		return (carUseInfo != null) ? carUseInfo.progress.Value : 0;
	}

	// Token: 0x06000BBE RID: 3006 RVA: 0x00047348 File Offset: 0x00045548
	public bool IsCarComplete(string carId)
	{
		int carProgress = this.GetCarProgress(carId);
		int num = 6;
		return carProgress >= num;
	}

	// Token: 0x06000BBF RID: 3007 RVA: 0x00047368 File Offset: 0x00045568
	private void Awake()
	{
		TournamentCarUseTracker.Instance = this;
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000BC0 RID: 3008 RVA: 0x00047380 File Offset: 0x00045580
	public IEnumerator Save(Id userId, Hashtable data)
	{
		if (TournamentManager.Instance.Latest == null || !TournamentManager.Instance.Latest.IsActive())
		{
			yield break;
		}
		data["tourneyId"] = TournamentManager.Instance.Latest.id;
		Hashtable useInfo = new Hashtable();
		foreach (TournamentCarUseTracker.CarUseInfo info in this.carUseInfo)
		{
			useInfo[info.carId] = info.progress;
		}
		data["useInfo"] = useInfo;
		yield break;
	}

	// Token: 0x06000BC1 RID: 3009 RVA: 0x000473AC File Offset: 0x000455AC
	public IEnumerator Load(Id userId, Hashtable data)
	{
		while (TournamentManager.Instance.GetLastFetchTime() < 1)
		{
			yield return null;
		}
		this.carUseInfo.Clear();
		string tourneyId = Dot.String("tourneyId", data, null);
		Hashtable useInfo = Dot.Object("useInfo", data, new Hashtable());
		if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.IsActive() && tourneyId == TournamentManager.Instance.Latest.id)
		{
			global::EB.Debug.Log("TournamentCarUseTracker > Load > Old tourney, load used car info.", new object[0]);
			this._postLoadSaveRequired = false;
			foreach (object obj in useInfo)
			{
				DictionaryEntry entry = (DictionaryEntry)obj;
				TournamentCarUseTracker.CarUseInfo info = new TournamentCarUseTracker.CarUseInfo(entry.Key as string, Convert.ToInt32(entry.Value));
				this.carUseInfo.Add(info);
			}
		}
		else if (useInfo.Count > 0)
		{
			global::EB.Debug.Log("TournamentCarUseTracker > Load > Car info does not match current tourney. Discard.", new object[0]);
			this._postLoadSaveRequired = true;
		}
		else
		{
			this._postLoadSaveRequired = false;
		}
		yield break;
	}

	// Token: 0x06000BC2 RID: 3010 RVA: 0x000473D8 File Offset: 0x000455D8
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x000473EC File Offset: 0x000455EC
	public string Key
	{
		get
		{
			return "tourneyCarUse";
		}
	}

	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x000473F4 File Offset: 0x000455F4
	public bool PostLoadSaveRequired
	{
		get
		{
			return this._postLoadSaveRequired;
		}
	}

	// Token: 0x04000B3F RID: 2879
	private List<TournamentCarUseTracker.CarUseInfo> carUseInfo = new List<TournamentCarUseTracker.CarUseInfo>();

	// Token: 0x04000B40 RID: 2880
	private bool _postLoadSaveRequired;

	// Token: 0x020001E0 RID: 480
	public class CarUseInfo
	{
		// Token: 0x06000BC5 RID: 3013 RVA: 0x000473FC File Offset: 0x000455FC
		public CarUseInfo(string carId, int progress)
		{
			this.carId = carId;
			this.progress = progress;
		}

		// Token: 0x04000B42 RID: 2882
		public string carId;

		// Token: 0x04000B43 RID: 2883
		public SafeInt progress = 0;

		// Token: 0x04000B44 RID: 2884
		public bool waitingForServer;

		// Token: 0x04000B45 RID: 2885
		public string prize = string.Empty;
	}
}
