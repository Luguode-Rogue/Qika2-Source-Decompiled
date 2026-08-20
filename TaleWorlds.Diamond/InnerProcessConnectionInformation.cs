using System;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000016 RID: 22
	public sealed class InnerProcessConnectionInformation : IConnectionInformation
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00002A29 File Offset: 0x00000C29
		string IConnectionInformation.GetAddress(bool isIpv6Compatible)
		{
			return "InnerProcess";
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002A30 File Offset: 0x00000C30
		string IConnectionInformation.GetCountry()
		{
			return "TR";
		}
	}
}
