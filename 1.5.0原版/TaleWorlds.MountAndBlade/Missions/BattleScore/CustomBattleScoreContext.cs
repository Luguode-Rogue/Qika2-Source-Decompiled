using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.Missions.BattleScore
{
	// Token: 0x020003F4 RID: 1012
	public class CustomBattleScoreContext : BattleScoreContext
	{
		// Token: 0x060037BF RID: 14271 RVA: 0x000E738E File Offset: 0x000E558E
		public CustomBattleScoreContext(Mission mission)
		{
			this._mission = mission;
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x060037C0 RID: 14272 RVA: 0x000E739D File Offset: 0x000E559D
		public override bool IsPowerComparisonRelevant
		{
			get
			{
				return this._mission.Mode != MissionMode.Deployment;
			}
		}

		// Token: 0x060037C1 RID: 14273 RVA: 0x000E73B0 File Offset: 0x000E55B0
		public override Banner GetAttackerBanner()
		{
			return this.GetSideBannerInfo(BattleSideEnum.Attacker);
		}

		// Token: 0x060037C2 RID: 14274 RVA: 0x000E73B9 File Offset: 0x000E55B9
		public override Banner GetDefenderBanner()
		{
			return this.GetSideBannerInfo(BattleSideEnum.Defender);
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x000E73C4 File Offset: 0x000E55C4
		private Banner GetSideBannerInfo(BattleSideEnum sideEnum)
		{
			MissionCombatantsLogic missionBehavior = this._mission.GetMissionBehavior<MissionCombatantsLogic>();
			if (missionBehavior == null)
			{
				return null;
			}
			return missionBehavior.GetBannerForSide(sideEnum);
		}

		// Token: 0x040017F0 RID: 6128
		private readonly Mission _mission;
	}
}
