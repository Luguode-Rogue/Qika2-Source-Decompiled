using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000144 RID: 324
	public class NavalMissionShipParametersModel : MissionShipParametersModel
	{
		// Token: 0x060015C3 RID: 5571 RVA: 0x00098A3C File Offset: 0x00096C3C
		public override int CalculateMainDeckCrewSize(IShipOrigin shipOrigin, Agent formationUnit)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber((float)shipOrigin.MainDeckCrewCapacity, false, null);
			object obj;
			if (formationUnit == null)
			{
				obj = null;
			}
			else
			{
				IAgentOriginBase origin = formationUnit.Origin;
				obj = ((origin != null) ? origin.BattleCombatant : null);
			}
			PartyBase partyBase = (PartyBase)obj;
			MobileParty mobileParty = (partyBase != null && partyBase.IsMobile) ? partyBase.MobileParty : null;
			if (mobileParty != null)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.PopularCaptain, BattleEnvironment.Naval, mobileParty, false, ref explainedNumber);
			}
			return MathF.Min(MathF.Ceiling(explainedNumber.ResultNumber), shipOrigin.TotalCrewCapacity);
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x00098AB8 File Offset: 0x00096CB8
		public override float CalculateWindBonus(IShipOrigin shipOrigin, Agent captain, float baseSailForceMagnitude)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(baseSailForceMagnitude, false, null);
			if (captain != null)
			{
				CharacterObject characterObject = captain.Character as CharacterObject;
				if (characterObject != null)
				{
					int skillValue = characterObject.GetSkillValue(NavalSkills.Shipmaster);
					SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.WindBonus, ref explainedNumber, skillValue);
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Shipmaster.Windborne, captain.CurrentBattleEnvironment, characterObject, ref explainedNumber);
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x00098B18 File Offset: 0x00096D18
		public override float CalculateOarForceMultiplier(Agent pilotAgent, float baseOarForceMultiplier)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(baseOarForceMultiplier, false, null);
			explainedNumber.LimitMin(0f);
			Agent agent;
			if (pilotAgent == null)
			{
				agent = null;
			}
			else
			{
				Formation formation = pilotAgent.Formation;
				agent = ((formation != null) ? formation.Captain : null);
			}
			Agent agent2 = agent;
			if (agent2 != null)
			{
				CharacterObject characterObject = agent2.Character as CharacterObject;
				if (characterObject != null)
				{
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Shipmaster.ChainToOars, agent2.CurrentBattleEnvironment, characterObject, ref explainedNumber);
				}
			}
			return explainedNumber.ResultNumber;
		}
	}
}
