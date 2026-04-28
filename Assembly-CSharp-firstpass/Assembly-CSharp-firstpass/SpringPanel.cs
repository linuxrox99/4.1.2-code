using System;
using UnityEngine;

// Token: 0x02000279 RID: 633
[RequireComponent(typeof(UIPanel))]
[AddComponentMenu("NGUI/Internal/Spring Panel")]
public class SpringPanel : IgnoreTimeScale
{
	// Token: 0x060012D0 RID: 4816 RVA: 0x00053050 File Offset: 0x00051250
	private void Start()
	{
		this.mPanel = base.GetComponent<UIPanel>();
		this.mDrag = base.GetComponent<UIDraggablePanel>();
		this.mTrans = base.transform;
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x00053084 File Offset: 0x00051284
	private void Update()
	{
		float num = base.UpdateRealTimeDelta();
		if (this._useWorldSpace)
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.position).magnitude * 0.005f;
			}
		}
		else if (this.mThreshold == 0f)
		{
			this.mThreshold = (this.target - this.mTrans.localPosition).magnitude * 0.005f;
		}
		bool flag = false;
		Vector3 vector = ((!this._useWorldSpace) ? this.mTrans.localPosition : this.mTrans.position);
		Vector3 vector2 = NGUIMath.SpringLerp((!this._useWorldSpace) ? this.mTrans.localPosition : this.mTrans.position, this.target, this.strength, num);
		if (this.mThreshold >= Vector3.Magnitude(vector2 - this.target))
		{
			vector2 = this.target;
			base.enabled = false;
			flag = true;
		}
		if (this._useWorldSpace)
		{
			this.mTrans.position = vector2;
		}
		else
		{
			this.mTrans.localPosition = vector2;
		}
		Vector3 vector3 = vector2 - vector;
		Vector4 clipRange = this.mPanel.clipRange;
		clipRange.x -= vector3.x;
		clipRange.y -= vector3.y;
		this.mPanel.clipRange = clipRange;
		if (this.mDrag != null)
		{
			this.mDrag.UpdateScrollbars(false);
		}
		if (flag && this.onFinished != null)
		{
			this.onFinished();
		}
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x0005325C File Offset: 0x0005145C
	public static SpringPanel Begin(GameObject go, Vector3 pos, float strength, bool useWorldSpace = false)
	{
		SpringPanel springPanel = go.GetComponent<SpringPanel>();
		if (springPanel == null)
		{
			springPanel = go.AddComponent<SpringPanel>();
		}
		springPanel.target = pos;
		springPanel.strength = strength;
		springPanel.onFinished = null;
		springPanel._useWorldSpace = useWorldSpace;
		if (!springPanel.enabled)
		{
			springPanel.mThreshold = 0f;
			springPanel.enabled = true;
		}
		return springPanel;
	}

	// Token: 0x04000AF7 RID: 2807
	public Vector3 target = Vector3.zero;

	// Token: 0x04000AF8 RID: 2808
	public float strength = 10f;

	// Token: 0x04000AF9 RID: 2809
	public SpringPanel.OnFinished onFinished;

	// Token: 0x04000AFA RID: 2810
	public bool _useWorldSpace;

	// Token: 0x04000AFB RID: 2811
	private UIPanel mPanel;

	// Token: 0x04000AFC RID: 2812
	private Transform mTrans;

	// Token: 0x04000AFD RID: 2813
	private float mThreshold;

	// Token: 0x04000AFE RID: 2814
	private UIDraggablePanel mDrag;

	// Token: 0x02000341 RID: 833
	// (Invoke) Token: 0x0600181A RID: 6170
	public delegate void OnFinished();
}
