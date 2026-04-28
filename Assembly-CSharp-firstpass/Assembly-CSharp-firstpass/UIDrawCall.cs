using System;
using EB;
using UnityEngine;

// Token: 0x0200027A RID: 634
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Draw Call")]
public class UIDrawCall : MonoBehaviour
{
	// Token: 0x170002FF RID: 767
	// (get) Token: 0x060012D4 RID: 4820 RVA: 0x000532D8 File Offset: 0x000514D8
	// (set) Token: 0x060012D5 RID: 4821 RVA: 0x000532E0 File Offset: 0x000514E0
	public bool depthPass
	{
		get
		{
			return this.mDepthPass;
		}
		set
		{
			if (this.mDepthPass != value)
			{
				this.mDepthPass = value;
				this.mReset = true;
			}
		}
	}

	// Token: 0x17000300 RID: 768
	// (get) Token: 0x060012D6 RID: 4822 RVA: 0x000532FC File Offset: 0x000514FC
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

	// Token: 0x17000301 RID: 769
	// (get) Token: 0x060012D7 RID: 4823 RVA: 0x00053324 File Offset: 0x00051524
	// (set) Token: 0x060012D8 RID: 4824 RVA: 0x0005332C File Offset: 0x0005152C
	public Material material
	{
		get
		{
			return this.mSharedMat;
		}
		set
		{
			this.mSharedMat = value;
		}
	}

	// Token: 0x17000302 RID: 770
	// (get) Token: 0x060012D9 RID: 4825 RVA: 0x00053338 File Offset: 0x00051538
	public int triangles
	{
		get
		{
			Mesh mesh = ((!this.mEven) ? this.mMesh1 : this.mMesh0);
			return (!(mesh != null)) ? 0 : (mesh.vertexCount >> 1);
		}
	}

	// Token: 0x17000303 RID: 771
	// (get) Token: 0x060012DA RID: 4826 RVA: 0x0005337C File Offset: 0x0005157C
	// (set) Token: 0x060012DB RID: 4827 RVA: 0x00053384 File Offset: 0x00051584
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
				this.mClipping = value;
				this.mReset = true;
			}
		}
	}

	// Token: 0x17000304 RID: 772
	// (get) Token: 0x060012DC RID: 4828 RVA: 0x000533A0 File Offset: 0x000515A0
	// (set) Token: 0x060012DD RID: 4829 RVA: 0x000533A8 File Offset: 0x000515A8
	public Vector4 clipRange
	{
		get
		{
			return this.mClipRange;
		}
		set
		{
			this.mClipRange = value;
		}
	}

	// Token: 0x17000305 RID: 773
	// (get) Token: 0x060012DE RID: 4830 RVA: 0x000533B4 File Offset: 0x000515B4
	// (set) Token: 0x060012DF RID: 4831 RVA: 0x000533BC File Offset: 0x000515BC
	public Vector2 clipSoftness
	{
		get
		{
			return this.mClipSoft;
		}
		set
		{
			this.mClipSoft = value;
		}
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x000533C8 File Offset: 0x000515C8
	private Mesh GetMesh(ref bool rebuildIndices, int vertexCount)
	{
		this.mEven = !this.mEven;
		if (this.mEven)
		{
			if (this.mMesh0 == null)
			{
				this.mMesh0 = new Mesh();
				this.mMesh0.hideFlags = HideFlags.DontSave;
				this.mMesh0.name = "Mesh0 for " + this.mSharedMat.name;
				rebuildIndices = true;
			}
			else if (rebuildIndices || this.mMesh0.vertexCount != vertexCount)
			{
				rebuildIndices = true;
				this.mMesh0.Clear();
			}
			return this.mMesh0;
		}
		if (this.mMesh1 == null)
		{
			this.mMesh1 = new Mesh();
			this.mMesh1.hideFlags = HideFlags.DontSave;
			this.mMesh1.name = "Mesh1 for " + this.mSharedMat.name;
			rebuildIndices = true;
		}
		else if (rebuildIndices || this.mMesh1.vertexCount != vertexCount)
		{
			rebuildIndices = true;
			this.mMesh1.Clear();
		}
		return this.mMesh1;
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x000534E8 File Offset: 0x000516E8
	private void UpdateMaterials()
	{
		bool flag = this.mClipping != UIDrawCall.Clipping.None;
		if (flag)
		{
			Shader shader = null;
			if (this.mClipping != UIDrawCall.Clipping.None)
			{
				string text = this.mSharedMat.shader.name;
				text = text.Replace(" (AlphaClip)", string.Empty);
				text = text.Replace(" (SoftClip)", string.Empty);
				if (this.mClipping == UIDrawCall.Clipping.HardClip || this.mClipping == UIDrawCall.Clipping.AlphaClip)
				{
					shader = Shader.Find(text + " (AlphaClip)");
				}
				else if (this.mClipping == UIDrawCall.Clipping.SoftClip)
				{
					shader = Shader.Find(text + " (SoftClip)");
				}
				if (shader == null)
				{
					this.mClipping = UIDrawCall.Clipping.None;
				}
			}
			if (shader != null)
			{
				if (this.mClippedMat == null)
				{
					this.mClippedMat = new Material(this.mSharedMat);
					this.mClippedMat.hideFlags = HideFlags.DontSave;
				}
				this.mClippedMat.shader = shader;
				this.mClippedMat.mainTexture = this.mSharedMat.mainTexture;
			}
			else if (this.mClippedMat != null)
			{
				NGUITools.Destroy(this.mClippedMat);
				this.mClippedMat = null;
			}
		}
		else if (this.mClippedMat != null)
		{
			NGUITools.Destroy(this.mClippedMat);
			this.mClippedMat = null;
		}
		if (this.mDepthPass)
		{
			if (this.mDepthMat == null)
			{
				Shader shader2 = Shader.Find("Unlit/Depth Cutout");
				this.mDepthMat = new Material(shader2);
				this.mDepthMat.hideFlags = HideFlags.DontSave;
			}
			this.mDepthMat.mainTexture = this.mSharedMat.mainTexture;
		}
		else if (this.mDepthMat != null)
		{
			NGUITools.Destroy(this.mDepthMat);
			this.mDepthMat = null;
		}
		Material material = ((!(this.mClippedMat != null)) ? this.mSharedMat : this.mClippedMat);
		if (this.mDepthMat != null)
		{
			if (this.mRen.sharedMaterials != null && this.mRen.sharedMaterials.Length == 2 && this.mRen.sharedMaterials[1] == material)
			{
				return;
			}
			this.mRen.sharedMaterials = new Material[] { this.mDepthMat, material };
		}
		else if (this.mRen.sharedMaterial != material)
		{
			this.mRen.sharedMaterials = new Material[] { material };
		}
	}

	// Token: 0x060012E2 RID: 4834 RVA: 0x0005379C File Offset: 0x0005199C
	public void Set(BetterList<Vector3> verts, BetterList<Vector3> norms, BetterList<Vector4> tans, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		int size = verts.size;
		if (size > 0 && size == uvs.size && size == cols.size && size % 4 == 0)
		{
			if (this.mFilter == null)
			{
				this.mFilter = base.gameObject.GetComponent<MeshFilter>();
			}
			if (this.mFilter == null)
			{
				this.mFilter = base.gameObject.AddComponent<MeshFilter>();
			}
			if (this.mRen == null)
			{
				this.mRen = base.gameObject.GetComponent<MeshRenderer>();
			}
			if (this.mRen == null)
			{
				this.mRen = base.gameObject.AddComponent<MeshRenderer>();
				this.UpdateMaterials();
			}
			else if (this.mClippedMat != null && this.mClippedMat.mainTexture != this.mSharedMat.mainTexture)
			{
				this.UpdateMaterials();
			}
			if (verts.size < 65000)
			{
				int num = (size >> 1) * 3;
				bool flag = this.mIndices == null || this.mIndices.Length != num;
				if (this.mVerts == null || size != this.mVerts.Length)
				{
					this.mVerts = new Vector3[size];
					this.mColors = new Color32[size];
					this.mUVs = new Vector2[size];
				}
				if (norms != null && (this.mNormals == null || norms.size != this.mNormals.Length))
				{
					this.mNormals = new Vector3[norms.size];
				}
				if (tans != null && (this.mTans == null || tans.size != this.mTans.Length))
				{
					this.mTans = new Vector4[tans.size];
				}
				if (flag)
				{
					this.mIndices = new int[num];
					int num2 = 0;
					for (int i = 0; i < size; i += 4)
					{
						this.mIndices[num2++] = i;
						this.mIndices[num2++] = i + 1;
						this.mIndices[num2++] = i + 2;
						this.mIndices[num2++] = i + 2;
						this.mIndices[num2++] = i + 3;
						this.mIndices[num2++] = i;
					}
				}
				Mesh mesh = this.GetMesh(ref flag, verts.size);
				Array.Copy(verts.buffer, 0, this.mVerts, 0, this.mVerts.Length);
				Array.Copy(uvs.buffer, 0, this.mUVs, 0, this.mUVs.Length);
				Array.Copy(cols.buffer, 0, this.mColors, 0, this.mColors.Length);
				mesh.vertices = this.mVerts;
				mesh.colors32 = this.mColors;
				mesh.uv = this.mUVs;
				if (norms != null)
				{
					Array.Copy(norms.buffer, 0, this.mNormals, 0, this.mNormals.Length);
					mesh.normals = this.mNormals;
				}
				if (tans != null)
				{
					Array.Copy(tans.buffer, 0, this.mTans, 0, this.mTans.Length);
					mesh.tangents = this.mTans;
				}
				if (flag)
				{
					mesh.triangles = this.mIndices;
				}
				mesh.RecalculateBounds();
				this.mFilter.mesh = mesh;
			}
			else
			{
				if (this.mFilter.mesh != null)
				{
					this.mFilter.mesh.Clear();
				}
				global::EB.Debug.LogError("Too many vertices on one panel: " + verts.size, new object[0]);
			}
		}
		else
		{
			if (this.mFilter.mesh != null)
			{
				this.mFilter.mesh.Clear();
			}
			global::EB.Debug.LogError("UIWidgets must fill the buffer with 4 vertices per quad. Found " + size, new object[0]);
		}
	}

	// Token: 0x060012E3 RID: 4835 RVA: 0x00053BA4 File Offset: 0x00051DA4
	private void OnWillRenderObject()
	{
		if (this.mReset)
		{
			this.mReset = false;
			this.UpdateMaterials();
		}
		if (this.mClippedMat != null)
		{
			this.mClippedMat.mainTextureOffset = new Vector2(-this.mClipRange.x / this.mClipRange.z, -this.mClipRange.y / this.mClipRange.w);
			this.mClippedMat.mainTextureScale = new Vector2(1f / this.mClipRange.z, 1f / this.mClipRange.w);
			Vector2 vector = new Vector2(1000f, 1000f);
			if (this.mClipSoft.x > 0f)
			{
				vector.x = this.mClipRange.z / this.mClipSoft.x;
			}
			if (this.mClipSoft.y > 0f)
			{
				vector.y = this.mClipRange.w / this.mClipSoft.y;
			}
			this.mClippedMat.SetVector("_ClipSharpness", vector);
		}
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x00053CDC File Offset: 0x00051EDC
	private void OnDestroy()
	{
		NGUITools.DestroyImmediate(this.mMesh0);
		NGUITools.DestroyImmediate(this.mMesh1);
		NGUITools.DestroyImmediate(this.mClippedMat);
		NGUITools.DestroyImmediate(this.mDepthMat);
	}

	// Token: 0x04000AFF RID: 2815
	private Transform mTrans;

	// Token: 0x04000B00 RID: 2816
	private Material mSharedMat;

	// Token: 0x04000B01 RID: 2817
	private Mesh mMesh0;

	// Token: 0x04000B02 RID: 2818
	private Mesh mMesh1;

	// Token: 0x04000B03 RID: 2819
	private MeshFilter mFilter;

	// Token: 0x04000B04 RID: 2820
	private MeshRenderer mRen;

	// Token: 0x04000B05 RID: 2821
	private UIDrawCall.Clipping mClipping;

	// Token: 0x04000B06 RID: 2822
	private Vector4 mClipRange;

	// Token: 0x04000B07 RID: 2823
	private Vector2 mClipSoft;

	// Token: 0x04000B08 RID: 2824
	private Material mClippedMat;

	// Token: 0x04000B09 RID: 2825
	private Material mDepthMat;

	// Token: 0x04000B0A RID: 2826
	private int[] mIndices;

	// Token: 0x04000B0B RID: 2827
	private Vector3[] mVerts;

	// Token: 0x04000B0C RID: 2828
	private Vector2[] mUVs;

	// Token: 0x04000B0D RID: 2829
	private Color32[] mColors;

	// Token: 0x04000B0E RID: 2830
	private Vector3[] mNormals;

	// Token: 0x04000B0F RID: 2831
	private Vector4[] mTans;

	// Token: 0x04000B10 RID: 2832
	private bool mDepthPass;

	// Token: 0x04000B11 RID: 2833
	private bool mReset = true;

	// Token: 0x04000B12 RID: 2834
	private bool mEven = true;

	// Token: 0x0200027B RID: 635
	public enum Clipping
	{
		// Token: 0x04000B14 RID: 2836
		None,
		// Token: 0x04000B15 RID: 2837
		HardClip,
		// Token: 0x04000B16 RID: 2838
		AlphaClip,
		// Token: 0x04000B17 RID: 2839
		SoftClip
	}
}
