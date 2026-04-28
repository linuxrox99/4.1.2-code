using System;
using UnityEngine;

namespace Kabam
{
	// Token: 0x020001E4 RID: 484
	public class KabamSODABomb : MonoBehaviour
	{
		// Token: 0x06000F08 RID: 3848 RVA: 0x0003E4DC File Offset: 0x0003C6DC
		protected virtual void Update()
		{
			this.SODACheckForClick();
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x0003E4E4 File Offset: 0x0003C6E4
		protected virtual void SODACheckForClick()
		{
			Vector3? vector = null;
			if (Input.touchCount == 1)
			{
				vector = new Vector3?(Input.touches[0].position);
			}
			else if (Input.GetMouseButtonDown(0))
			{
				vector = new Vector3?(Input.mousePosition);
			}
			if (vector != null)
			{
				if (base.gameObject.guiTexture != null)
				{
					GUILayer component = Camera.main.GetComponent<GUILayer>();
					if (component.HitTest(vector.Value) == base.gameObject.guiTexture)
					{
						Debug.Log("Kabam SODA GUI Texture Clicked");
						base.SendMessageUpwards("SODAStartGUI");
					}
				}
				else
				{
					Ray ray = Camera.main.ScreenPointToRay(vector.Value);
					RaycastHit raycastHit;
					if (Physics.Raycast(ray, out raycastHit) && raycastHit.collider != null && raycastHit.collider.gameObject == base.gameObject)
					{
						Debug.Log("Kabam SODA Scene Object Clicked");
						base.SendMessageUpwards("SODAStartGUI");
					}
				}
			}
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x0003E608 File Offset: 0x0003C808
		public virtual void SODAOnVisibilityChange(bool visible)
		{
			Debug.Log("KabamSODABomb Visibility Change: " + visible);
			if (base.gameObject.renderer != null)
			{
				base.gameObject.renderer.enabled = visible;
			}
			if (base.gameObject.guiTexture != null)
			{
				base.gameObject.guiTexture.enabled = visible;
			}
		}
	}
}
