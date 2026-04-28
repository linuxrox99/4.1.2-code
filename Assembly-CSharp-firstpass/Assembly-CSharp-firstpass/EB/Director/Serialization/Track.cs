using System;
using System.Collections.Generic;

namespace EB.Director.Serialization
{
	// Token: 0x020000BA RID: 186
	[Serializable]
	public class Track
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0001D388 File Offset: 0x0001B588
		public string name
		{
			get
			{
				return this.type.ToString();
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001D39C File Offset: 0x0001B59C
		public void Add(KeyFrame kf)
		{
			this.frames.RemoveAll((KeyFrame kf1) => kf1.frame == kf.frame);
			this.frames.Add(kf);
			this.Sort();
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001D3E8 File Offset: 0x0001B5E8
		public void Rmv(KeyFrame kf)
		{
			this.frames.Remove(kf);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001D3F8 File Offset: 0x0001B5F8
		public void Sort()
		{
			this.frames.Sort((KeyFrame kf1, KeyFrame fk2) => kf1.frame - fk2.frame);
		}

		// Token: 0x04000361 RID: 865
		public bool restoreState = true;

		// Token: 0x04000362 RID: 866
		public TrackType type;

		// Token: 0x04000363 RID: 867
		public SpaceType space;

		// Token: 0x04000364 RID: 868
		public List<KeyFrame> frames = new List<KeyFrame>();

		// Token: 0x04000365 RID: 869
		public string target = string.Empty;
	}
}
