using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001CC RID: 460
public class FastGachaManager : MonoBehaviour
{
	// Token: 0x170001BA RID: 442
	// (get) Token: 0x06000B2B RID: 2859 RVA: 0x000451FC File Offset: 0x000433FC
	public static string[] Groups
	{
		get
		{
			return new string[] { "base", "trials", "racewars", "tutorial", "events" };
		}
	}

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00045238 File Offset: 0x00043438
	public static FastGachaManager Instance
	{
		get
		{
			return FastGachaManager._this;
		}
	}

	// Token: 0x06000B2D RID: 2861 RVA: 0x00045240 File Offset: 0x00043440
	public void Initialize()
	{
		this.hub = Hub.Instance;
		this.GetTables();
	}

	// Token: 0x06000B2E RID: 2862 RVA: 0x00045254 File Offset: 0x00043454
	public List<string> GetRewardCars(string group)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.RewardCars;
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x06000B2F RID: 2863 RVA: 0x0004528C File Offset: 0x0004348C
	public List<string> GetAttractImages(string group)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.AttractImages;
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x06000B30 RID: 2864 RVA: 0x000452C4 File Offset: 0x000434C4
	public List<string> GetSetPossiblePrizes(string group)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.PossiblePrizes.SetPossiblePrizes;
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x06000B31 RID: 2865 RVA: 0x00045300 File Offset: 0x00043500
	public List<string> GetBoxPossiblePrizes(string group, string box)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.PossiblePrizes.GetBoxPossiblePrizes(box);
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x06000B32 RID: 2866 RVA: 0x00045340 File Offset: 0x00043540
	public int GetTokenCount(string box)
	{
		return this.hub.GachaManager.GetTokenCount(box);
	}

	// Token: 0x06000B33 RID: 2867 RVA: 0x00045354 File Offset: 0x00043554
	public GachaBox GetBox(string group, int index)
	{
		GachaBox gachaBox = null;
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			gachaBox = groupInfo.GetBoxByIndex(index);
		}
		return gachaBox;
	}

	// Token: 0x06000B34 RID: 2868 RVA: 0x00045384 File Offset: 0x00043584
	public int GetNumBoxes(string group)
	{
		int num = 0;
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			num = groupInfo.GetNumBoxes();
		}
		return num;
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x000453B0 File Offset: 0x000435B0
	public int GetIndexFromBox(string group, string box)
	{
		int num = -1;
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			num = groupInfo.GetIndexFromBox(box);
		}
		return num;
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x000453E0 File Offset: 0x000435E0
	public void DoGachaPick(string group, string box, int softPaid, string payment, global::EB.Action<FastGachaManager.GachaResult> resultCallback)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			this.hub.GachaManager.PickFromBox(group, box, payment, delegate(string error, GachaPickResult pickResult)
			{
				if (pickResult != null)
				{
					FastGachaManager.GachaResult gachaResult = new FastGachaManager.GachaResult(pickResult);
					global::EB.Debug.Log(string.Concat(new object[] { "> Awarded item was: ", gachaResult.rewardType, " x", gachaResult.rewardCount }), new object[0]);
					if (gachaResult.rewardType == "fuel")
					{
						Profile.Instance.AddEnergy(gachaResult.rewardCount);
					}
					if (gachaResult.rewardType == "sc")
					{
						Profile.Instance.AddSoftCurrency(gachaResult.rewardCount);
						this.hub.InventoryManager.UseItem("coins", gachaResult.rewardCount);
					}
					Hub.Instance.InventoryManager.Sync();
					int num = softPaid - pickResult.SoftCurrentToPay;
					if (num != 0)
					{
						Profile.Instance.AdjustSoftCurrency(num);
					}
					if (pickResult.XpToGive > 0)
					{
						float num2 = ((!PremiumAccountManager.Instance.IsMember()) ? 1f : (1f + Tuning.Instance.PremiumAccountXpBonus));
						Profile.Instance.AddXP(Mathf.RoundToInt((float)pickResult.XpToGive * num2));
					}
					resultCallback(gachaResult);
				}
				else
				{
					resultCallback(null);
				}
			});
		}
		else
		{
			resultCallback(null);
		}
	}

	// Token: 0x06000B37 RID: 2871 RVA: 0x00045450 File Offset: 0x00043650
	private void Awake()
	{
		FastGachaManager._this = this;
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x00045458 File Offset: 0x00043658
	private void GetTables()
	{
		foreach (string text in FastGachaManager.Groups)
		{
			GachaSet gachaSet = this.hub.GachaManager.GetGachaSet(text);
			if (gachaSet != null)
			{
				FastGachaManager.GroupInfo groupInfo = new FastGachaManager.GroupInfo(gachaSet);
				this._groups[text] = groupInfo;
			}
		}
	}

	// Token: 0x04000AEF RID: 2799
	public const int NumVisibleGachaTables = 4;

	// Token: 0x04000AF0 RID: 2800
	private const int GetTablesRetryTime = 5000;

	// Token: 0x04000AF1 RID: 2801
	public readonly int version = 2;

	// Token: 0x04000AF2 RID: 2802
	private Dictionary<string, FastGachaManager.GroupInfo> _groups = new Dictionary<string, FastGachaManager.GroupInfo>();

	// Token: 0x04000AF3 RID: 2803
	private Hub hub;

	// Token: 0x04000AF4 RID: 2804
	private static FastGachaManager _this;

	// Token: 0x020001CD RID: 461
	public class GachaResult
	{
		// Token: 0x06000B39 RID: 2873 RVA: 0x000454B4 File Offset: 0x000436B4
		public GachaResult(GachaPickResult result)
		{
			RedeemerItem redeemerItem = ((result.Items.Count <= 0) ? new RedeemerItem(null) : result.Items[0]);
			string data = redeemerItem.Data;
			this.rewardType = redeemerItem.Type;
			this.rewardCount = redeemerItem.Quantity;
			this.carName = string.Empty;
			if (data.Length > 0)
			{
				string rewardType = this.rewardType;
				switch (rewardType)
				{
				case "car":
					this.carName = "car_attribute_" + data;
					this.rewardType = "hc";
					goto IL_0140;
				case "gs":
					this.rewardType = "gs_" + data;
					goto IL_0140;
				case "elite":
					this.carName = "car_attribute_" + data;
					this.rewardType = "elite";
					goto IL_0140;
				}
				this.rewardType = data;
			}
			IL_0140:
			if (!string.IsNullOrEmpty(this.carName))
			{
				CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(this.carName);
				if (carMetaData != null)
				{
					this.rewardName = carMetaData.friendlyName;
				}
			}
			else if (this.rewardType.StartsWith("gs_"))
			{
				this.rewardName = Localizer.GetString("ID_UI_GACHA_REWARDTYPE_GS");
			}
			else if (this.rewardType.StartsWith("ecl"))
			{
				this.rewardName = Localizer.GetString("ID_UI_RACEWARS_PROMO_LICENSE");
			}
			if (string.IsNullOrEmpty(this.rewardName))
			{
				this.rewardName = Localizer.GetString("ID_UI_GACHA_REWARDTYPE_" + this.rewardType.ToUpper());
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x000456B4 File Offset: 0x000438B4
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x000456BC File Offset: 0x000438BC
		public string rewardType { get; private set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x000456C8 File Offset: 0x000438C8
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x000456D0 File Offset: 0x000438D0
		public int rewardCount { get; private set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x000456DC File Offset: 0x000438DC
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x000456E4 File Offset: 0x000438E4
		public string rewardName { get; private set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x000456F0 File Offset: 0x000438F0
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x000456F8 File Offset: 0x000438F8
		public string carName { get; private set; }

		// Token: 0x06000B42 RID: 2882 RVA: 0x00045704 File Offset: 0x00043904
		public string GetGachaIconPath()
		{
			string text = "ui_gacha/";
			string text2 = text + "Gacha_Icons_";
			string rewardType = this.rewardType;
			switch (rewardType)
			{
			case "ct":
				return text2 + "Token";
			case "fuel":
				return text2 + "Fuel";
			case "jcan":
			case "pvp_f_b":
				return text2 + "Jerrytank";
			case "pvp_f_p":
			case "refill":
				return text2 + "Refill";
			case "sc":
				return text2 + "Silver";
			case "pu":
				return text2 + "Perf";
			case "vu":
				return text2 + "Visual";
			case "gs_bronze":
				return text + "free_gagha_spin_black";
			case "gs_silver":
				return text + "free_gagha_spin_bronze";
			case "gs_gold":
				return text + "free_gagha_spin_silver";
			case "gs_platinum":
				return text + "free_gagha_spin_gold";
			case "hc":
			case "lc":
				return "ui_thumbnails/" + this.carName + "_large";
			case "elite":
				return "ui_elite_thumbnails/" + this.carName;
			}
			if (this.rewardType.StartsWith("ecl"))
			{
				return text2 + "Promote_license";
			}
			if (this.rewardType.StartsWith("all_"))
			{
				string text3 = this.rewardType.Substring(4);
				int num2 = 0;
				int.TryParse(text3, out num2);
				CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(num2);
				if (visualUpgradeMetaData != null)
				{
					string text4 = ((!string.IsNullOrEmpty(visualUpgradeMetaData.visualUpgradeUIIconNameLarge)) ? visualUpgradeMetaData.visualUpgradeUIIconNameLarge : visualUpgradeMetaData.visualUpgradeUIIconName);
					return "ui_visualupgrade/" + text4;
				}
			}
			else if (this.rewardType.StartsWith("gs_"))
			{
				return text + "Gacha_Box_" + this.rewardType.Substring(3);
			}
			global::EB.Debug.LogError("GachaManager > GachaResult > missing path for reward: '{0}'", new object[] { this.rewardType });
			return string.Empty;
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00045A04 File Offset: 0x00043C04
		public override string ToString()
		{
			return string.Format("rewardType:{0} rewardCount:{1}", this.rewardType, this.rewardCount);
		}
	}

	// Token: 0x020001CE RID: 462
	private class PossiblePrizes
	{
		// Token: 0x06000B44 RID: 2884 RVA: 0x00045A24 File Offset: 0x00043C24
		public PossiblePrizes(GachaSet set, List<string> cars)
		{
			this.SetPossiblePrizes = new List<string>();
			if (set != null)
			{
				this.SetPossiblePrizes = this.ConvertPossiblePrizes(set.PossiblePrizes, cars);
				foreach (GachaBox gachaBox in set.Boxes)
				{
					List<string> list = this.ConvertPossiblePrizes(gachaBox.PossiblePrizes, null);
					this.BoxPossiblePrizes[gachaBox.Name] = list;
				}
			}
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00045AD8 File Offset: 0x00043CD8
		private List<string> ConvertPossiblePrizes(List<RedeemerItem> prizes, List<string> cars)
		{
			List<string> list = new List<string>();
			foreach (RedeemerItem redeemerItem in prizes)
			{
				string text = redeemerItem.Data;
				if (!string.IsNullOrEmpty(text))
				{
					bool flag = redeemerItem.Data.StartsWith("car_attribute_") || redeemerItem.Type == "car";
					bool flag2 = redeemerItem.Type == "elite";
					if (cars != null && flag)
					{
						cars.Add(text);
					}
					if (flag && !text.StartsWith("car_attribute_"))
					{
						text = "car_attribute_" + text;
					}
					if (flag2)
					{
						text = "elite_car_attribute_" + text;
					}
					list.Add(text);
				}
			}
			return list;
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00045BD8 File Offset: 0x00043DD8
		public List<string> GetBoxPossiblePrizes(string box)
		{
			List<string> list = null;
			if (!this.BoxPossiblePrizes.TryGetValue(box, out list))
			{
				list = new List<string>();
			}
			return list;
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x00045C04 File Offset: 0x00043E04
		// (set) Token: 0x06000B48 RID: 2888 RVA: 0x00045C0C File Offset: 0x00043E0C
		public List<string> SetPossiblePrizes { get; private set; }

		// Token: 0x04000AFB RID: 2811
		private Dictionary<string, List<string>> BoxPossiblePrizes = new Dictionary<string, List<string>>();
	}

	// Token: 0x020001CF RID: 463
	private class GroupInfo
	{
		// Token: 0x06000B49 RID: 2889 RVA: 0x00045C18 File Offset: 0x00043E18
		public GroupInfo(GachaSet set)
		{
			this.RewardCars = new List<string>();
			this.PossiblePrizes = new FastGachaManager.PossiblePrizes(set, this.RewardCars);
			this._set = set;
			if (set != null)
			{
				this.AttractImages = set.AttractImages;
				this.Set = set.Name;
			}
			else
			{
				this.AttractImages = new List<string>();
				this.Set = "Unknown";
			}
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x00045C88 File Offset: 0x00043E88
		public int GetNumBoxes()
		{
			int num = 0;
			if (this._set != null)
			{
				num = this._set.Boxes.Count;
			}
			return num;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x00045CB4 File Offset: 0x00043EB4
		public GachaBox GetBoxByIndex(int index)
		{
			GachaBox gachaBox = null;
			if (this._set != null && index < this._set.Boxes.Count)
			{
				gachaBox = this._set.Boxes[index];
			}
			return gachaBox;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x00045CF8 File Offset: 0x00043EF8
		public int GetIndexFromBox(string boxName)
		{
			int num = -1;
			if (this._set != null)
			{
				foreach (GachaBox gachaBox in this._set.Boxes)
				{
					if (gachaBox.Name == boxName)
					{
						num = gachaBox.Index;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x00045D88 File Offset: 0x00043F88
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x00045D90 File Offset: 0x00043F90
		public string Set { get; private set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x00045D9C File Offset: 0x00043F9C
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x00045DA4 File Offset: 0x00043FA4
		public FastGachaManager.PossiblePrizes PossiblePrizes { get; private set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00045DB0 File Offset: 0x00043FB0
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x00045DB8 File Offset: 0x00043FB8
		public List<string> RewardCars { get; private set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00045DC4 File Offset: 0x00043FC4
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x00045DCC File Offset: 0x00043FCC
		public List<string> AttractImages { get; private set; }

		// Token: 0x04000AFD RID: 2813
		private GachaSet _set;
	}
}
