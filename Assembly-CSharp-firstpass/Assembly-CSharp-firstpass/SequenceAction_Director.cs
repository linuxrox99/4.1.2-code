using System;
using EB;
using EB.Director;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B7 RID: 183
[MenuItem(Path = "Actions/Director")]
public class SequenceAction_Director : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600059C RID: 1436 RVA: 0x0001CAF0 File Offset: 0x0001ACF0
	public override void Dispose()
	{
		if (this._instance != null)
		{
			this._instance.Stop();
			this._instance.enabled = false;
		}
	}

	// Token: 0x0600059D RID: 1437 RVA: 0x0001CB28 File Offset: 0x0001AD28
	public override void Init()
	{
		GameObject gameObject = GameObject.Find(this.DirectorData.name);
		this._instance = ((!(gameObject != null)) ? null : gameObject.GetComponent<global::EB.Director.Component>());
		if (this._instance == null)
		{
			global::EB.Debug.LogWarning("ERROR: missing director " + this.DirectorData.name + " data on prefab or in pool!", new object[0]);
			global::UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			this._instance.enabled = true;
			global::UnityEngine.Object.DontDestroyOnLoad(this._instance);
			this._instance.Bind(this);
			this._instance.enabled = false;
		}
	}

	// Token: 0x0600059E RID: 1438 RVA: 0x0001CBD4 File Offset: 0x0001ADD4
	public override bool Update()
	{
		return this._instance != null && this._instance.IsPlaying;
	}

	// Token: 0x0600059F RID: 1439 RVA: 0x0001CBF4 File Offset: 0x0001ADF4
	[Entry]
	public void Play()
	{
		if (this._instance != null)
		{
			this._instance.enabled = true;
			global::UnityEngine.Time.timeScale = 1f;
			global::EB.Debug.Log("Playing " + this.DirectorData.name + " from " + base.Parent.name, new object[0]);
			this._instance.Play();
			DirectorInformation.CameraToLerpFrom = this.DirectorData.name;
			this.Activate();
		}
	}

	// Token: 0x060005A0 RID: 1440 RVA: 0x0001CC7C File Offset: 0x0001AE7C
	[Entry]
	public void Pause()
	{
		if (this._instance != null)
		{
			this._instance.Pause();
		}
	}

	// Token: 0x060005A1 RID: 1441 RVA: 0x0001CC9C File Offset: 0x0001AE9C
	[Entry]
	public void Resume()
	{
		if (this._instance != null)
		{
			this._instance.Resume();
		}
	}

	// Token: 0x060005A2 RID: 1442 RVA: 0x0001CCBC File Offset: 0x0001AEBC
	[Entry]
	public void Stop()
	{
		if (this._instance != null)
		{
			this._instance.Stop();
		}
	}

	// Token: 0x04000355 RID: 853
	[Property]
	public GameObject DirectorData;

	// Token: 0x04000356 RID: 854
	[Variable(Show = false)]
	public Variable[] Groups = new Variable[0];

	// Token: 0x04000357 RID: 855
	[Trigger(Show = false)]
	public Trigger[] Events = new Trigger[0];

	// Token: 0x04000358 RID: 856
	private global::EB.Director.Component _instance;

	// Token: 0x04000359 RID: 857
	[Trigger]
	public Trigger Started = new Trigger();

	// Token: 0x0400035A RID: 858
	[Trigger]
	public Trigger Stopped = new Trigger();
}
