using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200013F RID: 319
[MenuItem(Path = "Conditions/Is Garage Loaded")]
public class SequenceCondition_IsGarageLoaded : Condition
{
	// Token: 0x0600070E RID: 1806 RVA: 0x0002A904 File Offset: 0x00028B04
	public override bool Update()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_GARAGE");
		if (gameObject != null && gameObject.transform.childCount > 0 && gameObject.transform.GetChild(0).gameObject.activeSelf)
		{
			this.GarageLoaded.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.GarageNotLoaded.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x040006BF RID: 1727
	[Trigger(EditorName = "Garage Loaded")]
	public Trigger GarageLoaded = new Trigger();

	// Token: 0x040006C0 RID: 1728
	[Trigger(EditorName = "Garage Not Loaded")]
	public Trigger GarageNotLoaded = new Trigger();

	// Token: 0x040006C1 RID: 1729
	[Property]
	public bool onlyTriggerOnce;
}
