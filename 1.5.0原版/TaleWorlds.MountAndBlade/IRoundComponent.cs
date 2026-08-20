using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002A7 RID: 679
	public interface IRoundComponent : IMissionBehavior
	{
		// Token: 0x14000040 RID: 64
		// (add) Token: 0x060025B4 RID: 9652
		// (remove) Token: 0x060025B5 RID: 9653
		event Action OnRoundStarted;

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x060025B6 RID: 9654
		// (remove) Token: 0x060025B7 RID: 9655
		event Action OnPreparationEnded;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x060025B8 RID: 9656
		// (remove) Token: 0x060025B9 RID: 9657
		event Action OnPreRoundEnding;

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x060025BA RID: 9658
		// (remove) Token: 0x060025BB RID: 9659
		event Action OnRoundEnding;

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x060025BC RID: 9660
		// (remove) Token: 0x060025BD RID: 9661
		event Action OnPostRoundEnded;

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x060025BE RID: 9662
		// (remove) Token: 0x060025BF RID: 9663
		event Action OnCurrentRoundStateChanged;

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x060025C0 RID: 9664
		float LastRoundEndRemainingTime { get; }

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x060025C1 RID: 9665
		float RemainingRoundTime { get; }

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x060025C2 RID: 9666
		MultiplayerRoundState CurrentRoundState { get; }

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060025C3 RID: 9667
		int RoundCount { get; }

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x060025C4 RID: 9668
		BattleSideEnum RoundWinner { get; }

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x060025C5 RID: 9669
		RoundEndReason RoundEndReason { get; }
	}
}
