using System;
using AnimationOrTween;
using UnityEngine;

// Token: 0x0200024D RID: 589
[AddComponentMenu("NGUI/Interaction/Checkbox")]
public class UICheckbox : MonoBehaviour
{
	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x0600118B RID: 4491 RVA: 0x0004A15C File Offset: 0x0004835C
	// (set) Token: 0x0600118C RID: 4492 RVA: 0x0004A164 File Offset: 0x00048364
	public bool isChecked
	{
		get
		{
			return this.mChecked;
		}
		set
		{
			if (this.radioButtonRoot == null || value || this.optionCanBeNone || !this.mStarted)
			{
				this.Set(value);
			}
		}
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x0004A1A8 File Offset: 0x000483A8
	private void Awake()
	{
		this.mTrans = base.transform;
		if (this.checkSprite != null)
		{
			this.checkSprite.alpha = ((!this.startsChecked) ? 0f : 1f);
		}
		if (this.option)
		{
			this.option = false;
			if (this.radioButtonRoot == null)
			{
				this.radioButtonRoot = this.mTrans.parent;
			}
		}
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x0004A22C File Offset: 0x0004842C
	private void Start()
	{
		if (this.eventReceiver == null)
		{
			this.eventReceiver = base.gameObject;
		}
		this.mChecked = !this.startsChecked;
		this.mStarted = true;
		this.Set(this.startsChecked);
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x0004A278 File Offset: 0x00048478
	private void OnClick()
	{
		if (base.enabled)
		{
			this.isChecked = !this.isChecked;
		}
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x0004A294 File Offset: 0x00048494
	private void Set(bool state)
	{
		if (!this.mStarted)
		{
			this.mChecked = state;
			this.startsChecked = state;
			if (this.checkSprite != null)
			{
				this.checkSprite.alpha = ((!state) ? 0f : 1f);
			}
		}
		else if (this.mChecked != state)
		{
			if (this.radioButtonRoot != null && state)
			{
				UICheckbox[] componentsInChildren = this.radioButtonRoot.GetComponentsInChildren<UICheckbox>(true);
				int i = 0;
				int num = componentsInChildren.Length;
				while (i < num)
				{
					UICheckbox uicheckbox = componentsInChildren[i];
					if (uicheckbox != this && uicheckbox.radioButtonRoot == this.radioButtonRoot)
					{
						uicheckbox.Set(false);
					}
					i++;
				}
			}
			this.mChecked = state;
			if (this.checkSprite != null)
			{
				TweenAlpha.Begin(this.checkSprite.gameObject, 0.15f, (!this.mChecked) ? 0f : 1f);
			}
			UICheckbox.current = this;
			if (this.onStateChange != null)
			{
				this.onStateChange(this.mChecked);
			}
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName))
			{
				this.eventReceiver.SendMessage(this.functionName, this.mChecked, SendMessageOptions.DontRequireReceiver);
			}
			UICheckbox.current = null;
			if (this.checkAnimation != null)
			{
				ActiveAnimation.Play(this.checkAnimation, (!state) ? Direction.Reverse : Direction.Forward);
			}
		}
	}

	// Token: 0x040009D1 RID: 2513
	public static UICheckbox current;

	// Token: 0x040009D2 RID: 2514
	public UISprite checkSprite;

	// Token: 0x040009D3 RID: 2515
	public Animation checkAnimation;

	// Token: 0x040009D4 RID: 2516
	public bool startsChecked = true;

	// Token: 0x040009D5 RID: 2517
	public Transform radioButtonRoot;

	// Token: 0x040009D6 RID: 2518
	public bool optionCanBeNone;

	// Token: 0x040009D7 RID: 2519
	public GameObject eventReceiver;

	// Token: 0x040009D8 RID: 2520
	public string functionName = "OnActivate";

	// Token: 0x040009D9 RID: 2521
	public UICheckbox.OnStateChange onStateChange;

	// Token: 0x040009DA RID: 2522
	[SerializeField]
	[HideInInspector]
	private bool option;

	// Token: 0x040009DB RID: 2523
	private bool mChecked = true;

	// Token: 0x040009DC RID: 2524
	private bool mStarted;

	// Token: 0x040009DD RID: 2525
	private Transform mTrans;

	// Token: 0x02000339 RID: 825
	// (Invoke) Token: 0x060017FA RID: 6138
	public delegate void OnStateChange(bool state);
}
