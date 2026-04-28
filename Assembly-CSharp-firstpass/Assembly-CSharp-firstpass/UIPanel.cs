using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using EB;
using UnityEngine;

// Token: 0x020002A9 RID: 681
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Panel")]
public class UIPanel : MonoBehaviour
{
	// Token: 0x1700035F RID: 863
	// (get) Token: 0x0600143F RID: 5183 RVA: 0x0005DE1C File Offset: 0x0005C01C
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

	// Token: 0x17000360 RID: 864
	// (get) Token: 0x06001440 RID: 5184 RVA: 0x0005DE44 File Offset: 0x0005C044
	public bool changedLastFrame
	{
		get
		{
			return this.mChangedLastFrame;
		}
	}

	// Token: 0x17000361 RID: 865
	// (get) Token: 0x06001441 RID: 5185 RVA: 0x0005DE4C File Offset: 0x0005C04C
	// (set) Token: 0x06001442 RID: 5186 RVA: 0x0005DE54 File Offset: 0x0005C054
	public float alpha
	{
		get
		{
			return this.mAlpha;
		}
		set
		{
			float num = Mathf.Clamp01(value);
			if (this.mAlpha != num)
			{
				this.mAlpha = num;
				this.mCheckVisibility = true;
				for (int i = 0; i < this.mDrawCalls.size; i++)
				{
					UIDrawCall uidrawCall = this.mDrawCalls[i];
					this.MarkMaterialAsChanged(uidrawCall.material, false);
				}
				for (int j = 0; j < this.mWidgets.size; j++)
				{
					this.mWidgets[j].MarkAsChangedLite();
				}
			}
		}
	}

	// Token: 0x17000362 RID: 866
	// (get) Token: 0x06001443 RID: 5187 RVA: 0x0005DEE8 File Offset: 0x0005C0E8
	// (set) Token: 0x06001444 RID: 5188 RVA: 0x0005DEF0 File Offset: 0x0005C0F0
	public UIPanel.DebugInfo debugInfo
	{
		get
		{
			return this.mDebugInfo;
		}
		set
		{
			if (this.mDebugInfo != value)
			{
				this.mDebugInfo = value;
				BetterList<UIDrawCall> drawCalls = this.drawCalls;
				HideFlags hideFlags = ((this.mDebugInfo != UIPanel.DebugInfo.Geometry) ? HideFlags.HideAndDontSave : (HideFlags.DontSave | HideFlags.NotEditable));
				int i = 0;
				int size = drawCalls.size;
				while (i < size)
				{
					UIDrawCall uidrawCall = drawCalls[i];
					GameObject gameObject = uidrawCall.gameObject;
					NGUITools.SetActiveSelf(gameObject, false);
					gameObject.hideFlags = hideFlags;
					NGUITools.SetActiveSelf(gameObject, true);
					i++;
				}
			}
		}
	}

	// Token: 0x17000363 RID: 867
	// (get) Token: 0x06001445 RID: 5189 RVA: 0x0005DF70 File Offset: 0x0005C170
	// (set) Token: 0x06001446 RID: 5190 RVA: 0x0005DF78 File Offset: 0x0005C178
	public UIDrawCall.Clipping clipping
	{
		get
		{
			return this.mClipping;
		}
		set
		{
			if (this.mClipping != value)
			{
				this.mCheckVisibility = true;
				this.mClipping = value;
				this.mMatrixTime = 0f;
				this.UpdateDrawcalls();
			}
		}
	}

	// Token: 0x17000364 RID: 868
	// (get) Token: 0x06001447 RID: 5191 RVA: 0x0005DFA8 File Offset: 0x0005C1A8
	// (set) Token: 0x06001448 RID: 5192 RVA: 0x0005DFB0 File Offset: 0x0005C1B0
	public Vector4 clipRange
	{
		get
		{
			return this.mClipRange;
		}
		set
		{
			if (this.mClipRange != value)
			{
				this.mCullTime = ((this.mCullTime != 0f) ? (global::UnityEngine.Time.realtimeSinceStartup + 0.15f) : 0.001f);
				this.mCheckVisibility = true;
				this.mClipRange = value;
				this.mMatrixTime = 0f;
				this.UpdateDrawcalls();
			}
		}
	}

	// Token: 0x17000365 RID: 869
	// (get) Token: 0x06001449 RID: 5193 RVA: 0x0005E018 File Offset: 0x0005C218
	// (set) Token: 0x0600144A RID: 5194 RVA: 0x0005E020 File Offset: 0x0005C220
	public Vector2 clipSoftness
	{
		get
		{
			return this.mClipSoftness;
		}
		set
		{
			if (this.mClipSoftness != value)
			{
				this.mClipSoftness = value;
				this.UpdateDrawcalls();
			}
		}
	}

	// Token: 0x17000366 RID: 870
	// (get) Token: 0x0600144B RID: 5195 RVA: 0x0005E040 File Offset: 0x0005C240
	public BetterList<UIWidget> widgets
	{
		get
		{
			return this.mWidgets;
		}
	}

	// Token: 0x17000367 RID: 871
	// (get) Token: 0x0600144C RID: 5196 RVA: 0x0005E048 File Offset: 0x0005C248
	public BetterList<UIDrawCall> drawCalls
	{
		get
		{
			int i = this.mDrawCalls.size;
			while (i > 0)
			{
				UIDrawCall uidrawCall = this.mDrawCalls[--i];
				if (uidrawCall == null)
				{
					this.mDrawCalls.RemoveAt(i);
				}
			}
			return this.mDrawCalls;
		}
	}

	// Token: 0x0600144D RID: 5197 RVA: 0x0005E09C File Offset: 0x0005C29C
	private UINode GetNode(Transform t)
	{
		UINode uinode = null;
		if (t != null && this.mChildren.Contains(t))
		{
			uinode = (UINode)this.mChildren[t];
		}
		return uinode;
	}

	// Token: 0x0600144E RID: 5198 RVA: 0x0005E0DC File Offset: 0x0005C2DC
	private bool IsVisible(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
	{
		this.UpdateTransformMatrix();
		a = this.mWorldToLocal.MultiplyPoint3x4(a);
		b = this.mWorldToLocal.MultiplyPoint3x4(b);
		c = this.mWorldToLocal.MultiplyPoint3x4(c);
		d = this.mWorldToLocal.MultiplyPoint3x4(d);
		UIPanel.mTemp[0] = a.x;
		UIPanel.mTemp[1] = b.x;
		UIPanel.mTemp[2] = c.x;
		UIPanel.mTemp[3] = d.x;
		float num = Mathf.Min(UIPanel.mTemp);
		float num2 = Mathf.Max(UIPanel.mTemp);
		UIPanel.mTemp[0] = a.y;
		UIPanel.mTemp[1] = b.y;
		UIPanel.mTemp[2] = c.y;
		UIPanel.mTemp[3] = d.y;
		float num3 = Mathf.Min(UIPanel.mTemp);
		float num4 = Mathf.Max(UIPanel.mTemp);
		return num2 >= this.mMin.x && num4 >= this.mMin.y && num <= this.mMax.x && num3 <= this.mMax.y;
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x0005E214 File Offset: 0x0005C414
	public bool IsVisible(Vector3 worldPos)
	{
		if (this.mAlpha < 0.001f)
		{
			return false;
		}
		if (this.mClipping == UIDrawCall.Clipping.None)
		{
			return true;
		}
		this.UpdateTransformMatrix();
		Vector3 vector = this.mWorldToLocal.MultiplyPoint3x4(worldPos);
		return vector.x >= this.mMin.x && vector.y >= this.mMin.y && vector.x <= this.mMax.x && vector.y <= this.mMax.y;
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x0005E2B8 File Offset: 0x0005C4B8
	public bool IsVisible(UIWidget w)
	{
		if (this.mAlpha < 0.001f)
		{
			return false;
		}
		if (!w.enabled || !NGUITools.GetActive(w.gameObject) || w.color.a < 0.001f)
		{
			return false;
		}
		if (this.mClipping == UIDrawCall.Clipping.None)
		{
			return true;
		}
		Vector2 relativeSize = w.relativeSize;
		Vector2 vector = Vector2.Scale(w.pivotOffset, relativeSize);
		Vector2 vector2 = vector;
		vector.x += relativeSize.x;
		vector.y -= relativeSize.y;
		Transform cachedTransform = w.cachedTransform;
		Vector3 vector3 = cachedTransform.TransformPoint(vector);
		Vector3 vector4 = cachedTransform.TransformPoint(new Vector2(vector.x, vector2.y));
		Vector3 vector5 = cachedTransform.TransformPoint(new Vector2(vector2.x, vector.y));
		Vector3 vector6 = cachedTransform.TransformPoint(vector2);
		return this.IsVisible(vector3, vector4, vector5, vector6);
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x0005E3CC File Offset: 0x0005C5CC
	public void MarkMaterialAsChanged(Material mat, bool sort)
	{
		if (mat != null)
		{
			if (sort)
			{
				this.mDepthChanged = true;
			}
			if (!this.mChanged.Contains(mat))
			{
				this.mChanged.Add(mat);
				this.mChangedLastFrame = true;
			}
		}
	}

	// Token: 0x06001452 RID: 5202 RVA: 0x0005E40C File Offset: 0x0005C60C
	public bool WatchesTransform(Transform t)
	{
		return t == this.cachedTransform || this.mChildren.Contains(t);
	}

	// Token: 0x06001453 RID: 5203 RVA: 0x0005E43C File Offset: 0x0005C63C
	private UINode AddTransform(Transform t)
	{
		UINode uinode = null;
		while (t != null && t != this.cachedTransform)
		{
			if (this.mChildren.Contains(t))
			{
				if (uinode == null)
				{
					uinode = (UINode)this.mChildren[t];
				}
				break;
			}
			UINode uinode2 = new UINode(t);
			if (uinode == null)
			{
				uinode = uinode2;
			}
			this.mChildren.Add(t, uinode2);
			t = t.parent;
		}
		return uinode;
	}

	// Token: 0x06001454 RID: 5204 RVA: 0x0005E4C4 File Offset: 0x0005C6C4
	private void RemoveTransform(Transform t)
	{
		if (t != null)
		{
			while (this.mChildren.Contains(t))
			{
				this.mChildren.Remove(t);
				t = t.parent;
				if (t == null || t == this.mTrans || t.childCount > 1)
				{
					break;
				}
			}
		}
	}

	// Token: 0x06001455 RID: 5205 RVA: 0x0005E538 File Offset: 0x0005C738
	public void AddWidget(UIWidget w)
	{
		if (w != null)
		{
			UINode uinode = this.AddTransform(w.cachedTransform);
			if (uinode != null)
			{
				uinode.widget = w;
				if (!this.mWidgets.Contains(w))
				{
					this.mWidgets.Add(w);
					if (!this.mChanged.Contains(w.material))
					{
						this.mChanged.Add(w.material);
						this.mChangedLastFrame = true;
					}
					this.mDepthChanged = true;
					this.mWidgetsAdded = true;
				}
			}
			else
			{
				global::EB.Debug.LogError("Unable to find an appropriate UIRoot for " + NGUITools.GetHierarchy(w.gameObject) + "\nPlease make sure that there is at least one game object above this widget!", new object[] { w.gameObject });
			}
		}
	}

	// Token: 0x06001456 RID: 5206 RVA: 0x0005E5F8 File Offset: 0x0005C7F8
	public void RemoveWidget(UIWidget w)
	{
		if (w != null)
		{
			UINode node = this.GetNode(w.cachedTransform);
			if (node != null)
			{
				if (node.visibleFlag == 1 && !this.mChanged.Contains(w.material))
				{
					this.mChanged.Add(w.material);
					this.mChangedLastFrame = true;
				}
				this.RemoveTransform(w.cachedTransform);
			}
			this.mWidgets.Remove(w);
		}
	}

	// Token: 0x06001457 RID: 5207 RVA: 0x0005E678 File Offset: 0x0005C878
	private UIDrawCall GetDrawCall(Material mat, bool createIfMissing)
	{
		int i = 0;
		int size = this.drawCalls.size;
		while (i < size)
		{
			UIDrawCall uidrawCall = this.drawCalls.buffer[i];
			if (uidrawCall.material == mat)
			{
				return uidrawCall;
			}
			i++;
		}
		UIDrawCall uidrawCall2 = null;
		if (createIfMissing)
		{
			GameObject gameObject = new GameObject("_UIDrawCall [" + mat.name + "]");
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			gameObject.layer = base.gameObject.layer;
			uidrawCall2 = gameObject.AddComponent<UIDrawCall>();
			uidrawCall2.material = mat;
			this.mDrawCalls.Add(uidrawCall2);
		}
		return uidrawCall2;
	}

	// Token: 0x06001458 RID: 5208 RVA: 0x0005E720 File Offset: 0x0005C920
	private void Start()
	{
		this.mLayer = base.gameObject.layer;
		UICamera uicamera = UICamera.FindCameraForLayer(this.mLayer);
		this.mCam = ((!(uicamera != null)) ? NGUITools.FindCameraForLayer(this.mLayer) : uicamera.cachedCamera);
	}

	// Token: 0x06001459 RID: 5209 RVA: 0x0005E774 File Offset: 0x0005C974
	private void OnEnable()
	{
		int i = 0;
		int size = this.mWidgets.size;
		while (i < size)
		{
			this.AddWidget(this.mWidgets.buffer[i]);
			i++;
		}
		this.mRebuildAll = true;
	}

	// Token: 0x0600145A RID: 5210 RVA: 0x0005E7BC File Offset: 0x0005C9BC
	private void OnDisable()
	{
		int i = this.mDrawCalls.size;
		while (i > 0)
		{
			UIDrawCall uidrawCall = this.mDrawCalls.buffer[--i];
			if (uidrawCall != null)
			{
				NGUITools.DestroyImmediate(uidrawCall.gameObject);
			}
		}
		this.mDrawCalls.Clear();
		this.mChanged.Clear();
		this.mChildren.Clear();
	}

	// Token: 0x0600145B RID: 5211 RVA: 0x0005E82C File Offset: 0x0005CA2C
	private int GetChangeFlag(UINode start)
	{
		int num = start.changeFlag;
		if (num == -1)
		{
			Transform transform = start.trans.parent;
			while (transform != null && this.mChildren.Contains(transform))
			{
				UINode uinode = (UINode)this.mChildren[transform];
				num = uinode.changeFlag;
				transform = transform.parent;
				if (num != -1)
				{
					IL_0089:
					int i = 0;
					int size = UIPanel.mHierarchy.size;
					while (i < size)
					{
						UINode uinode2 = UIPanel.mHierarchy.buffer[i];
						uinode2.changeFlag = num;
						i++;
					}
					UIPanel.mHierarchy.Clear();
					return num;
				}
				UIPanel.mHierarchy.Add(uinode);
			}
			num = 0;
			goto IL_0089;
		}
		return num;
	}

	// Token: 0x0600145C RID: 5212 RVA: 0x0005E904 File Offset: 0x0005CB04
	private void UpdateTransformMatrix()
	{
		float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
		if (realtimeSinceStartup == 0f || this.mMatrixTime != realtimeSinceStartup)
		{
			this.mMatrixTime = realtimeSinceStartup;
			this.mWorldToLocal = this.cachedTransform.worldToLocalMatrix;
			if (this.mClipping != UIDrawCall.Clipping.None)
			{
				Vector2 vector = new Vector2(this.mClipRange.z, this.mClipRange.w);
				if (vector.x == 0f)
				{
					vector.x = ((!(this.mCam == null)) ? this.mCam.pixelWidth : ((float)Screen.width));
				}
				if (vector.y == 0f)
				{
					vector.y = ((!(this.mCam == null)) ? this.mCam.pixelHeight : ((float)Screen.height));
				}
				vector *= 0.5f;
				this.mMin.x = this.mClipRange.x - vector.x;
				this.mMin.y = this.mClipRange.y - vector.y;
				this.mMax.x = this.mClipRange.x + vector.x;
				this.mMax.y = this.mClipRange.y + vector.y;
			}
		}
	}

	// Token: 0x0600145D RID: 5213 RVA: 0x0005EA70 File Offset: 0x0005CC70
	private void UpdateTransforms()
	{
		this.mChangedLastFrame = false;
		bool flag = false;
		bool flag2 = global::UnityEngine.Time.realtimeSinceStartup > this.mCullTime;
		if (!this.widgetsAreStatic || this.mWidgetsAdded || flag2 != this.mCulled)
		{
			int i = 0;
			int count = this.mChildren.Count;
			while (i < count)
			{
				UINode uinode = (UINode)this.mChildren[i];
				if (uinode.trans == null)
				{
					this.mRemoved.Add(uinode.trans);
				}
				else if (uinode.HasChanged())
				{
					uinode.changeFlag = 1;
					flag = true;
				}
				else
				{
					uinode.changeFlag = -1;
				}
				i++;
			}
			int j = 0;
			int count2 = this.mRemoved.Count;
			while (j < count2)
			{
				this.mChildren.Remove(this.mRemoved[j]);
				j++;
			}
			this.mRemoved.Clear();
		}
		if (!this.mCulled && flag2)
		{
			this.mCheckVisibility = true;
		}
		if (this.mCheckVisibility || flag || this.mRebuildAll)
		{
			int k = 0;
			int count3 = this.mChildren.Count;
			while (k < count3)
			{
				UINode uinode2 = (UINode)this.mChildren[k];
				if (uinode2.widget != null)
				{
					int num = 1;
					if (flag2 || flag)
					{
						if (uinode2.changeFlag == -1)
						{
							uinode2.changeFlag = this.GetChangeFlag(uinode2);
						}
						if (flag2)
						{
							num = ((!this.mCheckVisibility && uinode2.changeFlag != 1) ? uinode2.visibleFlag : ((!this.IsVisible(uinode2.widget)) ? 0 : 1));
						}
					}
					if (uinode2.visibleFlag != num)
					{
						uinode2.changeFlag = 1;
					}
					if (uinode2.changeFlag == 1 && (num == 1 || uinode2.visibleFlag != 0))
					{
						uinode2.visibleFlag = num;
						Material material = uinode2.widget.material;
						if (!this.mChanged.Contains(material))
						{
							this.mChanged.Add(material);
							this.mChangedLastFrame = true;
						}
					}
				}
				k++;
			}
		}
		this.mCulled = flag2;
		this.mCheckVisibility = false;
		this.mWidgetsAdded = false;
	}

	// Token: 0x0600145E RID: 5214 RVA: 0x0005ECF4 File Offset: 0x0005CEF4
	private void UpdateWidgets()
	{
		int i = 0;
		int count = this.mChildren.Count;
		while (i < count)
		{
			UINode uinode = (UINode)this.mChildren[i];
			UIWidget widget = uinode.widget;
			if (uinode.visibleFlag == 1 && widget != null && widget.UpdateGeometry(ref this.mWorldToLocal, uinode.changeFlag == 1, this.generateNormals) && !this.mChanged.Contains(widget.material))
			{
				this.mChanged.Add(widget.material);
				this.mChangedLastFrame = true;
			}
			uinode.changeFlag = 0;
			i++;
		}
	}

	// Token: 0x0600145F RID: 5215 RVA: 0x0005EDA8 File Offset: 0x0005CFA8
	public void UpdateDrawcalls()
	{
		Vector4 zero = Vector4.zero;
		if (this.mClipping != UIDrawCall.Clipping.None)
		{
			zero = new Vector4(this.mClipRange.x, this.mClipRange.y, this.mClipRange.z * 0.5f, this.mClipRange.w * 0.5f);
		}
		if (zero.z == 0f)
		{
			zero.z = (float)Screen.width * 0.5f;
		}
		if (zero.w == 0f)
		{
			zero.w = (float)Screen.height * 0.5f;
		}
		RuntimePlatform platform = Application.platform;
		if (platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.WindowsWebPlayer || platform == RuntimePlatform.WindowsEditor)
		{
			zero.x -= 0.5f;
			zero.y += 0.5f;
		}
		Transform cachedTransform = this.cachedTransform;
		int i = 0;
		int size = this.mDrawCalls.size;
		while (i < size)
		{
			UIDrawCall uidrawCall = this.mDrawCalls.buffer[i];
			uidrawCall.clipping = this.mClipping;
			uidrawCall.clipRange = zero;
			uidrawCall.clipSoftness = this.mClipSoftness;
			uidrawCall.depthPass = this.depthPass;
			Transform transform = uidrawCall.transform;
			transform.position = cachedTransform.position;
			transform.rotation = cachedTransform.rotation;
			transform.localScale = cachedTransform.lossyScale;
			i++;
		}
	}

	// Token: 0x06001460 RID: 5216 RVA: 0x0005EF24 File Offset: 0x0005D124
	private void Fill(Material mat)
	{
		int i = this.mWidgets.size;
		while (i > 0)
		{
			if (this.mWidgets[--i] == null)
			{
				this.mWidgets.RemoveAt(i);
			}
		}
		int j = 0;
		int size = this.mWidgets.size;
		while (j < size)
		{
			UIWidget uiwidget = this.mWidgets.buffer[j];
			if (uiwidget.visibleFlag == 1 && uiwidget.material == mat)
			{
				UINode node = this.GetNode(uiwidget.cachedTransform);
				if (node != null)
				{
					if (this.generateNormals)
					{
						uiwidget.WriteToBuffers(this.mVerts, this.mUvs, this.mCols, this.mNorms, this.mTans);
					}
					else
					{
						uiwidget.WriteToBuffers(this.mVerts, this.mUvs, this.mCols, null, null);
					}
				}
				else
				{
					global::EB.Debug.LogError("No transform found for " + NGUITools.GetHierarchy(uiwidget.gameObject), new object[] { this });
				}
			}
			j++;
		}
		if (this.mVerts.size > 0)
		{
			UIDrawCall drawCall = this.GetDrawCall(mat, true);
			drawCall.depthPass = this.depthPass;
			drawCall.Set(this.mVerts, (!this.generateNormals) ? null : this.mNorms, (!this.generateNormals) ? null : this.mTans, this.mUvs, this.mCols);
		}
		else
		{
			UIDrawCall drawCall2 = this.GetDrawCall(mat, false);
			if (drawCall2 != null)
			{
				this.mDrawCalls.Remove(drawCall2);
				NGUITools.DestroyImmediate(drawCall2.gameObject);
			}
		}
		this.mVerts.Clear();
		this.mNorms.Clear();
		this.mTans.Clear();
		this.mUvs.Clear();
		this.mCols.Clear();
	}

	// Token: 0x06001461 RID: 5217 RVA: 0x0005F124 File Offset: 0x0005D324
	private void LateUpdate()
	{
		this.UpdateTransformMatrix();
		this.UpdateTransforms();
		if (this.mLayer != base.gameObject.layer)
		{
			this.mLayer = base.gameObject.layer;
			UICamera uicamera = UICamera.FindCameraForLayer(this.mLayer);
			this.mCam = ((!(uicamera != null)) ? NGUITools.FindCameraForLayer(this.mLayer) : uicamera.cachedCamera);
			UIPanel.SetChildLayer(this.cachedTransform, this.mLayer);
			int i = 0;
			int size = this.drawCalls.size;
			while (i < size)
			{
				this.mDrawCalls.buffer[i].gameObject.layer = this.mLayer;
				i++;
			}
		}
		this.UpdateWidgets();
		if (this.mDepthChanged)
		{
			this.mDepthChanged = false;
			this.mWidgets.Sort(new Comparison<UIWidget>(UIWidget.CompareFunc));
		}
		int j = 0;
		int size2 = this.mChanged.size;
		while (j < size2)
		{
			this.Fill(this.mChanged.buffer[j]);
			j++;
		}
		this.UpdateDrawcalls();
		this.mChanged.Clear();
		this.mRebuildAll = false;
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x0005F260 File Offset: 0x0005D460
	public void Refresh()
	{
		UIWidget[] componentsInChildren = base.GetComponentsInChildren<UIWidget>();
		int i = 0;
		int num = componentsInChildren.Length;
		while (i < num)
		{
			componentsInChildren[i].Update();
			i++;
		}
		this.LateUpdate();
	}

	// Token: 0x06001463 RID: 5219 RVA: 0x0005F298 File Offset: 0x0005D498
	public Vector3 CalculateConstrainOffset(Vector2 min, Vector2 max)
	{
		float num = this.clipRange.z * 0.5f;
		float num2 = this.clipRange.w * 0.5f;
		Vector2 vector = new Vector2(min.x, min.y);
		Vector2 vector2 = new Vector2(max.x, max.y);
		Vector2 vector3 = new Vector2(this.clipRange.x - num, this.clipRange.y - num2);
		Vector2 vector4 = new Vector2(this.clipRange.x + num, this.clipRange.y + num2);
		if (this.clipping == UIDrawCall.Clipping.SoftClip)
		{
			vector3.x += this.clipSoftness.x;
			vector3.y += this.clipSoftness.y;
			vector4.x -= this.clipSoftness.x;
			vector4.y -= this.clipSoftness.y;
		}
		return NGUIMath.ConstrainRect(vector, vector2, vector3, vector4);
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x0005F3E0 File Offset: 0x0005D5E0
	public bool ConstrainTargetToBounds(Transform target, ref Bounds targetBounds, bool immediate)
	{
		Vector3 vector = this.CalculateConstrainOffset(targetBounds.min, targetBounds.max);
		if (vector.magnitude > 0f)
		{
			if (immediate)
			{
				target.localPosition += vector;
				targetBounds.center += vector;
				SpringPosition component = target.GetComponent<SpringPosition>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
			else
			{
				SpringPosition springPosition = SpringPosition.Begin(target.gameObject, target.localPosition + vector, 13f);
				springPosition.ignoreTimeScale = true;
				springPosition.worldSpace = false;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06001465 RID: 5221 RVA: 0x0005F494 File Offset: 0x0005D694
	public bool ConstrainTargetToBounds(Transform target, bool immediate)
	{
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(this.cachedTransform, target);
		return this.ConstrainTargetToBounds(target, ref bounds, immediate);
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x0005F4B8 File Offset: 0x0005D6B8
	private static void SetChildLayer(Transform t, int layer)
	{
		for (int i = 0; i < t.childCount; i++)
		{
			Transform child = t.GetChild(i);
			if (child.GetComponent<UIPanel>() == null)
			{
				child.gameObject.layer = layer;
				UIPanel.SetChildLayer(child, layer);
			}
		}
	}

	// Token: 0x06001467 RID: 5223 RVA: 0x0005F508 File Offset: 0x0005D708
	public static UIPanel Find(Transform trans, bool createIfMissing)
	{
		Transform transform = trans;
		UIPanel uipanel = null;
		while (uipanel == null && trans != null)
		{
			uipanel = trans.GetComponent<UIPanel>();
			if (uipanel != null)
			{
				break;
			}
			if (trans.parent == null)
			{
				break;
			}
			trans = trans.parent;
		}
		if (createIfMissing && uipanel == null && trans != transform)
		{
			uipanel = trans.gameObject.AddComponent<UIPanel>();
			UIPanel.SetChildLayer(uipanel.cachedTransform, uipanel.gameObject.layer);
		}
		return uipanel;
	}

	// Token: 0x06001468 RID: 5224 RVA: 0x0005F5B0 File Offset: 0x0005D7B0
	public static UIPanel Find(Transform trans)
	{
		return UIPanel.Find(trans, true);
	}

	// Token: 0x04000C73 RID: 3187
	public bool showInPanelTool = true;

	// Token: 0x04000C74 RID: 3188
	public bool generateNormals;

	// Token: 0x04000C75 RID: 3189
	public bool depthPass;

	// Token: 0x04000C76 RID: 3190
	public bool widgetsAreStatic;

	// Token: 0x04000C77 RID: 3191
	[HideInInspector]
	[SerializeField]
	private float mAlpha = 1f;

	// Token: 0x04000C78 RID: 3192
	[SerializeField]
	[HideInInspector]
	private UIPanel.DebugInfo mDebugInfo = UIPanel.DebugInfo.Gizmos;

	// Token: 0x04000C79 RID: 3193
	[HideInInspector]
	[SerializeField]
	private UIDrawCall.Clipping mClipping;

	// Token: 0x04000C7A RID: 3194
	[SerializeField]
	[HideInInspector]
	private Vector4 mClipRange = Vector4.zero;

	// Token: 0x04000C7B RID: 3195
	[SerializeField]
	[HideInInspector]
	private Vector2 mClipSoftness = new Vector2(40f, 40f);

	// Token: 0x04000C7C RID: 3196
	private OrderedDictionary mChildren = new OrderedDictionary();

	// Token: 0x04000C7D RID: 3197
	private BetterList<UIWidget> mWidgets = new BetterList<UIWidget>();

	// Token: 0x04000C7E RID: 3198
	private BetterList<Material> mChanged = new BetterList<Material>();

	// Token: 0x04000C7F RID: 3199
	private BetterList<UIDrawCall> mDrawCalls = new BetterList<UIDrawCall>();

	// Token: 0x04000C80 RID: 3200
	private BetterList<Vector3> mVerts = new BetterList<Vector3>();

	// Token: 0x04000C81 RID: 3201
	private BetterList<Vector3> mNorms = new BetterList<Vector3>();

	// Token: 0x04000C82 RID: 3202
	private BetterList<Vector4> mTans = new BetterList<Vector4>();

	// Token: 0x04000C83 RID: 3203
	private BetterList<Vector2> mUvs = new BetterList<Vector2>();

	// Token: 0x04000C84 RID: 3204
	private BetterList<Color32> mCols = new BetterList<Color32>();

	// Token: 0x04000C85 RID: 3205
	private Transform mTrans;

	// Token: 0x04000C86 RID: 3206
	private Camera mCam;

	// Token: 0x04000C87 RID: 3207
	private int mLayer = -1;

	// Token: 0x04000C88 RID: 3208
	private bool mDepthChanged;

	// Token: 0x04000C89 RID: 3209
	private bool mRebuildAll;

	// Token: 0x04000C8A RID: 3210
	private bool mChangedLastFrame;

	// Token: 0x04000C8B RID: 3211
	private bool mWidgetsAdded;

	// Token: 0x04000C8C RID: 3212
	private float mMatrixTime;

	// Token: 0x04000C8D RID: 3213
	private Matrix4x4 mWorldToLocal = Matrix4x4.identity;

	// Token: 0x04000C8E RID: 3214
	private static float[] mTemp = new float[4];

	// Token: 0x04000C8F RID: 3215
	private Vector2 mMin = Vector2.zero;

	// Token: 0x04000C90 RID: 3216
	private Vector2 mMax = Vector2.zero;

	// Token: 0x04000C91 RID: 3217
	private List<Transform> mRemoved = new List<Transform>();

	// Token: 0x04000C92 RID: 3218
	private bool mCheckVisibility;

	// Token: 0x04000C93 RID: 3219
	private float mCullTime;

	// Token: 0x04000C94 RID: 3220
	private bool mCulled;

	// Token: 0x04000C95 RID: 3221
	private static BetterList<UINode> mHierarchy = new BetterList<UINode>();

	// Token: 0x020002AA RID: 682
	public enum DebugInfo
	{
		// Token: 0x04000C97 RID: 3223
		None,
		// Token: 0x04000C98 RID: 3224
		Gizmos,
		// Token: 0x04000C99 RID: 3225
		Geometry
	}
}
