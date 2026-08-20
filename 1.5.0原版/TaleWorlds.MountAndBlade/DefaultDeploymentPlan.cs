using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000211 RID: 529
	public class DefaultDeploymentPlan
	{
		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06001EB5 RID: 7861 RVA: 0x0006A3D0 File Offset: 0x000685D0
		public bool SpawnWithHorses
		{
			get
			{
				return this._spawnWithHorses;
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x0006A3D8 File Offset: 0x000685D8
		public int PlanCount
		{
			get
			{
				return this._planCount;
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001EB7 RID: 7863 RVA: 0x0006A3E0 File Offset: 0x000685E0
		// (set) Token: 0x06001EB8 RID: 7864 RVA: 0x0006A3E8 File Offset: 0x000685E8
		public bool IsPlanMade { get; private set; }

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001EB9 RID: 7865 RVA: 0x0006A3F1 File Offset: 0x000685F1
		// (set) Token: 0x06001EBA RID: 7866 RVA: 0x0006A3F9 File Offset: 0x000685F9
		public float SpawnPathOffset { get; private set; }

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001EBB RID: 7867 RVA: 0x0006A402 File Offset: 0x00068602
		// (set) Token: 0x06001EBC RID: 7868 RVA: 0x0006A40A File Offset: 0x0006860A
		public float TargetOffset { get; private set; }

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06001EBD RID: 7869 RVA: 0x0006A413 File Offset: 0x00068613
		public bool IsSafeToDeploy
		{
			get
			{
				return this.SafetyScore >= 50f;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001EBE RID: 7870 RVA: 0x0006A425 File Offset: 0x00068625
		// (set) Token: 0x06001EBF RID: 7871 RVA: 0x0006A42D File Offset: 0x0006862D
		public float SafetyScore { get; private set; }

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001EC0 RID: 7872 RVA: 0x0006A438 File Offset: 0x00068638
		public int FootTroopCount
		{
			get
			{
				int num = 0;
				for (int i = 0; i < 11; i++)
				{
					num += this._formationFootTroopCounts[i];
				}
				return num;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x0006A460 File Offset: 0x00068660
		public int MountedTroopCount
		{
			get
			{
				int num = 0;
				for (int i = 0; i < 11; i++)
				{
					num += this._formationMountedTroopCounts[i];
				}
				return num;
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001EC2 RID: 7874 RVA: 0x0006A488 File Offset: 0x00068688
		public int TroopCount
		{
			get
			{
				int num = 0;
				for (int i = 0; i < 11; i++)
				{
					num += this._formationFootTroopCounts[i] + this._formationMountedTroopCounts[i];
				}
				return num;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001EC3 RID: 7875 RVA: 0x0006A4B9 File Offset: 0x000686B9
		public Vec3 MeanPosition
		{
			get
			{
				return this._meanPosition;
			}
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x0006A4C1 File Offset: 0x000686C1
		public static DefaultDeploymentPlan CreateInitialPlan(Mission mission, Team team)
		{
			return new DefaultDeploymentPlan(mission, team, false, null, 0f);
		}

		// Token: 0x06001EC5 RID: 7877 RVA: 0x0006A4D1 File Offset: 0x000686D1
		public static DefaultDeploymentPlan CreateReinforcementPlan(Mission mission, Team team)
		{
			return new DefaultDeploymentPlan(mission, team, true, null, 0f);
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x0006A4E1 File Offset: 0x000686E1
		public static DefaultDeploymentPlan CreateReinforcementPlanWithSpawnPath(Mission mission, Team team, SpawnPathData spawnPathData, float reinforcementOffset)
		{
			return new DefaultDeploymentPlan(mission, team, true, spawnPathData, reinforcementOffset);
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x0006A4F0 File Offset: 0x000686F0
		private DefaultDeploymentPlan(Mission mission, Team team, bool isReinforcement, SpawnPathData spawnPathData, float spawnPathReinforcementOffset = 0f)
		{
			this._mission = mission;
			this._planCount = 0;
			this.Team = team;
			this.IsReinforcement = isReinforcement;
			this.SpawnPathData = spawnPathData;
			int num = 11;
			this._formationPlans = new DefaultFormationDeploymentPlan[num];
			this._formationFootTroopCounts = new int[num];
			this._formationMountedTroopCounts = new int[num];
			this._meanPosition = Vec3.Zero;
			this.IsPlanMade = false;
			this.SpawnPathOffset = 0f;
			this.SpawnPathReinforcementOffset = spawnPathReinforcementOffset;
			this.TargetOffset = 0f;
			this.SafetyScore = 100f;
			for (int i = 0; i < this._formationPlans.Length; i++)
			{
				FormationClass fClass = (FormationClass)i;
				this._formationPlans[i] = new DefaultFormationDeploymentPlan(fClass);
			}
			for (int j = 0; j < 4; j++)
			{
				this._deploymentFlanks[j] = new SortedList<FormationDeploymentOrder, DefaultFormationDeploymentPlan>(FormationDeploymentOrder.GetComparer());
			}
			this.ClearAddedTroops();
			this.ClearPlan();
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x0006A5E2 File Offset: 0x000687E2
		public void SetSpawnWithHorses(bool value)
		{
			this._spawnWithHorses = value;
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x0006A5EB File Offset: 0x000687EB
		public void MakeDeploymentPlan(FormationSceneSpawnEntry[,] formationSceneSpawnEntries = null)
		{
			this.PlanFormationDimensions();
			if (this._mission.HasSpawnPath)
			{
				this.PlanFieldBattleDeploymentFromSpawnPath();
			}
			else if (this._mission.IsFieldBattle)
			{
				this.PlanFieldBattleDeploymentFromSceneData(formationSceneSpawnEntries);
			}
			else
			{
				this.PlanBattleDeploymentFromSceneData(formationSceneSpawnEntries);
			}
			this.ComputeMeanPosition();
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x0006A62C File Offset: 0x0006882C
		public void ClearPlan()
		{
			DefaultFormationDeploymentPlan[] formationPlans = this._formationPlans;
			for (int i = 0; i < formationPlans.Length; i++)
			{
				formationPlans[i].Clear();
			}
			SortedList<FormationDeploymentOrder, DefaultFormationDeploymentPlan>[] deploymentFlanks = this._deploymentFlanks;
			for (int i = 0; i < deploymentFlanks.Length; i++)
			{
				deploymentFlanks[i].Clear();
			}
			this.IsPlanMade = false;
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x0006A67C File Offset: 0x0006887C
		public void ClearAddedTroops()
		{
			for (int i = 0; i < 11; i++)
			{
				this._formationFootTroopCounts[i] = 0;
				this._formationMountedTroopCounts[i] = 0;
			}
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x0006A6A8 File Offset: 0x000688A8
		public void AddTroops(FormationClass formationClass, int footTroopCount, int mountedTroopCount)
		{
			if (footTroopCount + mountedTroopCount > 0 && formationClass < FormationClass.NumberOfAllFormationsWithUnset)
			{
				this._formationFootTroopCounts[(int)formationClass] += footTroopCount;
				this._formationMountedTroopCounts[(int)formationClass] += mountedTroopCount;
			}
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x0006A6E4 File Offset: 0x000688E4
		public DefaultFormationDeploymentPlan GetFormationPlan(FormationClass fClass)
		{
			return this._formationPlans[(int)fClass];
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x0006A6F0 File Offset: 0x000688F0
		public bool GetFormationDeploymentFrame(FormationClass fClass, out MatrixFrame frame)
		{
			DefaultFormationDeploymentPlan formationPlan = this.GetFormationPlan(fClass);
			if (formationPlan.HasFrame())
			{
				frame = formationPlan.GetFrame();
				return true;
			}
			frame = MatrixFrame.Identity;
			return false;
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x0006A728 File Offset: 0x00068928
		public bool GetFirstValidFormationFrame(out MatrixFrame frame, bool checkDimensions)
		{
			foreach (DefaultFormationDeploymentPlan defaultFormationDeploymentPlan in this._formationPlans)
			{
				if (defaultFormationDeploymentPlan.HasFrame() && (!checkDimensions || defaultFormationDeploymentPlan.HasDimensions))
				{
					frame = defaultFormationDeploymentPlan.GetFrame();
					return true;
				}
			}
			frame = MatrixFrame.Identity;
			return false;
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x0006A77C File Offset: 0x0006897C
		public MatrixFrame ComputeFormationsCenterFrameAndExtents(bool ignoreDimensionlessFormations, out Vec2 halfExtents)
		{
			MatrixFrame matrixFrame;
			this.GetFirstValidFormationFrame(out matrixFrame, true);
			float num = float.MinValue;
			float num2 = float.MaxValue;
			float num3 = float.MaxValue;
			float num4 = float.MinValue;
			foreach (DefaultFormationDeploymentPlan defaultFormationDeploymentPlan in this._formationPlans)
			{
				if (defaultFormationDeploymentPlan.HasFrame() && (!ignoreDimensionlessFormations || defaultFormationDeploymentPlan.HasDimensions))
				{
					MatrixFrame frame = defaultFormationDeploymentPlan.GetFrame();
					MatrixFrame matrixFrame2 = matrixFrame.TransformToLocal(frame);
					float num5 = defaultFormationDeploymentPlan.PlannedWidth * 0.5f;
					float plannedDepth = defaultFormationDeploymentPlan.PlannedDepth;
					float num6 = MathF.Abs(matrixFrame2.rotation.s.x) * num5 + MathF.Abs(matrixFrame2.rotation.f.x) * plannedDepth;
					float num7 = MathF.Abs(matrixFrame2.rotation.s.y) * num5;
					float num8 = MathF.Abs(matrixFrame2.rotation.s.y) * num5 + MathF.Abs(matrixFrame2.rotation.f.y) * plannedDepth;
					float b = matrixFrame2.origin.y + num7;
					float b2 = matrixFrame2.origin.y - num8;
					float b3 = matrixFrame2.origin.x - num6;
					float b4 = matrixFrame2.origin.x + num6;
					num = MathF.Max(num, b);
					num2 = MathF.Min(num2, b2);
					num3 = MathF.Min(num3, b3);
					num4 = MathF.Max(num4, b4);
				}
			}
			float x = (num3 + num4) * 0.5f;
			float y = (num2 + num) * 0.5f;
			halfExtents = new Vec2((num4 - num3) / 2f, (num - num2) / 2f);
			Vec3 vec = new Vec3(x, y, 0f, -1f);
			Vec3 vec2 = matrixFrame.TransformToParent(vec);
			vec2.z = Mission.Current.Scene.GetTerrainHeight(vec2.AsVec2, true);
			return new MatrixFrame(ref matrixFrame.rotation, ref vec2);
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x0006A98C File Offset: 0x00068B8C
		public bool IsPlanSuitableForFormations(ValueTuple<int, int>[] troopDataPerFormationClass)
		{
			if (troopDataPerFormationClass.Length == 11)
			{
				for (int i = 0; i < 11; i++)
				{
					FormationClass fClass = (FormationClass)i;
					DefaultFormationDeploymentPlan formationPlan = this.GetFormationPlan(fClass);
					ValueTuple<int, int> valueTuple = troopDataPerFormationClass[i];
					if (formationPlan.PlannedFootTroopCount != valueTuple.Item1 || formationPlan.PlannedMountedTroopCount != valueTuple.Item2)
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x0006A9E0 File Offset: 0x00068BE0
		public void UpdateSafetyScore()
		{
			if (this._mission.Teams == null)
			{
				return;
			}
			float num = 100f;
			Team team = (this.Team.Side == BattleSideEnum.Attacker) ? this._mission.Teams.Defender : ((this.Team.Side == BattleSideEnum.Defender) ? this._mission.Teams.Attacker : null);
			if (team != null)
			{
				foreach (Formation formation in team.FormationsIncludingEmpty)
				{
					if (formation.CountOfUnits > 0)
					{
						float num2 = this._meanPosition.AsVec2.Distance(formation.CachedAveragePosition);
						if (num >= num2)
						{
							num = num2;
						}
					}
				}
			}
			team = ((this.Team.Side == BattleSideEnum.Attacker) ? this._mission.Teams.DefenderAlly : ((this.Team.Side == BattleSideEnum.Defender) ? this._mission.Teams.AttackerAlly : null));
			if (team != null)
			{
				foreach (Formation formation2 in team.FormationsIncludingEmpty)
				{
					if (formation2.CountOfUnits > 0)
					{
						float num3 = this._meanPosition.AsVec2.Distance(formation2.CachedAveragePosition);
						if (num >= num3)
						{
							num = num3;
						}
					}
				}
			}
			this.SafetyScore = num;
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x0006AB68 File Offset: 0x00068D68
		public void SetSpawnPathOffset(float pathOffset = 0f, float targetOffset = 0f)
		{
			this.SpawnPathOffset = pathOffset;
			this.TargetOffset = targetOffset;
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x0006AB78 File Offset: 0x00068D78
		public WorldFrame GetFrameFromFormationSpawnEntity(GameEntity formationSpawnEntity, float depthOffset = 0f)
		{
			MatrixFrame globalFrame = formationSpawnEntity.GetGlobalFrame();
			globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			WorldPosition worldPosition = new WorldPosition(this._mission.Scene, UIntPtr.Zero, globalFrame.origin, false);
			WorldPosition origin = worldPosition;
			if (depthOffset != 0f)
			{
				origin.SetVec2(origin.AsVec2 - depthOffset * globalFrame.rotation.f.AsVec2);
				if (!origin.IsValid || origin.GetNavMesh() == UIntPtr.Zero)
				{
					origin = worldPosition;
				}
			}
			return new WorldFrame(globalFrame.rotation, origin);
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x0006AC14 File Offset: 0x00068E14
		private void PlanFieldBattleDeploymentFromSpawnPath()
		{
			bool teamPlanHasAnyFootTroops = this.FootTroopCount > 0;
			for (int i = 0; i < this._formationPlans.Length; i++)
			{
				FormationClass formationClass = (FormationClass)i;
				int num = this._formationFootTroopCounts[i] + this._formationMountedTroopCounts[i];
				if (num > 0 || (!this.IsReinforcement && (formationClass == FormationClass.NumberOfRegularFormations || formationClass == FormationClass.Bodyguard)))
				{
					DefaultFormationDeploymentPlan defaultFormationDeploymentPlan = this._formationPlans[i];
					FormationDeploymentFlank defaultFlank = defaultFormationDeploymentPlan.GetDefaultFlank(num, teamPlanHasAnyFootTroops, this._spawnWithHorses);
					int offset = (num > 0 || formationClass == FormationClass.NumberOfRegularFormations) ? 0 : 1;
					FormationDeploymentOrder flankDeploymentOrder = defaultFormationDeploymentPlan.GetFlankDeploymentOrder(offset);
					this._deploymentFlanks[(int)defaultFlank].Add(flankDeploymentOrder, defaultFormationDeploymentPlan);
				}
			}
			float horizontalCenterOffset = this.ComputeHorizontalCenterOffset();
			SpawnPathData initialSpawnPathData = this._mission.GetInitialSpawnPathData(this.Team.Side);
			Vec2 asVec;
			Vec2 deployDirection;
			if (this.IsReinforcement)
			{
				MatrixFrame matrixFrame = this.SpawnPathData.GetSpawnFrame(this.SpawnPathReinforcementOffset, true, SpawnPathData.SearchDirection.Forward);
				asVec = matrixFrame.origin.AsVec2;
				matrixFrame = initialSpawnPathData.GetCenterFrame();
				deployDirection = (matrixFrame.origin.AsVec2 - asVec).Normalized();
			}
			else
			{
				initialSpawnPathData.GetSpawnPathFrameFacingTarget(this.SpawnPathOffset, this.TargetOffset, false, out asVec, out deployDirection, true, 0.2f);
			}
			this.DeployFlanks(asVec, deployDirection, horizontalCenterOffset);
			SortedList<FormationDeploymentOrder, DefaultFormationDeploymentPlan>[] deploymentFlanks = this._deploymentFlanks;
			for (int j = 0; j < deploymentFlanks.Length; j++)
			{
				deploymentFlanks[j].Clear();
			}
			this.IsPlanMade = true;
			this._planCount++;
		}

		// Token: 0x06001ED6 RID: 7894 RVA: 0x0006AD94 File Offset: 0x00068F94
		private void PlanFieldBattleDeploymentFromSceneData(FormationSceneSpawnEntry[,] formationSceneSpawnEntries)
		{
			if (formationSceneSpawnEntries == null || formationSceneSpawnEntries.GetLength(0) != 2 || formationSceneSpawnEntries.GetLength(1) != this._formationPlans.Length)
			{
				return;
			}
			int side = (int)this.Team.Side;
			int num = (this.Team.Side == BattleSideEnum.Attacker) ? 0 : 1;
			Dictionary<GameEntity, float> dictionary = new Dictionary<GameEntity, float>();
			bool flag = !this.IsReinforcement;
			for (int i = 0; i < this._formationPlans.Length; i++)
			{
				DefaultFormationDeploymentPlan defaultFormationDeploymentPlan = this._formationPlans[i];
				FormationSceneSpawnEntry formationSceneSpawnEntry = formationSceneSpawnEntries[side, i];
				FormationSceneSpawnEntry formationSceneSpawnEntry2 = formationSceneSpawnEntries[num, i];
				GameEntity gameEntity = flag ? formationSceneSpawnEntry.SpawnEntity : formationSceneSpawnEntry.ReinforcementSpawnEntity;
				GameEntity gameEntity2 = flag ? formationSceneSpawnEntry2.SpawnEntity : formationSceneSpawnEntry2.ReinforcementSpawnEntity;
				if (gameEntity != null && gameEntity2 != null)
				{
					WorldFrame worldFrame = this.ComputeFieldBattleDeploymentFrameForFormation(defaultFormationDeploymentPlan, gameEntity, gameEntity2, ref dictionary);
					defaultFormationDeploymentPlan.SetFrame(worldFrame);
				}
				else
				{
					defaultFormationDeploymentPlan.SetFrame(WorldFrame.Invalid);
				}
				defaultFormationDeploymentPlan.SetSpawnClass(formationSceneSpawnEntry.FormationClass);
			}
			this.IsPlanMade = true;
			this._planCount++;
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x0006AEB8 File Offset: 0x000690B8
		private void PlanBattleDeploymentFromSceneData(FormationSceneSpawnEntry[,] formationSceneSpawnEntries)
		{
			if (formationSceneSpawnEntries == null || formationSceneSpawnEntries.GetLength(0) != 2 || formationSceneSpawnEntries.GetLength(1) != this._formationPlans.Length)
			{
				return;
			}
			int side = (int)this.Team.Side;
			Dictionary<GameEntity, float> dictionary = new Dictionary<GameEntity, float>();
			bool flag = !this.IsReinforcement;
			for (int i = 0; i < this._formationPlans.Length; i++)
			{
				DefaultFormationDeploymentPlan defaultFormationDeploymentPlan = this._formationPlans[i];
				FormationSceneSpawnEntry formationSceneSpawnEntry = formationSceneSpawnEntries[side, i];
				GameEntity gameEntity = flag ? formationSceneSpawnEntry.SpawnEntity : formationSceneSpawnEntry.ReinforcementSpawnEntity;
				if (gameEntity != null)
				{
					float andUpdateSpawnDepth = this.GetAndUpdateSpawnDepth(ref dictionary, gameEntity, defaultFormationDeploymentPlan);
					DefaultFormationDeploymentPlan defaultFormationDeploymentPlan2 = defaultFormationDeploymentPlan;
					WorldFrame frameFromFormationSpawnEntity = this.GetFrameFromFormationSpawnEntity(gameEntity, andUpdateSpawnDepth);
					defaultFormationDeploymentPlan2.SetFrame(frameFromFormationSpawnEntity);
				}
				else
				{
					defaultFormationDeploymentPlan.SetFrame(WorldFrame.Invalid);
				}
				defaultFormationDeploymentPlan.SetSpawnClass(formationSceneSpawnEntry.FormationClass);
			}
			this.IsPlanMade = true;
			this._planCount++;
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x0006AFA0 File Offset: 0x000691A0
		private void PlanFormationDimensions()
		{
			for (int i = 0; i < this._formationPlans.Length; i++)
			{
				int num = this._formationFootTroopCounts[i];
				int num2 = this._formationMountedTroopCounts[i];
				int num3 = num + num2;
				DefaultFormationDeploymentPlan defaultFormationDeploymentPlan = this._formationPlans[i];
				if (num3 > 0)
				{
					bool hasMountedTroops = DefaultMissionDeploymentPlan.HasSignificantMountedTroops(num, num2);
					ValueTuple<float, float> formationSpawnWidthAndDepth = DefaultDeploymentPlan.GetFormationSpawnWidthAndDepth(defaultFormationDeploymentPlan.Class, num3, hasMountedTroops, !this._spawnWithHorses);
					float item = formationSpawnWidthAndDepth.Item1;
					float item2 = formationSpawnWidthAndDepth.Item2;
					defaultFormationDeploymentPlan.SetPlannedDimensions(item, item2);
					defaultFormationDeploymentPlan.SetPlannedTroopCount(num, num2);
				}
			}
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x0006B028 File Offset: 0x00069228
		private void DeployFlanks(Vec2 deployPosition, Vec2 deployDirection, float horizontalCenterOffset)
		{
			ValueTuple<float, float> valueTuple = this.PlanFlankDeployment(FormationDeploymentFlank.Front, deployPosition, deployDirection, 0f, horizontalCenterOffset);
			float item = valueTuple.Item1;
			float num = valueTuple.Item2;
			num += 3f;
			float item2 = this.PlanFlankDeployment(FormationDeploymentFlank.Rear, deployPosition, deployDirection, num, horizontalCenterOffset).Item1;
			float num2 = MathF.Max(item, item2);
			float num3 = this.ComputeFlankDepth(FormationDeploymentFlank.Front, true);
			num3 += 3f;
			float num4 = this.ComputeFlankWidth(FormationDeploymentFlank.Left);
			float horizontalOffset = horizontalCenterOffset + 2f + 0.5f * (num2 + num4);
			this.PlanFlankDeployment(FormationDeploymentFlank.Left, deployPosition, deployDirection, num3, horizontalOffset);
			float num5 = this.ComputeFlankWidth(FormationDeploymentFlank.Right);
			float horizontalOffset2 = horizontalCenterOffset - (2f + 0.5f * (num2 + num5));
			this.PlanFlankDeployment(FormationDeploymentFlank.Right, deployPosition, deployDirection, num3, horizontalOffset2);
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x0006B0E4 File Offset: 0x000692E4
		private void ComputeMeanPosition()
		{
			this._meanPosition = Vec3.Zero;
			Vec2 vec = Vec2.Zero;
			int num = 0;
			foreach (DefaultFormationDeploymentPlan defaultFormationDeploymentPlan in this._formationPlans)
			{
				if (defaultFormationDeploymentPlan.HasFrame())
				{
					vec += defaultFormationDeploymentPlan.GetPosition().AsVec2;
					num++;
				}
			}
			if (num > 0)
			{
				vec = new Vec2(vec.X / (float)num, vec.Y / (float)num);
				float z = 0f;
				Mission.Current.Scene.GetHeightAtPoint(vec, BodyFlags.None, ref z);
				this._meanPosition = new Vec3(vec, z, -1f);
			}
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x0006B190 File Offset: 0x00069390
		[return: TupleElementNames(new string[]
		{
			"flankWidth",
			"flankDepth"
		})]
		private ValueTuple<float, float> PlanFlankDeployment(FormationDeploymentFlank flankFlank, Vec2 deployPosition, Vec2 deployDirection, float verticalOffset = 0f, float horizontalOffset = 0f)
		{
			Mat3 identity = Mat3.Identity;
			identity.RotateAboutUp(deployDirection.RotationInRadians);
			float num = 0f;
			float num2 = 0f;
			Vec2 v = deployDirection.LeftVec();
			WorldPosition worldPosition = new WorldPosition(this._mission.Scene, UIntPtr.Zero, deployPosition.ToVec3(0f), false);
			foreach (KeyValuePair<FormationDeploymentOrder, DefaultFormationDeploymentPlan> keyValuePair in this._deploymentFlanks[(int)flankFlank])
			{
				DefaultFormationDeploymentPlan value = keyValuePair.Value;
				Vec2 destination = worldPosition.AsVec2 - (num2 + verticalOffset) * deployDirection + horizontalOffset * v;
				Vec3 lastPointOnNavigationMeshFromWorldPositionToDestination = this._mission.Scene.GetLastPointOnNavigationMeshFromWorldPositionToDestination(ref worldPosition, destination);
				WorldPosition origin = new WorldPosition(this._mission.Scene, UIntPtr.Zero, lastPointOnNavigationMeshFromWorldPositionToDestination, false);
				WorldFrame worldFrame = new WorldFrame(identity, origin);
				value.SetFrame(worldFrame);
				float num3 = value.PlannedDepth + 3f;
				num2 += num3;
				num = MathF.Max(num, value.PlannedWidth);
			}
			num2 = MathF.Max(num2 - 3f, 0f);
			return new ValueTuple<float, float>(num, num2);
		}

		// Token: 0x06001EDC RID: 7900 RVA: 0x0006B2DC File Offset: 0x000694DC
		private WorldFrame ComputeFieldBattleDeploymentFrameForFormation(DefaultFormationDeploymentPlan formationPlan, GameEntity formationSceneEntity, GameEntity counterSideFormationSceneEntity, ref Dictionary<GameEntity, float> spawnDepths)
		{
			Vec3 globalPosition = formationSceneEntity.GlobalPosition;
			Vec2 asVec = (counterSideFormationSceneEntity.GlobalPosition - globalPosition).AsVec2;
			asVec.Normalize();
			float andUpdateSpawnDepth = this.GetAndUpdateSpawnDepth(ref spawnDepths, formationSceneEntity, formationPlan);
			WorldPosition origin = new WorldPosition(this._mission.Scene, UIntPtr.Zero, globalPosition, false);
			origin.SetVec2(origin.AsVec2 - andUpdateSpawnDepth * asVec);
			Mat3 identity = Mat3.Identity;
			identity.RotateAboutUp(asVec.RotationInRadians);
			return new WorldFrame(identity, origin);
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x0006B36C File Offset: 0x0006956C
		private float ComputeFlankWidth(FormationDeploymentFlank flank)
		{
			float num = 0f;
			foreach (KeyValuePair<FormationDeploymentOrder, DefaultFormationDeploymentPlan> keyValuePair in this._deploymentFlanks[(int)flank])
			{
				num = MathF.Max(num, keyValuePair.Value.PlannedWidth);
			}
			return num;
		}

		// Token: 0x06001EDE RID: 7902 RVA: 0x0006B3D0 File Offset: 0x000695D0
		private float ComputeFlankDepth(FormationDeploymentFlank flank, bool countPositiveNumTroops = false)
		{
			float num = 0f;
			foreach (KeyValuePair<FormationDeploymentOrder, DefaultFormationDeploymentPlan> keyValuePair in this._deploymentFlanks[(int)flank])
			{
				if (!countPositiveNumTroops)
				{
					num += keyValuePair.Value.PlannedDepth + 3f;
				}
				else if (keyValuePair.Value.PlannedTroopCount > 0)
				{
					num += keyValuePair.Value.PlannedDepth + 3f;
				}
			}
			num -= 3f;
			return num;
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x0006B468 File Offset: 0x00069668
		private float ComputeHorizontalCenterOffset()
		{
			float num = MathF.Max(this.ComputeFlankWidth(FormationDeploymentFlank.Front), this.ComputeFlankWidth(FormationDeploymentFlank.Rear));
			float num2 = this.ComputeFlankWidth(FormationDeploymentFlank.Left);
			float num3 = this.ComputeFlankWidth(FormationDeploymentFlank.Right);
			float num4 = num / 2f + num2 + 2f;
			return (num / 2f + num3 + 2f - num4) / 2f;
		}

		// Token: 0x06001EE0 RID: 7904 RVA: 0x0006B4C0 File Offset: 0x000696C0
		private float GetAndUpdateSpawnDepth(ref Dictionary<GameEntity, float> spawnDepths, GameEntity spawnEntity, DefaultFormationDeploymentPlan formationPlan)
		{
			float num;
			bool flag = spawnDepths.TryGetValue(spawnEntity, out num);
			float num2 = formationPlan.HasDimensions ? (formationPlan.PlannedDepth + 3f) : 0f;
			if (!flag)
			{
				num = 0f;
				spawnDepths[spawnEntity] = num2;
			}
			else if (formationPlan.HasDimensions)
			{
				spawnDepths[spawnEntity] = num + num2;
			}
			return num;
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x0006B51C File Offset: 0x0006971C
		public static ValueTuple<float, float> GetFormationSpawnWidthAndDepth(FormationClass formationNo, int troopCount, bool hasMountedTroops, bool considerCavalryAsInfantry = false)
		{
			bool flag = !considerCavalryAsInfantry && hasMountedTroops;
			float defaultUnitDiameter = Formation.GetDefaultUnitDiameter(flag);
			int unitSpacingOf = ArrangementOrder.GetUnitSpacingOf(ArrangementOrder.ArrangementOrderEnum.Line);
			float num = flag ? Formation.CavalryInterval(unitSpacingOf) : Formation.InfantryInterval(unitSpacingOf);
			float num2 = flag ? Formation.CavalryDistance(unitSpacingOf) : Formation.InfantryDistance(unitSpacingOf);
			float num3 = (float)MathF.Max(0, troopCount - 1) * (num + defaultUnitDiameter) + defaultUnitDiameter;
			float num4 = flag ? 18f : 9f;
			int num5 = (int)(num3 / MathF.Sqrt(num4 * (float)troopCount + 1f));
			num5 = MathF.Max(1, num5);
			float num6 = (float)troopCount / (float)num5;
			float item = MathF.Max(0f, num6 - 1f) * (num + defaultUnitDiameter) + defaultUnitDiameter;
			float item2 = (float)(num5 - 1) * (num2 + defaultUnitDiameter) + defaultUnitDiameter;
			return new ValueTuple<float, float>(item, item2);
		}

		// Token: 0x04000A89 RID: 2697
		public const float VerticalFormationGap = 3f;

		// Token: 0x04000A8A RID: 2698
		public const float HorizontalFormationGap = 2f;

		// Token: 0x04000A8B RID: 2699
		public const float MaxSafetyScore = 100f;

		// Token: 0x04000A8C RID: 2700
		public readonly Team Team;

		// Token: 0x04000A8D RID: 2701
		public readonly bool IsReinforcement;

		// Token: 0x04000A8E RID: 2702
		public readonly SpawnPathData SpawnPathData;

		// Token: 0x04000A8F RID: 2703
		public readonly float SpawnPathReinforcementOffset;

		// Token: 0x04000A94 RID: 2708
		private readonly Mission _mission;

		// Token: 0x04000A95 RID: 2709
		private int _planCount;

		// Token: 0x04000A96 RID: 2710
		private bool _spawnWithHorses;

		// Token: 0x04000A97 RID: 2711
		private readonly int[] _formationMountedTroopCounts;

		// Token: 0x04000A98 RID: 2712
		private readonly int[] _formationFootTroopCounts;

		// Token: 0x04000A99 RID: 2713
		private Vec3 _meanPosition;

		// Token: 0x04000A9A RID: 2714
		private readonly DefaultFormationDeploymentPlan[] _formationPlans;

		// Token: 0x04000A9B RID: 2715
		private readonly SortedList<FormationDeploymentOrder, DefaultFormationDeploymentPlan>[] _deploymentFlanks = new SortedList<FormationDeploymentOrder, DefaultFormationDeploymentPlan>[4];
	}
}
