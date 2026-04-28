using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E4 RID: 228
[MenuItem(Path = "Actions/Override PI Display")]
public class SequenceAction_OverridePIDisplay : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000611 RID: 1553 RVA: 0x000254E0 File Offset: 0x000236E0
	[Entry]
	public void In()
	{
		global::EB.Debug.LogWarning("Attempting to override PI Display", new object[0]);
		if (this.OverridePlayerPI)
		{
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			if (gameObject != null)
			{
				GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "PILabel");
				if (objectExactMatch != null)
				{
					UILabel component = objectExactMatch.GetComponent<UILabel>();
					if (component != null)
					{
						component.text = this.PI.ToString();
					}
				}
			}
		}
		if (this.OverrideAIPI)
		{
			GameObject gameObject2 = GameObject.Find("LOCATOR_AI");
			if (gameObject2 != null)
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject2, "PILabel");
				if (objectExactMatch2 != null)
				{
					UILabel component2 = objectExactMatch2.GetComponent<UILabel>();
					if (component2 != null)
					{
						component2.text = this.PI.ToString();
					}
				}
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000582 RID: 1410
	[Property]
	public float PI;

	// Token: 0x04000583 RID: 1411
	[Property]
	public bool OverridePlayerPI;

	// Token: 0x04000584 RID: 1412
	[Property]
	public bool OverrideAIPI;

	// Token: 0x04000585 RID: 1413
	[Trigger]
	public Trigger Out = new Trigger();
}
