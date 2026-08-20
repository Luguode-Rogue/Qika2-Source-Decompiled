using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Missions;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000145 RID: 325
	public class NavalMissionSiegeEngineCalculationModel : MissionSiegeEngineCalculationModel
	{
		// Token: 0x060015C7 RID: 5575 RVA: 0x00098B8C File Offset: 0x00096D8C
		public override float CalculateReloadSpeed(Agent userAgent, float baseSpeed)
		{
			float baseNumber = base.BaseModel.CalculateReloadSpeed(userAgent, baseSpeed);
			ExplainedNumber explainedNumber = new ExplainedNumber(baseNumber, false, null);
			if (Mission.Current.IsNavalBattle)
			{
				object obj;
				if (userAgent == null)
				{
					obj = null;
				}
				else
				{
					Formation formation = userAgent.Formation;
					obj = ((formation != null) ? formation.Captain : null);
				}
				object obj2 = obj;
				CharacterObject characterObject = ((obj2 != null) ? obj2.Character : null) as CharacterObject;
				if (((userAgent != null) ? userAgent.Character : null) == characterObject)
				{
					characterObject = null;
				}
				if (characterObject != null)
				{
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Boatswain.StreamlinedOperations, userAgent.CurrentBattleEnvironment, characterObject, ref explainedNumber);
				}
				AgentNavalComponent agentNavalComponent = (userAgent != null) ? userAgent.GetComponent<AgentNavalComponent>() : null;
				if (agentNavalComponent != null && agentNavalComponent.SteppedShip != null)
				{
					Figurehead figurehead = (agentNavalComponent.SteppedShip.ShipOrigin as Ship).Figurehead;
					if (figurehead != null && figurehead == DefaultFigureheads.Viper)
					{
						explainedNumber.AddFactor(figurehead.EffectAmount, null);
					}
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x060015C8 RID: 5576 RVA: 0x00098C64 File Offset: 0x00096E64
		public override int CalculateShipSiegeWeaponAmmoCount(IShipOrigin shipOrigin, Agent captain, RangedSiegeWeapon weapon)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber((float)weapon.AmmoCount, false, null);
			CharacterObject characterObject = ((captain != null) ? captain.Character : null) as CharacterObject;
			if (characterObject != null && weapon is Ballista)
			{
				PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Boatswain.SmoothOperator, captain.CurrentBattleEnvironment, characterObject, ref explainedNumber);
			}
			return MathF.Ceiling(explainedNumber.ResultNumber);
		}

		// Token: 0x060015C9 RID: 5577 RVA: 0x00098CC0 File Offset: 0x00096EC0
		public override int CalculateDamage(Agent attackerAgent, float baseDamage)
		{
			int num = base.BaseModel.CalculateDamage(attackerAgent, baseDamage);
			ExplainedNumber explainedNumber = new ExplainedNumber((float)num, false, null);
			CharacterObject character;
			if (attackerAgent.IsHero && (character = (attackerAgent.Character as CharacterObject)) != null)
			{
				PerkHelper.AddPerkBonusForCharacter(NavalPerks.Boatswain.ShipwrightsInsight, attackerAgent.CurrentBattleEnvironment, character, true, ref explainedNumber);
			}
			return MBMath.ClampInt(MathF.Ceiling(explainedNumber.ResultNumber), 0, 2000);
		}
	}
}
