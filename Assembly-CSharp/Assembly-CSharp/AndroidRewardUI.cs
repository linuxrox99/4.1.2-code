using System;
using EB;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200025A RID: 602
public class AndroidRewardUI : MonoBehaviour
{
	// Token: 0x0600101F RID: 4127 RVA: 0x000603A4 File Offset: 0x0005E5A4
	private void Start()
	{
		Util.GetObjectExactMatch(base.gameObject, "Description").GetComponent<UILabel>().text = "ID_UI_ANDROID_REWARD";
		Util.GetObjectExactMatch(base.gameObject, "VinylLabel").GetComponent<UILabel>().text = "ID_UI_SUMMER_VINYL";
		this._vinylTexture = Util.GetObjectExactMatch(base.gameObject, "VinylTexture").GetComponent<UITexture>();
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/android_summer", this, new global::EB.Action<Texture2D>(this.OnVinyl));
		this.Reward();
	}

	// Token: 0x06001020 RID: 4128 RVA: 0x0006042C File Offset: 0x0005E62C
	private void Reward()
	{
		if (!UnlocksManager.Instance.IsUnlocked("summervinyl"))
		{
			UnlocksManager.Instance.Unlock("summervinyl");
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-172002896));
			Profile.Instance.Save();
		}
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x00060488 File Offset: 0x0005E688
	private void OnOk()
	{
		global::EB.Sequence.Runtime.Event.Activate(null, "OnCloseRewardUI", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.ClosePopup("AndroidRewardUI");
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x000604BC File Offset: 0x0005E6BC
	private void OnVinyl(Texture2D texture)
	{
		if (texture != null)
		{
			this._vinylTexture.mainTexture = texture;
			this._vinylTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001023 RID: 4131 RVA: 0x000604E4 File Offset: 0x0005E6E4
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x000604EC File Offset: 0x0005E6EC
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/android_summer");
	}

	// Token: 0x0400102E RID: 4142
	private const int ANDROID_VINYL_VISUAL_UPGRADE_HASH = -172002896;

	// Token: 0x0400102F RID: 4143
	private UITexture _vinylTexture;
}
