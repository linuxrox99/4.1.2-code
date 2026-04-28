using System;
using UnityEngine;

// Token: 0x02000053 RID: 83
public class CarCameraController : MonoBehaviour
{
	// Token: 0x06000274 RID: 628 RVA: 0x0000EBF4 File Offset: 0x0000CDF4
	private void Start()
	{
	}

	// Token: 0x06000275 RID: 629 RVA: 0x0000EBF8 File Offset: 0x0000CDF8
	private void Update()
	{
		if (this._locator_camera_drift_left == null)
		{
			return;
		}
		base.transform.position = this._locator_camera_drift_left.transform.position;
		base.transform.rotation = this._locator_camera_drift_left.transform.rotation;
	}

	// Token: 0x06000276 RID: 630 RVA: 0x0000EC50 File Offset: 0x0000CE50
	private void OnPlayerReady(GameObject player)
	{
		this._locator_camera_drift_left = player;
	}

	// Token: 0x040001DC RID: 476
	public GameObject _locator_camera_drift_left;
}
