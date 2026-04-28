using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000151 RID: 337
[MenuItem(Path = "Conditions/Language Selected")]
public class SequenceCondition_LanguageSelected : Condition
{
	// Token: 0x06000739 RID: 1849 RVA: 0x0002B6FC File Offset: 0x000298FC
	public override bool Update()
	{
		if (Profile.Instance.Language == Language.Unknown)
		{
			this.LanguageNotSelected.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.LanguageSelected.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000704 RID: 1796
	[Trigger(EditorName = "Language Selected")]
	public Trigger LanguageSelected = new Trigger();

	// Token: 0x04000705 RID: 1797
	[Trigger(EditorName = "Language Not Selected")]
	public Trigger LanguageNotSelected = new Trigger();

	// Token: 0x04000706 RID: 1798
	[Property]
	public bool onlyTriggerOnce;
}
