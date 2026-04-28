using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200019D RID: 413
	public class UserManager : Manager
	{
		// Token: 0x06000C6D RID: 3181 RVA: 0x000365FC File Offset: 0x000347FC
		public override void Initialize(Config config)
		{
		}

		// Token: 0x170001C0 RID: 448
		public User this[Id id]
		{
			get
			{
				User user;
				this._users.TryGetValue(id, out user);
				return user;
			}
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x00036620 File Offset: 0x00034820
		public User GetUser(Hashtable data)
		{
			Id id = new Id(Dot.Find("uid", data));
			if (id.Valid)
			{
				User user;
				if (!this._users.TryGetValue(id, out user))
				{
					Debug.Log("Created user : " + id + " {0}", new object[] { data });
					user = new User(id);
					this._users[user.Id] = user;
				}
				user.Update(data);
				return user;
			}
			return null;
		}

		// Token: 0x04000709 RID: 1801
		private Dictionary<Id, User> _users = new Dictionary<Id, User>();
	}
}
