using System;
using EB;
using UnityEngine;

// Token: 0x0200034C RID: 844
public class NotificationBadge : MonoBehaviour
{
	// Token: 0x060019EF RID: 6639 RVA: 0x000B2E08 File Offset: 0x000B1008
	private void Awake()
	{
		this._badgeIcon = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "Badge_Icon"));
		this._badgeLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Badge_Label"));
		TexturePoolManager.Instance.LoadTexture(this._badgeIconTexture, this, new global::EB.Action<Texture2D>(this.OnBadgeTextureLoaded));
		this.SetNotificationsLabel();
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x060019F0 RID: 6640 RVA: 0x000B2E70 File Offset: 0x000B1070
	// (set) Token: 0x060019F1 RID: 6641 RVA: 0x000B2E78 File Offset: 0x000B1078
	public int Notifications
	{
		get
		{
			return this._notifications;
		}
		set
		{
			this._notifications = value;
			this.SetNotificationsLabel();
		}
	}

	// Token: 0x060019F2 RID: 6642 RVA: 0x000B2E88 File Offset: 0x000B1088
	public void SetNotificationsLabel()
	{
		if (this._badgeIcon == null || this._badgeLabel == null)
		{
			return;
		}
		if (this._notifications <= 0)
		{
			this._badgeIcon.alpha = 0f;
			this._badgeLabel.text = string.Empty;
		}
		else
		{
			this._badgeIcon.alpha = 1f;
			this._badgeLabel.text = this._notifications.ToString();
		}
	}

	// Token: 0x060019F3 RID: 6643 RVA: 0x000B2F10 File Offset: 0x000B1110
	private void OnBadgeTextureLoaded(Texture2D texture)
	{
		this._badgeIcon.mainTexture = texture;
	}

	// Token: 0x060019F4 RID: 6644 RVA: 0x000B2F20 File Offset: 0x000B1120
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._badgeIconTexture);
	}

	// Token: 0x04001ACD RID: 6861
	private int _notifications;

	// Token: 0x04001ACE RID: 6862
	private UILabel _badgeLabel;

	// Token: 0x04001ACF RID: 6863
	private UITexture _badgeIcon;

	// Token: 0x04001AD0 RID: 6864
	private string _badgeIconTexture = "ui_misc/badge_circle";
}
