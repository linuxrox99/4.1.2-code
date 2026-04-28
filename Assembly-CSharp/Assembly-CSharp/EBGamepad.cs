using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200018F RID: 399
public class EBGamepad : MonoBehaviour
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x0600086E RID: 2158 RVA: 0x00031A78 File Offset: 0x0002FC78
	// (remove) Token: 0x0600086F RID: 2159 RVA: 0x00031A94 File Offset: 0x0002FC94
	public event EBGamepad.ControllerConnectionHandler OnControllerConnectionChanged;

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x06000870 RID: 2160 RVA: 0x00031AB0 File Offset: 0x0002FCB0
	// (set) Token: 0x06000871 RID: 2161 RVA: 0x00031AB8 File Offset: 0x0002FCB8
	public static EBGamepad Instance { get; private set; }

	// Token: 0x06000872 RID: 2162 RVA: 0x00031AC0 File Offset: 0x0002FCC0
	protected virtual void Awake()
	{
		EBGamepad.Instance = this;
		for (int i = 0; i < 3; i++)
		{
			this.mEBGamepadData.Add(default(EBGamepad.EBGamepadSnapShotData));
		}
		this.SetupGamepad();
		if (this.mGamepadType != EBGamepad.GAMEPAD_TYPE.NONE)
		{
			Screen.sleepTimeout = -1;
		}
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x00031B10 File Offset: 0x0002FD10
	private void Update()
	{
		if (this.GamepadNumberChanged())
		{
			this._gamepadCount = this.DetermineGamepad();
			if (this.OnControllerConnectionChanged != null)
			{
				this.OnControllerConnectionChanged();
			}
		}
		this.mCurrentSnapshotIndex = (this.mCurrentSnapshotIndex + 1) % 3;
		this._knownPadMappings[this._readPadIdx]._readPadFn();
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x00031B78 File Offset: 0x0002FD78
	private void OnGUI()
	{
		if (!this.ShowDebugInfo)
		{
			return;
		}
		string text = string.Empty;
		GUI.Box(new Rect(100f, 80f, 300f, 600f), "Gamepad Controls");
		text = text + "buttonA: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		text = text + "\nbuttonB: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B);
		text = text + "\nbuttonX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X);
		text = text + "\nbuttonY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
		text = text + "\ndpadX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X);
		text = text + "\ndpadY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y);
		text = text + "\nleftShoulder: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER);
		text = text + "\nrightShoulder: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		text = text + "\npaused: " + this.mEBGamepadData[this.mCurrentSnapshotIndex].pause;
		text = text + "\ntype: " + this.mGamepadType;
		text += "\n---------------extended gamepad----------------";
		text = text + "\nleftThumbstickX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X);
		text = text + "\nleftThumbstickY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y);
		text = text + "\nrightThumbstickX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X);
		text = text + "\nrightThumbstickY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y);
		text = text + "\nleftTrigger: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER);
		text = text + "\nrightTrigger: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER);
		GUI.color = Color.green;
		GUI.Label(new Rect(100f, 100f, 2000f, 600f), text);
		GUI.color = Color.white;
	}

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x06000875 RID: 2165 RVA: 0x00031D90 File Offset: 0x0002FF90
	public EBGamepad.GAMEPAD_TYPE GamepadType
	{
		get
		{
			return this.mGamepadType;
		}
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x00031D98 File Offset: 0x0002FF98
	public void ToggleKeyboardGamepadType(bool enable)
	{
		this.mGamepadType = ((!enable) ? EBGamepad.GAMEPAD_TYPE.NONE : EBGamepad.GAMEPAD_TYPE.KEYBOARD);
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x00031DB0 File Offset: 0x0002FFB0
	public bool ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonDown(button);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				KeyCode keyCode = this.GamepadKeyboardMap[button];
				KeyCode keyCode2 = keyCode;
				return keyCode2 != KeyCode.None && Input.GetKey(keyCode);
			}
			return Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow);
		}
		return false;
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x00031E5C File Offset: 0x0003005C
	public bool ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonValue(button, 1) != 0f && this.GetGamepadButtonValue(button, 0) == 0f;
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.RightArrow);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				KeyCode keyCode = this.GamepadKeyboardMap[button];
				KeyCode keyCode2 = keyCode;
				return keyCode2 != KeyCode.None && Input.GetKeyUp(keyCode);
			}
			global::EB.Debug.LogError("RETURNING " + (Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.DownArrow)), new object[0]);
			return Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.DownArrow);
		}
		return false;
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x00031F5C File Offset: 0x0003015C
	public bool ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonValue(button, 2) == 0f && this.GetGamepadButtonValue(button, 1) == 0f && Mathf.Abs(this.GetGamepadButtonValue(button, 0)) != 0f;
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				KeyCode keyCode = this.GamepadKeyboardMap[button];
				KeyCode keyCode2 = keyCode;
				return keyCode2 != KeyCode.None && Input.GetKeyDown(keyCode);
			}
			return Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow);
		}
		return false;
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x00032040 File Offset: 0x00030240
	public float ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonValue(button, 0);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return ((!Input.GetKey(KeyCode.LeftArrow)) ? 0f : (-1f)) + ((!Input.GetKey(KeyCode.RightArrow)) ? 0f : 1f);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				return (!this.ButtonDown(button)) ? 0f : 1f;
			}
			return ((!Input.GetKey(KeyCode.DownArrow)) ? 0f : (-1f)) + ((!Input.GetKey(KeyCode.UpArrow)) ? 0f : 1f);
		}
		return 0f;
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x0003212C File Offset: 0x0003032C
	public Vector2 LeftStick()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = this.GamepadType;
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return Vector2.zero;
		}
		return new Vector2(this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X), this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y));
	}

	// Token: 0x0600087C RID: 2172 RVA: 0x00032168 File Offset: 0x00030368
	public Vector2 RightStick()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = this.GamepadType;
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return Vector2.zero;
		}
		return new Vector2(this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X), this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y));
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x000321A4 File Offset: 0x000303A4
	public Vector2 DPad()
	{
		switch (this.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return new Vector2(this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X), this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y));
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return new Vector2(((!Input.GetKeyDown(KeyCode.LeftArrow)) ? 0f : (-1f)) + ((!Input.GetKeyDown(KeyCode.RightArrow)) ? 0f : 1f), ((!Input.GetKeyDown(KeyCode.DownArrow)) ? 0f : (-1f)) + ((!Input.GetKeyDown(KeyCode.UpArrow)) ? 0f : 1f));
		}
		return Vector2.zero;
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x00032270 File Offset: 0x00030470
	public float GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON button, int framePast = 0)
	{
		int num = (3 + this.mCurrentSnapshotIndex - framePast) % 3;
		switch (button)
		{
		case EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X:
			return this.mEBGamepadData[num].dpadX;
		case EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y:
			return this.mEBGamepadData[num].dpadY;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A:
			return this.mEBGamepadData[num].buttonA;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B:
			return this.mEBGamepadData[num].buttonB;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X:
			return this.mEBGamepadData[num].buttonX;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y:
			return this.mEBGamepadData[num].buttonY;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER:
			return this.mEBGamepadData[num].leftShoulder;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER:
			return this.mEBGamepadData[num].rightShoulder;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X:
			return this.mEBGamepadData[num].leftThumbstickX;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y:
			return this.mEBGamepadData[num].leftThumbstickY;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X:
			return this.mEBGamepadData[num].rightThumbstickX;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y:
			return this.mEBGamepadData[num].rightThumbstickY;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER:
			return this.mEBGamepadData[num].leftTrigger;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER:
			return this.mEBGamepadData[num].rightTrigger;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE:
			return this.mEBGamepadData[num].pause;
		default:
			return 0f;
		}
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x00032420 File Offset: 0x00030620
	public bool GetGamepadButtonDown(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		return Mathf.Abs(this.GetGamepadButtonValue(button, 0)) > 0f;
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x00032438 File Offset: 0x00030638
	private void ReadNullPad()
	{
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x0003243C File Offset: 0x0003063C
	private void ReadAndroid()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 2")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 3")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 1")) ? 0f : 1f);
		ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
		ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
		ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
		ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
		ebgamepadSnapShotData.dpadX = Input.GetAxis("5th axis");
		ebgamepadSnapShotData.dpadY = -Input.GetAxis("6th axis");
		ebgamepadSnapShotData.leftTrigger = Input.GetAxis("7th axis");
		ebgamepadSnapShotData.rightTrigger = Input.GetAxis("8th axis");
		ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 4")) ? 0f : 1f);
		ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 5")) ? 0f : 1f);
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x06000882 RID: 2178 RVA: 0x000325CC File Offset: 0x000307CC
	private void Read360()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer)
		{
			ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 18")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 19")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 16")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 17")) ? 0f : 1f);
			ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
			ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
			ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
			ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
			ebgamepadSnapShotData.dpadX = ((!Input.GetButton("joystick button 7")) ? ((!Input.GetButton("joystick button 8")) ? 0f : 1f) : (-1f));
			ebgamepadSnapShotData.dpadY = ((!Input.GetButton("joystick button 6")) ? ((!Input.GetButton("joystick button 5")) ? 0f : 1f) : (-1f));
			ebgamepadSnapShotData.leftTrigger = Input.GetAxis("5th axis");
			ebgamepadSnapShotData.rightTrigger = Input.GetAxis("6th axis");
			ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
			ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
			ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
		}
		else if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
		{
			ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 2")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 3")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 1")) ? 0f : 1f);
			ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
			ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
			ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("4th axis");
			ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("5th axis");
			ebgamepadSnapShotData.dpadX = Input.GetAxis("6th axis");
			ebgamepadSnapShotData.dpadY = Input.GetAxis("7th axis");
			ebgamepadSnapShotData.leftTrigger = Input.GetAxis("9th axis");
			ebgamepadSnapShotData.rightTrigger = Input.GetAxis("10th axis");
			ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 4")) ? 0f : 1f);
			ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 5")) ? 0f : 1f);
			ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 7")) ? 0f : 1f);
		}
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x00032998 File Offset: 0x00030B98
	private void ReadiOSExtendedGamepad()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 15")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 12")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
		ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
		ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
		ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
		ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
		ebgamepadSnapShotData.dpadX = ((!Input.GetButton("joystick button 7")) ? ((!Input.GetButton("joystick button 5")) ? 0f : 1f) : (-1f));
		ebgamepadSnapShotData.dpadY = ((!Input.GetButton("joystick button 6")) ? ((!Input.GetButton("joystick button 4")) ? 0f : 1f) : (-1f));
		ebgamepadSnapShotData.leftTrigger = ((!Input.GetButton("joystick button 10")) ? 0f : 1f);
		ebgamepadSnapShotData.rightTrigger = ((!Input.GetButton("joystick button 11")) ? 0f : 1f);
		ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 8")) ? 0f : 1f);
		ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
		ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x00032BD0 File Offset: 0x00030DD0
	private void ReadiOSBasicGamepad()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 15")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 12")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
		ebgamepadSnapShotData.dpadX = Input.GetAxis("X axis");
		ebgamepadSnapShotData.dpadY = -Input.GetAxis("Y axis");
		ebgamepadSnapShotData.leftTrigger = ((!Input.GetButton("joystick button 10")) ? 0f : 1f);
		ebgamepadSnapShotData.rightTrigger = ((!Input.GetButton("joystick button 11")) ? 0f : 1f);
		ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 8")) ? 0f : 1f);
		ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
		ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x00032D68 File Offset: 0x00030F68
	private int KnownPad(string padName)
	{
		return this._knownPadMappings.FindIndex((EBGamepad.PadMapping p) => padName.Contains(p._identification));
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x00032D9C File Offset: 0x00030F9C
	private void SetupGamepad()
	{
		this._readPadIdx = 0;
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "null",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadNullPad)
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "NVIDIA Corporation NVIDIA Controller v01",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadAndroid),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "360",
			_readPadFn = new EBGamepad.ReadControllerFn(this.Read360),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "extended",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadiOSExtendedGamepad),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "basic",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadiOSBasicGamepad),
			_eType = EBGamepad.GAMEPAD_TYPE.GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "Broadcom Bluetooth HID",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadAndroid),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._gamepadCount = this.DetermineGamepad();
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x00032F18 File Offset: 0x00031118
	private bool GamepadNumberChanged()
	{
		string[] joystickNames = Input.GetJoystickNames();
		return joystickNames.Length != this._gamepadCount;
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x00032F3C File Offset: 0x0003113C
	private int DetermineGamepad()
	{
		this.mGamepadType = EBGamepad.GAMEPAD_TYPE.NONE;
		string[] joystickNames = Input.GetJoystickNames();
		if (joystickNames.Length > 0)
		{
			int num = this.KnownPad(joystickNames[0]);
			if (num != -1)
			{
				this._readPadIdx = num;
				global::EB.Debug.Log(string.Format("Known pad is {0}  ", num), new object[0]);
				this.mGamepadType = this._knownPadMappings[this._readPadIdx]._eType;
			}
		}
		return joystickNames.Length;
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x00032FB4 File Offset: 0x000311B4
	public static EBGamepad.GAMEPAD_TYPE TheGamepadType()
	{
		if (EBGamepad.Instance)
		{
			return EBGamepad.Instance.GamepadType;
		}
		return EBGamepad.GAMEPAD_TYPE.NONE;
	}

	// Token: 0x0400080F RID: 2063
	private const float XBOX_CONTROLLER_DEAD_ZONE = 0.2f;

	// Token: 0x04000810 RID: 2064
	private const int SNAPSHOT_BUFFER_SIZE = 3;

	// Token: 0x04000811 RID: 2065
	public readonly Dictionary<EBGamepad.EB_GAMEPAD_BUTTON, KeyCode> GamepadKeyboardMap = new Dictionary<EBGamepad.EB_GAMEPAD_BUTTON, KeyCode>
	{
		{
			EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A,
			KeyCode.Space
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B,
			KeyCode.Tab
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X,
			KeyCode.Return
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y,
			(Application.platform != RuntimePlatform.OSXEditor && Application.platform != RuntimePlatform.OSXWebPlayer && Application.platform != RuntimePlatform.OSXPlayer && Application.platform != RuntimePlatform.OSXDashboardPlayer) ? KeyCode.F11 : KeyCode.F8
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER,
			KeyCode.LeftShift
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER,
			KeyCode.RightShift
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER,
			KeyCode.I
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER,
			KeyCode.O
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE,
			KeyCode.Backspace
		}
	};

	// Token: 0x04000812 RID: 2066
	protected List<EBGamepad.EBGamepadSnapShotData> mEBGamepadData = new List<EBGamepad.EBGamepadSnapShotData>(3);

	// Token: 0x04000813 RID: 2067
	protected int mCurrentSnapshotIndex;

	// Token: 0x04000814 RID: 2068
	protected EBGamepad.GAMEPAD_TYPE mGamepadType;

	// Token: 0x04000815 RID: 2069
	public bool SimulateExtendedGamepad;

	// Token: 0x04000816 RID: 2070
	public bool ShowDebugInfo;

	// Token: 0x04000817 RID: 2071
	private int _readPadIdx;

	// Token: 0x04000818 RID: 2072
	private List<EBGamepad.PadMapping> _knownPadMappings = new List<EBGamepad.PadMapping>();

	// Token: 0x04000819 RID: 2073
	private int _gamepadCount;

	// Token: 0x02000190 RID: 400
	public enum GAMEPAD_TYPE
	{
		// Token: 0x0400081D RID: 2077
		NONE,
		// Token: 0x0400081E RID: 2078
		GAMEPAD,
		// Token: 0x0400081F RID: 2079
		EXTENDED_GAMEPAD,
		// Token: 0x04000820 RID: 2080
		KEYBOARD = 4
	}

	// Token: 0x02000191 RID: 401
	public enum EB_GAMEPAD_BUTTON
	{
		// Token: 0x04000822 RID: 2082
		DPAD_X,
		// Token: 0x04000823 RID: 2083
		DPAD_Y,
		// Token: 0x04000824 RID: 2084
		BUTTON_A,
		// Token: 0x04000825 RID: 2085
		BUTTON_B,
		// Token: 0x04000826 RID: 2086
		BUTTON_X,
		// Token: 0x04000827 RID: 2087
		BUTTON_Y,
		// Token: 0x04000828 RID: 2088
		LEFT_SHOULDER,
		// Token: 0x04000829 RID: 2089
		RIGHT_SHOULDER,
		// Token: 0x0400082A RID: 2090
		LEFT_THUMBSTICK_X,
		// Token: 0x0400082B RID: 2091
		LEFT_THUMBSTICK_Y,
		// Token: 0x0400082C RID: 2092
		RIGHT_THUMBSTICK_X,
		// Token: 0x0400082D RID: 2093
		RIGHT_THUMBSTICK_Y,
		// Token: 0x0400082E RID: 2094
		LEFT_TRIGGER,
		// Token: 0x0400082F RID: 2095
		RIGHT_TRIGGER,
		// Token: 0x04000830 RID: 2096
		BUTTON_PAUSE
	}

	// Token: 0x02000192 RID: 402
	public struct EBGamepadSnapShotData
	{
		// Token: 0x04000831 RID: 2097
		public float dpadX;

		// Token: 0x04000832 RID: 2098
		public float dpadY;

		// Token: 0x04000833 RID: 2099
		public float buttonA;

		// Token: 0x04000834 RID: 2100
		public float buttonB;

		// Token: 0x04000835 RID: 2101
		public float buttonX;

		// Token: 0x04000836 RID: 2102
		public float buttonY;

		// Token: 0x04000837 RID: 2103
		public float leftShoulder;

		// Token: 0x04000838 RID: 2104
		public float rightShoulder;

		// Token: 0x04000839 RID: 2105
		public float pause;

		// Token: 0x0400083A RID: 2106
		public float gamepadType;

		// Token: 0x0400083B RID: 2107
		public float leftThumbstickX;

		// Token: 0x0400083C RID: 2108
		public float leftThumbstickY;

		// Token: 0x0400083D RID: 2109
		public float rightThumbstickX;

		// Token: 0x0400083E RID: 2110
		public float rightThumbstickY;

		// Token: 0x0400083F RID: 2111
		public float leftTrigger;

		// Token: 0x04000840 RID: 2112
		public float rightTrigger;
	}

	// Token: 0x02000193 RID: 403
	private struct PadMapping
	{
		// Token: 0x04000841 RID: 2113
		public string _identification;

		// Token: 0x04000842 RID: 2114
		public EBGamepad.ReadControllerFn _readPadFn;

		// Token: 0x04000843 RID: 2115
		public EBGamepad.GAMEPAD_TYPE _eType;
	}

	// Token: 0x02000363 RID: 867
	// (Invoke) Token: 0x06001AB0 RID: 6832
	public delegate void ControllerConnectionHandler();

	// Token: 0x02000364 RID: 868
	// (Invoke) Token: 0x06001AB4 RID: 6836
	private delegate void ReadControllerFn();
}
