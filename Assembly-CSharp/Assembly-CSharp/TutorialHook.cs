using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000319 RID: 793
public class TutorialHook : MonoBehaviour
{
	// Token: 0x0600186E RID: 6254 RVA: 0x000A7B08 File Offset: 0x000A5D08
	private void EnableButton(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			if (param.toggleCollidersRecursively)
			{
				foreach (Collider collider in Util.FindAllComponents<Collider>(base.gameObject))
				{
					collider.enabled = true;
				}
			}
			else if (base.collider != null)
			{
				base.collider.enabled = true;
			}
			bool flag = this._savedAlphas.Count > 0;
			int num = 0;
			UIWidget[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				if (uiwidget is UILabel)
				{
					uiwidget.enabled = true;
				}
				uiwidget.alpha = ((!flag) ? 1f : this._savedAlphas[num]);
				num++;
			}
			this._savedAlphas.Clear();
		}
	}

	// Token: 0x0600186F RID: 6255 RVA: 0x000A7C10 File Offset: 0x000A5E10
	private void DisableButton(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			bool flag = this._savedAlphas.Count == 0;
			if (param.toggleCollidersRecursively)
			{
				foreach (Collider collider in Util.FindAllComponents<Collider>(base.gameObject))
				{
					collider.enabled = false;
				}
			}
			else if (base.collider != null)
			{
				base.collider.enabled = false;
			}
			UIWidget[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				if (flag)
				{
					this._savedAlphas.Add(uiwidget.alpha);
				}
				uiwidget.alpha *= param.alpha;
			}
		}
	}

	// Token: 0x06001870 RID: 6256 RVA: 0x000A7CF8 File Offset: 0x000A5EF8
	private void TutorialHookEnableGlow(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "glow");
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, true);
			}
			else
			{
				global::EB.Debug.Log("Unable to find glow object in " + base.name, new object[0]);
			}
		}
	}

	// Token: 0x06001871 RID: 6257 RVA: 0x000A7D60 File Offset: 0x000A5F60
	private void TutorialHookDisableGlow(TutorialHook.Parameters param)
	{
		if (param.tutorialId == this._tutorialId)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "glow");
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, false);
			}
			else
			{
				global::EB.Debug.Log("Unable to find glow object in " + base.name, new object[0]);
			}
		}
	}

	// Token: 0x04001901 RID: 6401
	public string _tutorialId;

	// Token: 0x04001902 RID: 6402
	private List<float> _savedAlphas = new List<float>();

	// Token: 0x0200031A RID: 794
	public class Parameters
	{
		// Token: 0x04001903 RID: 6403
		public string tutorialId;

		// Token: 0x04001904 RID: 6404
		public float alpha;

		// Token: 0x04001905 RID: 6405
		public bool toggleCollidersRecursively;
	}
}
