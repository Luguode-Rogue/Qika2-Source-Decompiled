using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace SandBox.GameComponents
{
	// Token: 0x020000C9 RID: 201
	public class SandboxBattleSpawnModel : BattleSpawnModel
	{
		// Token: 0x0600083F RID: 2111 RVA: 0x0003AB18 File Offset: 0x00038D18
		public override void OnMissionStart()
		{
			MissionReinforcementsHelper.OnMissionStart();
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0003AB1F File Offset: 0x00038D1F
		public override void OnMissionEnd()
		{
			MissionReinforcementsHelper.OnMissionEnd();
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x0003AB28 File Offset: 0x00038D28
		[return: TupleElementNames(new string[]
		{
			"origin",
			"formationIndex"
		})]
		public override List<ValueTuple<IAgentOriginBase, int>> GetInitialSpawnAssignments(BattleSideEnum battleSide, List<IAgentOriginBase> troopOrigins)
		{
			List<ValueTuple<IAgentOriginBase, int>> list = new List<ValueTuple<IAgentOriginBase, int>>();
			SandboxBattleSpawnModel.FormationOrderOfBattleConfiguration[] array;
			if (SandboxBattleSpawnModel.GetOrderOfBattleConfigurationsForFormations(battleSide, troopOrigins, out array))
			{
				using (List<IAgentOriginBase>.Enumerator enumerator = troopOrigins.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IAgentOriginBase agentOriginBase = enumerator.Current;
						SandboxBattleSpawnModel.OrderOfBattleInnerClassType orderOfBattleInnerClassType;
						FormationClass formationClass = SandboxBattleSpawnModel.FindBestOrderOfBattleFormationClassAssignmentForTroop(battleSide, agentOriginBase, array, out orderOfBattleInnerClassType);
						ValueTuple<IAgentOriginBase, int> item = new ValueTuple<IAgentOriginBase, int>(agentOriginBase, (int)formationClass);
						list.Add(item);
						if (orderOfBattleInnerClassType == SandboxBattleSpawnModel.OrderOfBattleInnerClassType.PrimaryClass)
						{
							SandboxBattleSpawnModel.FormationOrderOfBattleConfiguration[] array2 = array;
							FormationClass formationClass2 = formationClass;
							array2[(int)formationClass2].PrimaryClassTroopCount = array2[(int)formationClass2].PrimaryClassTroopCount + 1;
						}
						else if (orderOfBattleInnerClassType == SandboxBattleSpawnModel.OrderOfBattleInnerClassType.SecondaryClass)
						{
							SandboxBattleSpawnModel.FormationOrderOfBattleConfiguration[] array3 = array;
							FormationClass formationClass3 = formationClass;
							array3[(int)formationClass3].SecondaryClassTroopCount = array3[(int)formationClass3].SecondaryClassTroopCount + 1;
						}
					}
					return list;
				}
			}
			foreach (IAgentOriginBase agentOriginBase2 in troopOrigins)
			{
				ValueTuple<IAgentOriginBase, int> item2 = new ValueTuple<IAgentOriginBase, int>(agentOriginBase2, (int)Mission.Current.GetAgentTroopClass(battleSide, agentOriginBase2.Troop));
				list.Add(item2);
			}
			return list;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0003AC2C File Offset: 0x00038E2C
		[return: TupleElementNames(new string[]
		{
			"origin",
			"formationIndex"
		})]
		public override List<ValueTuple<IAgentOriginBase, int>> GetReinforcementAssignments(BattleSideEnum battleSide, List<IAgentOriginBase> troopOrigins)
		{
			return MissionReinforcementsHelper.GetReinforcementAssignments(battleSide, troopOrigins);
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0003AC38 File Offset: 0x00038E38
		private static bool GetOrderOfBattleConfigurationsForFormations(BattleSideEnum battleSide, List<IAgentOriginBase> troopOrigins, out SandboxBattleSpawnModel.FormationOrderOfBattleConfiguration[] formationOrderOfBattleConfigurations)
		{
			formationOrderOfBattleConfigurations = new SandboxBattleSpawnModel.FormationOrderOfBattleConfiguration[8];
			Campaign campaign = Campaign.Current;
			OrderOfBattleCampaignBehavior orderOfBattleCampaignBehavior = (campaign != null) ? campaign.GetCampaignBehavior<OrderOfBattleCampaignBehavior>() : null;
			if (orderOfBattleCampaignBehavior == null)
			{
				return false;
			}
			for (int i = 0; i < 8; i++)
			{
				OrderOfBattleCampaignBehavior orderOfBattleCampaignBehavior2 = orderOfBattleCampaignBehavior;
				int formationIndex = i;
				bool isSiegeBattle = Mission.Current.IsSiegeBattle;
				MobileParty mainParty = MobileParty.MainParty;
				if (orderOfBattleCampaignBehavior2.GetFormationDataAtIndex(formationIndex, isSiegeBattle, ((mainParty != null) ? mainParty.Army : null) != null) == null)
				{
					return false;
				}
			}
			int[] array = SandboxBattleSpawnModel.CalculateTroopCountsPerDefaultFormation(battleSide, troopOrigins);
			for (int j = 0; j < 8; j++)
			{
				OrderOfBattleCampaignBehavior orderOfBattleCampaignBehavior3 = orderOfBattleCampaignBehavior;
				int formationIndex2 = j;
				bool isSiegeBattle2 = Mission.Current.IsSiegeBattle;
				MobileParty mainParty2 = MobileParty.MainParty;
				OrderOfBattleCampaignBehavior.OrderOfBattleFormationData formationDataAtIndex = orderOfBattleCampaignBehavior3.GetFormationDataAtIndex(formationIndex2, isSiegeBattle2, ((mainParty2 != null) ? mainParty2.Army : null) != null);
				formationOrderOfBattleConfigurations[j].OOBFormationClass = formationDataAtIndex.FormationClass;
				formationOrderOfBattleConfigurations[j].Captain = formationDataAtIndex.Captain;
				FormationClass formationClass = FormationClass.NumberOfAllFormations;
				FormationClass formationClass2 = FormationClass.NumberOfAllFormations;
				switch (formationDataAtIndex.FormationClass)
				{
				case DeploymentFormationClass.Infantry:
					formationClass = FormationClass.Infantry;
					break;
				case DeploymentFormationClass.Ranged:
					formationClass = FormationClass.Ranged;
					break;
				case DeploymentFormationClass.Cavalry:
					formationClass = FormationClass.Cavalry;
					break;
				case DeploymentFormationClass.HorseArcher:
					formationClass = FormationClass.HorseArcher;
					break;
				case DeploymentFormationClass.InfantryAndRanged:
					formationClass = FormationClass.Infantry;
					formationClass2 = FormationClass.Ranged;
					break;
				case DeploymentFormationClass.CavalryAndHorseArcher:
					formationClass = FormationClass.Cavalry;
					formationClass2 = FormationClass.HorseArcher;
					break;
				}
				formationOrderOfBattleConfigurations[j].PrimaryFormationClass = formationClass;
				if (formationClass != FormationClass.NumberOfAllFormations)
				{
					formationOrderOfBattleConfigurations[j].PrimaryClassDesiredTroopCount = (int)Math.Ceiling((double)((float)array[(int)formationClass] * ((float)formationDataAtIndex.PrimaryClassWeight / 100f)));
				}
				formationOrderOfBattleConfigurations[j].SecondaryFormationClass = formationClass2;
				if (formationClass2 != FormationClass.NumberOfAllFormations)
				{
					formationOrderOfBattleConfigurations[j].SecondaryClassDesiredTroopCount = (int)Math.Ceiling((double)((float)array[(int)formationClass2] * ((float)formationDataAtIndex.SecondaryClassWeight / 100f)));
				}
			}
			return true;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0003ADD4 File Offset: 0x00038FD4
		private static int[] CalculateTroopCountsPerDefaultFormation(BattleSideEnum battleSide, List<IAgentOriginBase> troopOrigins)
		{
			int[] array = new int[4];
			foreach (IAgentOriginBase agentOriginBase in troopOrigins)
			{
				FormationClass formationClass = Mission.Current.GetAgentTroopClass(battleSide, agentOriginBase.Troop).DefaultClass();
				array[(int)formationClass]++;
			}
			return array;
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0003AE48 File Offset: 0x00039048
		private static FormationClass FindBestOrderOfBattleFormationClassAssignmentForTroop(BattleSideEnum battleSide, IAgentOriginBase origin, SandboxBattleSpawnModel.FormationOrderOfBattleConfiguration[] formationOrderOfBattleConfigurations, out SandboxBattleSpawnModel.OrderOfBattleInnerClassType bestClassInnerClassType)
		{
			FormationClass formationClass = Mission.Current.GetAgentTroopClass(battleSide, origin.Troop).DefaultClass();
			FormationClass result = formationClass;
			float num = float.MinValue;
			bestClassInnerClassType = SandboxBattleSpawnModel.OrderOfBattleInnerClassType.None;
			for (int i = 0; i < 8; i++)
			{
				CharacterObject characterObject;
				if (origin.Troop.IsHero && (characterObject = (origin.Troop as CharacterObject)) != null && characterObject.HeroObject == formationOrderOfBattleConfigurations[i].Captain)
				{
					result = (FormationClass)i;
					bestClassInnerClassType = SandboxBattleSpawnModel.OrderOfBattleInnerClassType.None;
					break;
				}
				if (formationClass == formationOrderOfBattleConfigurations[i].PrimaryFormationClass)
				{
					float num2 = (float)formationOrderOfBattleConfigurations[i].PrimaryClassDesiredTroopCount;
					float num3 = (float)formationOrderOfBattleConfigurations[i].PrimaryClassTroopCount;
					float num4 = 1f - num3 / (num2 + 1f);
					if (num4 > num)
					{
						result = (FormationClass)i;
						bestClassInnerClassType = SandboxBattleSpawnModel.OrderOfBattleInnerClassType.PrimaryClass;
						num = num4;
					}
				}
				else if (formationClass == formationOrderOfBattleConfigurations[i].SecondaryFormationClass)
				{
					float num5 = (float)formationOrderOfBattleConfigurations[i].SecondaryClassDesiredTroopCount;
					float num6 = (float)formationOrderOfBattleConfigurations[i].SecondaryClassTroopCount;
					float num7 = 1f - num6 / (num5 + 1f);
					if (num7 > num)
					{
						result = (FormationClass)i;
						bestClassInnerClassType = SandboxBattleSpawnModel.OrderOfBattleInnerClassType.SecondaryClass;
						num = num7;
					}
				}
			}
			return result;
		}

		// Token: 0x020001E8 RID: 488
		private enum OrderOfBattleInnerClassType
		{
			// Token: 0x040008F5 RID: 2293
			None,
			// Token: 0x040008F6 RID: 2294
			PrimaryClass,
			// Token: 0x040008F7 RID: 2295
			SecondaryClass
		}

		// Token: 0x020001E9 RID: 489
		private struct FormationOrderOfBattleConfiguration
		{
			// Token: 0x040008F8 RID: 2296
			public DeploymentFormationClass OOBFormationClass;

			// Token: 0x040008F9 RID: 2297
			public FormationClass PrimaryFormationClass;

			// Token: 0x040008FA RID: 2298
			public int PrimaryClassTroopCount;

			// Token: 0x040008FB RID: 2299
			public int PrimaryClassDesiredTroopCount;

			// Token: 0x040008FC RID: 2300
			public FormationClass SecondaryFormationClass;

			// Token: 0x040008FD RID: 2301
			public int SecondaryClassTroopCount;

			// Token: 0x040008FE RID: 2302
			public int SecondaryClassDesiredTroopCount;

			// Token: 0x040008FF RID: 2303
			public Hero Captain;
		}
	}
}
