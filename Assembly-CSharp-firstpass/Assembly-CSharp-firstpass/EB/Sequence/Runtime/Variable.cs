using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000108 RID: 264
	public class Variable : Node
	{
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00025D80 File Offset: 0x00023F80
		public bool IsNull
		{
			get
			{
				return base.Id == 0;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x00025D8C File Offset: 0x00023F8C
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x00025D90 File Offset: 0x00023F90
		public virtual object Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00025D94 File Offset: 0x00023F94
		public T GetValue<T>()
		{
			object value = this.Value;
			if (value != null && value is T)
			{
				return (T)((object)value);
			}
			return default(T);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00025DCC File Offset: 0x00023FCC
		public override void GlobalValueChanged()
		{
			this.ValueChanged();
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00025DD4 File Offset: 0x00023FD4
		public void ValueChanged()
		{
			base.Parent.VariableChanged(this);
		}

		// Token: 0x040004C1 RID: 1217
		public const string ValueLinkName = "Value";

		// Token: 0x040004C2 RID: 1218
		public static Variable Null = new Variable();
	}
}
