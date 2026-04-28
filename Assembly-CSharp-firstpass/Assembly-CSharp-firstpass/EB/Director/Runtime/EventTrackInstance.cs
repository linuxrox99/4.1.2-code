using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000B2 RID: 178
	public class EventTrackInstance : TrackInstance
	{
		// Token: 0x0600058E RID: 1422 RVA: 0x0001C7AC File Offset: 0x0001A9AC
		public override void Update(float frameTime)
		{
			int num = (int)frameTime;
			while (this._lastFrame <= num)
			{
				for (int i = this._lastIndex; i < this._track.frames.Count; i++)
				{
					KeyFrame keyFrame = this._track.frames[i];
					if (keyFrame.frame == this._lastFrame)
					{
						this._parent.FireEvent(keyFrame.StringValue);
						this._lastIndex = i + 1;
					}
					else if (keyFrame.frame > this._lastFrame)
					{
						break;
					}
				}
				this._lastFrame++;
			}
		}

		// Token: 0x0400034C RID: 844
		private int _lastFrame;

		// Token: 0x0400034D RID: 845
		private int _lastIndex;
	}
}
