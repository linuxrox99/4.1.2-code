using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000109 RID: 265
	public abstract class Operation : Node
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x00025DEC File Offset: 0x00023FEC
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x00025DF4 File Offset: 0x00023FF4
		public bool IsActive { get; set; }

		// Token: 0x06000786 RID: 1926 RVA: 0x00025E00 File Offset: 0x00024000
		public virtual bool Activate()
		{
			if (!this.IsActive)
			{
				this.IsActive = true;
				base.Parent.AddToUpdate(this);
				return true;
			}
			return false;
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00025E30 File Offset: 0x00024030
		public virtual bool Update()
		{
			return false;
		}
	}
}
