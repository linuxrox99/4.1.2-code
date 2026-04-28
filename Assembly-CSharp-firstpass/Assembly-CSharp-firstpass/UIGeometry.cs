using System;
using UnityEngine;

// Token: 0x0200027D RID: 637
public class UIGeometry
{
	// Token: 0x17000306 RID: 774
	// (get) Token: 0x060012F3 RID: 4851 RVA: 0x00053EE8 File Offset: 0x000520E8
	public bool hasVertices
	{
		get
		{
			return this.verts.size > 0;
		}
	}

	// Token: 0x17000307 RID: 775
	// (get) Token: 0x060012F4 RID: 4852 RVA: 0x00053EF8 File Offset: 0x000520F8
	public bool hasTransformed
	{
		get
		{
			return this.mRtpVerts != null && this.mRtpVerts.size > 0 && this.mRtpVerts.size == this.verts.size;
		}
	}

	// Token: 0x060012F5 RID: 4853 RVA: 0x00053F34 File Offset: 0x00052134
	public void Clear()
	{
		this.verts.Clear();
		this.uvs.Clear();
		this.cols.Clear();
		this.mRtpVerts.Clear();
	}

	// Token: 0x060012F6 RID: 4854 RVA: 0x00053F70 File Offset: 0x00052170
	public void ApplyOffset(Vector3 pivotOffset)
	{
		for (int i = 0; i < this.verts.size; i++)
		{
			this.verts.buffer[i] += pivotOffset;
		}
	}

	// Token: 0x060012F7 RID: 4855 RVA: 0x00053FBC File Offset: 0x000521BC
	public void ApplyTransform(Matrix4x4 widgetToPanel, bool normals)
	{
		if (this.verts.size > 0)
		{
			this.mRtpVerts.Clear();
			int i = 0;
			int size = this.verts.size;
			while (i < size)
			{
				this.mRtpVerts.Add(widgetToPanel.MultiplyPoint3x4(this.verts[i]));
				i++;
			}
			this.mRtpNormal = widgetToPanel.MultiplyVector(Vector3.back).normalized;
			Vector3 normalized = widgetToPanel.MultiplyVector(Vector3.right).normalized;
			this.mRtpTan = new Vector4(normalized.x, normalized.y, normalized.z, -1f);
		}
		else
		{
			this.mRtpVerts.Clear();
		}
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x00054088 File Offset: 0x00052288
	public void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color32> c, BetterList<Vector3> n, BetterList<Vector4> t)
	{
		if (this.mRtpVerts != null && this.mRtpVerts.size > 0)
		{
			if (n == null)
			{
				for (int i = 0; i < this.mRtpVerts.size; i++)
				{
					v.Add(this.mRtpVerts.buffer[i]);
					u.Add(this.uvs.buffer[i]);
					c.Add(this.cols.buffer[i]);
				}
			}
			else
			{
				for (int j = 0; j < this.mRtpVerts.size; j++)
				{
					v.Add(this.mRtpVerts.buffer[j]);
					u.Add(this.uvs.buffer[j]);
					c.Add(this.cols.buffer[j]);
					n.Add(this.mRtpNormal);
					t.Add(this.mRtpTan);
				}
			}
		}
	}

	// Token: 0x04000B24 RID: 2852
	public BetterList<Vector3> verts = new BetterList<Vector3>();

	// Token: 0x04000B25 RID: 2853
	public BetterList<Vector2> uvs = new BetterList<Vector2>();

	// Token: 0x04000B26 RID: 2854
	public BetterList<Color32> cols = new BetterList<Color32>();

	// Token: 0x04000B27 RID: 2855
	private BetterList<Vector3> mRtpVerts = new BetterList<Vector3>();

	// Token: 0x04000B28 RID: 2856
	private Vector3 mRtpNormal;

	// Token: 0x04000B29 RID: 2857
	private Vector4 mRtpTan;
}
