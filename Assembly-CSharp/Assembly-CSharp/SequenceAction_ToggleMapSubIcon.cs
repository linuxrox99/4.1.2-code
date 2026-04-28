using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000115 RID: 277
[MenuItem(Path = "Actions/Set tutorial drift Sub-Icon")]
public class SequenceAction_ToggleMapSubIcon : EB.Sequence.Runtime.Action
{
	// Token: 0x06000699 RID: 1689 RVA: 0x000285D8 File Offset: 0x000267D8
	[Entry]
	public void Toggle()
	{
		foreach (MapIcon mapIcon in MapManager.Instance.GetComponentsInChildren<MapIcon>())
		{
			if (mapIcon.Parent._mapId == this._mapID)
			{
				this._icon = mapIcon.GetComponent<MapIcon>();
			}
		}
		if (this._icon != null && this._icon._isCollapsible)
		{
			UICameraController.Instance.SetMapFocus(this._icon.Parent.transform, true);
			this._icon.Select(true);
			this._icon.SetSubIconEnabled((RaceDB.RACE_TYPE)this._raceType, this._disableOthers);
		}
		this.Out.Invoke();
	}

	// Token: 0x04000625 RID: 1573
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();

	// Token: 0x04000626 RID: 1574
	[Property]
	public string _mapID = string.Empty;

	// Token: 0x04000627 RID: 1575
	[Property]
	public bool _enable;

	// Token: 0x04000628 RID: 1576
	[Property]
	public bool _disableOthers = true;

	// Token: 0x04000629 RID: 1577
	[Property(MapTo = typeof(RaceDB.RACE_TYPE))]
	public int _raceType;

	// Token: 0x0400062A RID: 1578
	private MapIcon _icon;
}
