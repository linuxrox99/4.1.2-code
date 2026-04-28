using System;
using EB;
using UnityEngine;

// Token: 0x0200027F RID: 639
public abstract class UIWidget : MonoBehaviour
{
	// Token: 0x17000309 RID: 777
	// (get) Token: 0x060012FE RID: 4862 RVA: 0x000542EC File Offset: 0x000524EC
	public bool isVisible
	{
		get
		{
			return this.finalAlpha > 0.001f;
		}
	}

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x060012FF RID: 4863 RVA: 0x000542FC File Offset: 0x000524FC
	// (set) Token: 0x06001300 RID: 4864 RVA: 0x00054304 File Offset: 0x00052504
	public Color color
	{
		get
		{
			return this.mColor;
		}
		set
		{
			if (!this.mColor.Equals(value))
			{
				this.mColor = value;
				this.mChanged = true;
			}
		}
	}

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06001301 RID: 4865 RVA: 0x00054338 File Offset: 0x00052538
	// (set) Token: 0x06001302 RID: 4866 RVA: 0x00054348 File Offset: 0x00052548
	public float alpha
	{
		get
		{
			return this.mColor.a;
		}
		set
		{
			Color color = this.mColor;
			color.a = value;
			this.color = color;
		}
	}

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x06001303 RID: 4867 RVA: 0x0005436C File Offset: 0x0005256C
	public float finalAlpha
	{
		get
		{
			if (this.mPanel == null)
			{
				this.CreatePanel();
			}
			return (!(this.mPanel != null)) ? this.mColor.a : (this.mColor.a * this.mPanel.alpha);
		}
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x06001304 RID: 4868 RVA: 0x000543C8 File Offset: 0x000525C8
	// (set) Token: 0x06001305 RID: 4869 RVA: 0x000543D0 File Offset: 0x000525D0
	public UIWidget.Pivot pivot
	{
		get
		{
			return this.mPivot;
		}
		set
		{
			if (this.mPivot != value)
			{
				this.mPivot = value;
				this.mChanged = true;
			}
		}
	}

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x06001306 RID: 4870 RVA: 0x000543EC File Offset: 0x000525EC
	// (set) Token: 0x06001307 RID: 4871 RVA: 0x000543F4 File Offset: 0x000525F4
	public int depth
	{
		get
		{
			return this.mDepth;
		}
		set
		{
			if (this.mDepth != value)
			{
				this.mDepth = value;
				if (this.mPanel != null)
				{
					this.mPanel.MarkMaterialAsChanged(this.material, true);
				}
			}
		}
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x06001308 RID: 4872 RVA: 0x00054438 File Offset: 0x00052638
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06001309 RID: 4873 RVA: 0x00054460 File Offset: 0x00052660
	// (set) Token: 0x0600130A RID: 4874 RVA: 0x00054468 File Offset: 0x00052668
	public virtual Material material
	{
		get
		{
			return this.mMat;
		}
		set
		{
			if (this.mMat != value)
			{
				if (this.mMat != null && this.mPanel != null)
				{
					this.mPanel.RemoveWidget(this);
				}
				this.mPanel = null;
				this.mMat = value;
				this.mTex = null;
				if (this.mMat != null)
				{
					this.CreatePanel();
				}
			}
		}
	}

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x0600130B RID: 4875 RVA: 0x000544E0 File Offset: 0x000526E0
	// (set) Token: 0x0600130C RID: 4876 RVA: 0x00054580 File Offset: 0x00052780
	public virtual Texture mainTexture
	{
		get
		{
			Material material = this.material;
			if (material != null)
			{
				if (material.mainTexture != null)
				{
					this.mTex = material.mainTexture;
				}
				else if (this.mTex != null)
				{
					if (this.mPanel != null)
					{
						this.mPanel.RemoveWidget(this);
					}
					this.mPanel = null;
					this.mMat.mainTexture = this.mTex;
					if (base.enabled)
					{
						this.CreatePanel();
					}
				}
			}
			return this.mTex;
		}
		set
		{
			Material material = this.material;
			if (material == null || material.mainTexture != value)
			{
				if (this.mPanel != null)
				{
					this.mPanel.RemoveWidget(this);
				}
				this.mPanel = null;
				this.mTex = value;
				material = this.material;
				if (material != null)
				{
					material.mainTexture = value;
					if (base.enabled)
					{
						this.CreatePanel();
					}
				}
			}
		}
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x00054608 File Offset: 0x00052808
	public bool HasChanged()
	{
		return this.mChanged;
	}

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x0600130E RID: 4878 RVA: 0x00054610 File Offset: 0x00052810
	// (set) Token: 0x0600130F RID: 4879 RVA: 0x00054630 File Offset: 0x00052830
	public UIPanel panel
	{
		get
		{
			if (this.mPanel == null)
			{
				this.CreatePanel();
			}
			return this.mPanel;
		}
		set
		{
			this.mPanel = value;
		}
	}

	// Token: 0x17000313 RID: 787
	// (get) Token: 0x06001310 RID: 4880 RVA: 0x0005463C File Offset: 0x0005283C
	// (set) Token: 0x06001311 RID: 4881 RVA: 0x00054644 File Offset: 0x00052844
	public int visibleFlag
	{
		get
		{
			return this.mVisibleFlag;
		}
		set
		{
			this.mVisibleFlag = value;
		}
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x00054650 File Offset: 0x00052850
	public static int CompareFunc(UIWidget left, UIWidget right)
	{
		if (left.mDepth > right.mDepth)
		{
			return 1;
		}
		if (left.mDepth < right.mDepth)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x0005467C File Offset: 0x0005287C
	public void MarkAsChangedLite()
	{
		this.mChanged = true;
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x00054688 File Offset: 0x00052888
	public virtual void MarkAsChanged()
	{
		this.mChanged = true;
		if (this.mPanel != null && base.enabled && NGUITools.GetActive(base.gameObject) && !Application.isPlaying && this.material != null)
		{
			this.mPanel.AddWidget(this);
			this.CheckLayer();
		}
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x000546F8 File Offset: 0x000528F8
	public void CreatePanel()
	{
		if (this.mPanel == null && base.enabled && NGUITools.GetActive(base.gameObject) && this.material != null)
		{
			this.mPanel = UIPanel.Find(this.cachedTransform);
			if (this.mPanel != null)
			{
				this.CheckLayer();
				this.mPanel.AddWidget(this);
				this.mChanged = true;
			}
		}
	}

	// Token: 0x06001316 RID: 4886 RVA: 0x00054780 File Offset: 0x00052980
	public void CheckLayer()
	{
		if (this.mPanel != null && this.mPanel.gameObject.layer != base.gameObject.layer)
		{
			global::EB.Debug.LogWarning("You can't place widgets on a layer different than the UIPanel that manages them.\nIf you want to move widgets to a different layer, parent them to a new panel instead.", new object[] { this });
			base.gameObject.layer = this.mPanel.gameObject.layer;
		}
	}

	// Token: 0x06001317 RID: 4887 RVA: 0x000547F0 File Offset: 0x000529F0
	public void CheckParent()
	{
		if (this.mPanel != null)
		{
			bool flag = true;
			Transform transform = this.cachedTransform.parent;
			while (transform != null)
			{
				if (transform == this.mPanel.cachedTransform)
				{
					break;
				}
				if (!this.mPanel.WatchesTransform(transform))
				{
					flag = false;
					break;
				}
				transform = transform.parent;
			}
			if (!flag)
			{
				if (!this.keepMaterial || Application.isPlaying)
				{
					this.material = null;
				}
				this.mPanel = null;
				this.CreatePanel();
			}
		}
	}

	// Token: 0x06001318 RID: 4888 RVA: 0x00054898 File Offset: 0x00052A98
	protected virtual void Awake()
	{
		this.mPlayMode = Application.isPlaying;
	}

	// Token: 0x06001319 RID: 4889 RVA: 0x000548A8 File Offset: 0x00052AA8
	private void OnEnable()
	{
		this.mChanged = true;
		if (!this.keepMaterial)
		{
			this.mMat = null;
			this.mTex = null;
		}
		this.mPanel = null;
	}

	// Token: 0x0600131A RID: 4890 RVA: 0x000548D4 File Offset: 0x00052AD4
	private void Start()
	{
		this.OnStart();
		this.CreatePanel();
	}

	// Token: 0x0600131B RID: 4891 RVA: 0x000548E4 File Offset: 0x00052AE4
	public void Update()
	{
		this.CheckLayer();
		if (this.mPanel == null)
		{
			this.CreatePanel();
		}
		Vector3 localScale = this.cachedTransform.localScale;
		if (localScale.z != 1f)
		{
			localScale.z = 1f;
			this.mTrans.localScale = localScale;
		}
	}

	// Token: 0x0600131C RID: 4892 RVA: 0x00054944 File Offset: 0x00052B44
	private void OnDisable()
	{
		if (!this.keepMaterial)
		{
			this.material = null;
		}
		else if (this.mPanel != null)
		{
			this.mPanel.RemoveWidget(this);
		}
		this.mPanel = null;
	}

	// Token: 0x0600131D RID: 4893 RVA: 0x0005498C File Offset: 0x00052B8C
	private void OnDestroy()
	{
		if (this.mPanel != null)
		{
			this.mPanel.RemoveWidget(this);
			this.mPanel = null;
		}
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x000549C0 File Offset: 0x00052BC0
	public bool UpdateGeometry(ref Matrix4x4 worldToPanel, bool parentMoved, bool generateNormals)
	{
		if (this.material == null)
		{
			return false;
		}
		if (this.OnUpdate() || this.mChanged)
		{
			this.mChanged = false;
			this.mGeom.Clear();
			this.OnFill(this.mGeom.verts, this.mGeom.uvs, this.mGeom.cols);
			if (this.mGeom.hasVertices)
			{
				Vector3 vector = this.pivotOffset;
				Vector2 relativeSize = this.relativeSize;
				vector.x *= relativeSize.x;
				vector.y *= relativeSize.y;
				this.mGeom.ApplyOffset(vector);
				this.mGeom.ApplyTransform(worldToPanel * this.cachedTransform.localToWorldMatrix, generateNormals);
			}
			return true;
		}
		if (this.mGeom.hasVertices && parentMoved)
		{
			this.mGeom.ApplyTransform(worldToPanel * this.cachedTransform.localToWorldMatrix, generateNormals);
		}
		return false;
	}

	// Token: 0x0600131F RID: 4895 RVA: 0x00054AE8 File Offset: 0x00052CE8
	public void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color32> c, BetterList<Vector3> n, BetterList<Vector4> t)
	{
		this.mGeom.WriteToBuffers(v, u, c, n, t);
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x00054AFC File Offset: 0x00052CFC
	public virtual void MakePixelPerfect()
	{
		Vector3 localScale = this.cachedTransform.localScale;
		int num = Mathf.RoundToInt(localScale.x);
		int num2 = Mathf.RoundToInt(localScale.y);
		localScale.x = (float)num;
		localScale.y = (float)num2;
		localScale.z = 1f;
		Vector3 localPosition = this.cachedTransform.localPosition;
		localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
		if (num % 2 == 1 && (this.pivot == UIWidget.Pivot.Top || this.pivot == UIWidget.Pivot.Center || this.pivot == UIWidget.Pivot.Bottom))
		{
			localPosition.x = Mathf.Floor(localPosition.x) + 0.5f;
		}
		else
		{
			localPosition.x = Mathf.Round(localPosition.x);
		}
		if (num2 % 2 == 1 && (this.pivot == UIWidget.Pivot.Left || this.pivot == UIWidget.Pivot.Center || this.pivot == UIWidget.Pivot.Right))
		{
			localPosition.y = Mathf.Ceil(localPosition.y) - 0.5f;
		}
		else
		{
			localPosition.y = Mathf.Round(localPosition.y);
		}
		this.cachedTransform.localPosition = localPosition;
		this.cachedTransform.localScale = localScale;
	}

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06001321 RID: 4897 RVA: 0x00054C44 File Offset: 0x00052E44
	public virtual Vector2 pivotOffset
	{
		get
		{
			Vector2 zero = Vector2.zero;
			if (this.mPivot == UIWidget.Pivot.Top || this.mPivot == UIWidget.Pivot.Center || this.mPivot == UIWidget.Pivot.Bottom)
			{
				zero.x = -0.5f;
			}
			else if (this.mPivot == UIWidget.Pivot.TopRight || this.mPivot == UIWidget.Pivot.Right || this.mPivot == UIWidget.Pivot.BottomRight)
			{
				zero.x = -1f;
			}
			if (this.mPivot == UIWidget.Pivot.Left || this.mPivot == UIWidget.Pivot.Center || this.mPivot == UIWidget.Pivot.Right)
			{
				zero.y = 0.5f;
			}
			else if (this.mPivot == UIWidget.Pivot.BottomLeft || this.mPivot == UIWidget.Pivot.Bottom || this.mPivot == UIWidget.Pivot.BottomRight)
			{
				zero.y = 1f;
			}
			return zero;
		}
	}

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x06001322 RID: 4898 RVA: 0x00054D24 File Offset: 0x00052F24
	public virtual Vector2 relativeSize
	{
		get
		{
			return Vector2.one;
		}
	}

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x06001323 RID: 4899 RVA: 0x00054D2C File Offset: 0x00052F2C
	public virtual bool keepMaterial
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x00054D30 File Offset: 0x00052F30
	protected virtual void OnStart()
	{
	}

	// Token: 0x06001325 RID: 4901 RVA: 0x00054D34 File Offset: 0x00052F34
	public virtual bool OnUpdate()
	{
		return false;
	}

	// Token: 0x06001326 RID: 4902 RVA: 0x00054D38 File Offset: 0x00052F38
	public virtual void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
	}

	// Token: 0x04000B2F RID: 2863
	[SerializeField]
	[HideInInspector]
	protected Material mMat;

	// Token: 0x04000B30 RID: 2864
	[HideInInspector]
	[SerializeField]
	protected Texture mTex;

	// Token: 0x04000B31 RID: 2865
	[SerializeField]
	[HideInInspector]
	private Color mColor = Color.white;

	// Token: 0x04000B32 RID: 2866
	[SerializeField]
	[HideInInspector]
	private UIWidget.Pivot mPivot = UIWidget.Pivot.Center;

	// Token: 0x04000B33 RID: 2867
	[SerializeField]
	[HideInInspector]
	private int mDepth;

	// Token: 0x04000B34 RID: 2868
	protected Transform mTrans;

	// Token: 0x04000B35 RID: 2869
	protected UIPanel mPanel;

	// Token: 0x04000B36 RID: 2870
	protected bool mChanged = true;

	// Token: 0x04000B37 RID: 2871
	protected bool mPlayMode = true;

	// Token: 0x04000B38 RID: 2872
	private Vector3 mDiffPos;

	// Token: 0x04000B39 RID: 2873
	private Quaternion mDiffRot;

	// Token: 0x04000B3A RID: 2874
	private Vector3 mDiffScale;

	// Token: 0x04000B3B RID: 2875
	private int mVisibleFlag = -1;

	// Token: 0x04000B3C RID: 2876
	private UIGeometry mGeom = new UIGeometry();

	// Token: 0x02000280 RID: 640
	public enum Pivot
	{
		// Token: 0x04000B3E RID: 2878
		TopLeft,
		// Token: 0x04000B3F RID: 2879
		Top,
		// Token: 0x04000B40 RID: 2880
		TopRight,
		// Token: 0x04000B41 RID: 2881
		Left,
		// Token: 0x04000B42 RID: 2882
		Center,
		// Token: 0x04000B43 RID: 2883
		Right,
		// Token: 0x04000B44 RID: 2884
		BottomLeft,
		// Token: 0x04000B45 RID: 2885
		Bottom,
		// Token: 0x04000B46 RID: 2886
		BottomRight
	}
}
