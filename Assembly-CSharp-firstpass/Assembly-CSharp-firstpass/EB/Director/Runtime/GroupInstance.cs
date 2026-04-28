using System;
using System.Collections.Generic;
using EB.Director.Serialization;
using EB.Sequence.Runtime;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000A9 RID: 169
	public class GroupInstance
	{
		// Token: 0x06000564 RID: 1380 RVA: 0x0001B284 File Offset: 0x00019484
		public GroupInstance(Component parent, Group group, Variable variable)
		{
			this._group = group;
			GroupType type = this._group.type;
			if (type != GroupType.ImageEffect)
			{
				object value = variable.Value;
				if (value != null && value is GameObject)
				{
					this._target = (GameObject)value;
				}
				else
				{
					this._target = GameObject.Find(group.targetName);
					if (!(this._target == null) || this._group.type != GroupType.Event)
					{
					}
				}
			}
			else
			{
				this._target = parent.DirectorCamera;
				if (Application.platform == RuntimePlatform.OSXWebPlayer)
				{
					return;
				}
			}
			foreach (Track track in this._group.tracks)
			{
				TrackInstance trackInstance = null;
				switch (track.type)
				{
				case TrackType.Transform:
					trackInstance = new TransformTrackInstance();
					break;
				case TrackType.FOV:
					trackInstance = new FOVTrackInstance();
					break;
				case TrackType.Event:
					trackInstance = new EventTrackInstance();
					break;
				case TrackType.Director:
					trackInstance = new DirectorTrackInstance();
					break;
				case TrackType.TimeScale:
					trackInstance = new TimeScaleTrackInstance();
					break;
				case TrackType.EnableComponent:
					trackInstance = new EnableComponentTrackInstance();
					break;
				case TrackType.Variable:
					trackInstance = new ComponentVariableTrackInstance();
					break;
				case TrackType.OrthographicSize:
					trackInstance = new OrthographicSizeTrackInstance();
					break;
				case TrackType.CameraShake:
					trackInstance = new CameraShakeInstance();
					break;
				case TrackType.Far:
					trackInstance = new FarTrackInstance();
					break;
				}
				if (trackInstance != null)
				{
					trackInstance._track = track;
					trackInstance._group = this._group;
					trackInstance._target = this._target;
					trackInstance._parent = parent;
					trackInstance.SaveState();
					this._tracks.Add(trackInstance);
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0001B488 File Offset: 0x00019688
		public List<TrackInstance> Tracks
		{
			get
			{
				return this._tracks;
			}
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001B490 File Offset: 0x00019690
		public void Update(float frameTime)
		{
			foreach (TrackInstance trackInstance in this._tracks)
			{
				trackInstance.Update(frameTime);
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0001B4F8 File Offset: 0x000196F8
		public void Restore()
		{
			foreach (TrackInstance trackInstance in this._tracks)
			{
				if (trackInstance._track.restoreState || !Application.isPlaying)
				{
					trackInstance.RestoreState();
				}
			}
		}

		// Token: 0x04000336 RID: 822
		public readonly Group _group;

		// Token: 0x04000337 RID: 823
		public readonly GameObject _target;

		// Token: 0x04000338 RID: 824
		private List<TrackInstance> _tracks = new List<TrackInstance>();
	}
}
