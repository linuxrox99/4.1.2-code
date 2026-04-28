using System;
using UnityEngine;

// Token: 0x020002B7 RID: 695
[AddComponentMenu("NGUI/UI/Tooltip")]
public class UITooltip : MonoBehaviour
{
	// Token: 0x060014BE RID: 5310 RVA: 0x00062174 File Offset: 0x00060374
	private void Awake()
	{
		UITooltip.mInstance = this;
	}

	// Token: 0x060014BF RID: 5311 RVA: 0x0006217C File Offset: 0x0006037C
	private void OnDestroy()
	{
		UITooltip.mInstance = null;
	}

	// Token: 0x060014C0 RID: 5312 RVA: 0x00062184 File Offset: 0x00060384
	private void Start()
	{
		this.mTrans = base.transform;
		this.mWidgets = base.GetComponentsInChildren<UIWidget>();
		this.mPos = this.mTrans.localPosition;
		this.mSize = this.mTrans.localScale;
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this.SetAlpha(0f);
	}

	// Token: 0x060014C1 RID: 5313 RVA: 0x00062200 File Offset: 0x00060400
	private void Update()
	{
		if (this.mCurrent != this.mTarget)
		{
			this.mCurrent = Mathf.Lerp(this.mCurrent, this.mTarget, Time.deltaTime * this.appearSpeed);
			if (Mathf.Abs(this.mCurrent - this.mTarget) < 0.001f)
			{
				this.mCurrent = this.mTarget;
			}
			this.SetAlpha(this.mCurrent * this.mCurrent);
			if (this.scalingTransitions)
			{
				Vector3 vector = this.mSize * 0.25f;
				vector.y = -vector.y;
				Vector3 vector2 = Vector3.one * (1.5f - this.mCurrent * 0.5f);
				Vector3 vector3 = Vector3.Lerp(this.mPos - vector, this.mPos, this.mCurrent);
				this.mTrans.localPosition = vector3;
				this.mTrans.localScale = vector2;
			}
		}
	}

	// Token: 0x060014C2 RID: 5314 RVA: 0x000622FC File Offset: 0x000604FC
	private void SetAlpha(float val)
	{
		int i = 0;
		int num = this.mWidgets.Length;
		while (i < num)
		{
			UIWidget uiwidget = this.mWidgets[i];
			Color color = uiwidget.color;
			color.a = val;
			uiwidget.color = color;
			i++;
		}
	}

	// Token: 0x060014C3 RID: 5315 RVA: 0x00062344 File Offset: 0x00060544
	private void SetText(string tooltipText)
	{
		if (this.text != null && !string.IsNullOrEmpty(tooltipText))
		{
			this.mTarget = 1f;
			if (this.text != null)
			{
				this.text.text = tooltipText;
			}
			this.mPos = Input.mousePosition;
			if (this.background != null)
			{
				Transform transform = this.background.transform;
				Transform transform2 = this.text.transform;
				Vector3 localPosition = transform2.localPosition;
				Vector3 localScale = transform2.localScale;
				this.mSize = this.text.relativeSize;
				this.mSize.x = this.mSize.x * localScale.x;
				this.mSize.y = this.mSize.y * localScale.y;
				this.mSize.x = this.mSize.x + (this.background.border.x + this.background.border.z + (localPosition.x - this.background.border.x) * 2f);
				this.mSize.y = this.mSize.y + (this.background.border.y + this.background.border.w + (-localPosition.y - this.background.border.y) * 2f);
				this.mSize.z = 1f;
				transform.localScale = this.mSize;
			}
			if (this.uiCamera != null)
			{
				this.mPos.x = Mathf.Clamp01(this.mPos.x / (float)Screen.width);
				this.mPos.y = Mathf.Clamp01(this.mPos.y / (float)Screen.height);
				float num = this.uiCamera.orthographicSize / this.mTrans.parent.lossyScale.y;
				float num2 = (float)Screen.height * 0.5f / num;
				Vector2 vector = new Vector2(num2 * this.mSize.x / (float)Screen.width, num2 * this.mSize.y / (float)Screen.height);
				this.mPos.x = Mathf.Min(this.mPos.x, 1f - vector.x);
				this.mPos.y = Mathf.Max(this.mPos.y, vector.y);
				this.mTrans.position = this.uiCamera.ViewportToWorldPoint(this.mPos);
				this.mPos = this.mTrans.localPosition;
				this.mPos.x = Mathf.Round(this.mPos.x);
				this.mPos.y = Mathf.Round(this.mPos.y);
				this.mTrans.localPosition = this.mPos;
			}
			else
			{
				if (this.mPos.x + this.mSize.x > (float)Screen.width)
				{
					this.mPos.x = (float)Screen.width - this.mSize.x;
				}
				if (this.mPos.y - this.mSize.y < 0f)
				{
					this.mPos.y = this.mSize.y;
				}
				this.mPos.x = this.mPos.x - (float)Screen.width * 0.5f;
				this.mPos.y = this.mPos.y - (float)Screen.height * 0.5f;
			}
		}
		else
		{
			this.mTarget = 0f;
		}
	}

	// Token: 0x060014C4 RID: 5316 RVA: 0x0006273C File Offset: 0x0006093C
	public static void ShowText(string tooltipText)
	{
		if (UITooltip.mInstance != null)
		{
			UITooltip.mInstance.SetText(tooltipText);
		}
	}

	// Token: 0x04000CDC RID: 3292
	private static UITooltip mInstance;

	// Token: 0x04000CDD RID: 3293
	public Camera uiCamera;

	// Token: 0x04000CDE RID: 3294
	public UILabel text;

	// Token: 0x04000CDF RID: 3295
	public UISlicedSprite background;

	// Token: 0x04000CE0 RID: 3296
	public float appearSpeed = 10f;

	// Token: 0x04000CE1 RID: 3297
	public bool scalingTransitions = true;

	// Token: 0x04000CE2 RID: 3298
	private Transform mTrans;

	// Token: 0x04000CE3 RID: 3299
	private float mTarget;

	// Token: 0x04000CE4 RID: 3300
	private float mCurrent;

	// Token: 0x04000CE5 RID: 3301
	private Vector3 mPos;

	// Token: 0x04000CE6 RID: 3302
	private Vector3 mSize;

	// Token: 0x04000CE7 RID: 3303
	private UIWidget[] mWidgets;
}
