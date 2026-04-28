using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200031D RID: 797
public class UITutorialArrow : MonoBehaviour
{
	// Token: 0x06001893 RID: 6291 RVA: 0x000A930C File Offset: 0x000A750C
	public void ShowArrow()
	{
		this.isArrowActive = true;
		this.DoShowArrow();
	}

	// Token: 0x06001894 RID: 6292 RVA: 0x000A931C File Offset: 0x000A751C
	public void DoShowArrow()
	{
		if (this.isArrowAllowed)
		{
			if (this.arrow == null)
			{
				this.arrow = base.gameObject.AddComponent<BigArrow>();
				this.arrow.arrowAssetPath = this.arrowAssetPath;
				this.arrow.SetArrowType(this.arrowType);
				this.arrow.transform.position = base.gameObject.transform.position;
				this.arrow.SetOffset(this.offset.x, this.offset.y, this.offset.z);
				this.arrow.SetAngle(this.angle);
				this.arrow.SetUIParent(base.gameObject);
				this.arrow.SetCallback(new global::EB.Action(this.OnClickedFromArrow));
			}
		}
		else
		{
			this.DoHideArrow();
		}
	}

	// Token: 0x06001895 RID: 6293 RVA: 0x000A9408 File Offset: 0x000A7608
	public void OnClickedFromArrow()
	{
	}

	// Token: 0x06001896 RID: 6294 RVA: 0x000A940C File Offset: 0x000A760C
	public void Start()
	{
		TutorialManager.Instance.RegisterArrow(this.tutorialId, this);
	}

	// Token: 0x06001897 RID: 6295 RVA: 0x000A9420 File Offset: 0x000A7620
	public void HideArrow()
	{
		this.isArrowActive = false;
		this.DoHideArrow();
	}

	// Token: 0x06001898 RID: 6296 RVA: 0x000A9430 File Offset: 0x000A7630
	public void DoHideArrow()
	{
		global::UnityEngine.Object.Destroy(this.arrow);
	}

	// Token: 0x06001899 RID: 6297 RVA: 0x000A9440 File Offset: 0x000A7640
	public void OnUILayerChange(bool state)
	{
		TutorialManager.Instance.RegisterArrow(this.tutorialId, this);
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x000A9454 File Offset: 0x000A7654
	public void OnDestroy()
	{
		this.HideArrow();
		if (TutorialManager.Instance != null)
		{
			TutorialManager.Instance.UnRegisterArrow(this.tutorialId, this);
		}
	}

	// Token: 0x0600189B RID: 6299 RVA: 0x000A9488 File Offset: 0x000A7688
	public void OnPress(bool down)
	{
		if (down)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, this.tutorialId, typeof(SequenceEvent_OnButtonPressed));
		}
	}

	// Token: 0x0600189C RID: 6300 RVA: 0x000A94AC File Offset: 0x000A76AC
	public void OnClick()
	{
		global::EB.Sequence.Component.Activate(base.gameObject, this.tutorialId, typeof(SequenceEvent_OnButtonClick));
	}

	// Token: 0x04001940 RID: 6464
	public string tutorialId = string.Empty;

	// Token: 0x04001941 RID: 6465
	private BigArrow arrow;

	// Token: 0x04001942 RID: 6466
	public Vector3 offset = Vector3.zero;

	// Token: 0x04001943 RID: 6467
	public float angle;

	// Token: 0x04001944 RID: 6468
	public bool isArrowActive;

	// Token: 0x04001945 RID: 6469
	public bool isArrowAllowed = true;

	// Token: 0x04001946 RID: 6470
	public BigArrow.ArrowType arrowType = BigArrow.ArrowType.UI;

	// Token: 0x04001947 RID: 6471
	public string arrowAssetPath = "UI/BigArrow";
}
