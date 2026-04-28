using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000122 RID: 290
[MenuItem(Path = "Actions/Turn Off Car Extras")]
public class SequenceAction_TurnOffCarExtras : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060006C5 RID: 1733 RVA: 0x000297F0 File Offset: 0x000279F0
	[Entry]
	public void TurnOff()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			if (this._disableHeadlights)
			{
				GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Headlight");
				if (objectExactMatch != null)
				{
					objectExactMatch.SetActive(false);
				}
			}
			if (this._disableShadow)
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "Shadow");
				if (objectExactMatch2 != null)
				{
					objectExactMatch2.SetActive(false);
				}
			}
			if (this._disableUnderglow)
			{
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject, "Underglow");
				if (objectExactMatch3 != null)
				{
					objectExactMatch3.SetActive(false);
				}
			}
		}
	}

	// Token: 0x04000668 RID: 1640
	[Property]
	public bool _disableHeadlights;

	// Token: 0x04000669 RID: 1641
	[Property]
	public bool _disableShadow;

	// Token: 0x0400066A RID: 1642
	[Property]
	public bool _disableUnderglow;
}
