using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000155 RID: 341
public class SparxAppiraterManager : MonoBehaviour
{
	// Token: 0x1700013E RID: 318
	// (get) Token: 0x060009ED RID: 2541 RVA: 0x0002E368 File Offset: 0x0002C568
	// (set) Token: 0x060009EE RID: 2542 RVA: 0x0002E370 File Offset: 0x0002C570
	public AppiraterListener Listener { get; set; }

	// Token: 0x060009EF RID: 2543 RVA: 0x0002E37C File Offset: 0x0002C57C
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x060009F0 RID: 2544 RVA: 0x0002E38C File Offset: 0x0002C58C
	private void OnDisplay(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnDisplay();
		}
	}

	// Token: 0x060009F1 RID: 2545 RVA: 0x0002E3A4 File Offset: 0x0002C5A4
	private void OnDeclined(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnDeclined();
		}
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x0002E3BC File Offset: 0x0002C5BC
	private void OnRated(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnRated();
		}
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x0002E3D4 File Offset: 0x0002C5D4
	private void OnRemind(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnRemind();
		}
	}
}
