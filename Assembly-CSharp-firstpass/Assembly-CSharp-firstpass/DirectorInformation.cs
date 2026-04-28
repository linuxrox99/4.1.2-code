using System;
using System.Collections.Generic;
using EB.Director;
using UnityEngine;

// Token: 0x020000A6 RID: 166
public class DirectorInformation : MonoBehaviour
{
	// Token: 0x0400031F RID: 799
	public static bool Paused = false;

	// Token: 0x04000320 RID: 800
	public static string CameraToLerpFrom;

	// Token: 0x04000321 RID: 801
	public static Vector3 LastPosition = Vector3.zero;

	// Token: 0x04000322 RID: 802
	public static Quaternion LastRotation = Quaternion.identity;

	// Token: 0x04000323 RID: 803
	public static float LastFOV = 45f;

	// Token: 0x04000324 RID: 804
	public static float LastTimeScale = 1f;

	// Token: 0x04000325 RID: 805
	public static bool ACameraIsLerping = false;

	// Token: 0x04000326 RID: 806
	public static List<EB.Director.Component> LocalToWorldDirectors = new List<EB.Director.Component>();

	// Token: 0x04000327 RID: 807
	public static bool LerpToNextCamera = false;

	// Token: 0x04000328 RID: 808
	public static float LerpTime = 1f;

	// Token: 0x04000329 RID: 809
	public static float LerpProgress = 0f;

	// Token: 0x0400032A RID: 810
	public static DirectorInformation.RaceState CurrentRaceState = DirectorInformation.RaceState.NECK_WINNING;

	// Token: 0x020000A7 RID: 167
	public enum RaceState
	{
		// Token: 0x0400032C RID: 812
		REALLY_WINNING,
		// Token: 0x0400032D RID: 813
		WINNING,
		// Token: 0x0400032E RID: 814
		NECK_WINNING,
		// Token: 0x0400032F RID: 815
		NECK_LOSING,
		// Token: 0x04000330 RID: 816
		LOSING,
		// Token: 0x04000331 RID: 817
		REALLY_LOSING
	}
}
