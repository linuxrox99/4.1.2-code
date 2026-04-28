using System;
using UnityEngine;

// Token: 0x0200027C RID: 636
[AddComponentMenu("NGUI/Internal/Event Listener")]
public class UIEventListener : MonoBehaviour
{
	// Token: 0x060012E6 RID: 4838 RVA: 0x00053D20 File Offset: 0x00051F20
	private void OnSubmit()
	{
		if (this.onSubmit != null)
		{
			this.onSubmit(base.gameObject);
		}
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x00053D40 File Offset: 0x00051F40
	private void OnClick()
	{
		if (this.onClick != null)
		{
			this.onClick(base.gameObject);
		}
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x00053D60 File Offset: 0x00051F60
	private void OnDoubleClick()
	{
		if (this.onDoubleClick != null)
		{
			this.onDoubleClick(base.gameObject);
		}
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x00053D80 File Offset: 0x00051F80
	private void OnHover(bool isOver)
	{
		if (this.onHover != null)
		{
			this.onHover(base.gameObject, isOver);
		}
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x00053DA0 File Offset: 0x00051FA0
	private void OnPress(bool isPressed)
	{
		if (this.onPress != null)
		{
			this.onPress(base.gameObject, isPressed);
		}
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x00053DC0 File Offset: 0x00051FC0
	private void OnSelect(bool selected)
	{
		if (this.onSelect != null)
		{
			this.onSelect(base.gameObject, selected);
		}
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x00053DE0 File Offset: 0x00051FE0
	private void OnScroll(float delta)
	{
		if (this.onScroll != null)
		{
			this.onScroll(base.gameObject, delta);
		}
	}

	// Token: 0x060012ED RID: 4845 RVA: 0x00053E00 File Offset: 0x00052000
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag != null)
		{
			this.onDrag(base.gameObject, delta);
		}
	}

	// Token: 0x060012EE RID: 4846 RVA: 0x00053E20 File Offset: 0x00052020
	private void OnDrop(GameObject go)
	{
		if (this.onDrop != null)
		{
			this.onDrop(base.gameObject, go);
		}
	}

	// Token: 0x060012EF RID: 4847 RVA: 0x00053E40 File Offset: 0x00052040
	private void OnInput(string text)
	{
		if (this.onInput != null)
		{
			this.onInput(base.gameObject, text);
		}
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x00053E60 File Offset: 0x00052060
	private void OnKey(KeyCode key)
	{
		if (this.onKey != null)
		{
			this.onKey(base.gameObject, key);
		}
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x00053E80 File Offset: 0x00052080
	public static UIEventListener Get(GameObject go)
	{
		UIEventListener uieventListener = go.GetComponent<UIEventListener>();
		if (uieventListener == null)
		{
			uieventListener = go.AddComponent<UIEventListener>();
		}
		return uieventListener;
	}

	// Token: 0x04000B18 RID: 2840
	public object parameter;

	// Token: 0x04000B19 RID: 2841
	public UIEventListener.VoidDelegate onSubmit;

	// Token: 0x04000B1A RID: 2842
	public UIEventListener.VoidDelegate onClick;

	// Token: 0x04000B1B RID: 2843
	public UIEventListener.VoidDelegate onDoubleClick;

	// Token: 0x04000B1C RID: 2844
	public UIEventListener.BoolDelegate onHover;

	// Token: 0x04000B1D RID: 2845
	public UIEventListener.BoolDelegate onPress;

	// Token: 0x04000B1E RID: 2846
	public UIEventListener.BoolDelegate onSelect;

	// Token: 0x04000B1F RID: 2847
	public UIEventListener.FloatDelegate onScroll;

	// Token: 0x04000B20 RID: 2848
	public UIEventListener.VectorDelegate onDrag;

	// Token: 0x04000B21 RID: 2849
	public UIEventListener.ObjectDelegate onDrop;

	// Token: 0x04000B22 RID: 2850
	public UIEventListener.StringDelegate onInput;

	// Token: 0x04000B23 RID: 2851
	public UIEventListener.KeyCodeDelegate onKey;

	// Token: 0x02000342 RID: 834
	// (Invoke) Token: 0x0600181E RID: 6174
	public delegate void VoidDelegate(GameObject go);

	// Token: 0x02000343 RID: 835
	// (Invoke) Token: 0x06001822 RID: 6178
	public delegate void BoolDelegate(GameObject go, bool state);

	// Token: 0x02000344 RID: 836
	// (Invoke) Token: 0x06001826 RID: 6182
	public delegate void FloatDelegate(GameObject go, float delta);

	// Token: 0x02000345 RID: 837
	// (Invoke) Token: 0x0600182A RID: 6186
	public delegate void VectorDelegate(GameObject go, Vector2 delta);

	// Token: 0x02000346 RID: 838
	// (Invoke) Token: 0x0600182E RID: 6190
	public delegate void StringDelegate(GameObject go, string text);

	// Token: 0x02000347 RID: 839
	// (Invoke) Token: 0x06001832 RID: 6194
	public delegate void ObjectDelegate(GameObject go, GameObject draggedObject);

	// Token: 0x02000348 RID: 840
	// (Invoke) Token: 0x06001836 RID: 6198
	public delegate void KeyCodeDelegate(GameObject go, KeyCode key);
}
