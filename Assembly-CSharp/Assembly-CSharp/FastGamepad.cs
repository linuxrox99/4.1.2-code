using System;
using UnityEngine;

// Token: 0x02000194 RID: 404
public class FastGamepad
{
	// Token: 0x17000135 RID: 309
	// (get) Token: 0x0600088B RID: 2187 RVA: 0x00032FDC File Offset: 0x000311DC
	public static FastGamepad Instance
	{
		get
		{
			if (FastGamepad._instance == null)
			{
				FastGamepad._instance = new FastGamepad();
			}
			return FastGamepad._instance;
		}
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x00032FF8 File Offset: 0x000311F8
	public static bool ActivateButtonPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		if (FastGamepad.Instance != null)
		{
			switch (EBGamepad.Instance.GamepadType)
			{
			case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
			case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
				return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
			}
			return false;
		}
		return false;
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x00033058 File Offset: 0x00031258
	public static bool ActivateButtonDown()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		if (FastGamepad.Instance != null)
		{
			EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
			return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		}
		return false;
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x000330B0 File Offset: 0x000312B0
	public bool ShiftUpPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER) || (EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 2) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 1) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 0) > 0.001f);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.DPad().y > 0f;
		}
		return false;
	}

	// Token: 0x0600088F RID: 2191 RVA: 0x00033168 File Offset: 0x00031368
	public bool ShiftDownPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) || (EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 2) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 1) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 0) < -0.001f);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.DPad().y < 0f;
		}
		return false;
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x00033220 File Offset: 0x00031420
	public bool LaunchPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		}
		return false;
	}

	// Token: 0x06000891 RID: 2193 RVA: 0x00033274 File Offset: 0x00031474
	public bool DriftPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		}
		return false;
	}

	// Token: 0x06000892 RID: 2194 RVA: 0x000332D4 File Offset: 0x000314D4
	public bool DriftReleased()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		}
		return false;
	}

	// Token: 0x06000893 RID: 2195 RVA: 0x00033334 File Offset: 0x00031534
	public bool NitrousPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) || EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		}
		return false;
	}

	// Token: 0x06000894 RID: 2196 RVA: 0x000333A8 File Offset: 0x000315A8
	public bool DoubleNitrousPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) || EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		}
		return false;
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x0003341C File Offset: 0x0003161C
	public float GetCarRotation()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		if (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD)
		{
			return -EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		}
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return 0f;
		}
		return Mathf.Clamp(-EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER) + -EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER), -1f, 1f);
	}

	// Token: 0x06000896 RID: 2198 RVA: 0x000334A8 File Offset: 0x000316A8
	public Vector2 GetCameraRotation()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		if (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD)
		{
			return new Vector2(EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X), EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y));
		}
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return Vector2.zero;
		}
		float num = Mathf.Clamp(EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X), -1f, 1f);
		float num2 = Mathf.Clamp(EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y), -1f, 1f);
		return new Vector2(num, num2);
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x0003354C File Offset: 0x0003174C
	public bool ZoomInPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X);
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x00033598 File Offset: 0x00031798
	public bool ZoomOutPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x000335E4 File Offset: 0x000317E4
	public bool Paused()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE, 1) != EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE, 0);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE);
		}
		return false;
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x00033658 File Offset: 0x00031858
	public bool FullScreenPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		return gamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD && EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x0003369C File Offset: 0x0003189C
	public bool OKPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		return gamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD && EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X);
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x000336E0 File Offset: 0x000318E0
	public bool NextFieldPressed()
	{
		if (!ScreenManager.Instance.IsApplicationFocused)
		{
			return false;
		}
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		return gamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD && EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B);
	}

	// Token: 0x04000844 RID: 2116
	private static FastGamepad _instance;
}
