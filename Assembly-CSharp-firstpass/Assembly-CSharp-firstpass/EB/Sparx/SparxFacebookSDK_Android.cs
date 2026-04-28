using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000145 RID: 325
	public class SparxFacebookSDK_Android : MonoBehaviour
	{
		// Token: 0x06000974 RID: 2420 RVA: 0x0002D554 File Offset: 0x0002B754
		private void OnAuthorize(string access_token)
		{
			Debug.Log("!*!*!*Facebook Authorize: Success - access_token = " + access_token, new object[0]);
			object obj = new Hashtable { { "access_token", access_token } };
			this.Emitter.Emit<object>("authorize", obj);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x0002D59C File Offset: 0x0002B79C
		private void OnAuthorizeFailed(string cancel)
		{
			bool flag = false;
			bool.TryParse(cancel, out flag);
			string text = string.Empty;
			if (flag)
			{
				text = "ID_SPARX_ERROR_FACEBOOK_CANCELED";
				Debug.Log("!*!*!*Facebook Authorize: Failed - Cancelled by user", new object[0]);
			}
			else
			{
				text = "ID_SPARX_ERROR_FACEBOOK";
				Debug.LogError("!*!*!*Facebook Authorize: Failed - Facebook error while authorizing", new object[0]);
			}
			object obj = new Hashtable { { "err", text } };
			this.Emitter.Emit<object>("authorize", obj);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0002D618 File Offset: 0x0002B818
		private void OnStreamPostSuccess(string values)
		{
			Debug.Log("!*!*!*Facebook StreamPost: Success - values = " + values, new object[0]);
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0002D630 File Offset: 0x0002B830
		private void OnStreamPostFailed(string error)
		{
			Debug.LogError("!*!*!*Facebook StreamPost: Failed - error = " + error, new object[0]);
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0002D648 File Offset: 0x0002B848
		private void OnRequestSuccess(string values)
		{
			Debug.Log("!*!*!*Facebook Request: Success - values = " + values, new object[0]);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0002D660 File Offset: 0x0002B860
		private void OnRequestFailed(string error)
		{
			Debug.LogError("!*!*!*Facebook Request: Failed - error = " + error, new object[0]);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0002D678 File Offset: 0x0002B878
		private void OnInviteSuccess(string values)
		{
			Debug.Log("!*!*!*Facebook Invite: Success - values = " + values, new object[0]);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0002D690 File Offset: 0x0002B890
		private void OnInviteFailed(string error)
		{
			Debug.LogError("!*!*!*Facebook Invite: Failed - error = " + error, new object[0]);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0002D6A8 File Offset: 0x0002B8A8
		private void OnDialog(string data)
		{
			Debug.Log("!*!*!*Facebook OnDialog - data = " + data, new object[0]);
		}

		// Token: 0x040005D0 RID: 1488
		public EventEmitter Emitter = new EventEmitter();
	}
}
