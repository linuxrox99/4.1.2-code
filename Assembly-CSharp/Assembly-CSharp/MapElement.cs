using System;
using UnityEngine;

// Token: 0x020001C2 RID: 450
public class MapElement : MonoBehaviour
{
	// Token: 0x06000AC3 RID: 2755 RVA: 0x00042E90 File Offset: 0x00041090
	private void Start()
	{
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x00042E94 File Offset: 0x00041094
	public static string GetTag()
	{
		return "MapElement";
	}

	// Token: 0x170001B2 RID: 434
	// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x00042E9C File Offset: 0x0004109C
	public bool Visible
	{
		get
		{
			return this._visible;
		}
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x00042EA4 File Offset: 0x000410A4
	private void EnableMapElement(string mapid)
	{
		if (mapid == this._mapId)
		{
			this.SetVisibleIcon(true);
		}
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x00042EC0 File Offset: 0x000410C0
	private void DisableMapElement(string mapid)
	{
		if (mapid == this._mapId)
		{
			this.SetVisibleIcon(false);
		}
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x00042EDC File Offset: 0x000410DC
	private void SetVisibleIcon(bool active)
	{
		this._visible = active;
		base.gameObject.GetComponentInChildren<Collider>().enabled = active;
		GameObject gameObject = base.transform.GetChild(0).gameObject;
		NGUITools.SetActiveChildren(gameObject, active);
		MapIcon component = gameObject.GetComponent<MapIcon>();
		if (component != null)
		{
			component.ToggleSubIcons(false);
			component.ToggleNewMissionMessage(false);
		}
	}

	// Token: 0x04000AB4 RID: 2740
	public string _mapId = string.Empty;

	// Token: 0x04000AB5 RID: 2741
	public bool CountsForProgress = true;

	// Token: 0x04000AB6 RID: 2742
	private bool _visible;
}
