using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200029A RID: 666
public class GameCenterChallengeActiveChallengesUI : MonoBehaviour
{
	// Token: 0x0600129A RID: 4762 RVA: 0x000715C4 File Offset: 0x0006F7C4
	private void Awake()
	{
		this._grid = Util.GetObjectExactMatch(base.gameObject, "Grid").GetComponent<UIGrid>();
	}

	// Token: 0x0600129B RID: 4763 RVA: 0x000715E4 File Offset: 0x0006F7E4
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOK");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnOk;
		}
		this.Init(GameCenterChallengeManager.Instance.ActiveChallengeData);
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x00071638 File Offset: 0x0006F838
	public void Init(List<GameCenterChallengeManager.Challenge> challenges)
	{
		foreach (GameCenterChallengeManager.Challenge challenge in challenges)
		{
			GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this.challengerPrefab);
			GameCenterChallengeChallengerItem component = gameObject.GetComponent<GameCenterChallengeChallengerItem>();
			component.Initialize(challenge, new global::EB.Action<GameObject>(this.UpdateList));
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelNoChallenges");
		NGUITools.SetActive(objectExactMatch, challenges.Count == 0);
		this._grid.repositionNow = true;
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x000716F4 File Offset: 0x0006F8F4
	private void UpdateList(GameObject caller)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelNoChallenges");
		NGUITools.SetActive(objectExactMatch, this._grid.transform.childCount <= 1);
		global::UnityEngine.Object.Destroy(caller);
		this._grid.Invoke("Reposition", 0.1f);
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x0007174C File Offset: 0x0006F94C
	private void OnOk(GameObject caller)
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x040012A4 RID: 4772
	public GameObject challengerPrefab;

	// Token: 0x040012A5 RID: 4773
	private UIGrid _grid;
}
