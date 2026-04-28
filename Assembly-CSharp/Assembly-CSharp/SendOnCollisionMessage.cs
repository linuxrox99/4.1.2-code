using System;
using UnityEngine;

// Token: 0x020001BB RID: 443
public class SendOnCollisionMessage : MonoBehaviour
{
	// Token: 0x06000AA2 RID: 2722 RVA: 0x00042518 File Offset: 0x00040718
	private void OnTriggerEnter(Collider collider)
	{
		this.SendCollisionMessage(collider.gameObject);
	}

	// Token: 0x06000AA3 RID: 2723 RVA: 0x00042528 File Offset: 0x00040728
	private void OnCollisionEnter(Collision collision)
	{
		this.SendCollisionMessage(collision.gameObject);
	}

	// Token: 0x06000AA4 RID: 2724 RVA: 0x00042538 File Offset: 0x00040738
	private void SendCollisionMessage(GameObject gameObj)
	{
		if (this._receiver == null || this._methodName.Equals(string.Empty))
		{
			return;
		}
		this._receiver.SendMessage(this._methodName, gameObj);
	}

	// Token: 0x04000A90 RID: 2704
	public GameObject _receiver;

	// Token: 0x04000A91 RID: 2705
	public string _methodName = string.Empty;
}
