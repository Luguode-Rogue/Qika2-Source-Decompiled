using System;

namespace TaleWorlds.Library
{
	// Token: 0x02000030 RID: 48
	public static class UiStringHelper
	{
		// Token: 0x060001A0 RID: 416 RVA: 0x00006CB4 File Offset: 0x00004EB4
		public static bool IsStringNoneOrEmptyForUi(string str)
		{
			return string.IsNullOrEmpty(str) || str == "none";
		}
	}
}
