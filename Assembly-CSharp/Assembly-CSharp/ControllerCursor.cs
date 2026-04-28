using System;
using EB;
using UnityEngine;

// Token: 0x02000272 RID: 626
public class ControllerCursor : MonoBehaviour
{
	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x060010F1 RID: 4337 RVA: 0x00065130 File Offset: 0x00063330
	// (set) Token: 0x060010F2 RID: 4338 RVA: 0x00065138 File Offset: 0x00063338
	public static ControllerCursor Instance { get; private set; }

	// Token: 0x060010F3 RID: 4339 RVA: 0x00065140 File Offset: 0x00063340
	private void Awake()
	{
		ControllerCursor.Instance = this;
		UICamera.onCustomInput = new UICamera.OnCustomInput(this.CustomInput);
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x0006515C File Offset: 0x0006335C
	private void Start()
	{
		this._cursorPos = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
		this._pointer = base.GetComponentInChildren<UITexture>();
		if (this._uiCamera == null)
		{
			this._uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this._bEnable = true;
		this._Enable(false, true);
		EBGamepad.Instance.OnControllerConnectionChanged += this.HandleOnControllerConnectionChanged;
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x000651E4 File Offset: 0x000633E4
	private void HandleOnControllerConnectionChanged()
	{
		global::EB.Debug.LogWarning("Got connection change!", new object[0]);
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.NONE || EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD)
		{
			this._Enable(false, true);
		}
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x00065228 File Offset: 0x00063428
	private void CustomInput()
	{
		if (!this._bEnable || !EBGamepad.Instance)
		{
			return;
		}
		if (!this._bPosLock)
		{
			EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
			if (gamepadType != EBGamepad.GAMEPAD_TYPE.GAMEPAD)
			{
				if (gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
				{
					if (this._useLeftStick)
					{
						Vector2 vector = EBGamepad.Instance.LeftStick();
						vector.x *= vector.x * vector.x;
						vector.y *= vector.y * vector.y;
						this._delta = vector;
					}
					if (this._useRightStick)
					{
						Vector2 vector = EBGamepad.Instance.RightStick();
						vector.x *= vector.x * vector.x;
						vector.y *= vector.y * vector.y;
						this._delta += vector;
					}
				}
			}
			else
			{
				this._delta = EBGamepad.Instance.DPad();
			}
		}
		this._cursorPos += this._delta * this._pointerSpeed * (float)Screen.height / 640f;
		this._cursorPos.x = Mathf.Clamp(this._cursorPos.x, 0f, (float)Screen.width);
		this._cursorPos.y = Mathf.Clamp(this._cursorPos.y, 0f, (float)Screen.height);
		RaycastHit raycastHit = default(RaycastHit);
		if (!(UICamera.selectedObject != null) || !(UICamera.selectedObject.GetComponent<UIInput>() != null))
		{
			if (UICamera.Raycast(this._cursorPos, out raycastHit))
			{
				GameObject gameObject = raycastHit.collider.gameObject;
				bool flag = gameObject.GetComponent<UIDragPanelContents>();
				this._scrolly = flag;
				if (gameObject.GetComponent<UIInput>() == null)
				{
					if (EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A))
					{
						UICamera.Notify(gameObject, "OnPress", true);
						UICamera.Notify(gameObject, "OnClick", null);
					}
					else if (flag)
					{
						UICamera.currentTouch = UICamera.GetTouch(1);
						UICamera.currentTouch.pos = this._cursorPos;
						UICamera.hoveredObject = ((!UICamera.Raycast(UICamera.currentTouch.pos, out UICamera.lastHit)) ? null : UICamera.lastHit.collider.gameObject);
						UICamera.currentTouch.current = gameObject;
						if (EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y))
						{
							this._cursorDownAt = this._cursorPos;
							UICamera.Notify(gameObject, "OnPress", true);
						}
						if (EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y))
						{
							UICamera.Notify(gameObject, "OnDrag", this._delta * 10f);
						}
					}
				}
				else if (EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A))
				{
					UICamera.selectedObject = gameObject;
				}
			}
			else
			{
				UICamera.selectedObject = null;
			}
		}
		else if (EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A))
		{
			UICamera.selectedObject = null;
		}
		if (this._pointer != null)
		{
			Vector3 zero = Vector3.zero;
			if (this._uiCamera != null)
			{
				zero.x = Mathf.Clamp01(this._cursorPos.x / (float)Screen.width);
				zero.y = Mathf.Clamp01(this._cursorPos.y / (float)Screen.height);
				base.transform.position = this._uiCamera.ViewportToWorldPoint(zero);
				Vector3 vector2 = new Vector3(0f, 0f, this._zBias);
				base.transform.localPosition += vector2;
			}
		}
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x00065634 File Offset: 0x00063834
	public static void LockToPos(Vector2 worldPos)
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._LockToPos(worldPos);
		}
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x00065658 File Offset: 0x00063858
	public static void UnlockPos()
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._UnlockPos();
		}
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x00065674 File Offset: 0x00063874
	private void _LockToPos(Vector3 worldPos)
	{
		Vector3 vector = this._uiCamera.WorldToScreenPoint(worldPos);
		this._cursorPos.x = vector.x;
		this._cursorPos.y = vector.y;
		this._bPosLock = true;
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x000656BC File Offset: 0x000638BC
	private void _UnlockPos()
	{
		this._bPosLock = false;
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x000656C8 File Offset: 0x000638C8
	private void _Enable(bool enable, bool hide)
	{
		if ((!enable || (EBGamepad.Instance && EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.NONE && EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.KEYBOARD)) && this._bEnable != enable)
		{
			if (hide || !enable)
			{
				this._Hide(true);
			}
			else
			{
				this._Hide(false);
			}
			this._bEnable = enable;
		}
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x0006573C File Offset: 0x0006393C
	private void _Hide(bool hide)
	{
		if (this._pointer != null)
		{
			this._pointer.enabled = !hide;
		}
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x0006576C File Offset: 0x0006396C
	public static void Enable(bool enable, bool hide)
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._Enable(enable, hide);
		}
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x0006578C File Offset: 0x0006398C
	public static void Hide(bool hide)
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._Hide(hide);
		}
	}

	// Token: 0x170002B6 RID: 694
	// (get) Token: 0x060010FF RID: 4351 RVA: 0x000657A8 File Offset: 0x000639A8
	public static Vector2 CursorPosition
	{
		get
		{
			if (ControllerCursor.Instance)
			{
				return ControllerCursor.Instance._cursorPos;
			}
			return new Vector2(float.MaxValue, float.MaxValue);
		}
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x000657D4 File Offset: 0x000639D4
	private void OnDestroy()
	{
		if (EBGamepad.Instance)
		{
			EBGamepad.Instance.OnControllerConnectionChanged -= this.HandleOnControllerConnectionChanged;
		}
	}

	// Token: 0x040010B9 RID: 4281
	public Camera _uiCamera;

	// Token: 0x040010BA RID: 4282
	public float _zBias;

	// Token: 0x040010BB RID: 4283
	public bool _useLeftStick = true;

	// Token: 0x040010BC RID: 4284
	public bool _useRightStick = true;

	// Token: 0x040010BD RID: 4285
	public float _pointerSpeed = 10f;

	// Token: 0x040010BE RID: 4286
	private Vector2 _cursorPos;

	// Token: 0x040010BF RID: 4287
	private Vector2 _cursorDownAt;

	// Token: 0x040010C0 RID: 4288
	private Vector2 _delta;

	// Token: 0x040010C1 RID: 4289
	private Texture2D _cursorTex;

	// Token: 0x040010C2 RID: 4290
	private UITexture _pointer;

	// Token: 0x040010C3 RID: 4291
	private bool _bEnable;

	// Token: 0x040010C4 RID: 4292
	private bool _bPosLock;

	// Token: 0x040010C5 RID: 4293
	private bool _scrolly;
}
