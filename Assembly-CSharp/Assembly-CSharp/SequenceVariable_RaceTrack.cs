using System;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200017C RID: 380
[MenuItem(Path = "Variables/Race Track", VariableType = typeof(SequenceVariable_RaceTrack.RaceTrackInfo))]
public class SequenceVariable_RaceTrack : Variable
{
	// Token: 0x17000101 RID: 257
	// (get) Token: 0x060007A4 RID: 1956 RVA: 0x0002CEA4 File Offset: 0x0002B0A4
	// (set) Token: 0x060007A5 RID: 1957 RVA: 0x0002CEAC File Offset: 0x0002B0AC
	public override object Value
	{
		get
		{
			return this._raceTrackInfo;
		}
		set
		{
			this._raceTrackInfo = (SequenceVariable_RaceTrack.RaceTrackInfo)value;
		}
	}

	// Token: 0x0400077E RID: 1918
	public SequenceVariable_RaceTrack.RaceTrackInfo _raceTrackInfo;

	// Token: 0x0200017D RID: 381
	public class RaceTrackInfo
	{
		// Token: 0x0400077F RID: 1919
		public List<float> _heistGateTimeList = new List<float>();

		// Token: 0x04000780 RID: 1920
		public float _totalTrackLength;

		// Token: 0x04000781 RID: 1921
		public float _totalTrackLengthAI;
	}
}
