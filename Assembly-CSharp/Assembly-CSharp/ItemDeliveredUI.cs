using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002A8 RID: 680
public class ItemDeliveredUI : PopupScript
{
	// Token: 0x0600131F RID: 4895 RVA: 0x00074D94 File Offset: 0x00072F94
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonLater");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnLater;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonShowMe");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnShowMe;
		}
		this._partName.text = "ID_UI_PERF_UPGRADE_" + this.engineUpgradeCategory.ToString();
		this._levelNumber.text = (Profile.Instance.Recipe._engineUpgradeList[(int)this.engineUpgradeCategory] + 1).ToString();
		TexturePoolManager.Instance.LoadTexture(this.GetThumbnailPath(this.engineUpgradeCategory), this, new global::EB.Action<Texture2D>(this.OnThumbnailLoaded));
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x00074E84 File Offset: 0x00073084
	private string GetThumbnailPath(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = (int)(engineUpgradeCategory + 1);
		string text = "ui_performanceupgrade/part_thumbnail_";
		if (num < 10)
		{
			text += "0";
		}
		return text + num.ToString();
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x00074EC0 File Offset: 0x000730C0
	public void OnThumbnailLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x00074EDC File Offset: 0x000730DC
	private void OnLater(GameObject caller)
	{
		GameObject gameObject = GameObject.Find("GoalProgressPanelUI");
		if (gameObject != null)
		{
			gameObject.GetComponent<GoalProgressPanel>().ShowProgress();
		}
		ScreenManager.Instance.ClosePopup("ItemDeliveredUI");
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x00074F1C File Offset: 0x0007311C
	private void OnShowMe(GameObject caller)
	{
		GameObject gameObject = ScreenManager.Instance.GetScreen("PerformanceUpgradeUI");
		if (gameObject == null)
		{
			gameObject = ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
		}
		UICameraController.Instance.SelectionMade("PERFORMANCE");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGaragePartsClicked", typeof(SequenceEvent_GameEvent));
		PerformanceUpgradeUI performanceUpgradeUI = Util.FindComponent<PerformanceUpgradeUI>(gameObject);
		performanceUpgradeUI.PartDelivered = this.engineUpgradeCategory;
		performanceUpgradeUI.StartCoroutine("OnPartDelivered");
		GameObject gameObject2 = GameObject.Find("GoalProgressPanelUI");
		if (gameObject2 != null)
		{
			gameObject2.GetComponent<GoalProgressPanel>().ShowProgress();
		}
		ScreenManager.Instance.ClosePopup("ItemDeliveredUI");
	}

	// Token: 0x0400130F RID: 4879
	internal CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory;

	// Token: 0x04001310 RID: 4880
	public UILabel _levelNumber;

	// Token: 0x04001311 RID: 4881
	public UILabel _partName;

	// Token: 0x04001312 RID: 4882
	public UITexture _thumbnail;
}
