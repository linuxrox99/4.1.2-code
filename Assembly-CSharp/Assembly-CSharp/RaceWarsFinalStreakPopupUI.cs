using System;
using EB;
using UnityEngine;

// Token: 0x020002EB RID: 747
public class RaceWarsFinalStreakPopupUI : PopupScript
{
	// Token: 0x06001671 RID: 5745 RVA: 0x0009417C File Offset: 0x0009237C
	private void Awake()
	{
		base.OnAwake();
		this._eliteBadgeTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "Texture"));
	}

	// Token: 0x06001672 RID: 5746 RVA: 0x000941A0 File Offset: 0x000923A0
	private void Start()
	{
		base.OnStart();
		string text = "ui_portraits/story_actorpopup_small_elite_car";
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnEliteBadgeTextureLoaded));
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x000941D4 File Offset: 0x000923D4
	private void OnContinueClicked()
	{
		base.OnClose();
	}

	// Token: 0x06001674 RID: 5748 RVA: 0x000941DC File Offset: 0x000923DC
	private void OnEliteBadgeTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._eliteBadgeTexture.mainTexture = texture;
			this._eliteBadgeTexture.MakePixelPerfect();
		}
	}

	// Token: 0x04001668 RID: 5736
	private UITexture _eliteBadgeTexture;
}
