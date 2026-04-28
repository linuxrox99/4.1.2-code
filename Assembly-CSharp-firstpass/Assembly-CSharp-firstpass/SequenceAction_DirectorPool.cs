using System;
using EB.Director;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B8 RID: 184
[MenuItem(Path = "Actions/Director Pool")]
public class SequenceAction_DirectorPool : EB.Sequence.Runtime.Action
{
	// Token: 0x060005A4 RID: 1444 RVA: 0x0001CCF0 File Offset: 0x0001AEF0
	[Entry]
	public void Populate()
	{
		GameObject gameObject = GameObject.Find("Directors");
		if (gameObject != null)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		gameObject = new GameObject("Directors");
		int num = 0;
		DirectorInformation.LocalToWorldDirectors.Clear();
		foreach (GameObject gameObject2 in this.DirectorData)
		{
			if (gameObject2 != null)
			{
				GameObject gameObject3 = (GameObject)global::UnityEngine.Object.Instantiate(gameObject2);
				gameObject3.transform.parent = gameObject.transform;
				gameObject3.name = gameObject2.name;
				gameObject3.GetComponent<EB.Director.Component>().enabled = false;
				num++;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x0400035B RID: 859
	[Property]
	public GameObject[] DirectorData;

	// Token: 0x0400035C RID: 860
	[Trigger]
	public Trigger Out = new Trigger();
}
