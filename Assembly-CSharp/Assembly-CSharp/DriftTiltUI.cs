using System;
using System.Collections;
using UnityEngine;

// Token: 0x020001B3 RID: 435
public class DriftTiltUI : MonoBehaviour
{
	// Token: 0x060009F9 RID: 2553 RVA: 0x0003A400 File Offset: 0x00038600
	private void Start()
	{
		this.Create();
	}

	// Token: 0x060009FA RID: 2554 RVA: 0x0003A408 File Offset: 0x00038608
	private void Create()
	{
		this.block.transform.eulerAngles = new Vector3(0f, 0f, (float)this.NumberOfBlocks * 0.5f * this.AngleBetweenBlocks);
		UISprite componentInChildren = this.block.GetComponentInChildren<UISprite>();
		componentInChildren.color = this.RedColor;
		componentInChildren.enabled = false;
		this.blocks.Add(componentInChildren);
		for (int i = 1; i < this.NumberOfBlocks; i++)
		{
			GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(this.block, this.block.transform.position, Quaternion.identity);
			gameObject.transform.parent = base.transform;
			gameObject.layer = LayerMask.NameToLayer("GUI");
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, ((float)this.NumberOfBlocks * 0.5f - (float)i) * this.AngleBetweenBlocks);
			gameObject.transform.localScale = Vector3.one;
			UISprite componentInChildren2 = gameObject.GetComponentInChildren<UISprite>();
			componentInChildren2.color = this.RedColor;
			componentInChildren2.enabled = false;
			this.blocks.Add(componentInChildren2);
		}
		this._created = true;
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x0003A544 File Offset: 0x00038744
	public void ShowTiltUI(bool show)
	{
		for (int i = 0; i < this.NumberOfBlocks; i++)
		{
			((UISprite)this.blocks[i]).enabled = show;
		}
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x0003A580 File Offset: 0x00038780
	public void AnimateIn(float duration)
	{
		base.StartCoroutine(this.AnimateInWithDelay(duration));
	}

	// Token: 0x060009FD RID: 2557 RVA: 0x0003A590 File Offset: 0x00038790
	private IEnumerator AnimateInWithDelay(float duration)
	{
		int middleBlock = (int)((float)this.NumberOfBlocks * 0.5f);
		((UISprite)this.blocks[middleBlock]).enabled = true;
		float timer = 0f;
		int numIterations = (int)(((float)this.NumberOfBlocks - 1f) / 2f);
		int i = 1;
		while (i < numIterations)
		{
			timer += Time.deltaTime;
			if (timer > duration / (float)numIterations)
			{
				if (middleBlock - i >= 0)
				{
					((UISprite)this.blocks[middleBlock - i]).enabled = true;
				}
				if (middleBlock + i < this.blocks.Count)
				{
					((UISprite)this.blocks[middleBlock + i]).enabled = true;
				}
				i++;
			}
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x0003A5BC File Offset: 0x000387BC
	public void SetGreenWindow(float percent, float position, float yellowEdgePercent)
	{
		int num = (int)((float)this.NumberOfBlocks * position);
		int num2 = num - (int)((float)this.NumberOfBlocks * percent * 0.5f);
		int num3 = num + (int)((float)this.NumberOfBlocks * percent * 0.5f);
		int num4 = num2 - (int)((float)this.NumberOfBlocks * yellowEdgePercent * 0.5f);
		int num5 = num3 + (int)((float)this.NumberOfBlocks * yellowEdgePercent * 0.5f);
		for (int i = 0; i < this.NumberOfBlocks; i++)
		{
			if (i < num4 || i > num5)
			{
				((UISprite)this.blocks[i]).color = this.RedColor;
			}
			else if (i < num2 || i > num3)
			{
				((UISprite)this.blocks[i]).color = this.YellowColor;
			}
			else
			{
				((UISprite)this.blocks[i]).color = this.GreenColor;
			}
		}
	}

	// Token: 0x060009FF RID: 2559 RVA: 0x0003A6C0 File Offset: 0x000388C0
	public void SetGreenEdges(float percent)
	{
		int num = Mathf.CeilToInt(percent * (float)this.NumberOfBlocks * 0.5f);
		for (int i = 0; i < this.NumberOfBlocks; i++)
		{
			if (i < num || i > this.NumberOfBlocks - num)
			{
				((UISprite)this.blocks[i]).color = this.GreenColor;
			}
			else
			{
				((UISprite)this.blocks[i]).color = this.RedColor;
			}
		}
	}

	// Token: 0x0400095D RID: 2397
	public int NumberOfBlocks = 30;

	// Token: 0x0400095E RID: 2398
	public float AngleBetweenBlocks = 2f;

	// Token: 0x0400095F RID: 2399
	public Color RedColor;

	// Token: 0x04000960 RID: 2400
	public Color GreenColor;

	// Token: 0x04000961 RID: 2401
	public Color YellowColor;

	// Token: 0x04000962 RID: 2402
	public GameObject block;

	// Token: 0x04000963 RID: 2403
	private ArrayList blocks = new ArrayList();

	// Token: 0x04000964 RID: 2404
	private bool _created;

	// Token: 0x04000965 RID: 2405
	private float tempTimer;

	// Token: 0x04000966 RID: 2406
	private float percent;
}
