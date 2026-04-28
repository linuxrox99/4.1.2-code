using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200017A RID: 378
[MenuItem(Path = "Variables/Player Stat", VariableType = typeof(float))]
public class SequenceVariable_PlayerStat : Variable
{
	// Token: 0x170000FF RID: 255
	// (get) Token: 0x0600079F RID: 1951 RVA: 0x0002CE2C File Offset: 0x0002B02C
	public override object Value
	{
		get
		{
			if (StatManager.Instance != null)
			{
				return StatManager.Instance.GetStat((StatManager.STAT_TYPE)this._statType);
			}
			return null;
		}
	}

	// Token: 0x0400077D RID: 1917
	[Property(MapTo = typeof(StatManager.STAT_TYPE))]
	public int _statType = 2;
}
