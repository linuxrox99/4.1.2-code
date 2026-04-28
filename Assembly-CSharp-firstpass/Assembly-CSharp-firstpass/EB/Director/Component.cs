using System;
using System.Collections.Generic;
using EB.Director.Runtime;
using EB.Director.Serialization;
using EB.Sequence.Runtime;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x0200009D RID: 157
	public class Component : MonoBehaviour
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0001A4F4 File Offset: 0x000186F4
		public List<GroupInstance> Instances
		{
			get
			{
				return this._instances;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0001A4FC File Offset: 0x000186FC
		public bool IsPlaying
		{
			get
			{
				return this._playing;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0001A504 File Offset: 0x00018704
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0001A50C File Offset: 0x0001870C
		public float PlayTime
		{
			get
			{
				return this._playTime;
			}
			set
			{
				this._playTime = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0001A518 File Offset: 0x00018718
		public virtual bool IsPaused
		{
			get
			{
				return this._paused;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0001A520 File Offset: 0x00018720
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x0001A528 File Offset: 0x00018728
		public GameObject DirectorCamera { get; set; }

		// Token: 0x0600053C RID: 1340 RVA: 0x0001A534 File Offset: 0x00018734
		public string[] GetEvents()
		{
			List<string> list = new List<string>();
			Group groupByType = this.GetGroupByType(GroupType.Event);
			if (groupByType != null)
			{
				foreach (Track track in groupByType.tracks)
				{
					if (track.type == TrackType.Event)
					{
						foreach (KeyFrame keyFrame in track.frames)
						{
							string stringValue = keyFrame.StringValue;
							if (!list.Contains(stringValue))
							{
								list.Add(stringValue);
							}
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001A628 File Offset: 0x00018828
		public Group GetGroupByType(GroupType type)
		{
			foreach (Group group in this.Groups)
			{
				if (group.type == type)
				{
					return group;
				}
			}
			return null;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001A6A0 File Offset: 0x000188A0
		public GroupInstance GetGroupInstanceById(int id)
		{
			foreach (GroupInstance groupInstance in this._instances)
			{
				if (groupInstance._group.id == id)
				{
					return groupInstance;
				}
			}
			return null;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001A71C File Offset: 0x0001891C
		public Group GetGroupById(int id)
		{
			foreach (Group group in this.Groups)
			{
				if (group.id == id)
				{
					return group;
				}
			}
			return null;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001A794 File Offset: 0x00018994
		public bool AddGroup(Group group)
		{
			if (!Utils.HasGroupInput(group.type) && this.GetGroupByType(group.type) != null)
			{
				return false;
			}
			group.id = this._nextId++;
			this.Groups.Add(group);
			this.Groups.Sort(delegate(Group group1, Group group2)
			{
				if (group1.type == group2.type)
				{
					return group1.id - group2.id;
				}
				return group1.type - group2.type;
			});
			return true;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001A810 File Offset: 0x00018A10
		public void Pause()
		{
			this._paused = true;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0001A81C File Offset: 0x00018A1C
		public void Resume()
		{
			this._paused = false;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001A828 File Offset: 0x00018A28
		public void FireEvent(string eventName)
		{
			Trigger trigger;
			if (this._action != null && this._events.TryGetValue(eventName, out trigger))
			{
				trigger.Invoke();
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0001A85C File Offset: 0x00018A5C
		public void Bind(SequenceAction_Director action)
		{
			this._action = action;
			this._events.Clear();
			string[] events = this.GetEvents();
			action.Events = new Trigger[events.Length];
			for (int i = 0; i < events.Length; i++)
			{
				action.Events[i] = new Trigger();
				this._events[events[i]] = action.Events[i];
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001A8C8 File Offset: 0x00018AC8
		public void Play()
		{
			this._paused = false;
			if (!this._playing)
			{
				this._instances.Clear();
				int num = 0;
				foreach (Group group in this.Groups)
				{
					Variable variable = Variable.Null;
					if (Utils.HasGroupInput(group.type) && this._action != null)
					{
						if (num < this._action.Groups.Length)
						{
							variable = this._action.Groups[num];
						}
						num++;
					}
					GroupInstance groupInstance = new GroupInstance(this, group, variable);
					this._instances.Add(groupInstance);
				}
				if (this._action != null)
				{
					this._action.Started.Invoke();
				}
				this._playTime = 0f;
				this._playRealTime = Time.realtimeSinceStartup;
				this._playing = true;
				this._doStop = false;
				this._inUpdate = false;
				foreach (GroupInstance groupInstance2 in this.Instances)
				{
					foreach (TrackInstance trackInstance in groupInstance2.Tracks)
					{
						if (trackInstance._track.type == TrackType.Transform)
						{
							TransformTrackInstance transformTrackInstance = (TransformTrackInstance)trackInstance;
							transformTrackInstance.Reset();
						}
					}
				}
				this.OnPlay();
				this.UpdateTracks(0f);
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001AAC0 File Offset: 0x00018CC0
		public void Stop()
		{
			this.Stop(true);
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0001AACC File Offset: 0x00018CCC
		public void Stop(bool notify)
		{
			if (this._inUpdate)
			{
				this._doStop = true;
				return;
			}
			if (this._playing)
			{
				this._instances.Clear();
				this._playing = false;
				this._doStop = false;
				this.OnStop();
				if (this._action != null && notify)
				{
					this._action.Stopped.Invoke();
				}
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0001AB38 File Offset: 0x00018D38
		public virtual void OnPlay()
		{
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0001AB3C File Offset: 0x00018D3C
		public virtual void OnStop()
		{
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0001AB40 File Offset: 0x00018D40
		public void LateUpdate()
		{
			float num = Time.realtimeSinceStartup - this._playRealTime;
			this._playRealTime = Time.realtimeSinceStartup;
			num = Mathf.Min(num, 1f);
			this.UpdateTracks(num);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0001AB78 File Offset: 0x00018D78
		public void UpdateTracks(float dT)
		{
			if (this._playing)
			{
				this._playTime += ((!this.IsPaused) ? (dT * this._playSpeed) : 0f);
				bool flag = false;
				if (this._playTime > this.Length)
				{
					this._playTime = this.Length;
					flag = true;
				}
				float num = this._playTime * 15f;
				this._inUpdate = true;
				foreach (GroupInstance groupInstance in this._instances)
				{
					groupInstance.Update(num);
				}
				this._inUpdate = false;
				if (flag || this._doStop)
				{
					this.Stop();
				}
			}
		}

		// Token: 0x040002DC RID: 732
		public const int kFPS = 15;

		// Token: 0x040002DD RID: 733
		public float Length = 10f;

		// Token: 0x040002DE RID: 734
		public int _nextId = 1;

		// Token: 0x040002DF RID: 735
		public List<Group> Groups = new List<Group>();

		// Token: 0x040002E0 RID: 736
		private bool _playing;

		// Token: 0x040002E1 RID: 737
		private bool _paused;

		// Token: 0x040002E2 RID: 738
		private bool _inUpdate;

		// Token: 0x040002E3 RID: 739
		private bool _doStop;

		// Token: 0x040002E4 RID: 740
		private float _playSpeed = 1f;

		// Token: 0x040002E5 RID: 741
		private float _playTime;

		// Token: 0x040002E6 RID: 742
		private float _playRealTime;

		// Token: 0x040002E7 RID: 743
		private SequenceAction_Director _action;

		// Token: 0x040002E8 RID: 744
		private List<GroupInstance> _instances = new List<GroupInstance>();

		// Token: 0x040002E9 RID: 745
		private Dictionary<string, Trigger> _events = new Dictionary<string, Trigger>();
	}
}
