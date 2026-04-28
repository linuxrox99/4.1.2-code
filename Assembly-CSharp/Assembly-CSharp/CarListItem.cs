using System;
using EB;
using UnityEngine;

// Token: 0x02000275 RID: 629
public class CarListItem : MonoBehaviour
{
	// Token: 0x170002B7 RID: 695
	// (get) Token: 0x06001107 RID: 4359 RVA: 0x0006583C File Offset: 0x00063A3C
	// (set) Token: 0x06001108 RID: 4360 RVA: 0x00065844 File Offset: 0x00063A44
	public CarListItem.CarListItemData itemData { get; private set; }

	// Token: 0x06001109 RID: 4361 RVA: 0x00065850 File Offset: 0x00063A50
	private void Awake()
	{
		this._carNameLabel = Util.GetObjectExactMatch(base.gameObject, "CarName").GetComponent<UILabel>();
	}

	// Token: 0x0600110A RID: 4362 RVA: 0x00065870 File Offset: 0x00063A70
	public void SetCar(CarListItem.CarListItemData data)
	{
		this.itemData = data;
		this._carNameLabel.text = this.itemData.FriendlyName;
		this._carNameLabel.color = ((!this.itemData.Owned) ? this.NotOwnedColor : this.OwnedColor);
	}

	// Token: 0x040010C7 RID: 4295
	public Color OwnedColor;

	// Token: 0x040010C8 RID: 4296
	public Color NotOwnedColor;

	// Token: 0x040010C9 RID: 4297
	private UILabel _carNameLabel;

	// Token: 0x02000276 RID: 630
	public class CarListItemData
	{
		// Token: 0x0600110B RID: 4363 RVA: 0x000658C8 File Offset: 0x00063AC8
		public CarListItemData(string name, string friendlyName, bool owned)
		{
			this.CarName = name;
			this.FriendlyName = friendlyName;
			this.Owned = owned;
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x000658F0 File Offset: 0x00063AF0
		// (set) Token: 0x0600110D RID: 4365 RVA: 0x000658F8 File Offset: 0x00063AF8
		public string FriendlyName { get; private set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x00065904 File Offset: 0x00063B04
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x0006590C File Offset: 0x00063B0C
		public string CarName { get; private set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x00065918 File Offset: 0x00063B18
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x00065920 File Offset: 0x00063B20
		public bool Owned { get; private set; }
	}
}
