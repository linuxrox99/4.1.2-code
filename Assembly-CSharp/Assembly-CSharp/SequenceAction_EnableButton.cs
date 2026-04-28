using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000B5 RID: 181
[MenuItem(Path = "Actions/Enable Button")]
public class SequenceAction_EnableButton : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600055C RID: 1372 RVA: 0x0002207C File Offset: 0x0002027C
	[Entry]
	public void Enable()
	{
		GameObject gameObject = GameObject.Find(this._buttonName);
		if (gameObject == null)
		{
			return;
		}
		if (gameObject.GetComponent<ButtonScript>())
		{
			gameObject.GetComponent<ButtonScript>().SetEnabled(true);
		}
		else if (gameObject.GetComponent<UIButton>())
		{
			gameObject.GetComponent<UIButton>().isEnabled = true;
		}
		else
		{
			foreach (BoxCollider boxCollider in Util.FindAllComponents<BoxCollider>(gameObject))
			{
				boxCollider.enabled = true;
			}
		}
		this.OnEnable.Invoke();
	}

	// Token: 0x0600055D RID: 1373 RVA: 0x00022118 File Offset: 0x00020318
	[Entry]
	public void Disable()
	{
		GameObject gameObject = GameObject.Find(this._buttonName);
		if (gameObject == null)
		{
			return;
		}
		if (gameObject.GetComponent<ButtonScript>())
		{
			gameObject.GetComponent<ButtonScript>().SetEnabled(false);
		}
		else if (gameObject.GetComponent<UIButton>())
		{
			gameObject.GetComponent<UIButton>().isEnabled = false;
		}
		else
		{
			foreach (BoxCollider boxCollider in Util.FindAllComponents<BoxCollider>(gameObject))
			{
				boxCollider.enabled = false;
			}
		}
		this.OnDisable.Invoke();
	}

	// Token: 0x040004F3 RID: 1267
	[Property]
	public string _buttonName = string.Empty;

	// Token: 0x040004F4 RID: 1268
	[Trigger]
	public Trigger OnEnable = new Trigger();

	// Token: 0x040004F5 RID: 1269
	[Trigger]
	public Trigger OnDisable = new Trigger();
}
