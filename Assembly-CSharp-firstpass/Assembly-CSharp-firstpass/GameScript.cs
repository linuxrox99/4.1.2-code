using System;
using System.Collections;
using Kabam;
using UnityEngine;

// Token: 0x020001E2 RID: 482
public class GameScript : KabamSODA
{
	// Token: 0x06000EF9 RID: 3833 RVA: 0x0003E2E8 File Offset: 0x0003C4E8
	private IEnumerator Start()
	{
		base.SODAInit();
		Debug.Log("Contacting Game Server");
		string server = "http://glass-test-app.herokuapp.com";
		string playerId = "abc";
		WWW www = new WWW(server + "/certificates/" + playerId);
		yield return www;
		string playerCertificate = www.text;
		Debug.Log("Result From Game Server: " + playerCertificate);
		string languageCode = null;
		string countryCode = null;
		base.SODALogin(playerId, playerCertificate, languageCode, countryCode);
		yield break;
	}
}
