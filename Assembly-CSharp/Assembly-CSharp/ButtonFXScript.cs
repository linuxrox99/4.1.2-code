using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000359 RID: 857
public class ButtonFXScript : MonoBehaviour
{
	// Token: 0x06001A6C RID: 6764 RVA: 0x000B5200 File Offset: 0x000B3400
	private void Awake()
	{
		if (this.glares == null || this.glares.Length == 0)
		{
			base.enabled = false;
			return;
		}
		List<GameObject> list = new List<GameObject>();
		foreach (GameObject gameObject in this.glares)
		{
			if (null != gameObject)
			{
				list.Add(gameObject);
			}
		}
		this._internalGlares = list.ToArray();
		if (this._internalGlares.Length == 0)
		{
			base.enabled = false;
			return;
		}
		this.EnableShaders(true);
	}

	// Token: 0x06001A6D RID: 6765 RVA: 0x000B5290 File Offset: 0x000B3490
	private void EnableShaders(bool bEnable)
	{
		foreach (GameObject gameObject in this._internalGlares)
		{
			gameObject.renderer.enabled = bEnable;
		}
	}

	// Token: 0x06001A6E RID: 6766 RVA: 0x000B52C8 File Offset: 0x000B34C8
	private void Update()
	{
		if (!this.delayActive)
		{
			this.currentTimer += Time.deltaTime;
			foreach (GameObject gameObject in this._internalGlares)
			{
				gameObject.renderer.material.SetFloat(this.shaderSpeedName, this.currentTimer);
			}
			if (this.currentTimer >= 1f)
			{
				this.currentTimer = 0f;
				this.EnableShaders(false);
				this.delayActive = true;
			}
		}
		else
		{
			this.delayTimer += Time.deltaTime;
			if (this.delayTimer >= this.timeBetweenEffect)
			{
				this.EnableShaders(true);
				this.delayTimer = 0f;
				this.delayActive = false;
			}
		}
	}

	// Token: 0x04001B4A RID: 6986
	public float timeBetweenEffect = 2f;

	// Token: 0x04001B4B RID: 6987
	public float currentTimer;

	// Token: 0x04001B4C RID: 6988
	public float delayTimer;

	// Token: 0x04001B4D RID: 6989
	public GameObject[] glares;

	// Token: 0x04001B4E RID: 6990
	public string shaderSpeedName = "_Speed0";

	// Token: 0x04001B4F RID: 6991
	private bool delayActive;

	// Token: 0x04001B50 RID: 6992
	private GameObject[] _internalGlares;
}
