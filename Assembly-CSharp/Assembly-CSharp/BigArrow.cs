using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000317 RID: 791
public class BigArrow : MonoBehaviour
{
	// Token: 0x06001860 RID: 6240 RVA: 0x000A76F4 File Offset: 0x000A58F4
	private IEnumerator Start()
	{
		GameObject prefab = null;
		yield return Assets.LoadAsync(this.arrowAssetPath, typeof(GameObject), delegate(global::UnityEngine.Object asset)
		{
			prefab = (GameObject)asset;
		});
		this.arrow = (GameObject)global::UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
		if (this.arrowType == BigArrow.ArrowType.UI)
		{
			this.arrow.transform.parent = base.gameObject.transform;
		}
		else
		{
			GameObject uiPanel = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
			this.arrow.transform.parent = uiPanel.transform;
			this.uiCamera = NGUITools.FindCameraForLayer(uiPanel.layer);
		}
		this.arrow.transform.localPosition = Vector3.zero;
		if (this.arrowType == BigArrow.ArrowType.UI)
		{
			this.arrow.transform.localScale = Vector3.one * 1f;
		}
		else
		{
			this.arrow.transform.localScale = Vector3.one * 1f;
		}
		this.RefreshArrowProperties();
		global::UnityEngine.Object.DontDestroyOnLoad(this.arrow);
		yield break;
	}

	// Token: 0x06001861 RID: 6241 RVA: 0x000A7710 File Offset: 0x000A5910
	private void OnClicked(object context)
	{
		if (this.callback != null)
		{
			this.callback();
		}
	}

	// Token: 0x06001862 RID: 6242 RVA: 0x000A7728 File Offset: 0x000A5928
	public void SetCallback(global::EB.Action user)
	{
		this.callback = user;
	}

	// Token: 0x06001863 RID: 6243 RVA: 0x000A7734 File Offset: 0x000A5934
	public void SetUIParent(GameObject go)
	{
		this.uiParent = go;
	}

	// Token: 0x06001864 RID: 6244 RVA: 0x000A7740 File Offset: 0x000A5940
	private Vector3 WorldToScreen(Vector3 pos)
	{
		Vector3 vector = Camera.main.WorldToViewportPoint(pos);
		return this.uiCamera.ViewportToWorldPoint(vector);
	}

	// Token: 0x06001865 RID: 6245 RVA: 0x000A7768 File Offset: 0x000A5968
	private void WorldToScreen(Transform t, Vector3 pos)
	{
		t.position = this.WorldToScreen(pos);
		Vector3 vector = new Vector3((float)((int)t.localPosition.x), (float)((int)t.localPosition.y), 5f);
		t.localPosition = vector;
	}

	// Token: 0x06001866 RID: 6246 RVA: 0x000A77B8 File Offset: 0x000A59B8
	private void RefreshArrowProperties()
	{
		if (this.arrow != null)
		{
			this.amplitude = Tuning.Instance.bigarrow_uiAmplitude;
			this.speed = Tuning.Instance.bigarrow_uiSpeed;
			this.squish = Tuning.Instance.bigarrow_uiSquish;
			if (this.arrowType == BigArrow.ArrowType.World)
			{
				Vector3 position = this.uiParent.transform.position;
				this.WorldToScreen(this.arrow.transform, position + this.offset);
			}
			else if (this.arrowType == BigArrow.ArrowType.UI)
			{
				this.bounds.y = this.bounds.y - this.arrow.transform.localPosition.y;
				Vector3 vector = new Vector3(0f, 0f, -50f);
				this.arrow.transform.localPosition += vector;
			}
			this.originalScale = this.arrow.transform.localScale;
		}
		this.Update();
	}

	// Token: 0x06001867 RID: 6247 RVA: 0x000A78CC File Offset: 0x000A5ACC
	private void OnDestroy()
	{
		global::UnityEngine.Object.Destroy(this.arrow);
	}

	// Token: 0x06001868 RID: 6248 RVA: 0x000A78DC File Offset: 0x000A5ADC
	public void SetArrowType(BigArrow.ArrowType at)
	{
		this.arrowType = at;
	}

	// Token: 0x06001869 RID: 6249 RVA: 0x000A78E8 File Offset: 0x000A5AE8
	public void SetOffset(float x, float y, float z)
	{
		this.offset = new Vector3(x, y, z);
	}

	// Token: 0x0600186A RID: 6250 RVA: 0x000A78F8 File Offset: 0x000A5AF8
	public void SetAngle(float rot)
	{
		this.angle = rot;
	}

	// Token: 0x0600186B RID: 6251 RVA: 0x000A7904 File Offset: 0x000A5B04
	public void Update()
	{
		if (this.arrow != null)
		{
			this.count = global::UnityEngine.Time.realtimeSinceStartup * this.speed;
			Vector3 zero = Vector3.zero;
			zero.x = -Mathf.Sin(this.angle * 0.0174532924f) * 1f;
			zero.y = Mathf.Cos(this.angle * 0.0174532924f) * 1f;
			this.arrow.transform.localRotation = Quaternion.Euler(0f, 0f, this.angle);
			float num = Mathf.Sin(this.count) * this.amplitude;
			float num2 = (1f - Mathf.Sin(this.count)) * this.squish;
			Vector3 zero2 = Vector3.zero;
			zero2.x = num2;
			this.arrow.transform.localScale = this.originalScale + zero2;
			this.animationOffset.x = zero.x * num;
			this.animationOffset.y = zero.y * num;
			if (this.uiParent != null && this.arrowType == BigArrow.ArrowType.World)
			{
				Vector3 position = this.uiParent.transform.position;
				this.WorldToScreen(this.arrow.transform, position + this.offset);
				this.arrow.transform.localPosition = this.arrow.transform.localPosition + this.animationOffset;
			}
			else
			{
				this.arrow.transform.localPosition = this.offset + this.bounds + this.animationOffset;
			}
		}
	}

	// Token: 0x0600186C RID: 6252 RVA: 0x000A7AC4 File Offset: 0x000A5CC4
	private void OnDrawGizmos()
	{
		if (this.arrow != null)
		{
			Gizmos.DrawSphere(this.arrow.transform.position, 0.1f);
		}
	}

	// Token: 0x040018EE RID: 6382
	public GameObject arrow;

	// Token: 0x040018EF RID: 6383
	private Vector3 offset = Vector3.zero;

	// Token: 0x040018F0 RID: 6384
	private Vector3 animationOffset = Vector3.zero;

	// Token: 0x040018F1 RID: 6385
	private Vector3 originalScale = Vector3.zero;

	// Token: 0x040018F2 RID: 6386
	private float count;

	// Token: 0x040018F3 RID: 6387
	private float speed = 10f;

	// Token: 0x040018F4 RID: 6388
	private float amplitude = 0.1f;

	// Token: 0x040018F5 RID: 6389
	private float squish = 1f;

	// Token: 0x040018F6 RID: 6390
	private Vector3 bounds = Vector3.zero;

	// Token: 0x040018F7 RID: 6391
	private float angle;

	// Token: 0x040018F8 RID: 6392
	private GameObject uiParent;

	// Token: 0x040018F9 RID: 6393
	private global::EB.Action callback;

	// Token: 0x040018FA RID: 6394
	public string arrowAssetPath = string.Empty;

	// Token: 0x040018FB RID: 6395
	private BigArrow.ArrowType arrowType;

	// Token: 0x040018FC RID: 6396
	private Camera uiCamera;

	// Token: 0x02000318 RID: 792
	public enum ArrowType
	{
		// Token: 0x040018FE RID: 6398
		Unknown,
		// Token: 0x040018FF RID: 6399
		World,
		// Token: 0x04001900 RID: 6400
		UI
	}
}
