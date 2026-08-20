using System;

namespace TaleWorlds.Library
{
	// Token: 0x0200002F RID: 47
	public static class EnumHelper
	{
		// Token: 0x0600019E RID: 414 RVA: 0x00006BFC File Offset: 0x00004DFC
		public static ulong GetCombinedULongEnumFlagsValue(Type type)
		{
			ulong num = 0UL;
			foreach (object obj in Enum.GetValues(type))
			{
				num |= (ulong)obj;
			}
			return num;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00006C58 File Offset: 0x00004E58
		public static uint GetCombinedUIntEnumFlagsValue(Type type)
		{
			uint num = 0U;
			foreach (object obj in Enum.GetValues(type))
			{
				num |= (uint)obj;
			}
			return num;
		}
	}
}
