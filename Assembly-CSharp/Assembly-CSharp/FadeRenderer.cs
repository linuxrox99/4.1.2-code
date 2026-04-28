using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200033A RID: 826
public class FadeRenderer : MonoBehaviour
{
	// Token: 0x06001995 RID: 6549 RVA: 0x000B1424 File Offset: 0x000AF624
	public static FadeRenderer.FadeRendererColor Do(GameObject go, Color startValue, Color endValue, float duration, float delay)
	{
		if (FadeRenderer._fadeRendererGameObject == null)
		{
			FadeRenderer._fadeRendererGameObject = new GameObject("FadeRenderer");
			FadeRenderer._fadeRendererGameObject.AddComponent<FadeRenderer>();
		}
		FadeRenderer.FadeRendererColor fadeRendererColor = new FadeRenderer.FadeRendererColor();
		fadeRendererColor.go = go;
		fadeRendererColor.startValue = startValue;
		fadeRendererColor.currentValue = startValue;
		fadeRendererColor.endValue = endValue;
		fadeRendererColor.startTime = Time.time + delay;
		fadeRendererColor.endTime = fadeRendererColor.startTime + duration;
		FadeRenderer.animationList.Add(fadeRendererColor);
		return fadeRendererColor;
	}

	// Token: 0x06001996 RID: 6550 RVA: 0x000B14A8 File Offset: 0x000AF6A8
	public static FadeRenderer.FadeRendererColor Do(GameObject go, Color startValue, Color endValue, float duration, float delay, bool useRealTime)
	{
		if (FadeRenderer._fadeRendererGameObject == null)
		{
			FadeRenderer._fadeRendererGameObject = new GameObject("FadeRenderer");
			FadeRenderer._fadeRendererGameObject.AddComponent<FadeRenderer>();
		}
		FadeRenderer.FadeRendererColor fadeRendererColor = new FadeRenderer.FadeRendererColor();
		fadeRendererColor.go = go;
		fadeRendererColor.startValue = startValue;
		fadeRendererColor.currentValue = startValue;
		fadeRendererColor.endValue = endValue;
		fadeRendererColor.startTime = Time.time + delay;
		fadeRendererColor.realStartTime = Time.realtimeSinceStartup + delay;
		fadeRendererColor.endTime = fadeRendererColor.startTime + duration;
		fadeRendererColor.realEndTime = fadeRendererColor.realStartTime + duration;
		fadeRendererColor.useRealTime = useRealTime;
		FadeRenderer.animationList.Add(fadeRendererColor);
		return fadeRendererColor;
	}

	// Token: 0x06001997 RID: 6551 RVA: 0x000B1550 File Offset: 0x000AF750
	private void Update()
	{
		foreach (object obj in FadeRenderer.animationList)
		{
			FadeRenderer.FadeRendererColor fadeRendererColor = (FadeRenderer.FadeRendererColor)obj;
			if (fadeRendererColor != null)
			{
				if (fadeRendererColor.go == null)
				{
					FadeRenderer.animationList.Remove(fadeRendererColor);
					break;
				}
				if (fadeRendererColor.go.renderer == null)
				{
					FadeRenderer.animationList.Remove(fadeRendererColor);
					break;
				}
				if (fadeRendererColor.go.renderer.material == null)
				{
					FadeRenderer.animationList.Remove(fadeRendererColor);
					break;
				}
				if (fadeRendererColor.useRealTime)
				{
					if (Time.time > fadeRendererColor.endTime)
					{
						fadeRendererColor.currentValue = fadeRendererColor.endValue;
						FadeRenderer.UpdateRenderer(fadeRendererColor);
						FadeRenderer.animationList.Remove(fadeRendererColor);
						break;
					}
					if (Time.realtimeSinceStartup > fadeRendererColor.realStartTime)
					{
						float num = (Time.realtimeSinceStartup - fadeRendererColor.realStartTime) / (fadeRendererColor.realEndTime - fadeRendererColor.realStartTime);
						fadeRendererColor.currentValue = Color.Lerp(fadeRendererColor.startValue, fadeRendererColor.endValue, num);
						FadeRenderer.UpdateRenderer(fadeRendererColor);
					}
				}
				else
				{
					if (Time.time > fadeRendererColor.endTime)
					{
						fadeRendererColor.currentValue = fadeRendererColor.endValue;
						FadeRenderer.UpdateRenderer(fadeRendererColor);
						FadeRenderer.animationList.Remove(fadeRendererColor);
						break;
					}
					if (Time.time > fadeRendererColor.startTime)
					{
						float num2 = (Time.time - fadeRendererColor.startTime) / (fadeRendererColor.endTime - fadeRendererColor.startTime);
						fadeRendererColor.currentValue = Color.Lerp(fadeRendererColor.startValue, fadeRendererColor.endValue, num2);
						FadeRenderer.UpdateRenderer(fadeRendererColor);
					}
				}
			}
		}
	}

	// Token: 0x06001998 RID: 6552 RVA: 0x000B1748 File Offset: 0x000AF948
	private static void UpdateRenderer(FadeRenderer.FadeRendererColor theAnim)
	{
		if (theAnim.go.renderer.material.HasProperty("_Color"))
		{
			theAnim.go.renderer.material.SetColor("_Color", theAnim.currentValue);
		}
		else if (theAnim.go.renderer.material.HasProperty("_TintColor"))
		{
			theAnim.go.renderer.material.SetColor("_TintColor", theAnim.currentValue);
		}
		else if (theAnim.go.renderer.material.HasProperty("_MainColor"))
		{
			theAnim.go.renderer.material.SetColor("_MainColor", theAnim.currentValue);
		}
	}

	// Token: 0x04001A57 RID: 6743
	public static ArrayList animationList = new ArrayList();

	// Token: 0x04001A58 RID: 6744
	private static GameObject _fadeRendererGameObject;

	// Token: 0x0200033B RID: 827
	public class FadeRendererColor
	{
		// Token: 0x0600199A RID: 6554 RVA: 0x000B1824 File Offset: 0x000AFA24
		public void End()
		{
			this.currentValue = this.endValue;
			FadeRenderer.UpdateRenderer(this);
			FadeRenderer.animationList.Remove(this);
		}

		// Token: 0x04001A59 RID: 6745
		public GameObject go;

		// Token: 0x04001A5A RID: 6746
		public Color startValue;

		// Token: 0x04001A5B RID: 6747
		public Color currentValue;

		// Token: 0x04001A5C RID: 6748
		public Color endValue;

		// Token: 0x04001A5D RID: 6749
		public float startTime;

		// Token: 0x04001A5E RID: 6750
		public float realStartTime;

		// Token: 0x04001A5F RID: 6751
		public float currentTime;

		// Token: 0x04001A60 RID: 6752
		public float endTime;

		// Token: 0x04001A61 RID: 6753
		public float realEndTime;

		// Token: 0x04001A62 RID: 6754
		public EZAnimation.EASING_TYPE easing;

		// Token: 0x04001A63 RID: 6755
		public bool useRealTime;
	}
}
