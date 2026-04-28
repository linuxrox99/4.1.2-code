using System;
using System.Collections;

namespace EB.Sequence.Runtime
{
	// Token: 0x0200010A RID: 266
	public class EventList : ArrayList
	{
		// Token: 0x0600078A RID: 1930 RVA: 0x00025E48 File Offset: 0x00024048
		public void Add(Event e)
		{
			this._dirty = true;
			base.Add(e);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00025E5C File Offset: 0x0002405C
		public void Remove(Event e)
		{
			base.Remove(e);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00025E68 File Offset: 0x00024068
		public void Check()
		{
			if (this._dirty)
			{
				this._dirty = false;
				base.Sort(EventList._compare);
			}
		}

		// Token: 0x040004C4 RID: 1220
		private bool _dirty;

		// Token: 0x040004C5 RID: 1221
		private static EventList.EventCompare _compare = new EventList.EventCompare();

		// Token: 0x0200010B RID: 267
		private class EventCompare : IComparer
		{
			// Token: 0x0600078E RID: 1934 RVA: 0x00025E90 File Offset: 0x00024090
			public int Compare(object e1, object e2)
			{
				return ((Event)e2).Priority - ((Event)e1).Priority;
			}
		}
	}
}
