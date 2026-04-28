using System;
using UnityEngine;

// Token: 0x0200030F RID: 783
public class TachometerColorChanger : MonoBehaviour
{
	// Token: 0x060017EA RID: 6122 RVA: 0x000A39B0 File Offset: 0x000A1BB0
	private void Start()
	{
		if (base.gameObject.GetComponent<UISprite>() != null)
		{
			this.sprite = base.gameObject.GetComponent<UISprite>();
			this.OriginalSpriteName = this.sprite.spriteName;
		}
		if (base.gameObject.GetComponent<UILabel>() != null)
		{
			this.label = base.gameObject.GetComponent<UILabel>();
			this.OriginalColor = this.label.color;
		}
	}

	// Token: 0x060017EB RID: 6123 RVA: 0x000A3A30 File Offset: 0x000A1C30
	public void UpdateTint(Color newColor, float angleMin, float angleMax)
	{
		if (this.Angle >= angleMin && this.Angle <= angleMax)
		{
			if (this.sprite != null)
			{
				if (newColor == Color.green)
				{
					if (this.OriginalSpriteName == "blue_pin")
					{
						this.sprite.spriteName = "green_pin";
					}
					else if (this.OriginalSpriteName == "blue_pin_long")
					{
						this.sprite.spriteName = "green_pin_long";
					}
				}
				else if (newColor == Color.red)
				{
					if (this.OriginalSpriteName == "blue_pin")
					{
						this.sprite.spriteName = "red_pin";
					}
					else if (this.OriginalSpriteName == "blue_pin_long")
					{
						this.sprite.spriteName = "red_pin_long";
					}
				}
			}
			if (this.label != null)
			{
				if (newColor == Color.green)
				{
					this.label.color = this.GreenColor;
				}
				else if (newColor == Color.red)
				{
					this.label.color = this.RedColor;
				}
			}
		}
		else
		{
			if (this.sprite != null && this.sprite.spriteName != this.OriginalSpriteName)
			{
				this.sprite.spriteName = this.OriginalSpriteName;
			}
			if (this.label != null && this.label.color != this.OriginalColor)
			{
				this.label.color = this.OriginalColor;
			}
		}
	}

	// Token: 0x04001850 RID: 6224
	private UISprite sprite;

	// Token: 0x04001851 RID: 6225
	private UILabel label;

	// Token: 0x04001852 RID: 6226
	public float Angle;

	// Token: 0x04001853 RID: 6227
	public Color OriginalColor = Color.white;

	// Token: 0x04001854 RID: 6228
	public string OriginalSpriteName;

	// Token: 0x04001855 RID: 6229
	private Color RedColor = new Color(0.784313738f, 0.196078435f, 0.196078435f, 1f);

	// Token: 0x04001856 RID: 6230
	private Color GreenColor = new Color(0.498039216f, 0.870588243f, 0.164705887f, 1f);
}
