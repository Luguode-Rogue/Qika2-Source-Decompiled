using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200025A RID: 602
	public sealed class MissionGameModels : GameModelsManager
	{
		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06002256 RID: 8790 RVA: 0x000799C3 File Offset: 0x00077BC3
		// (set) Token: 0x06002257 RID: 8791 RVA: 0x000799CA File Offset: 0x00077BCA
		public static MissionGameModels Current { get; private set; }

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06002258 RID: 8792 RVA: 0x000799D2 File Offset: 0x00077BD2
		// (set) Token: 0x06002259 RID: 8793 RVA: 0x000799DA File Offset: 0x00077BDA
		public AgentStatCalculateModel AgentStatCalculateModel { get; private set; }

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x0600225A RID: 8794 RVA: 0x000799E3 File Offset: 0x00077BE3
		// (set) Token: 0x0600225B RID: 8795 RVA: 0x000799EB File Offset: 0x00077BEB
		public ApplyWeatherEffectsModel ApplyWeatherEffectsModel { get; private set; }

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x0600225C RID: 8796 RVA: 0x000799F4 File Offset: 0x00077BF4
		// (set) Token: 0x0600225D RID: 8797 RVA: 0x000799FC File Offset: 0x00077BFC
		public StrikeMagnitudeCalculationModel StrikeMagnitudeModel { get; private set; }

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x0600225E RID: 8798 RVA: 0x00079A05 File Offset: 0x00077C05
		// (set) Token: 0x0600225F RID: 8799 RVA: 0x00079A0D File Offset: 0x00077C0D
		public AgentApplyDamageModel AgentApplyDamageModel { get; private set; }

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06002260 RID: 8800 RVA: 0x00079A16 File Offset: 0x00077C16
		// (set) Token: 0x06002261 RID: 8801 RVA: 0x00079A1E File Offset: 0x00077C1E
		public AgentDecideKilledOrUnconsciousModel AgentDecideKilledOrUnconsciousModel { get; private set; }

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06002262 RID: 8802 RVA: 0x00079A27 File Offset: 0x00077C27
		// (set) Token: 0x06002263 RID: 8803 RVA: 0x00079A2F File Offset: 0x00077C2F
		public MissionDifficultyModel MissionDifficultyModel { get; private set; }

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06002264 RID: 8804 RVA: 0x00079A38 File Offset: 0x00077C38
		// (set) Token: 0x06002265 RID: 8805 RVA: 0x00079A40 File Offset: 0x00077C40
		public BattleMoraleModel BattleMoraleModel { get; private set; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06002266 RID: 8806 RVA: 0x00079A49 File Offset: 0x00077C49
		// (set) Token: 0x06002267 RID: 8807 RVA: 0x00079A51 File Offset: 0x00077C51
		public BattleInitializationModel BattleInitializationModel { get; private set; }

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06002268 RID: 8808 RVA: 0x00079A5A File Offset: 0x00077C5A
		// (set) Token: 0x06002269 RID: 8809 RVA: 0x00079A62 File Offset: 0x00077C62
		public BattleSpawnModel BattleSpawnModel { get; private set; }

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x0600226A RID: 8810 RVA: 0x00079A6B File Offset: 0x00077C6B
		// (set) Token: 0x0600226B RID: 8811 RVA: 0x00079A73 File Offset: 0x00077C73
		public BattleBannerBearersModel BattleBannerBearersModel { get; private set; }

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x0600226C RID: 8812 RVA: 0x00079A7C File Offset: 0x00077C7C
		// (set) Token: 0x0600226D RID: 8813 RVA: 0x00079A84 File Offset: 0x00077C84
		public FormationArrangementModel FormationArrangementsModel { get; private set; }

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x0600226E RID: 8814 RVA: 0x00079A8D File Offset: 0x00077C8D
		// (set) Token: 0x0600226F RID: 8815 RVA: 0x00079A95 File Offset: 0x00077C95
		public AutoBlockModel AutoBlockModel { get; private set; }

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06002270 RID: 8816 RVA: 0x00079A9E File Offset: 0x00077C9E
		// (set) Token: 0x06002271 RID: 8817 RVA: 0x00079AA6 File Offset: 0x00077CA6
		public DamageParticleModel DamageParticleModel { get; private set; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06002272 RID: 8818 RVA: 0x00079AAF File Offset: 0x00077CAF
		// (set) Token: 0x06002273 RID: 8819 RVA: 0x00079AB7 File Offset: 0x00077CB7
		public ItemPickupModel ItemPickupModel { get; private set; }

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06002274 RID: 8820 RVA: 0x00079AC0 File Offset: 0x00077CC0
		// (set) Token: 0x06002275 RID: 8821 RVA: 0x00079AC8 File Offset: 0x00077CC8
		public MissionShipParametersModel MissionShipParametersModel { get; private set; }

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06002276 RID: 8822 RVA: 0x00079AD1 File Offset: 0x00077CD1
		// (set) Token: 0x06002277 RID: 8823 RVA: 0x00079AD9 File Offset: 0x00077CD9
		public MissionSiegeEngineCalculationModel MissionSiegeEngineCalculationModel { get; private set; }

		// Token: 0x06002278 RID: 8824 RVA: 0x00079AE4 File Offset: 0x00077CE4
		private void GetSpecificGameBehaviors()
		{
			this.AgentStatCalculateModel = base.GetGameModel<AgentStatCalculateModel>();
			this.ApplyWeatherEffectsModel = base.GetGameModel<ApplyWeatherEffectsModel>();
			this.StrikeMagnitudeModel = base.GetGameModel<StrikeMagnitudeCalculationModel>();
			this.AgentApplyDamageModel = base.GetGameModel<AgentApplyDamageModel>();
			this.AgentDecideKilledOrUnconsciousModel = base.GetGameModel<AgentDecideKilledOrUnconsciousModel>();
			this.MissionDifficultyModel = base.GetGameModel<MissionDifficultyModel>();
			this.BattleMoraleModel = base.GetGameModel<BattleMoraleModel>();
			this.BattleInitializationModel = base.GetGameModel<BattleInitializationModel>();
			this.BattleSpawnModel = base.GetGameModel<BattleSpawnModel>();
			this.BattleBannerBearersModel = base.GetGameModel<BattleBannerBearersModel>();
			this.FormationArrangementsModel = base.GetGameModel<FormationArrangementModel>();
			this.AutoBlockModel = base.GetGameModel<AutoBlockModel>();
			this.DamageParticleModel = base.GetGameModel<DamageParticleModel>();
			this.ItemPickupModel = base.GetGameModel<ItemPickupModel>();
			this.MissionShipParametersModel = base.GetGameModel<MissionShipParametersModel>();
			this.MissionSiegeEngineCalculationModel = base.GetGameModel<MissionSiegeEngineCalculationModel>();
		}

		// Token: 0x06002279 RID: 8825 RVA: 0x00079BB1 File Offset: 0x00077DB1
		private void MakeGameComponentBindings()
		{
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x00079BB3 File Offset: 0x00077DB3
		public MissionGameModels(IEnumerable<GameModel> inputComponents) : base(inputComponents)
		{
			MissionGameModels.Current = this;
			this.GetSpecificGameBehaviors();
			this.MakeGameComponentBindings();
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x00079BCE File Offset: 0x00077DCE
		public static void Clear()
		{
			MissionGameModels.Current = null;
		}
	}
}
