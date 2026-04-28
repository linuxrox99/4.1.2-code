using System;
using EB;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x0200029C RID: 668
public class GameCenterChallengeFriendItem : MonoBehaviour
{
	// Token: 0x170002CF RID: 719
	// (get) Token: 0x060012A4 RID: 4772 RVA: 0x0007191C File Offset: 0x0006FB1C
	// (set) Token: 0x060012A5 RID: 4773 RVA: 0x00071924 File Offset: 0x0006FB24
	public bool Selected
	{
		get
		{
			return this._isSelected;
		}
		set
		{
			this._isSelected = value;
			if (this.selectedObj != null && this.defaultObj != null)
			{
				NGUITools.SetActive(this.selectedObj, this._isSelected);
				NGUITools.SetActive(this.defaultObj, !this._isSelected);
			}
			if (this._updateCallback != null)
			{
				this._updateCallback();
			}
		}
	}

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x060012A6 RID: 4774 RVA: 0x00071998 File Offset: 0x0006FB98
	public IUserProfile UserProfile
	{
		get
		{
			return this._friendProfile;
		}
	}

	// Token: 0x060012A7 RID: 4775 RVA: 0x000719A0 File Offset: 0x0006FBA0
	public void Initialize(IUserProfile profile, global::EB.Action callback)
	{
		this._updateCallback = callback;
		this._friendProfile = profile;
		if (this._friendProfile != null)
		{
			global::EB.Debug.Log("Initialize friend item", new object[0]);
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "texture").GetComponent<UITexture>();
			component.mainTexture = this._friendProfile.image;
			if (component.mainTexture == null)
			{
				global::EB.Debug.Log("texture is null for " + this._friendProfile.userName, new object[0]);
			}
			this.selectedObj = Util.GetObjectExactMatch(base.gameObject, "Selected");
			this.defaultObj = Util.GetObjectExactMatch(base.gameObject, "Default");
			UIUtils.SetLabelContents(this.selectedObj, "LabelName", this._friendProfile.userName);
			UIUtils.SetLabelContents(this.defaultObj, "LabelName", this._friendProfile.userName);
			this.Selected = false;
		}
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x00071A9C File Offset: 0x0006FC9C
	private void OnClick()
	{
		this.Selected = !this.Selected;
	}

	// Token: 0x040012A8 RID: 4776
	private IUserProfile _friendProfile;

	// Token: 0x040012A9 RID: 4777
	private bool _isSelected;

	// Token: 0x040012AA RID: 4778
	private GameObject selectedObj;

	// Token: 0x040012AB RID: 4779
	private GameObject defaultObj;

	// Token: 0x040012AC RID: 4780
	private global::EB.Action _updateCallback;
}
