using System;
using System.Collections.Generic;

// Token: 0x0200019E RID: 414
public class PauseManager
{
	// Token: 0x060008DC RID: 2268 RVA: 0x00035D14 File Offset: 0x00033F14
	public static void Register(IPausable pausableObject)
	{
		if (!PauseManager._pausableObjects.Contains(pausableObject))
		{
			PauseManager._pausableObjects.Add(pausableObject);
		}
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x00035D34 File Offset: 0x00033F34
	public static void Unregister(IPausable pausableObject)
	{
		if (PauseManager._pausableObjects.Contains(pausableObject))
		{
			PauseManager._pausableObjects.Remove(pausableObject);
		}
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x00035D54 File Offset: 0x00033F54
	public static void PauseAll()
	{
		DirectorInformation.Paused = true;
		foreach (IPausable pausable in PauseManager._pausableObjects)
		{
			pausable.Pause();
		}
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x00035DC0 File Offset: 0x00033FC0
	public static void ResumeAll()
	{
		DirectorInformation.Paused = false;
		foreach (IPausable pausable in PauseManager._pausableObjects)
		{
			pausable.Resume();
		}
	}

	// Token: 0x04000880 RID: 2176
	public static List<IPausable> _pausableObjects = new List<IPausable>();
}
