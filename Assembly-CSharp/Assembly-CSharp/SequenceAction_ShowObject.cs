using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000101 RID: 257
[MenuItem(Path = "Actions/Show Object")]
public class SequenceAction_ShowObject : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600065E RID: 1630 RVA: 0x00027304 File Offset: 0x00025504
	[Entry]
	public void ShowObject()
	{
		foreach (string text in this._objects)
		{
			GameObject gameObject = GameObject.Find(text);
			if (gameObject != null)
			{
				if (this.isMeshRenderer)
				{
					if (gameObject.GetComponent<MeshRenderer>() != null)
					{
						gameObject.GetComponent<MeshRenderer>().enabled = this.show;
					}
					else
					{
						global::EB.Debug.LogWarning("Object is missing a renderer! - Sequence Action Show Object", new object[0]);
					}
				}
				else if (gameObject.renderer != null)
				{
					gameObject.renderer.enabled = this.show;
				}
				else
				{
					global::EB.Debug.LogWarning("Object is missing a renderer! - Sequence Action Show Object", new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogWarning("Object is missing! - Sequence Action Show Object", new object[0]);
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x040005E4 RID: 1508
	[Property]
	public string[] _objects = new string[0];

	// Token: 0x040005E5 RID: 1509
	[Property]
	public bool show;

	// Token: 0x040005E6 RID: 1510
	[Property]
	public bool isMeshRenderer;

	// Token: 0x040005E7 RID: 1511
	[Trigger]
	public Trigger Finished = new Trigger();
}
