using System;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000015 RID: 21
	public interface IConnectionInformation
	{
		// Token: 0x06000075 RID: 117
		string GetAddress(bool isIpv6Compatible = false);

		// Token: 0x06000076 RID: 118
		string GetCountry();
	}
}
