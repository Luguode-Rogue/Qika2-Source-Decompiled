using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000C0 RID: 192
	public class UserDamageCalculateComponent : UsableMissionObjectComponent
	{
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x00071BB2 File Offset: 0x0006FDB2
		// (set) Token: 0x06000E9E RID: 3742 RVA: 0x00071BBA File Offset: 0x0006FDBA
		public float DamageReductionFactor { get; private set; }

		// Token: 0x06000E9F RID: 3743 RVA: 0x00071BC3 File Offset: 0x0006FDC3
		public UserDamageCalculateComponent(PerkObject perkObject, bool isPrimaryBonus, float damageReductionFactor)
		{
			this._perkObject = perkObject;
			this._isPrimaryBonus = isPrimaryBonus;
			this.DamageReductionFactor = damageReductionFactor;
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00071BE0 File Offset: 0x0006FDE0
		public void ApplyPerkBonusForCharacter(PerkObject perkObject, bool isPrimaryBonus, CharacterObject agentCharacterObject, BattleEnvironment battleEnvironment, ref ExplainedNumber damageResult)
		{
			if (perkObject == this._perkObject && isPrimaryBonus == this._isPrimaryBonus)
			{
				PerkHelper.AddPerkBonusForCharacter(this._perkObject, battleEnvironment, agentCharacterObject, this._isPrimaryBonus, ref damageResult);
			}
		}

		// Token: 0x04000939 RID: 2361
		private PerkObject _perkObject;

		// Token: 0x0400093A RID: 2362
		private bool _isPrimaryBonus;
	}
}
