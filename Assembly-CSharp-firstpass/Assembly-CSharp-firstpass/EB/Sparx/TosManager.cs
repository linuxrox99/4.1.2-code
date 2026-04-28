using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200019A RID: 410
	public class TosManager : SubSystem
	{
		// Token: 0x06000C57 RID: 3159 RVA: 0x00036018 File Offset: 0x00034218
		public override void Initialize(Config config)
		{
			this._loginListener = config.LoginConfig.Listener;
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0003602C File Offset: 0x0003422C
		public override void Connect()
		{
			this._data = Dot.Object("tos", base.Hub.LoginManager.LoginData, null);
			if (this._data != null)
			{
				this._loginListener.EnableInput(true);
				this._loginListener.ShowLoginScreen(LoginScreenFlags.TermsOfService, this._data, string.Empty);
			}
			else
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00036098 File Offset: 0x00034298
		public void GetToS(Action<string, object> cb)
		{
			Request request = base.Hub.ApiEndPoint.Get("/tos");
			base.Hub.ApiEndPoint.Service(request, delegate(Response obj)
			{
				if (obj.sucessful)
				{
					cb(null, obj.result);
				}
				else
				{
					cb(obj.localizedError, null);
				}
			});
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x000360E8 File Offset: 0x000342E8
		public void Accept()
		{
			Request request = base.Hub.ApiEndPoint.Post("/tos/accept");
			request.AddData("version", Dot.Integer("version", this._data, 0));
			base.Hub.ApiEndPoint.Service(request, delegate(Response obj)
			{
				if (obj.sucessful)
				{
					base.State = SubSystemState.Connected;
				}
				else
				{
					base.FatalError(obj.localizedError);
				}
			});
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x0003614C File Offset: 0x0003434C
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x04000706 RID: 1798
		private LoginListener _loginListener;

		// Token: 0x04000707 RID: 1799
		private Hashtable _data;
	}
}
