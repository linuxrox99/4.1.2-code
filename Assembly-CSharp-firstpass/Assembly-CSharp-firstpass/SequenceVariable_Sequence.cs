using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000103 RID: 259
[MenuItem(Path = "Variables/Sequence", VariableType = typeof(GameObject))]
public class SequenceVariable_Sequence : Variable
{
	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x06000766 RID: 1894 RVA: 0x00025C0C File Offset: 0x00023E0C
	// (set) Token: 0x06000767 RID: 1895 RVA: 0x00025C70 File Offset: 0x00023E70
	public override object Value
	{
		get
		{
			if (this.sequenceObject == null)
			{
				this.sequenceObject = GameObject.Find(this.SequenceId);
				if (this.sequenceObject == null)
				{
					global::EB.Debug.Log("SEQUENCEVARIABLE_SEQUENCE ERROR - CANNOT FIND SEQUENCE " + this.SequenceId, new object[0]);
					return null;
				}
			}
			return this.sequenceObject;
		}
		set
		{
			this.sequenceObject = (GameObject)value;
			this.SequenceId = this.sequenceObject.name;
		}
	}

	// Token: 0x040004B8 RID: 1208
	[Property(Hint = "Sequence", NonEditable = true)]
	public string SequenceId = string.Empty;

	// Token: 0x040004B9 RID: 1209
	private GameObject sequenceObject;
}
