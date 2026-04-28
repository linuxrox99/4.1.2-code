using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F4 RID: 244
[MenuItem(Path = "Actions/Set Camera Far")]
public class SequenceAction_SetCameraFar : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000641 RID: 1601 RVA: 0x00026CC4 File Offset: 0x00024EC4
	[Entry]
	public void SetCameraFar()
	{
		if (this._cameraName != null)
		{
			GameObject gameObject = GameObject.Find(this._cameraName);
			if (gameObject != null)
			{
				Camera camera = gameObject.camera;
				if (camera != null)
				{
					camera.far = this._farValue;
				}
				else
				{
					global::EB.Debug.LogWarning("NO CAMERA FOUND ON OBJECT: " + this._cameraName, new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogWarning("CANNOT FIND OBJECT: " + this._cameraName, new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogWarning("PLEASE ENTER CAMERA NAME ON SEQUENCEACTION_SETCAMERAFAR", new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x040005C4 RID: 1476
	[Property]
	public string _cameraName = string.Empty;

	// Token: 0x040005C5 RID: 1477
	[Property]
	public float _farValue = 150f;

	// Token: 0x040005C6 RID: 1478
	[Trigger]
	public Trigger Finished = new Trigger();
}
