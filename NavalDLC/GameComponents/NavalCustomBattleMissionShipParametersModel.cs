using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010A RID: 266
	public class NavalCustomBattleMissionShipParametersModel : MissionShipParametersModel
	{
		// Token: 0x06001392 RID: 5010 RVA: 0x0008EAB4 File Offset: 0x0008CCB4
		public override int CalculateMainDeckCrewSize(IShipOrigin shipOrigin, Agent formationUnit)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber((float)shipOrigin.MainDeckCrewCapacity, false, null);
			return MathF.Min(MathF.Ceiling(explainedNumber.ResultNumber), shipOrigin.TotalCrewCapacity);
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0008EAE8 File Offset: 0x0008CCE8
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

		// Token: 0x06001394 RID: 5012 RVA: 0x0008EB48 File Offset: 0x0008CD48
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
