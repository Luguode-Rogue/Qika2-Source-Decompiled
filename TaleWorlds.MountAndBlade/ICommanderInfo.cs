using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.Objects;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000265 RID: 613
	public interface ICommanderInfo : IMissionBehavior
	{
		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060022C1 RID: 8897
		// (remove) Token: 0x060022C2 RID: 8898
		event Action<BattleSideEnum, float> OnMoraleChangedEvent;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x060022C3 RID: 8899
		// (remove) Token: 0x060022C4 RID: 8900
		event Action OnFlagNumberChangedEvent;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x060022C5 RID: 8901
		// (remove) Token: 0x060022C6 RID: 8902
		event Action<FlagCapturePoint, Team> OnCapturePointOwnerChangedEvent;

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x060022C7 RID: 8903
		IEnumerable<FlagCapturePoint> AllCapturePoints { get; }

		// Token: 0x060022C8 RID: 8904
		Team GetFlagOwner(FlagCapturePoint flag);

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x060022C9 RID: 8905
		bool AreMoralesIndependent { get; }
	}
}
