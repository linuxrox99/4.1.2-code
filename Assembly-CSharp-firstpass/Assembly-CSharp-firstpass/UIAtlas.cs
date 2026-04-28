using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000295 RID: 661
[AddComponentMenu("NGUI/UI/Atlas")]
public class UIAtlas : MonoBehaviour
{
	// Token: 0x17000328 RID: 808
	// (get) Token: 0x0600138A RID: 5002 RVA: 0x00056FF8 File Offset: 0x000551F8
	// (set) Token: 0x0600138B RID: 5003 RVA: 0x00057024 File Offset: 0x00055224
	public Material spriteMaterial
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.material : this.mReplacement.spriteMaterial;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.spriteMaterial = value;
			}
			else if (this.material == null)
			{
				this.mPMA = 0;
				this.material = value;
			}
			else
			{
				this.MarkAsDirty();
				this.mPMA = -1;
				this.material = value;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x17000329 RID: 809
	// (get) Token: 0x0600138C RID: 5004 RVA: 0x00057094 File Offset: 0x00055294
	public bool premultipliedAlpha
	{
		get
		{
			if (this.mReplacement != null)
			{
				return this.mReplacement.premultipliedAlpha;
			}
			if (this.mPMA == -1)
			{
				Material spriteMaterial = this.spriteMaterial;
				this.mPMA = ((!(spriteMaterial != null) || !(spriteMaterial.shader != null) || !spriteMaterial.shader.name.Contains("Premultiplied")) ? 0 : 1);
			}
			return this.mPMA == 1;
		}
	}

	// Token: 0x1700032A RID: 810
	// (get) Token: 0x0600138D RID: 5005 RVA: 0x00057120 File Offset: 0x00055320
	// (set) Token: 0x0600138E RID: 5006 RVA: 0x0005714C File Offset: 0x0005534C
	public List<UIAtlas.Sprite> spriteList
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.sprites : this.mReplacement.spriteList;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.spriteList = value;
			}
			else
			{
				this.sprites = value;
			}
		}
	}

	// Token: 0x1700032B RID: 811
	// (get) Token: 0x0600138F RID: 5007 RVA: 0x00057178 File Offset: 0x00055378
	public Texture texture
	{
		get
		{
			return (!(this.mReplacement != null)) ? ((!(this.material != null)) ? null : this.material.mainTexture) : this.mReplacement.texture;
		}
	}

	// Token: 0x1700032C RID: 812
	// (get) Token: 0x06001390 RID: 5008 RVA: 0x000571C8 File Offset: 0x000553C8
	// (set) Token: 0x06001391 RID: 5009 RVA: 0x000571F4 File Offset: 0x000553F4
	public UIAtlas.Coordinates coordinates
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mCoordinates : this.mReplacement.coordinates;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.coordinates = value;
			}
			else if (this.mCoordinates != value)
			{
				if (this.material == null || this.material.mainTexture == null)
				{
					global::EB.Debug.LogError("Can't switch coordinates until the atlas material has a valid texture", new object[0]);
					return;
				}
				this.mCoordinates = value;
				Texture mainTexture = this.material.mainTexture;
				int i = 0;
				int count = this.sprites.Count;
				while (i < count)
				{
					UIAtlas.Sprite sprite = this.sprites[i];
					if (this.mCoordinates == UIAtlas.Coordinates.TexCoords)
					{
						sprite.outer = NGUIMath.ConvertToTexCoords(sprite.outer, mainTexture.width, mainTexture.height);
						sprite.inner = NGUIMath.ConvertToTexCoords(sprite.inner, mainTexture.width, mainTexture.height);
					}
					else
					{
						sprite.outer = NGUIMath.ConvertToPixels(sprite.outer, mainTexture.width, mainTexture.height, true);
						sprite.inner = NGUIMath.ConvertToPixels(sprite.inner, mainTexture.width, mainTexture.height, true);
					}
					i++;
				}
			}
		}
	}

	// Token: 0x1700032D RID: 813
	// (get) Token: 0x06001392 RID: 5010 RVA: 0x0005732C File Offset: 0x0005552C
	// (set) Token: 0x06001393 RID: 5011 RVA: 0x00057358 File Offset: 0x00055558
	public float pixelSize
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mPixelSize : this.mReplacement.pixelSize;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.pixelSize = value;
			}
			else
			{
				float num = Mathf.Clamp(value, 0.25f, 4f);
				if (this.mPixelSize != num)
				{
					this.mPixelSize = num;
					this.MarkAsDirty();
				}
			}
		}
	}

	// Token: 0x1700032E RID: 814
	// (get) Token: 0x06001394 RID: 5012 RVA: 0x000573B4 File Offset: 0x000555B4
	// (set) Token: 0x06001395 RID: 5013 RVA: 0x000573BC File Offset: 0x000555BC
	public UIAtlas replacement
	{
		get
		{
			return this.mReplacement;
		}
		set
		{
			UIAtlas uiatlas = value;
			if (uiatlas == this)
			{
				uiatlas = null;
			}
			if (this.mReplacement != uiatlas)
			{
				if (uiatlas != null && uiatlas.replacement == this)
				{
					uiatlas.replacement = null;
				}
				if (this.mReplacement != null)
				{
					this.MarkAsDirty();
				}
				this.mReplacement = uiatlas;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x06001396 RID: 5014 RVA: 0x00057434 File Offset: 0x00055634
	public UIAtlas.Sprite GetSprite(string name)
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.GetSprite(name);
		}
		if (!string.IsNullOrEmpty(name))
		{
			int i = 0;
			int count = this.sprites.Count;
			while (i < count)
			{
				UIAtlas.Sprite sprite = this.sprites[i];
				if (!string.IsNullOrEmpty(sprite.name) && name == sprite.name)
				{
					return sprite;
				}
				i++;
			}
		}
		else
		{
			global::EB.Debug.LogWarning("Expected a valid name, found nothing", new object[0]);
		}
		return null;
	}

	// Token: 0x06001397 RID: 5015 RVA: 0x000574D0 File Offset: 0x000556D0
	private static int CompareString(string a, string b)
	{
		return a.CompareTo(b);
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x000574DC File Offset: 0x000556DC
	public BetterList<string> GetListOfSprites()
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.GetListOfSprites();
		}
		BetterList<string> betterList = new BetterList<string>();
		int i = 0;
		int count = this.sprites.Count;
		while (i < count)
		{
			UIAtlas.Sprite sprite = this.sprites[i];
			if (sprite != null && !string.IsNullOrEmpty(sprite.name))
			{
				betterList.Add(sprite.name);
			}
			i++;
		}
		return betterList;
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x0005755C File Offset: 0x0005575C
	public BetterList<string> GetListOfSprites(string match)
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.GetListOfSprites(match);
		}
		if (string.IsNullOrEmpty(match))
		{
			return this.GetListOfSprites();
		}
		BetterList<string> betterList = new BetterList<string>();
		int i = 0;
		int count = this.sprites.Count;
		while (i < count)
		{
			UIAtlas.Sprite sprite = this.sprites[i];
			if (sprite != null && !string.IsNullOrEmpty(sprite.name) && string.Equals(match, sprite.name, StringComparison.OrdinalIgnoreCase))
			{
				betterList.Add(sprite.name);
				return betterList;
			}
			i++;
		}
		string[] array = match.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = array[j].ToLower();
		}
		int k = 0;
		int count2 = this.sprites.Count;
		while (k < count2)
		{
			UIAtlas.Sprite sprite2 = this.sprites[k];
			if (sprite2 != null && !string.IsNullOrEmpty(sprite2.name))
			{
				string text = sprite2.name.ToLower();
				int num = 0;
				for (int l = 0; l < array.Length; l++)
				{
					if (text.Contains(array[l]))
					{
						num++;
					}
				}
				if (num == array.Length)
				{
					betterList.Add(sprite2.name);
				}
			}
			k++;
		}
		return betterList;
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x000576E4 File Offset: 0x000558E4
	private bool References(UIAtlas atlas)
	{
		return !(atlas == null) && (atlas == this || (this.mReplacement != null && this.mReplacement.References(atlas)));
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x00057730 File Offset: 0x00055930
	public static bool CheckIfRelated(UIAtlas a, UIAtlas b)
	{
		return !(a == null) && !(b == null) && (a == b || a.References(b) || b.References(a));
	}

	// Token: 0x0600139C RID: 5020 RVA: 0x0005777C File Offset: 0x0005597C
	public void MarkAsDirty()
	{
		if (this.mReplacement != null)
		{
			this.mReplacement.MarkAsDirty();
		}
		UISprite[] array = NGUITools.FindActive<UISprite>();
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			UISprite uisprite = array[i];
			if (UIAtlas.CheckIfRelated(this, uisprite.atlas))
			{
				UIAtlas atlas = uisprite.atlas;
				uisprite.atlas = null;
				uisprite.atlas = atlas;
			}
			i++;
		}
		UIFont[] array2 = Resources.FindObjectsOfTypeAll(typeof(UIFont)) as UIFont[];
		int j = 0;
		int num2 = array2.Length;
		while (j < num2)
		{
			UIFont uifont = array2[j];
			if (UIAtlas.CheckIfRelated(this, uifont.atlas))
			{
				UIAtlas atlas2 = uifont.atlas;
				uifont.atlas = null;
				uifont.atlas = atlas2;
			}
			j++;
		}
		UILabel[] array3 = NGUITools.FindActive<UILabel>();
		int k = 0;
		int num3 = array3.Length;
		while (k < num3)
		{
			UILabel uilabel = array3[k];
			if (uilabel.font != null && uilabel.font is UIFont && UIAtlas.CheckIfRelated(this, ((UIFont)uilabel.font).atlas))
			{
				UIFont uifont2 = (UIFont)uilabel.font;
				uilabel.font = null;
				uilabel.font = uifont2;
			}
			k++;
		}
	}

	// Token: 0x04000BBF RID: 3007
	[SerializeField]
	[HideInInspector]
	private Material material;

	// Token: 0x04000BC0 RID: 3008
	[HideInInspector]
	[SerializeField]
	private List<UIAtlas.Sprite> sprites = new List<UIAtlas.Sprite>();

	// Token: 0x04000BC1 RID: 3009
	[HideInInspector]
	[SerializeField]
	private UIAtlas.Coordinates mCoordinates;

	// Token: 0x04000BC2 RID: 3010
	[SerializeField]
	[HideInInspector]
	private float mPixelSize = 1f;

	// Token: 0x04000BC3 RID: 3011
	[SerializeField]
	[HideInInspector]
	private UIAtlas mReplacement;

	// Token: 0x04000BC4 RID: 3012
	private int mPMA = -1;

	// Token: 0x02000296 RID: 662
	[global::System.Serializable]
	public class Sprite
	{
		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600139E RID: 5022 RVA: 0x00057938 File Offset: 0x00055B38
		public bool hasPadding
		{
			get
			{
				return this.paddingLeft != 0f || this.paddingRight != 0f || this.paddingTop != 0f || this.paddingBottom != 0f;
			}
		}

		// Token: 0x04000BC5 RID: 3013
		public string name = "Unity Bug";

		// Token: 0x04000BC6 RID: 3014
		public Rect outer = new Rect(0f, 0f, 1f, 1f);

		// Token: 0x04000BC7 RID: 3015
		public Rect inner = new Rect(0f, 0f, 1f, 1f);

		// Token: 0x04000BC8 RID: 3016
		public bool rotated;

		// Token: 0x04000BC9 RID: 3017
		public float paddingLeft;

		// Token: 0x04000BCA RID: 3018
		public float paddingRight;

		// Token: 0x04000BCB RID: 3019
		public float paddingTop;

		// Token: 0x04000BCC RID: 3020
		public float paddingBottom;
	}

	// Token: 0x02000297 RID: 663
	public enum Coordinates
	{
		// Token: 0x04000BCE RID: 3022
		Pixels,
		// Token: 0x04000BCF RID: 3023
		TexCoords
	}
}
