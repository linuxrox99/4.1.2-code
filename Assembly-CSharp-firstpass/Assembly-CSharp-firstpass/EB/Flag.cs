using System;

namespace EB
{
	// Token: 0x0200006C RID: 108
	public static class Flag
	{
		// Token: 0x060003D8 RID: 984 RVA: 0x00012950 File Offset: 0x00010B50
		public static bool IsSet<EnumType>(EnumType val, EnumType flag)
		{
			return (Convert.ToInt32(val) & Convert.ToInt32(flag)) != 0;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00012970 File Offset: 0x00010B70
		public static EnumType Set<EnumType>(ref EnumType val, EnumType flag)
		{
			val = Flag.Set<EnumType>(val, flag);
			return val;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0001298C File Offset: 0x00010B8C
		public static EnumType Set<EnumType>(EnumType val, EnumType flag)
		{
			val = (EnumType)((object)(Convert.ToInt32(val) | Convert.ToInt32(flag)));
			return val;
		}

		// Token: 0x060003DB RID: 987 RVA: 0x000129C0 File Offset: 0x00010BC0
		public static EnumType Unset<EnumType>(ref EnumType val, EnumType flag)
		{
			val = Flag.Unset<EnumType>(val, flag);
			return val;
		}

		// Token: 0x060003DC RID: 988 RVA: 0x000129DC File Offset: 0x00010BDC
		public static EnumType Unset<EnumType>(EnumType val, EnumType flag)
		{
			val = (EnumType)((object)(Convert.ToInt32(val) & ~Convert.ToInt32(flag)));
			return val;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00012A04 File Offset: 0x00010C04
		public static EnumType Set<EnumType>(ref EnumType val, EnumType flag, bool set)
		{
			val = ((!set) ? Flag.Unset<EnumType>(ref val, flag) : Flag.Set<EnumType>(ref val, flag));
			return val;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00012A2C File Offset: 0x00010C2C
		public static EnumType Set<EnumType>(EnumType val, EnumType flag, bool set)
		{
			val = ((!set) ? Flag.Unset<EnumType>(ref val, flag) : Flag.Set<EnumType>(ref val, flag));
			return val;
		}
	}
}
