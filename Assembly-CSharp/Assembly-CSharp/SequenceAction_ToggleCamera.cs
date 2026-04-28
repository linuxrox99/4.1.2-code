using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200010E RID: 270
[MenuItem(Path = "Actions/Toggle Camera")]
public class SequenceAction_ToggleCamera : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000682 RID: 1666 RVA: 0x00028080 File Offset: 0x00026280
	[Entry]
	public void Enable()
	{
		this.ToggleCamera(true);
		this.Out.Invoke();
	}

	// Token: 0x06000683 RID: 1667 RVA: 0x00028094 File Offset: 0x00026294
	[Entry]
	public void Disable()
	{
		this.ToggleCamera(false);
		this.Out.Invoke();
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x000280A8 File Offset: 0x000262A8
	private void ToggleCamera(bool enable)
	{
		if (this._camera == null)
		{
			this._camera = GameObject.Find(this.CameraObjectName);
		}
		if (this._camera == null)
		{
			global::EB.Debug.LogError("Camera couldn't be found: " + this.CameraObjectName, new object[0]);
		}
		else
		{
			this._camera.camera.enabled = enable;
		}
	}

	// Token: 0x04000617 RID: 1559
	[Property]
	public string CameraObjectName;

	// Token: 0x04000618 RID: 1560
	private GameObject _camera;

	// Token: 0x04000619 RID: 1561
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
