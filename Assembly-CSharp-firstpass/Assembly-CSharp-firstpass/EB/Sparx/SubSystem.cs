using System;

namespace EB.Sparx
{
	// Token: 0x02000197 RID: 407
	public abstract class SubSystem : Manager
	{
		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x00035BB8 File Offset: 0x00033DB8
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x00035BC0 File Offset: 0x00033DC0
		public SubSystemState State { get; set; }

		// Token: 0x06000C41 RID: 3137
		public abstract void Connect();

		// Token: 0x06000C42 RID: 3138
		public abstract void Disconnect(bool isLogout);

		// Token: 0x06000C43 RID: 3139 RVA: 0x00035BCC File Offset: 0x00033DCC
		protected void FatalError(string error)
		{
			Debug.LogError("SubSystem Error: {0}", new object[] { error });
			this.State = SubSystemState.Error;
			base.Hub.FatalError(error);
		}
	}
}
