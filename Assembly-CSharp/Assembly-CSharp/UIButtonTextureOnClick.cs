using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x0200035A RID: 858
public class UIButtonTextureOnClick : MonoBehaviour
{
	// Token: 0x1400000C RID: 12
	// (add) Token: 0x06001A70 RID: 6768 RVA: 0x000B53AC File Offset: 0x000B35AC
	// (remove) Token: 0x06001A71 RID: 6769 RVA: 0x000B53E0 File Offset: 0x000B35E0
	public event UIButtonTextureOnClick.buttonEventHandler onButtonClick
	{
		add
		{
			if (this._onButtonClick.IndexOf(value) < 0)
			{
				global::EB.Debug.Log("Adding a button event handler", new object[0]);
				this._onButtonClick.Add(value);
			}
		}
		remove
		{
			this._onButtonClick.Remove(value);
		}
	}

	// Token: 0x06001A72 RID: 6770 RVA: 0x000B53F0 File Offset: 0x000B35F0
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Background");
		if (objectExactMatch != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(objectExactMatch);
			uieventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener.onPress, new UIEventListener.BoolDelegate(this.ButtonPress));
			UIEventListener uieventListener2 = UIEventListener.Get(objectExactMatch);
			uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.ButtonClick));
		}
		if (this.TextureOnClick != null)
		{
			NGUITools.SetActive(this.TextureOnClick, false);
		}
		else
		{
			global::EB.Debug.LogError("Unable to add UIEventListener to TextureOnClick " + base.name, new object[] { this });
		}
	}

	// Token: 0x06001A73 RID: 6771 RVA: 0x000B54AC File Offset: 0x000B36AC
	private void ButtonPress(GameObject go, bool isPressed)
	{
		if (this.TextureOnClick != null)
		{
			NGUITools.SetActive(this.TextureOnClick, isPressed);
		}
	}

	// Token: 0x06001A74 RID: 6772 RVA: 0x000B54CC File Offset: 0x000B36CC
	private void ButtonClick(GameObject go)
	{
		AudioEmitter component = base.GetComponent<AudioEmitter>();
		if (component != null)
		{
			component.Play();
		}
		ArrayList arrayList = new ArrayList();
		foreach (object obj in this._onButtonClick)
		{
			arrayList.Add(obj);
		}
		foreach (object obj2 in arrayList)
		{
			UIButtonTextureOnClick.buttonEventHandler buttonEventHandler = (UIButtonTextureOnClick.buttonEventHandler)obj2;
			buttonEventHandler(base.gameObject);
		}
	}

	// Token: 0x04001B51 RID: 6993
	public GameObject TextureOnClick;

	// Token: 0x04001B52 RID: 6994
	private ArrayList _onButtonClick = new ArrayList();

	// Token: 0x02000367 RID: 871
	// (Invoke) Token: 0x06001AC0 RID: 6848
	public delegate void buttonEventHandler(GameObject go);
}
