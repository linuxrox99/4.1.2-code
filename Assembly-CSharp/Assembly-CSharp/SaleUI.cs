using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000300 RID: 768
public class SaleUI : PopupScript
{
	// Token: 0x0600175C RID: 5980 RVA: 0x0009F3D4 File Offset: 0x0009D5D4
	public static string GetSaleTime()
	{
		int secondsRemaining = SaleManager.Instance.SaleData.SecondsRemaining;
		if (secondsRemaining >= 0)
		{
			int num = secondsRemaining / 3600;
			int num2 = secondsRemaining / 60 % 60;
			int num3 = secondsRemaining % 60;
			string text = string.Empty;
			if (num > 0)
			{
				text += string.Format("{0:00}:", num);
			}
			if (num > 0 || num2 > 0)
			{
				text += string.Format("{0:00}:", num2);
			}
			return text + string.Format("{0:00}", num3);
		}
		if (SaleManager.Instance.SaleData.EndTime == -1)
		{
			return string.Empty;
		}
		return "ID_UI_BEGINNERSALE_EXPIRED";
	}

	// Token: 0x0600175D RID: 5981 RVA: 0x0009F4A0 File Offset: 0x0009D6A0
	protected override void OnStart()
	{
		this._draggablePanel = Util.GetObjectExactMatch(base.gameObject, "ScrollListPanel").GetComponent<UIDraggablePanel>();
		this._thumbnailName = string.Empty;
		base.OnStart();
		PayoutSale saleData = SaleManager.Instance.SaleData;
		if (saleData != null)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", saleData.Title.ToUpper());
			UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", saleData.Flash);
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "bg_strip");
			if (objectExactMatch != null)
			{
				UIWidget component = objectExactMatch.GetComponent<UIWidget>();
				component.color = saleData.Colour;
			}
			this._thumbnailName = saleData.Image;
			TexturePoolManager.Instance.LoadTexture(this._thumbnailName, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
			this._timerText = SaleUI.GetSaleTime();
			UIUtils.SetLabelContents(base.gameObject, "LabelTimer", this._timerText);
			if (string.IsNullOrEmpty(this._timerText))
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "LabelSaleEndsHint");
				if (objectExactMatch2 != null)
				{
					NGUITools.SetActive(objectExactMatch2, false);
				}
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "SpriteStopwatchIcon");
				if (objectExactMatch3 != null)
				{
					NGUITools.SetActive(objectExactMatch3, false);
				}
			}
			int num = 0;
			string text = string.Empty;
			foreach (RedeemerItem redeemerItem in Hub.Instance.WalletManager.BonusItems)
			{
				string label = Hub.Instance.RedeemerManager.GetLabel(redeemerItem);
				if (!string.IsNullOrEmpty(label))
				{
					if (redeemerItem.Type == "car")
					{
						text = text + Localizer.Format("ID_UI_SALE_BONUS_ITEM", new object[] { label }) + "\n";
					}
					else
					{
						text = text + Localizer.Format("ID_UI_SALE_BONUS_ITEM_QUANTITY", new object[] { redeemerItem.Quantity, label }) + "\n";
					}
					num++;
				}
				else
				{
					global::EB.Debug.LogError("item has no label! " + redeemerItem.ToString(), new object[0]);
				}
			}
			string text2 = string.Format(saleData.Description, text);
			this._descObj = Util.GetObjectExactMatch(base.gameObject, "LabelDescription");
			this._labelDesc = this._descObj.GetComponent<UILabel>();
			this._labelDesc.text = text2;
			BoxCollider component2 = this._descObj.GetComponent<BoxCollider>();
			component2.size = NGUIMath.CalculateRelativeWidgetBounds(this._labelDesc.transform).size;
			component2.center = new Vector3(component2.size.x * 0.5f, -component2.size.y * 0.5f, 0f);
			if (component2.size.y < 8f)
			{
				this._draggablePanel.enabled = false;
				NGUITools.SetActive(this._scrollDownBtn.gameObject, false);
				NGUITools.SetActive(this._scrollUpBtn.gameObject, false);
			}
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "ButtonYes");
		if (objectExactMatch4 != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch4);
			buttonScript.onButtonClick += this.OnYes;
		}
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
		if (objectExactMatch5 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch5);
			buttonScript2.onButtonClick += this.OnNo;
		}
	}

	// Token: 0x0600175E RID: 5982 RVA: 0x0009F850 File Offset: 0x0009DA50
	protected override void OnUpdate()
	{
		string saleTime = SaleUI.GetSaleTime();
		if (this._timerText != saleTime)
		{
			this._timerText = saleTime;
			UIUtils.SetLabelContents(base.gameObject, "LabelTimer", this._timerText);
		}
		if (this.TouchEnded())
		{
			this._scrollDelta = 0f;
		}
		this.DoScroll(this._scrollDelta);
	}

	// Token: 0x0600175F RID: 5983 RVA: 0x0009F8B4 File Offset: 0x0009DAB4
	protected override void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._thumbnailName);
		base.OnDestroy();
	}

	// Token: 0x06001760 RID: 5984 RVA: 0x0009F8CC File Offset: 0x0009DACC
	private bool TouchEnded()
	{
		return Input.touchCount == 1 && (Input.GetTouch(0).phase == TouchPhase.Ended || Input.GetTouch(0).phase == TouchPhase.Canceled);
	}

	// Token: 0x06001761 RID: 5985 RVA: 0x0009F910 File Offset: 0x0009DB10
	private void DoScroll(float delta)
	{
		if (this._draggablePanel != null)
		{
			this._draggablePanel.Scroll(delta);
		}
	}

	// Token: 0x06001762 RID: 5986 RVA: 0x0009F930 File Offset: 0x0009DB30
	private void OnScrollUpPressed()
	{
		this._scrollDelta = -0.1f;
	}

	// Token: 0x06001763 RID: 5987 RVA: 0x0009F940 File Offset: 0x0009DB40
	private void OnScrollDownPressed()
	{
		this._scrollDelta = 0.1f;
	}

	// Token: 0x06001764 RID: 5988 RVA: 0x0009F950 File Offset: 0x0009DB50
	protected override void OnTransitionOutComplete()
	{
		base.OnTransitionOutComplete();
		if (this._transitionToStore && !ScreenManager.Instance.IsPopupOpen("StoreCurrencyUI"))
		{
			ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
		}
	}

	// Token: 0x06001765 RID: 5989 RVA: 0x0009F994 File Offset: 0x0009DB94
	private void OnYes(GameObject caller)
	{
		this._transitionToStore = true;
		PayoutSale saleData = SaleManager.Instance.SaleData;
		if (saleData != null)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["title"] = saleData.Title;
			hashtable["uid"] = Hub.Instance.LoginManager.LocalUser.Id;
			Telemetry.Event("custom/saleui_yes", 1, hashtable);
		}
		base.ClosePopup();
	}

	// Token: 0x06001766 RID: 5990 RVA: 0x0009FA04 File Offset: 0x0009DC04
	private void OnNo(GameObject caller)
	{
		this._transitionToStore = false;
		PayoutSale saleData = SaleManager.Instance.SaleData;
		if (saleData != null)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["title"] = saleData.Title;
			hashtable["uid"] = Hub.Instance.LoginManager.LocalUser.Id;
			Telemetry.Event("custom/saleui_no", 1, hashtable);
		}
		base.ClosePopup();
	}

	// Token: 0x06001767 RID: 5991 RVA: 0x0009FA74 File Offset: 0x0009DC74
	private void OnCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
				uitexture.MakePixelPerfect();
			}
		}
	}

	// Token: 0x040017C9 RID: 6089
	private string _timerText;

	// Token: 0x040017CA RID: 6090
	private bool _transitionToStore;

	// Token: 0x040017CB RID: 6091
	private string _thumbnailName;

	// Token: 0x040017CC RID: 6092
	private UIDraggablePanel _draggablePanel;

	// Token: 0x040017CD RID: 6093
	private float _scrollDelta;

	// Token: 0x040017CE RID: 6094
	private GameObject _descObj;

	// Token: 0x040017CF RID: 6095
	private UILabel _labelDesc;

	// Token: 0x040017D0 RID: 6096
	public UIButton _scrollUpBtn;

	// Token: 0x040017D1 RID: 6097
	public UIButton _scrollDownBtn;
}
