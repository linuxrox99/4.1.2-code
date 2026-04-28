using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002A5 RID: 677
public class IntroVideoUI : MonoBehaviour
{
	// Token: 0x0600130F RID: 4879 RVA: 0x00074808 File Offset: 0x00072A08
	public void PlayVideo()
	{
		if (Hub.Instance.State == HubState.Connected && Setup.Instance.IntroVideoStatus == IntroVideoUI.INTRO_VIDEO_STATUS.NOT_PLAYED && (ScreenManager.Instance.GetActiveScreen() == null || !ScreenManager.Instance.GetActiveScreen().ToString().StartsWith("LoadingUI")))
		{
			Setup.Instance.IntroVideoStatus = IntroVideoUI.INTRO_VIDEO_STATUS.PLAYING;
			MoviePlayer.Instance.Play("FTE_video", SafeAction.Wrap(this, delegate
			{
				Setup.Instance.IntroVideoStatus = IntroVideoUI.INTRO_VIDEO_STATUS.PLAYED;
				global::EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
				AudioControl.EnableJukebox(true);
			}));
		}
		else
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x020002A6 RID: 678
	public enum INTRO_VIDEO_STATUS
	{
		// Token: 0x040012FD RID: 4861
		NOT_PLAYED,
		// Token: 0x040012FE RID: 4862
		PLAYING,
		// Token: 0x040012FF RID: 4863
		PLAYED
	}
}
