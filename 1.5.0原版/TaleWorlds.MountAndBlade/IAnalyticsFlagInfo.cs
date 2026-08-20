using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Objects;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000266 RID: 614
	public interface IAnalyticsFlagInfo : IMissionBehavior
	{
		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x060022CA RID: 8906
		MBReadOnlyList<FlagCapturePoint> AllCapturePoints { get; }

		// Token: 0x060022CB RID: 8907
		Team GetFlagOwnerTeam(FlagCapturePoint flag);
	}
}
