using System;
using UnityEngine;

// Token: 0x020002A4 RID: 676
[AddComponentMenu("NGUI/UI/Input (Saved)")]
public class UIInputSaved : UIInput
{
	// Token: 0x0600140D RID: 5133 RVA: 0x0005CA2C File Offset: 0x0005AC2C
	private void Awake()
	{
		this.onSubmit = new UIInput.OnSubmit(this.SaveToPlayerPrefs);
		if (!string.IsNullOrEmpty(this.playerPrefsField) && PlayerPrefs.HasKey(this.playerPrefsField))
		{
			base.text = PlayerPrefs.GetString(this.playerPrefsField);
		}
	}

	// Token: 0x0600140E RID: 5134 RVA: 0x0005CA7C File Offset: 0x0005AC7C
	private void SaveToPlayerPrefs(string val)
	{
		if (!string.IsNullOrEmpty(this.playerPrefsField))
		{
			PlayerPrefs.SetString(this.playerPrefsField, val);
		}
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x0005CA9C File Offset: 0x0005AC9C
	private void OnApplicationQuit()
	{
		this.SaveToPlayerPrefs(base.text);
	}

	// Token: 0x04000C4F RID: 3151
	public string playerPrefsField;
}
