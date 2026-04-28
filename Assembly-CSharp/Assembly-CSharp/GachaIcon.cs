using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200028B RID: 651
public class GachaIcon : MonoBehaviour
{
	// Token: 0x060011EE RID: 4590 RVA: 0x0006C6F8 File Offset: 0x0006A8F8
	public void DisplayIcons(string group, List<GachaIcon.Icon> icons, GachaIcon.Type type)
	{
		this.displayIcons = icons;
		this.resetAnimations = true;
		Coroutines.NextFrame(SafeAction.Wrap(this, delegate
		{
			this.resetAnimations = false;
			int stillLoading = icons.Count;
			this.ReleaseTextures();
			Coroutines.NextFrame(SafeAction.Wrap(this, delegate
			{
				this.textures = new Dictionary<string, Texture2D>();
				for (int i = 0; i < icons.Count; i++)
				{
					string path = icons[i].iconPath;
					if (this.textures.ContainsKey(path))
					{
						stillLoading--;
						if (stillLoading < 1)
						{
							NGUITools.SetActive(this.textureAnimContainer, true);
							this.StartCoroutine(this.AnimateIcons(type));
						}
					}
					else
					{
						this.textures[path] = null;
						TexturePoolManager.Instance.LoadTexture(path, this, SafeAction.Wrap<Texture2D>(this, delegate(Texture2D t)
						{
							stillLoading--;
							this.textures[path] = t;
							if (stillLoading < 1)
							{
								NGUITools.SetActive(this.textureAnimContainer, true);
								this.StartCoroutine(this.AnimateIcons(type));
							}
						}));
					}
				}
			}));
		}));
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x0006C74C File Offset: 0x0006A94C
	public void SetIconTint(Color c)
	{
		this.icon.color = c;
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x0006C75C File Offset: 0x0006A95C
	public void SetNameColors(Color car, Color other)
	{
		this.carNameColor = car;
		this.otherNameColor = other;
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x0006C76C File Offset: 0x0006A96C
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Texture");
		this.icon = Util.FindComponent<UITexture>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TextureCar");
		this.carIcon = Util.FindComponent<UITexture>(objectExactMatch2);
		this.carOnlyElements = new List<GameObject>();
		this.carOnlyElements.Add(Util.GetObjectExactMatch(base.gameObject, "0 - Underlay"));
		this.carOnlyElements.Add(Util.GetObjectExactMatch(base.gameObject, "2 - Overlay"));
		this.textureAnimContainer = Util.GetObjectExactMatch(base.gameObject, "TextureAnim");
		this.iconAnim = Util.FindComponent<Animation>(this.textureAnimContainer);
		this.audioEmitter = Util.FindComponent<AudioEmitter>(base.gameObject);
		this.carNameLabel = Util.GetObjectExactMatch(base.gameObject, "GachaCarNameLabel").GetComponent<UILabel>();
		this.otherLabel = Util.GetObjectExactMatch(base.gameObject, "GachaOtherNameLabel").GetComponent<UILabel>();
		this.carNameLabel.text = string.Empty;
		this.carNameLabel.alpha = 0f;
		this.otherLabel.text = string.Empty;
		this.otherLabel.alpha = 0f;
		NGUITools.SetActive(this.textureAnimContainer, false);
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x0006C8B0 File Offset: 0x0006AAB0
	private void OnDestroy()
	{
		base.StopAllCoroutines();
		this.ReleaseTextures();
		this.forceExit = true;
	}

	// Token: 0x060011F3 RID: 4595 RVA: 0x0006C8C8 File Offset: 0x0006AAC8
	private IEnumerator AnimateIcons(GachaIcon.Type type)
	{
		int iconIdx = 0;
		while (iconIdx < this.displayIcons.Count && !this.forceExit && !this.resetAnimations)
		{
			if (type == GachaIcon.Type.Attractor && this.displayIcons[iconIdx].isCar)
			{
				GachaUI gachaUI = Util.FindComponent<GachaUI>(ScreenManager.Instance.FindScreen("GachaUI", true).gameObject);
				gachaUI.UpdatePILabels(this.displayIcons[iconIdx].iconPath);
			}
			if (this.forceExit)
			{
				yield break;
			}
			bool isCar = this.displayIcons[iconIdx].isCar;
			NGUITools.SetActive(this.icon.gameObject, !isCar);
			NGUITools.SetActive(this.carIcon.gameObject, isCar);
			foreach (GameObject go in this.carOnlyElements)
			{
				NGUITools.SetActive(go, isCar);
			}
			if (this.displayIcons[iconIdx].isElite)
			{
				TexturePoolManager.Instance.LoadTexture("ui_misc/Elite_badge", this, new global::EB.Action<Texture2D>(this.OnEliteIconLoaded));
			}
			else if (isCar)
			{
				TexturePoolManager.Instance.LoadTexture("ui_gacha/car_keys", this, new global::EB.Action<Texture2D>(this.OnCarKeysLoaded));
			}
			this.carNameLabel.color = this.carNameColor;
			this.otherLabel.color = this.otherNameColor;
			string path = this.displayIcons[iconIdx].iconPath;
			if (this.textures.ContainsKey(path))
			{
				Texture2D tex = this.textures[path];
				this.icon.mainTexture = tex;
				this.carIcon.mainTexture = tex;
			}
			if (this.carNameLabel.text != null)
			{
				this.carNameLabel.text = string.Empty;
			}
			if (this.otherLabel.text != null)
			{
				this.otherLabel.text = string.Empty;
			}
			if (isCar && this.carNameLabel != null)
			{
				this.carNameLabel.text = this.displayIcons[iconIdx].name;
			}
			else if (this.otherLabel != null)
			{
				this.otherLabel.text = this.displayIcons[iconIdx].name;
			}
			if (isCar && path.EndsWith("_large"))
			{
				this.icon.transform.localScale = new Vector3(256f, 128f, 1f);
				this.carIcon.transform.localScale = this.icon.transform.localScale;
			}
			else
			{
				this.icon.MakePixelPerfect();
				this.carIcon.MakePixelPerfect();
			}
			if (this.playTickSounds)
			{
				this.audioEmitter.Play(this.tickAudioEvent);
			}
			if (this.iconAnim == null)
			{
				yield break;
			}
			float fadeSpeed = 1f / this.displayIcons[iconIdx].fadeTime;
			if (type == GachaIcon.Type.Spinner || type == GachaIcon.Type.Attractor)
			{
				this.iconAnim.Play("IconAnimIn");
				this.iconAnim["IconAnimIn"].normalizedSpeed = fadeSpeed;
			}
			else if (type == GachaIcon.Type.Scroller)
			{
				this.iconAnim.Play("IconAnimIn2");
				this.iconAnim["IconAnimIn2"].normalizedSpeed = fadeSpeed;
			}
			while (this.iconAnim.isPlaying && !this.forceExit && !this.resetAnimations)
			{
				if (this.carNameLabel != null)
				{
					this.carNameLabel.alpha = this.icon.alpha;
				}
				if (this.otherLabel != null)
				{
					this.otherLabel.alpha = this.icon.alpha;
				}
				yield return null;
			}
			if (this.icon.alpha != 1f)
			{
				this.icon.alpha = 1f;
				this.carIcon.alpha = 1f;
			}
			float t = 0f;
			float maxT = 0f;
			if (this.displayIcons != null && this.displayIcons.Count > iconIdx)
			{
				maxT = this.displayIcons[iconIdx].displayTime;
			}
			while (maxT > 0f && t < maxT && !this.forceExit && !this.resetAnimations)
			{
				if (!this.paused)
				{
					t += global::UnityEngine.Time.deltaTime;
				}
				yield return null;
			}
			if (iconIdx < this.displayIcons.Count - 1 || this.fadeOutLast)
			{
				if (this.iconAnim == null)
				{
					yield break;
				}
				if (type == GachaIcon.Type.Spinner || type == GachaIcon.Type.Attractor)
				{
					this.iconAnim.Play("IconAnimOut");
					this.iconAnim["IconAnimOut"].normalizedSpeed = fadeSpeed;
				}
				else if (type == GachaIcon.Type.Scroller)
				{
					this.iconAnim.Play("IconAnimOut2");
					this.iconAnim["IconAnimOut2"].normalizedSpeed = fadeSpeed;
				}
				while (this.iconAnim.isPlaying && !this.forceExit && !this.resetAnimations)
				{
					if (this.carNameLabel != null)
					{
						this.carNameLabel.alpha = this.icon.alpha;
					}
					if (this.otherLabel != null)
					{
						this.otherLabel.alpha = this.icon.alpha;
					}
					yield return null;
				}
			}
			iconIdx++;
		}
		if (!this.forceExit && !this.resetAnimations && this.animationCompleteCb != null)
		{
			this.animationCompleteCb();
		}
		yield break;
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x0006C8F4 File Offset: 0x0006AAF4
	private void OnEliteIconLoaded(Texture2D texture)
	{
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "CarKeys").GetComponent<UITexture>();
		if (texture != null)
		{
			component.mainTexture = texture;
			this.textures["ui_misc/Elite_badge"] = texture;
			component.gameObject.transform.localScale = new Vector3(65f, 65f, 1f);
		}
	}

	// Token: 0x060011F5 RID: 4597 RVA: 0x0006C960 File Offset: 0x0006AB60
	private void OnCarKeysLoaded(Texture2D texture)
	{
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "CarKeys").GetComponent<UITexture>();
		if (texture != null)
		{
			component.mainTexture = texture;
			this.textures["ui_gacha/car_keys"] = texture;
			component.gameObject.transform.localScale = new Vector3(40f, 80f, 1f);
		}
	}

	// Token: 0x060011F6 RID: 4598 RVA: 0x0006C9CC File Offset: 0x0006ABCC
	private void ReleaseTextures()
	{
		if (this.textures == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Texture2D> keyValuePair in this.textures)
		{
			TexturePoolManager.Instance.ReleaseTexture(keyValuePair.Key);
		}
		this.textures = null;
	}

	// Token: 0x040011C2 RID: 4546
	public AudioEvent tickAudioEvent;

	// Token: 0x040011C3 RID: 4547
	public bool forceExit;

	// Token: 0x040011C4 RID: 4548
	public bool playTickSounds = true;

	// Token: 0x040011C5 RID: 4549
	public bool fadeOutLast;

	// Token: 0x040011C6 RID: 4550
	public bool paused;

	// Token: 0x040011C7 RID: 4551
	public global::EB.Action animationCompleteCb;

	// Token: 0x040011C8 RID: 4552
	private UITexture icon;

	// Token: 0x040011C9 RID: 4553
	private UITexture carIcon;

	// Token: 0x040011CA RID: 4554
	private Animation iconAnim;

	// Token: 0x040011CB RID: 4555
	private Animation descriptionTextAnim;

	// Token: 0x040011CC RID: 4556
	private List<GachaIcon.Icon> displayIcons;

	// Token: 0x040011CD RID: 4557
	private Dictionary<string, Texture2D> textures;

	// Token: 0x040011CE RID: 4558
	private AudioEmitter audioEmitter;

	// Token: 0x040011CF RID: 4559
	private bool resetAnimations;

	// Token: 0x040011D0 RID: 4560
	private List<GameObject> carOnlyElements;

	// Token: 0x040011D1 RID: 4561
	private UILabel carNameLabel;

	// Token: 0x040011D2 RID: 4562
	private UILabel otherLabel;

	// Token: 0x040011D3 RID: 4563
	private Color carNameColor;

	// Token: 0x040011D4 RID: 4564
	private Color otherNameColor;

	// Token: 0x040011D5 RID: 4565
	private GameObject textureAnimContainer;

	// Token: 0x0200028C RID: 652
	public class Icon
	{
		// Token: 0x060011F7 RID: 4599 RVA: 0x0006CA50 File Offset: 0x0006AC50
		public Icon(string path, float duration, float fadeTime, string name, bool isCar, bool isElite = false)
		{
			this.iconPath = path;
			this.displayTime = duration;
			this.fadeTime = fadeTime;
			this.name = name;
			this.isCar = isCar;
			this.isElite = isElite;
		}

		// Token: 0x040011D6 RID: 4566
		public string iconPath;

		// Token: 0x040011D7 RID: 4567
		public float displayTime;

		// Token: 0x040011D8 RID: 4568
		public float fadeTime;

		// Token: 0x040011D9 RID: 4569
		public string name;

		// Token: 0x040011DA RID: 4570
		public bool isCar;

		// Token: 0x040011DB RID: 4571
		public bool isElite;
	}

	// Token: 0x0200028D RID: 653
	public enum Type
	{
		// Token: 0x040011DD RID: 4573
		Scroller,
		// Token: 0x040011DE RID: 4574
		Spinner,
		// Token: 0x040011DF RID: 4575
		Attractor
	}
}
