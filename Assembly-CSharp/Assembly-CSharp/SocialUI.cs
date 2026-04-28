using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000304 RID: 772
public class SocialUI : MonoBehaviour
{
	// Token: 0x06001780 RID: 6016 RVA: 0x000A028C File Offset: 0x0009E48C
	private void Start()
	{
		this._sliderGameObj = Util.GetObjectExactMatch(base.gameObject, "Content");
		base.gameObject.GetComponent<UIAnchor>().uiCamera = base.transform.root.GetComponentInChildren<Camera>();
		this._sliderGameObj.transform.localPosition = new Vector3(-87f, 0f, 0f);
		UIEventListener uieventListener = UIEventListener.Get(this._button.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnTabClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this._button.gameObject);
		uieventListener2.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener2.onDrag, new UIEventListener.VectorDelegate(this.OnDrag));
		UIEventListener uieventListener3 = UIEventListener.Get(this._button.gameObject);
		uieventListener3.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener3.onPress, new UIEventListener.BoolDelegate(this.OnPress));
		this.cameraRotation = (CameraRotation)global::UnityEngine.Object.FindObjectOfType(typeof(CameraRotation));
		this._button.isEnabled = true;
	}

	// Token: 0x06001781 RID: 6017 RVA: 0x000A03AC File Offset: 0x0009E5AC
	private void Update()
	{
		if (this._totalTimeSinceOpened > this._autoCloseTime)
		{
			if (this._sliderOpen)
			{
				this.ToggleSlider();
			}
		}
		else
		{
			this._totalTimeSinceOpened += global::UnityEngine.Time.deltaTime;
		}
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x000A03E8 File Offset: 0x0009E5E8
	private void OnDrag(GameObject caller, Vector2 dir)
	{
		this.cameraRotation.DisableInput();
		if (!this._hasMoved && this._hasStoppedDragging)
		{
			this.ToggleSlider();
			this._hasMoved = true;
			base.StartCoroutine(this.EnableSwipe());
		}
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x000A043C File Offset: 0x0009E63C
	private IEnumerator EnableSwipe()
	{
		yield return new WaitForSeconds(0.3f);
		this._hasMoved = false;
		yield break;
	}

	// Token: 0x06001784 RID: 6020 RVA: 0x000A0458 File Offset: 0x0009E658
	private void OnTabClicked(GameObject caller)
	{
		if (!this._hasMoved && this._hasStoppedDragging)
		{
			this._hasMoved = true;
			base.StartCoroutine(this.EnableSwipe());
			this.ToggleSlider();
			this._totalTimeSinceOpened = 0f;
		}
	}

	// Token: 0x06001785 RID: 6021 RVA: 0x000A0498 File Offset: 0x0009E698
	private void OnPress(GameObject caller, bool isPressed)
	{
		if (!isPressed)
		{
			this.cameraRotation.EnableInput();
			this._hasStoppedDragging = true;
		}
	}

	// Token: 0x06001786 RID: 6022 RVA: 0x000A04B4 File Offset: 0x0009E6B4
	private void ToggleSlider()
	{
		if (this._sliderOpen)
		{
			AnimatePosition.Do(this._sliderGameObj, EZAnimation.ANIM_MODE.By, new Vector3(-87f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 0f, null, null);
		}
		else
		{
			AnimatePosition.Do(this._sliderGameObj, EZAnimation.ANIM_MODE.By, new Vector3(87f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.1f, 0f, null, null);
		}
		this._hasStoppedDragging = false;
		this._sliderOpen = !this._sliderOpen;
	}

	// Token: 0x06001787 RID: 6023 RVA: 0x000A055C File Offset: 0x0009E75C
	private void OnFriendsClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x06001788 RID: 6024 RVA: 0x000A0570 File Offset: 0x0009E770
	private void OnLeaderboardClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x06001789 RID: 6025 RVA: 0x000A0584 File Offset: 0x0009E784
	private void OnMessagesClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x0600178A RID: 6026 RVA: 0x000A0598 File Offset: 0x0009E798
	private void OnTournamentClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x0600178B RID: 6027 RVA: 0x000A05AC File Offset: 0x0009E7AC
	private void ShowComingSoon()
	{
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("DisableInput");
		}
		ScreenManager.Instance.ShowComingSoon(true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (Camera.mainCamera != null)
			{
				Camera.mainCamera.SendMessage("EnableInput");
			}
		});
	}

	// Token: 0x040017DE RID: 6110
	public float _autoCloseTime = 5f;

	// Token: 0x040017DF RID: 6111
	private GameObject _sliderGameObj;

	// Token: 0x040017E0 RID: 6112
	private bool _sliderOpen;

	// Token: 0x040017E1 RID: 6113
	private string _currentSocialTabScreen = string.Empty;

	// Token: 0x040017E2 RID: 6114
	private float _totalTimeSinceOpened;

	// Token: 0x040017E3 RID: 6115
	public UIButton _button;

	// Token: 0x040017E4 RID: 6116
	private bool _hasMoved;

	// Token: 0x040017E5 RID: 6117
	private bool _hasStoppedDragging = true;

	// Token: 0x040017E6 RID: 6118
	private CameraRotation cameraRotation;
}
