using System;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001B9 RID: 441
public class DriftLight : MonoBehaviour
{
	// Token: 0x06000A9D RID: 2717 RVA: 0x00042440 File Offset: 0x00040640
	private void Start()
	{
		this._thisSprite = base.gameObject.GetComponent<UISprite>();
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x00042460 File Offset: 0x00040660
	private void OnTriggerEnter(Collider col)
	{
		if (col.tag == "Player")
		{
			EB.Sequence.Component.Activate(base.gameObject, this.lightNumber.ToString(), typeof(SequenceEvent_DriftLightsMessage));
		}
	}

	// Token: 0x04000A8D RID: 2701
	private UISprite _thisSprite;

	// Token: 0x04000A8E RID: 2702
	public Color _onColor;

	// Token: 0x04000A8F RID: 2703
	public int lightNumber;
}
