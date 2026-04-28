using System;
using UnityEngine;

// Token: 0x02000285 RID: 645
[ExecuteInEditMode]
[RequireComponent(typeof(UIWidget))]
public class AnimatedColor : MonoBehaviour
{
	// Token: 0x0600133C RID: 4924 RVA: 0x000553D4 File Offset: 0x000535D4
	private void Awake()
	{
		this.mLabel = base.GetComponent<UILabel>();
	}

	// Token: 0x0600133D RID: 4925 RVA: 0x000553E4 File Offset: 0x000535E4
	private void Update()
	{
		this.mLabel.color = this.color;
	}

	// Token: 0x04000B5E RID: 2910
	public Color color = Color.white;

	// Token: 0x04000B5F RID: 2911
	private UILabel mLabel;
}
