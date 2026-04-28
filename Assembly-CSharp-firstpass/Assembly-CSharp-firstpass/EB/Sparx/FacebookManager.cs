using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200015D RID: 349
	public class FacebookManager : SubSystem
	{
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x0002F4C4 File Offset: 0x0002D6C4
		public string AccessToken
		{
			get
			{
				return this._accessToken;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x0002F4CC File Offset: 0x0002D6CC
		public bool IsLoggedIn
		{
			get
			{
				return this.SDK != null && this.SDK.IsLoggedIn() && !string.IsNullOrEmpty(this._accessToken);
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0002F50C File Offset: 0x0002D70C
		public FacebookUser[] Friends
		{
			get
			{
				return this._friends.ToArray();
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x0002F51C File Offset: 0x0002D71C
		public FacebookUser[] AppFriends
		{
			get
			{
				return this._appFriends.ToArray();
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0002F52C File Offset: 0x0002D72C
		public FacebookUser LocalUser
		{
			get
			{
				return this._me;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x0002F534 File Offset: 0x0002D734
		public FacebookAPI API
		{
			get
			{
				return this._api;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x0002F53C File Offset: 0x0002D73C
		public FacebookSDK SDK
		{
			get
			{
				return this._sdk;
			}
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0002F544 File Offset: 0x0002D744
		public override void Initialize(Config config)
		{
			this._config = config.FacebookConfig;
			this._sdk = new FacebookSDK_UnityPlugin();
			this._users = new Dictionary<string, FacebookUser>();
			this._friends = new List<FacebookUser>();
			this._appFriends = new List<FacebookUser>();
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0002F58C File Offset: 0x0002D78C
		public FacebookUser GetUser(Id id)
		{
			foreach (FacebookUser facebookUser in this._users.Values)
			{
				if (facebookUser.UserId == id)
				{
					return facebookUser;
				}
			}
			return null;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0002F60C File Offset: 0x0002D80C
		public void Invite(string message)
		{
			this._sdk.Invite(message);
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0002F61C File Offset: 0x0002D81C
		public void Authorize(bool silent, Action<string> callback)
		{
			this._sdk.Authorize(silent, this._config.Scope, delegate(string err, string access_token)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err);
					return;
				}
				if (string.IsNullOrEmpty(access_token) || !this._sdk.IsLoggedIn())
				{
					callback("ID_SPARX_ERROR_FACEBOOK_CANCELED");
					return;
				}
				Debug.LogWarning("AccessToken: " + access_token, new object[0]);
				this._accessToken = access_token;
				this._api = new FacebookAPI(access_token);
				callback(null);
			});
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0002F660 File Offset: 0x0002D860
		public void OnAuthorize()
		{
			this._accessToken = FB.AccessToken;
			this._api = new FacebookAPI(FB.AccessToken);
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0002F680 File Offset: 0x0002D880
		public void FetchUsers(List<string> fbIds, Action<List<FacebookUser>> cb)
		{
			Request request = base.Hub.ApiEndPoint.Post("/login/facebook/lookup");
			request.AddData("ids", fbIds);
			base.Hub.ApiEndPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful && res.arrayList != null)
				{
					List<FacebookUser> list = new List<FacebookUser>();
					foreach (object obj in res.arrayList)
					{
						Hashtable hashtable = (Hashtable)obj;
						FacebookUser facebookUser = this.LoadUser(hashtable);
						if (facebookUser.UserId.Valid)
						{
							list.Add(facebookUser);
						}
					}
					cb(list);
				}
			});
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0002F6E4 File Offset: 0x0002D8E4
		public override void Connect()
		{
			if (this._api == null)
			{
				base.State = SubSystemState.Connected;
			}
			else
			{
				this.FetchMe();
			}
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0002F704 File Offset: 0x0002D904
		public override void Disconnect(bool isLogout)
		{
			if (isLogout)
			{
				this._sdk.Logout();
				this._accessToken = string.Empty;
			}
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0002F724 File Offset: 0x0002D924
		private void FetchMe()
		{
			if (this._api != null && this._config.FetchMe)
			{
				this._api.Get("/me", null, new Action<string, object>(this.OnFetchMe));
			}
			else
			{
				this.FetchFriends();
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0002F778 File Offset: 0x0002D978
		public void SetLocalUser(object result)
		{
			if (result is Hashtable)
			{
				Hashtable hashtable = (Hashtable)result;
				hashtable["fbid"] = hashtable["id"];
				hashtable["uid"] = base.Hub.LoginManager.LocalUserId;
				this._me = this.LoadUser(hashtable);
			}
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0002F7D8 File Offset: 0x0002D9D8
		private void OnFetchMe(string err, object result)
		{
			if (!string.IsNullOrEmpty(err))
			{
				base.Hub.FatalError(err);
				return;
			}
			if (result == null)
			{
				base.Hub.FatalError("Failed to fetch user");
				return;
			}
			this.SetLocalUser(result);
			this.FetchFriends();
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0002F824 File Offset: 0x0002DA24
		private FacebookUser LoadUser(Hashtable data)
		{
			string text = Dot.String("fbid", data, string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			FacebookUser facebookUser;
			if (!this._users.TryGetValue(text, out facebookUser))
			{
				facebookUser = new FacebookUser(text);
				this._users.Add(text, facebookUser);
			}
			facebookUser.Update(data);
			return facebookUser;
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0002F880 File Offset: 0x0002DA80
		private void FetchFriends()
		{
			if (this._api != null && this._config.FetchFriends)
			{
				string text = "SELECT uid,first_name,last_name,is_app_user from user where uid in (select uid2 from friend where uid1=me())";
				this._api.Get("/fql", new Hashtable { { "q", text } }, new Action<string, object>(this.OnFetchFriends));
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0002F8EC File Offset: 0x0002DAEC
		private void DoLookup(List<string> fbIds)
		{
			Request request = base.Hub.ApiEndPoint.Post("/login/facebook/lookup");
			request.AddData("ids", fbIds.ToArray());
			base.Hub.ApiEndPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful && res.arrayList != null)
				{
					foreach (object obj2 in res.arrayList)
					{
						Hashtable hashtable = (Hashtable)obj2;
						this.LoadUser(hashtable);
					}
				}
				this._appFriends.RemoveAll((FacebookUser obj) => !obj.UserId.Valid);
				base.State = SubSystemState.Connected;
			});
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0002F940 File Offset: 0x0002DB40
		private void OnFetchFriends(string err, object results)
		{
			if (!string.IsNullOrEmpty(err))
			{
				base.Hub.FatalError(err);
				return;
			}
			this._friends.Clear();
			this._appFriends.Clear();
			List<string> list = new List<string>();
			if (results != null)
			{
				ArrayList arrayList = Dot.Array("data", results, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = (Hashtable)obj;
						if (hashtable != null)
						{
							hashtable["fbid"] = hashtable["uid"];
							hashtable.Remove("uid");
							FacebookUser facebookUser = this.LoadUser(hashtable);
							if (facebookUser != null && facebookUser.IsAppUser)
							{
								this._appFriends.Add(facebookUser);
								if (!facebookUser.UserId.Valid)
								{
									list.Add(facebookUser.FacebookId);
								}
							}
							this._friends.Add(facebookUser);
						}
					}
				}
			}
			if (list.Count > 0)
			{
				this.DoLookup(list);
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0002FA90 File Offset: 0x0002DC90
		public static Request CreateErrorPostRequest(string title, string text = "", Action<Request> cb = null)
		{
			Request request = Hub.Instance.ApiEndPoint.Post("/fberror");
			request.AddData("appId", FB.AppId);
			request.AddData("userId", FB.UserId);
			request.AddData("title", title);
			request.AddData("text", text);
			request.AddData("accessToken", FB.AccessToken);
			request.AddData("callstack", Environment.StackTrace);
			KabamAPI.AddRequestData(request);
			if (cb != null)
			{
				cb(request);
			}
			Hub.Instance.ApiEndPoint.Service(request, delegate(Response res)
			{
			});
			return request;
		}

		// Token: 0x0400060E RID: 1550
		private FacebookAPI _api;

		// Token: 0x0400060F RID: 1551
		private FacebookSDK _sdk;

		// Token: 0x04000610 RID: 1552
		private FacebookConfig _config;

		// Token: 0x04000611 RID: 1553
		private Dictionary<string, FacebookUser> _users;

		// Token: 0x04000612 RID: 1554
		private string _accessToken = string.Empty;

		// Token: 0x04000613 RID: 1555
		private List<FacebookUser> _friends;

		// Token: 0x04000614 RID: 1556
		private List<FacebookUser> _appFriends;

		// Token: 0x04000615 RID: 1557
		private FacebookUser _me;
	}
}
