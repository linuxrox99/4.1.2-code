using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200028E RID: 654
public class GachaInfoUI : PopupScript
{
	// Token: 0x060011F9 RID: 4601 RVA: 0x0006CAB4 File Offset: 0x0006ACB4
	private void Start()
	{
		this._visUpgradeIcons = Util.GetObjects(base.gameObject, "VisUpgrade");
		this._perfUpgradeIcons = Util.GetObjects(base.gameObject, "PerfUpgrade");
		this._tokens3Icon = Util.GetObjectExactMatch(base.gameObject, "Token3").GetComponent<UITexture>();
		this._tokens4Icon = Util.GetObjectExactMatch(base.gameObject, "Token4").GetComponent<UITexture>();
		this._coins3Icon = Util.GetObjectExactMatch(base.gameObject, "Coin3").GetComponent<UITexture>();
		this._coins4Icon = Util.GetObjectExactMatch(base.gameObject, "Coin4").GetComponent<UITexture>();
		this._gachaBox1Icon = Util.GetObjectExactMatch(base.gameObject, "Box1").GetComponent<UITexture>();
		this._gachaBox2Icon = Util.GetObjectExactMatch(base.gameObject, "Box2").GetComponent<UITexture>();
		this._gachaBox3Icon = Util.GetObjectExactMatch(base.gameObject, "Box3").GetComponent<UITexture>();
		this._gachaBox4Icon = Util.GetObjectExactMatch(base.gameObject, "Box4").GetComponent<UITexture>();
		this.LoadTextures();
	}

	// Token: 0x060011FA RID: 4602 RVA: 0x0006CBCC File Offset: 0x0006ADCC
	private void LoadTextures()
	{
		string text = "ui_gacha/Gacha_Icons_Perf";
		string text2 = "ui_gacha/Gacha_Icons_Visual";
		string text3 = "ui_gacha/tokens_3";
		string text4 = "ui_gacha/tokens_4";
		string text5 = "ui_gacha/coins_3";
		string text6 = "ui_gacha/coins_4";
		string text7 = "ui_gacha/Gacha_Box_0";
		string text8 = "ui_gacha/Gacha_Box_1";
		string text9 = "ui_gacha/Gacha_Box_2";
		string text10 = "ui_gacha/Gacha_Box_3";
		this.gachaInfoTextures.Add(text);
		this.gachaInfoTextures.Add(text2);
		this.gachaInfoTextures.Add(text3);
		this.gachaInfoTextures.Add(text4);
		this.gachaInfoTextures.Add(text5);
		this.gachaInfoTextures.Add(text6);
		this.gachaInfoTextures.Add(text7);
		this.gachaInfoTextures.Add(text8);
		this.gachaInfoTextures.Add(text9);
		this.gachaInfoTextures.Add(text10);
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnPerfUpgradeTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnVisUpgradeTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text3, this, new global::EB.Action<Texture2D>(this.OnTokens3TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text4, this, new global::EB.Action<Texture2D>(this.OnTokens4TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text5, this, new global::EB.Action<Texture2D>(this.OnCoins3TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text6, this, new global::EB.Action<Texture2D>(this.OnCoins4TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text7, this, new global::EB.Action<Texture2D>(this.OnGachaBox1TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text8, this, new global::EB.Action<Texture2D>(this.OnGachaBox2TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text9, this, new global::EB.Action<Texture2D>(this.OnGachaBox3TextureLoaded));
		TexturePoolManager.Instance.LoadTexture(text10, this, new global::EB.Action<Texture2D>(this.OnGachaBox4TextureLoaded));
	}

	// Token: 0x060011FB RID: 4603 RVA: 0x0006CD90 File Offset: 0x0006AF90
	private void OnPerfUpgradeTextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			foreach (GameObject gameObject in this._perfUpgradeIcons)
			{
				gameObject.GetComponent<UITexture>().mainTexture = texture;
			}
		}
	}

	// Token: 0x060011FC RID: 4604 RVA: 0x0006CDD4 File Offset: 0x0006AFD4
	private void OnVisUpgradeTextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			foreach (GameObject gameObject in this._visUpgradeIcons)
			{
				gameObject.GetComponent<UITexture>().mainTexture = texture;
			}
		}
	}

	// Token: 0x060011FD RID: 4605 RVA: 0x0006CE18 File Offset: 0x0006B018
	private void OnTokens3TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._tokens3Icon.mainTexture = texture;
			this._tokens3Icon.MakePixelPerfect();
		}
	}

	// Token: 0x060011FE RID: 4606 RVA: 0x0006CE48 File Offset: 0x0006B048
	private void OnTokens4TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._tokens4Icon.mainTexture = texture;
			this._tokens4Icon.MakePixelPerfect();
		}
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x0006CE78 File Offset: 0x0006B078
	private void OnCoins3TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._coins3Icon.mainTexture = texture;
			this._coins3Icon.MakePixelPerfect();
		}
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x0006CEA8 File Offset: 0x0006B0A8
	private void OnCoins4TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._coins4Icon.mainTexture = texture;
			this._coins4Icon.MakePixelPerfect();
		}
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x0006CED8 File Offset: 0x0006B0D8
	private void OnGachaBox1TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox1Icon.mainTexture = texture;
		}
	}

	// Token: 0x06001202 RID: 4610 RVA: 0x0006CEF4 File Offset: 0x0006B0F4
	private void OnGachaBox2TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox2Icon.mainTexture = texture;
		}
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x0006CF10 File Offset: 0x0006B110
	private void OnGachaBox3TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox3Icon.mainTexture = texture;
		}
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x0006CF2C File Offset: 0x0006B12C
	private void OnGachaBox4TextureLoaded(Texture2D texture)
	{
		if (texture)
		{
			this._gachaBox4Icon.mainTexture = texture;
		}
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x0006CF48 File Offset: 0x0006B148
	private void OnOKClicked()
	{
		this.ReleaseTextures();
		base.OnClose();
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x0006CF58 File Offset: 0x0006B158
	private void ReleaseTextures()
	{
		foreach (string text in this.gachaInfoTextures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x040011E0 RID: 4576
	private GameObject[] _perfUpgradeIcons = new GameObject[5];

	// Token: 0x040011E1 RID: 4577
	private GameObject[] _visUpgradeIcons = new GameObject[5];

	// Token: 0x040011E2 RID: 4578
	private UITexture _tokens3Icon;

	// Token: 0x040011E3 RID: 4579
	private UITexture _tokens4Icon;

	// Token: 0x040011E4 RID: 4580
	private UITexture _coins3Icon;

	// Token: 0x040011E5 RID: 4581
	private UITexture _coins4Icon;

	// Token: 0x040011E6 RID: 4582
	private UITexture _gachaBox1Icon;

	// Token: 0x040011E7 RID: 4583
	private UITexture _gachaBox2Icon;

	// Token: 0x040011E8 RID: 4584
	private UITexture _gachaBox3Icon;

	// Token: 0x040011E9 RID: 4585
	private UITexture _gachaBox4Icon;

	// Token: 0x040011EA RID: 4586
	private List<string> gachaInfoTextures = new List<string>();
}
