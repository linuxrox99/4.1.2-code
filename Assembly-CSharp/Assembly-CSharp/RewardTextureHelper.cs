using System;
using EB;
using UnityEngine;

// Token: 0x020002F8 RID: 760
public class RewardTextureHelper : MonoBehaviour
{
	// Token: 0x060016FA RID: 5882 RVA: 0x00097E34 File Offset: 0x00096034
	private void Awake()
	{
		this._rewardTexture = Util.FindComponent<UITexture>(base.gameObject);
	}

	// Token: 0x060016FB RID: 5883 RVA: 0x00097E48 File Offset: 0x00096048
	public void LoadTexture(string textureName)
	{
		this._texturePath = textureName;
		TexturePoolManager.Instance.LoadTexture(this._texturePath, this, new global::EB.Action<Texture2D>(this.OnRewardTextureLoaded));
	}

	// Token: 0x060016FC RID: 5884 RVA: 0x00097E7C File Offset: 0x0009607C
	private void OnRewardTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._rewardTexture.mainTexture = texture;
		}
	}

	// Token: 0x060016FD RID: 5885 RVA: 0x00097E98 File Offset: 0x00096098
	private void OnDestroy()
	{
		if (!string.IsNullOrEmpty(this._texturePath))
		{
			TexturePoolManager.Instance.ReleaseTexture(this._texturePath);
		}
	}

	// Token: 0x0400170F RID: 5903
	private UITexture _rewardTexture;

	// Token: 0x04001710 RID: 5904
	private string _texturePath;
}
