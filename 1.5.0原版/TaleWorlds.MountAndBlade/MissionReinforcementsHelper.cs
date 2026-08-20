using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002A2 RID: 674
	public static class MissionReinforcementsHelper
	{
		// Token: 0x06002577 RID: 9591 RVA: 0x00088B9C File Offset: 0x00086D9C
		public static void OnMissionStart()
		{
			Mission mission = Mission.Current;
			MissionReinforcementsHelper._reinforcementFormationsData = new MissionReinforcementsHelper.ReinforcementFormationData[mission.Teams.Count, 8];
			foreach (Team team in mission.Teams)
			{
				for (int i = 0; i < 8; i++)
				{
					MissionReinforcementsHelper._reinforcementFormationsData[team.TeamIndex, i] = new MissionReinforcementsHelper.ReinforcementFormationData();
				}
			}
			MissionReinforcementsHelper._localInitTime = 0U;
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x00088C2C File Offset: 0x00086E2C
		[return: TupleElementNames(new string[]
		{
			"origin",
			"formationIndex"
		})]
		public unsafe static List<ValueTuple<IAgentOriginBase, int>> GetReinforcementAssignments(BattleSideEnum battleSide, List<IAgentOriginBase> troopOrigins)
		{
			Mission mission = Mission.Current;
			MissionReinforcementsHelper._localInitTime += 1U;
			List<ValueTuple<IAgentOriginBase, int>> list = new List<ValueTuple<IAgentOriginBase, int>>();
			PriorityQueue<MissionReinforcementsHelper.ReinforcementFormationPriority, Formation> priorityQueue = new PriorityQueue<MissionReinforcementsHelper.ReinforcementFormationPriority, Formation>(new MissionReinforcementsHelper.ReinforcementFormationPreferenceComparer());
			foreach (IAgentOriginBase agentOriginBase in troopOrigins)
			{
				priorityQueue.Clear();
				FormationClass agentTroopClass = Mission.Current.GetAgentTroopClass(battleSide, agentOriginBase.Troop);
				bool isPlayerSide = Mission.Current.PlayerTeam.Side == battleSide;
				Team agentTeam = Mission.GetAgentTeam(agentOriginBase, isPlayerSide);
				foreach (Formation formation in agentTeam.FormationsIncludingEmpty)
				{
					int formationIndex = (int)formation.FormationIndex;
					if (formation.GetReadonlyMovementOrderReference()->OrderEnum != MovementOrder.MovementOrderEnum.Retreat)
					{
						MissionReinforcementsHelper.ReinforcementFormationData reinforcementFormationData = MissionReinforcementsHelper._reinforcementFormationsData[agentTeam.TeamIndex, formationIndex];
						if (!reinforcementFormationData.IsInitialized(MissionReinforcementsHelper._localInitTime))
						{
							reinforcementFormationData.Initialize(formation, MissionReinforcementsHelper._localInitTime);
						}
						MissionReinforcementsHelper.ReinforcementFormationPriority priority = reinforcementFormationData.GetPriority(agentTroopClass);
						if (priorityQueue.IsEmpty<KeyValuePair<MissionReinforcementsHelper.ReinforcementFormationPriority, Formation>>() || priority >= priorityQueue.Peek().Key)
						{
							priorityQueue.Enqueue(priority, formation);
						}
					}
				}
				Formation formation2 = MissionReinforcementsHelper.FindBestFormationAmong(priorityQueue);
				if (formation2 == null)
				{
					formation2 = agentTeam.GetFormation(agentTroopClass);
				}
				int formationIndex2 = (int)formation2.FormationIndex;
				MissionReinforcementsHelper._reinforcementFormationsData[formation2.Team.TeamIndex, formationIndex2].AddProspectiveTroop(agentTroopClass);
				ValueTuple<IAgentOriginBase, int> item = new ValueTuple<IAgentOriginBase, int>(agentOriginBase, formationIndex2);
				list.Add(item);
			}
			return list;
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x00088E00 File Offset: 0x00087000
		public static void OnMissionEnd()
		{
			MissionReinforcementsHelper._reinforcementFormationsData = null;
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x00088E08 File Offset: 0x00087008
		private static Formation FindBestFormationAmong(PriorityQueue<MissionReinforcementsHelper.ReinforcementFormationPriority, Formation> matchingFormations)
		{
			Formation formation = null;
			float num = float.MinValue;
			if (!matchingFormations.IsEmpty<KeyValuePair<MissionReinforcementsHelper.ReinforcementFormationPriority, Formation>>())
			{
				int key = (int)matchingFormations.Peek().Key;
				foreach (KeyValuePair<MissionReinforcementsHelper.ReinforcementFormationPriority, Formation> keyValuePair in matchingFormations)
				{
					int key2 = (int)keyValuePair.Key;
					if (key2 < key)
					{
						break;
					}
					Formation value = keyValuePair.Value;
					if (key2 == 3 || key2 == 4)
					{
						if (formation == null || value.FormationIndex < formation.FormationIndex)
						{
							formation = value;
						}
					}
					else
					{
						float formationReinforcementScore = MissionReinforcementsHelper.GetFormationReinforcementScore(value);
						if (formationReinforcementScore > num)
						{
							num = formationReinforcementScore;
							formation = value;
						}
					}
				}
			}
			return formation;
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x00088EC0 File Offset: 0x000870C0
		private static float GetFormationReinforcementScore(Formation formation)
		{
			Mission mission = Mission.Current;
			float num = (float)formation.CountOfUnits / (float)Math.Max(1, formation.Team.ActiveAgents.Count);
			float num2 = MathF.Max(0f, 1f - num);
			float num3 = 0f;
			Team team = formation.Team;
			DefaultMissionDeploymentPlan defaultMissionDeploymentPlan;
			if (mission.GetDeploymentPlan<DefaultMissionDeploymentPlan>(out defaultMissionDeploymentPlan) && formation.HasBeenPositioned && defaultMissionDeploymentPlan.IsReinforcementPlanMade(team))
			{
				Vec2 asVec = defaultMissionDeploymentPlan.GetMeanPosition(team, false).AsVec2;
				float num4 = formation.CurrentPosition.DistanceSquared(asVec);
				float num5 = MathF.Min(1f, num4 / 62500f);
				num3 = MathF.Max(0f, 1f - num5);
			}
			return 0.6f * num2 + 0.4f * num3;
		}

		// Token: 0x04000E7E RID: 3710
		private const float DominantClassThreshold = 0.5f;

		// Token: 0x04000E7F RID: 3711
		private const float CommonClassThreshold = 0.25f;

		// Token: 0x04000E80 RID: 3712
		private static uint _localInitTime;

		// Token: 0x04000E81 RID: 3713
		private static MissionReinforcementsHelper.ReinforcementFormationData[,] _reinforcementFormationsData;

		// Token: 0x02000578 RID: 1400
		public enum ReinforcementFormationPriority
		{
			// Token: 0x04001E7E RID: 7806
			Dominant = 6,
			// Token: 0x04001E7F RID: 7807
			Common = 5,
			// Token: 0x04001E80 RID: 7808
			EmptyRepresentativeMatch = 4,
			// Token: 0x04001E81 RID: 7809
			EmptyNoMatch = 3,
			// Token: 0x04001E82 RID: 7810
			AlternativeDominant = 2,
			// Token: 0x04001E83 RID: 7811
			AlternativeCommon = 1,
			// Token: 0x04001E84 RID: 7812
			Default = 0
		}

		// Token: 0x02000579 RID: 1401
		public class ReinforcementFormationPreferenceComparer : IComparer<MissionReinforcementsHelper.ReinforcementFormationPriority>
		{
			// Token: 0x06003DB7 RID: 15799 RVA: 0x000F55B8 File Offset: 0x000F37B8
			public int Compare(MissionReinforcementsHelper.ReinforcementFormationPriority left, MissionReinforcementsHelper.ReinforcementFormationPriority right)
			{
				if (right < left)
				{
					return 1;
				}
				if (right > left)
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x0200057A RID: 1402
		public class ReinforcementFormationData
		{
			// Token: 0x06003DB9 RID: 15801 RVA: 0x000F55DE File Offset: 0x000F37DE
			public ReinforcementFormationData()
			{
				this._initTime = 0U;
				this._expectedTroopCountPerClass = new int[4];
				this._expectedTotalTroopCount = 0;
				this._isClassified = false;
				this._representativeClass = FormationClass.NumberOfAllFormations;
				this._troopClasses = new bool[4];
			}

			// Token: 0x06003DBA RID: 15802 RVA: 0x000F561C File Offset: 0x000F381C
			public void Initialize(Formation formation, uint initTime)
			{
				int countOfUnits = formation.CountOfUnits;
				this._expectedTroopCountPerClass[0] = (int)(formation.QuerySystem.InfantryUnitRatio * (float)countOfUnits);
				this._expectedTroopCountPerClass[1] = (int)(formation.QuerySystem.RangedUnitRatio * (float)countOfUnits);
				this._expectedTroopCountPerClass[2] = (int)(formation.QuerySystem.CavalryUnitRatio * (float)countOfUnits);
				this._expectedTroopCountPerClass[3] = (int)(formation.QuerySystem.RangedCavalryUnitRatio * (float)countOfUnits);
				this._expectedTotalTroopCount = countOfUnits;
				this._isClassified = false;
				this._representativeClass = formation.RepresentativeClass;
				this._initTime = initTime;
			}

			// Token: 0x06003DBB RID: 15803 RVA: 0x000F56B0 File Offset: 0x000F38B0
			public void AddProspectiveTroop(FormationClass troopClass)
			{
				this._expectedTroopCountPerClass[(int)troopClass]++;
				this._expectedTotalTroopCount++;
				this._isClassified = false;
			}

			// Token: 0x06003DBC RID: 15804 RVA: 0x000F56E5 File Offset: 0x000F38E5
			public bool IsInitialized(uint initTime)
			{
				return initTime == this._initTime;
			}

			// Token: 0x06003DBD RID: 15805 RVA: 0x000F56F0 File Offset: 0x000F38F0
			public MissionReinforcementsHelper.ReinforcementFormationPriority GetPriority(FormationClass troopClass)
			{
				if (this._expectedTotalTroopCount == 0)
				{
					if (this._representativeClass == troopClass)
					{
						return MissionReinforcementsHelper.ReinforcementFormationPriority.EmptyRepresentativeMatch;
					}
					return MissionReinforcementsHelper.ReinforcementFormationPriority.EmptyNoMatch;
				}
				else
				{
					if (!this._isClassified)
					{
						this.Classify();
					}
					bool flag;
					if (this.HasTroopClass(troopClass, out flag))
					{
						if (!flag)
						{
							return MissionReinforcementsHelper.ReinforcementFormationPriority.Common;
						}
						return MissionReinforcementsHelper.ReinforcementFormationPriority.Dominant;
					}
					else
					{
						FormationClass troopClass2 = troopClass.AlternativeClass();
						if (!this.HasTroopClass(troopClass2, out flag))
						{
							return MissionReinforcementsHelper.ReinforcementFormationPriority.Default;
						}
						if (!flag)
						{
							return MissionReinforcementsHelper.ReinforcementFormationPriority.AlternativeCommon;
						}
						return MissionReinforcementsHelper.ReinforcementFormationPriority.AlternativeDominant;
					}
				}
			}

			// Token: 0x06003DBE RID: 15806 RVA: 0x000F5750 File Offset: 0x000F3950
			private void Classify()
			{
				if (this._expectedTotalTroopCount > 0)
				{
					int num = -1;
					int num2 = 4;
					for (int i = 0; i < num2; i++)
					{
						float num3 = (float)this._expectedTroopCountPerClass[i] / (float)this._expectedTotalTroopCount;
						this._troopClasses[i] = (num3 >= 0.25f);
						if (num3 > 0.5f)
						{
							num = i;
							break;
						}
					}
					if (num >= 0)
					{
						this.ResetClassAssignments();
						this._troopClasses[num] = true;
					}
				}
				else
				{
					this.ResetClassAssignments();
				}
				this._isClassified = true;
			}

			// Token: 0x06003DBF RID: 15807 RVA: 0x000F57CC File Offset: 0x000F39CC
			private bool HasTroopClass(FormationClass troopClass, out bool isDominant)
			{
				int num = 0;
				for (int i = 0; i < 4; i++)
				{
					if (i == (int)troopClass && this._troopClasses[i])
					{
						num++;
					}
				}
				isDominant = (num == 1);
				return num >= 1;
			}

			// Token: 0x06003DC0 RID: 15808 RVA: 0x000F5808 File Offset: 0x000F3A08
			private void ResetClassAssignments()
			{
				int num = 4;
				for (int i = 0; i < num; i++)
				{
					this._troopClasses[i] = false;
				}
			}

			// Token: 0x04001E85 RID: 7813
			private uint _initTime;

			// Token: 0x04001E86 RID: 7814
			private bool _isClassified;

			// Token: 0x04001E87 RID: 7815
			private int[] _expectedTroopCountPerClass;

			// Token: 0x04001E88 RID: 7816
			private int _expectedTotalTroopCount;

			// Token: 0x04001E89 RID: 7817
			private bool[] _troopClasses;

			// Token: 0x04001E8A RID: 7818
			private FormationClass _representativeClass;
		}
	}
}
