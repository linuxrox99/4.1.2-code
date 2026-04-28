using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000AA RID: 170
	public abstract class BlendableTrackInstance : TrackInstance
	{
		// Token: 0x06000569 RID: 1385 RVA: 0x0001B580 File Offset: 0x00019780
		public static float Blend(BlendMode mode, float t)
		{
			switch (mode)
			{
			case BlendMode.Cut:
				t = 0f;
				break;
			case BlendMode.EaseIn:
				t = EZAnimation.sinusOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseOut:
				t = EZAnimation.sinusIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicIn:
				t = EZAnimation.cubicIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicOut:
				t = EZAnimation.cubicOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseOutIn:
				t = EZAnimation.sinusInOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseInOut:
				t = EZAnimation.sinusOutIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicInOut:
				t = EZAnimation.cubicInOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicOutIn:
				t = EZAnimation.cubicOutIn(t, 0f, 1f, 1f);
				break;
			}
			return t;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001B6B4 File Offset: 0x000198B4
		public override void Update(float frameTime)
		{
			int num = (int)frameTime;
			KeyFrame keyFrame = this.LowerEqual(num);
			KeyFrame keyFrame2 = this.Greater(num);
			if (keyFrame != null && keyFrame2 != null)
			{
				float num2 = Mathf.Clamp01((frameTime - (float)keyFrame.frame) / (float)(keyFrame2.frame - keyFrame.frame));
				num2 = BlendableTrackInstance.Blend(keyFrame.mode, num2);
				this.Apply(num2, keyFrame, keyFrame2);
			}
			else if (keyFrame != null)
			{
				this.Apply(0f, keyFrame, keyFrame);
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001B72C File Offset: 0x0001992C
		public KeyFrame LowerEqual(int frameNumber)
		{
			KeyFrame keyFrame = null;
			foreach (KeyFrame keyFrame2 in this._track.frames)
			{
				if (keyFrame2.frame > frameNumber)
				{
					break;
				}
				keyFrame = keyFrame2;
			}
			return keyFrame;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001B7AC File Offset: 0x000199AC
		public KeyFrame Greater(int frameNumber)
		{
			foreach (KeyFrame keyFrame in this._track.frames)
			{
				if (keyFrame.frame > frameNumber)
				{
					return keyFrame;
				}
			}
			return null;
		}

		// Token: 0x0600056D RID: 1389
		public abstract void Apply(float blend, KeyFrame from, KeyFrame to);
	}
}
