using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001AB RID: 427
	public abstract class CombatXpModel : MBGameModel<CombatXpModel>
	{
		// Token: 0x06001D51 RID: 7505
		public abstract SkillObject GetSkillForWeapon(WeaponComponentData weapon, bool isSiegeEngineHit);

		// Token: 0x06001D52 RID: 7506
		public abstract ExplainedNumber GetXpFromHit(CharacterObject attackerTroop, CharacterObject captain, CharacterObject attackedTroop, PartyBase attackerParty, int damage, bool isFatal, CombatXpModel.MissionTypeEnum missionType);

		// Token: 0x06001D53 RID: 7507
		public abstract float GetXpMultiplierFromShotDifficulty(float shotDifficulty);

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001D54 RID: 7508
		public abstract float CaptainRadius { get; }

		// Token: 0x0200062B RID: 1579
		public enum MissionTypeEnum
		{
			// Token: 0x04001A1D RID: 6685
			Battle,
			// Token: 0x04001A1E RID: 6686
			PracticeFight,
			// Token: 0x04001A1F RID: 6687
			Tournament,
			// Token: 0x04001A20 RID: 6688
			SimulationBattle,
			// Token: 0x04001A21 RID: 6689
			NoXp
		}
	}
}
