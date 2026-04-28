using System;
using UnityEngine;

// Token: 0x02000288 RID: 648
[AddComponentMenu("NGUI/Tween/Color")]
public class TweenColor : UITweener
{
	// Token: 0x17000318 RID: 792
	// (get) Token: 0x06001349 RID: 4937 RVA: 0x00055804 File Offset: 0x00053A04
	// (set) Token: 0x0600134A RID: 4938 RVA: 0x00055870 File Offset: 0x00053A70
	public Color color
	{
		get
		{
			if (this.mWidget != null)
			{
				return this.mWidget.color;
			}
			if (this.mLight != null)
			{
				return this.mLight.color;
			}
			if (this.mMat != null)
			{
				return this.mMat.color;
			}
			return Color.black;
		}
		set
		{
			if (this.mWidget != null)
			{
				this.mWidget.color = value;
			}
			if (this.mMat != null)
			{
				this.mMat.color = value;
			}
			if (this.mLight != null)
			{
				this.mLight.color = value;
				this.mLight.enabled = value.r + value.g + value.b > 0.01f;
			}
		}
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x00055900 File Offset: 0x00053B00
	private void Awake()
	{
		this.mWidget = base.GetComponentInChildren<UIWidget>();
		Renderer renderer = base.renderer;
		if (renderer != null)
		{
			this.mMat = renderer.material;
		}
		this.mLight = base.light;
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x00055944 File Offset: 0x00053B44
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.color = Color.Lerp(this.from, this.to, factor);
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x00055960 File Offset: 0x00053B60
	public static TweenColor Begin(GameObject go, float duration, Color color)
	{
		TweenColor tweenColor = UITweener.Begin<TweenColor>(go, duration);
		tweenColor.from = tweenColor.color;
		tweenColor.to = color;
		if (duration <= 0f)
		{
			tweenColor.Sample(1f, true);
			tweenColor.enabled = false;
		}
		return tweenColor;
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x000559A8 File Offset: 0x00053BA8
	public static void End(GameObject go)
	{
		TweenColor component = go.GetComponent<TweenColor>();
		if (component != null)
		{
			component.color = component.to;
			global::UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x04000B6E RID: 2926
	public Color from = Color.white;

	// Token: 0x04000B6F RID: 2927
	public Color to = Color.white;

	// Token: 0x04000B70 RID: 2928
	private Transform mTrans;

	// Token: 0x04000B71 RID: 2929
	private UIWidget mWidget;

	// Token: 0x04000B72 RID: 2930
	private Material mMat;

	// Token: 0x04000B73 RID: 2931
	private Light mLight;
}
