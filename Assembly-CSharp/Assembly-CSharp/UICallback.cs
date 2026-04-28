using System;
using UnityEngine;

// Token: 0x0200035B RID: 859
[AddComponentMenu("NGUI/UICallback")]
[RequireComponent(typeof(Collider))]
public class UICallback : MonoBehaviour
{
	// Token: 0x06001A76 RID: 6774 RVA: 0x000B55CC File Offset: 0x000B37CC
	private void OnClick()
	{
		if (this.Target != null)
		{
			this.Target.SendMessage(this.Method, base.gameObject, SendMessageOptions.RequireReceiver);
		}
		else
		{
			base.gameObject.SendMessage(this.Method, base.gameObject, SendMessageOptions.RequireReceiver);
		}
	}

	// Token: 0x04001B53 RID: 6995
	public MonoBehaviour Target;

	// Token: 0x04001B54 RID: 6996
	public string Method;
}
