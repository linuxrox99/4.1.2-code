using System;
using UnityEngine;

// Token: 0x0200022A RID: 554
[AddComponentMenu("NGUI/Examples/Chat Input")]
[RequireComponent(typeof(UIInput))]
public class ChatInput : MonoBehaviour
{
	// Token: 0x060010F9 RID: 4345 RVA: 0x00047274 File Offset: 0x00045474
	private void Start()
	{
		this.mInput = base.GetComponent<UIInput>();
		if (this.fillWithDummyData && this.textList != null)
		{
			for (int i = 0; i < 30; i++)
			{
				this.textList.Add(string.Concat(new object[]
				{
					(i % 2 != 0) ? "[AAAAAA]" : "[FFFFFF]",
					"This is an example paragraph for the text list, testing line ",
					i,
					"[-]"
				}));
			}
		}
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x00047308 File Offset: 0x00045508
	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Return))
		{
			if (!this.mIgnoreNextEnter && !this.mInput.selected)
			{
				this.mInput.selected = true;
			}
			this.mIgnoreNextEnter = false;
		}
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x00047350 File Offset: 0x00045550
	private void OnSubmit()
	{
		if (this.textList != null)
		{
			string text = NGUITools.StripSymbols(this.mInput.text);
			if (!string.IsNullOrEmpty(text))
			{
				this.textList.Add(text);
				this.mInput.text = string.Empty;
				this.mInput.selected = false;
			}
		}
		this.mIgnoreNextEnter = true;
	}

	// Token: 0x04000933 RID: 2355
	public UITextList textList;

	// Token: 0x04000934 RID: 2356
	public bool fillWithDummyData;

	// Token: 0x04000935 RID: 2357
	private UIInput mInput;

	// Token: 0x04000936 RID: 2358
	private bool mIgnoreNextEnter;
}
