using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000051 RID: 81
public class CameraRotation : MonoBehaviour
{
	// Token: 0x1700004B RID: 75
	// (get) Token: 0x06000260 RID: 608 RVA: 0x0000E394 File Offset: 0x0000C594
	// (set) Token: 0x06000261 RID: 609 RVA: 0x0000E39C File Offset: 0x0000C59C
	public UICameraController UI
	{
		get
		{
			return this._uiCameraController;
		}
		set
		{
			this._uiCameraController = value;
		}
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000E3A8 File Offset: 0x0000C5A8
	private IEnumerator Start()
	{
		while (this._uiCameraController == null)
		{
			this._uiCameraController = UICameraController.Instance;
			yield return new WaitForSeconds(0.5f);
		}
		yield break;
	}

	// Token: 0x06000263 RID: 611 RVA: 0x0000E3C4 File Offset: 0x0000C5C4
	private void Update()
	{
		if (!this._inputEnabled)
		{
			return;
		}
		if (Input.touchCount > 0 && Input.GetTouch(0).position.y > this._touchYCutoff)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase == TouchPhase.Moved && touch.deltaPosition.x != 0f && touch.deltaTime > 0f)
			{
				this._rotateByAmount = new Vector3(0f, -touch.deltaPosition.x * (global::UnityEngine.Time.deltaTime / touch.deltaTime) * 360f / (float)Screen.width);
			}
		}
		this._rotateByAmount += new Vector3(0f, FastGamepad.Instance.GetCarRotation() * -3f, 0f);
		if (this._uiCameraController != null)
		{
			if (this._uiCameraController.CurrentScreen == UICameraController.ScreenType.Visual && this._animatingForVisualUpgradeSelection)
			{
				this._animationProgress += global::UnityEngine.Time.deltaTime * 5f;
				float num = Mathf.Lerp(this._origRotation, this._targetRotation, this._animationProgress);
				if (this._uiCameraController.CurrentScreen != UICameraController.ScreenType.CameraMode)
				{
					foreach (GameObject gameObject in this._objectsToRotate)
					{
						gameObject.transform.eulerAngles = new Vector3(gameObject.transform.eulerAngles.x, num, gameObject.transform.eulerAngles.z);
					}
				}
				if (this._animationProgress >= 1f)
				{
					this._animatingForVisualUpgradeSelection = false;
					this._rotateByAmount = Vector3.zero;
				}
			}
			else if (this._uiCameraController.CurrentScreen == UICameraController.ScreenType.GarageMain || this._uiCameraController.CurrentScreen == UICameraController.ScreenType.MyCars || this._uiCameraController.CurrentScreen == UICameraController.ScreenType.Visual)
			{
				this._rotateByAmount = Vector3.Lerp(this._rotateByAmount, Vector3.zero, global::UnityEngine.Time.deltaTime * 5f);
				if (this._uiCameraController.CurrentScreen != UICameraController.ScreenType.CameraMode)
				{
					foreach (GameObject gameObject2 in this._objectsToRotate)
					{
						gameObject2.transform.Rotate(this._rotateByAmount);
					}
				}
			}
		}
	}

	// Token: 0x06000264 RID: 612 RVA: 0x0000E6A0 File Offset: 0x0000C8A0
	public void FindPlatform()
	{
		this._objectsToRotate = new List<GameObject>
		{
			this._objectsToRotate[0],
			Util.GetObjectExactMatch(GameObject.Find("LOCATOR_GARAGE"), "garage_platform")
		};
	}

	// Token: 0x06000265 RID: 613 RVA: 0x0000E6E8 File Offset: 0x0000C8E8
	public void ToggleEnableInput(bool enableTouch)
	{
		this._inputEnabled = enableTouch;
		if (this._uiCameraController != null)
		{
			this._uiCameraController.ToggleEnableInput(enableTouch);
		}
	}

	// Token: 0x06000266 RID: 614 RVA: 0x0000E71C File Offset: 0x0000C91C
	public void DisableInput()
	{
		this.ToggleEnableInput(false);
	}

	// Token: 0x06000267 RID: 615 RVA: 0x0000E728 File Offset: 0x0000C928
	public void DisableRender()
	{
		if (base.camera)
		{
			if (this._cullFlags == 0)
			{
				this._cullFlags = base.camera.cullingMask;
			}
			base.camera.cullingMask = 0;
		}
	}

	// Token: 0x06000268 RID: 616 RVA: 0x0000E770 File Offset: 0x0000C970
	public void EnableInput()
	{
		this.ToggleEnableInput(true);
	}

	// Token: 0x06000269 RID: 617 RVA: 0x0000E77C File Offset: 0x0000C97C
	public void EnableRender()
	{
		if (base.camera && base.camera.cullingMask == 0)
		{
			if (this._cullFlags == 0)
			{
				base.camera.cullingMask = -1;
			}
			else
			{
				base.camera.cullingMask = this._cullFlags;
			}
		}
	}

	// Token: 0x0600026A RID: 618 RVA: 0x0000E7D8 File Offset: 0x0000C9D8
	public IEnumerator RotateCarToSell(float timer)
	{
		float originalYRot = this._rotateByAmount.y;
		float t = 0f;
		while (t < timer)
		{
			this._rotateByAmount += new Vector3(0f, Mathf.SmoothStep(originalYRot, 30f, t / timer), 0f);
			t += global::UnityEngine.Time.deltaTime;
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600026B RID: 619 RVA: 0x0000E804 File Offset: 0x0000CA04
	public void RotateCarToVisualUpgradeAngle(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		if (!this._inputEnabled)
		{
			return;
		}
		if (visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL || visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL_REAR || visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER_MATERIAL)
		{
			return;
		}
		this._rotateByAmount = -this._objectsToRotate[0].transform.eulerAngles;
		this._animatingForVisualUpgradeSelection = true;
		this._animationProgress = 0f;
		this._origRotation = this._objectsToRotate[0].transform.eulerAngles.y;
		this._targetRotation = this._visualUpgradeLocatorList[visualUpgradeCategory];
	}

	// Token: 0x040001C0 RID: 448
	public float _touchYCutoff;

	// Token: 0x040001C1 RID: 449
	public List<GameObject> _objectsToRotate;

	// Token: 0x040001C2 RID: 450
	private Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, float> _visualUpgradeLocatorList = new Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, float>
	{
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.BODY,
			130f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY,
			120f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD,
			196f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.VINYL,
			255f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW,
			215f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER,
			20f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.RIM,
			135f
		}
	};

	// Token: 0x040001C3 RID: 451
	private float lastX;

	// Token: 0x040001C4 RID: 452
	private Vector3 _rotateByAmount = Vector3.zero;

	// Token: 0x040001C5 RID: 453
	private UICameraController _uiCameraController;

	// Token: 0x040001C6 RID: 454
	private bool _animatingForVisualUpgradeSelection;

	// Token: 0x040001C7 RID: 455
	private float _origRotation;

	// Token: 0x040001C8 RID: 456
	private float _targetRotation;

	// Token: 0x040001C9 RID: 457
	private float _animationProgress;

	// Token: 0x040001CA RID: 458
	private int _cullFlags;

	// Token: 0x040001CB RID: 459
	private bool _inputEnabled = true;
}
