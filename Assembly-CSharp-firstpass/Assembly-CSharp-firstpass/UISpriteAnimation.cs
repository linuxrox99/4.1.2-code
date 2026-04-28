using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002AF RID: 687
[RequireComponent(typeof(UISprite))]
[AddComponentMenu("NGUI/UI/Sprite Animation")]
[ExecuteInEditMode]
public class UISpriteAnimation : MonoBehaviour
{
	// Token: 0x17000376 RID: 886
	// (get) Token: 0x06001491 RID: 5265 RVA: 0x00060D30 File Offset: 0x0005EF30
	public int frames
	{
		get
		{
			return this.mSpriteNames.Count;
		}
	}

	// Token: 0x17000377 RID: 887
	// (get) Token: 0x06001492 RID: 5266 RVA: 0x00060D40 File Offset: 0x0005EF40
	// (set) Token: 0x06001493 RID: 5267 RVA: 0x00060D48 File Offset: 0x0005EF48
	public int framesPerSecond
	{
		get
		{
			return this.mFPS;
		}
		set
		{
			this.mFPS = value;
		}
	}

	// Token: 0x17000378 RID: 888
	// (get) Token: 0x06001494 RID: 5268 RVA: 0x00060D54 File Offset: 0x0005EF54
	// (set) Token: 0x06001495 RID: 5269 RVA: 0x00060D5C File Offset: 0x0005EF5C
	public string namePrefix
	{
		get
		{
			return this.mPrefix;
		}
		set
		{
			if (this.mPrefix != value)
			{
				this.mPrefix = value;
				this.RebuildSpriteList();
			}
		}
	}

	// Token: 0x17000379 RID: 889
	// (get) Token: 0x06001496 RID: 5270 RVA: 0x00060D7C File Offset: 0x0005EF7C
	// (set) Token: 0x06001497 RID: 5271 RVA: 0x00060D84 File Offset: 0x0005EF84
	public bool loop
	{
		get
		{
			return this.mLoop;
		}
		set
		{
			this.mLoop = value;
		}
	}

	// Token: 0x1700037A RID: 890
	// (get) Token: 0x06001498 RID: 5272 RVA: 0x00060D90 File Offset: 0x0005EF90
	public bool isPlaying
	{
		get
		{
			return this.mActive;
		}
	}

	// Token: 0x06001499 RID: 5273 RVA: 0x00060D98 File Offset: 0x0005EF98
	private void Start()
	{
		this.RebuildSpriteList();
	}

	// Token: 0x0600149A RID: 5274 RVA: 0x00060DA0 File Offset: 0x0005EFA0
	private void Update()
	{
		if (this.mActive && this.mSpriteNames.Count > 1 && Application.isPlaying && (float)this.mFPS > 0f)
		{
			this.mDelta += Time.deltaTime;
			float num = 1f / (float)this.mFPS;
			if (num < this.mDelta)
			{
				this.mDelta = ((num <= 0f) ? 0f : (this.mDelta - num));
				if (++this.mIndex >= this.mSpriteNames.Count)
				{
					this.mIndex = 0;
					this.mActive = this.loop;
				}
				if (this.mActive)
				{
					this.mSprite.spriteName = this.mSpriteNames[this.mIndex];
					this.mSprite.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x00060E9C File Offset: 0x0005F09C
	private void RebuildSpriteList()
	{
		if (this.mSprite == null)
		{
			this.mSprite = base.GetComponent<UISprite>();
		}
		this.mSpriteNames.Clear();
		if (this.mSprite != null && this.mSprite.atlas != null)
		{
			List<UIAtlas.Sprite> spriteList = this.mSprite.atlas.spriteList;
			int i = 0;
			int count = spriteList.Count;
			while (i < count)
			{
				UIAtlas.Sprite sprite = spriteList[i];
				if (string.IsNullOrEmpty(this.mPrefix) || sprite.name.StartsWith(this.mPrefix))
				{
					this.mSpriteNames.Add(sprite.name);
				}
				i++;
			}
			this.mSpriteNames.Sort();
		}
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x00060F6C File Offset: 0x0005F16C
	public void Reset()
	{
		this.mActive = true;
		this.mIndex = 0;
	}

	// Token: 0x04000CB0 RID: 3248
	[HideInInspector]
	[SerializeField]
	private int mFPS = 30;

	// Token: 0x04000CB1 RID: 3249
	[HideInInspector]
	[SerializeField]
	private string mPrefix = string.Empty;

	// Token: 0x04000CB2 RID: 3250
	[SerializeField]
	[HideInInspector]
	private bool mLoop = true;

	// Token: 0x04000CB3 RID: 3251
	private UISprite mSprite;

	// Token: 0x04000CB4 RID: 3252
	private float mDelta;

	// Token: 0x04000CB5 RID: 3253
	private int mIndex;

	// Token: 0x04000CB6 RID: 3254
	private bool mActive = true;

	// Token: 0x04000CB7 RID: 3255
	private List<string> mSpriteNames = new List<string>();
}
