using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000212 RID: 530
	public class DefaultFormationDeploymentPlan : IFormationDeploymentPlan
	{
		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001EE2 RID: 7906 RVA: 0x0006B5D7 File Offset: 0x000697D7
		public FormationClass Class
		{
			get
			{
				return this._class;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001EE3 RID: 7907 RVA: 0x0006B5DF File Offset: 0x000697DF
		public FormationClass SpawnClass
		{
			get
			{
				return this._spawnClass;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001EE4 RID: 7908 RVA: 0x0006B5E7 File Offset: 0x000697E7
		public float PlannedWidth
		{
			get
			{
				return this._plannedWidth;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001EE5 RID: 7909 RVA: 0x0006B5EF File Offset: 0x000697EF
		public float PlannedDepth
		{
			get
			{
				return this._plannedDepth;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001EE6 RID: 7910 RVA: 0x0006B5F7 File Offset: 0x000697F7
		public int PlannedTroopCount
		{
			get
			{
				return this._plannedFootTroopCount + this._plannedMountedTroopCount;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001EE7 RID: 7911 RVA: 0x0006B606 File Offset: 0x00069806
		public int PlannedFootTroopCount
		{
			get
			{
				return this._plannedFootTroopCount;
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001EE8 RID: 7912 RVA: 0x0006B60E File Offset: 0x0006980E
		public int PlannedMountedTroopCount
		{
			get
			{
				return this._plannedMountedTroopCount;
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x0006B616 File Offset: 0x00069816
		public bool HasDimensions
		{
			get
			{
				return this._plannedWidth >= 1E-05f && this._plannedDepth >= 1E-05f;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001EEA RID: 7914 RVA: 0x0006B637 File Offset: 0x00069837
		public bool HasSignificantMountedTroops
		{
			get
			{
				return DefaultMissionDeploymentPlan.HasSignificantMountedTroops(this._plannedFootTroopCount, this._plannedMountedTroopCount);
			}
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x0006B64A File Offset: 0x0006984A
		public DefaultFormationDeploymentPlan(FormationClass fClass)
		{
			this._class = fClass;
			this._spawnClass = fClass;
			this.Clear();
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x0006B666 File Offset: 0x00069866
		public bool HasFrame()
		{
			return this._spawnFrame.IsValid;
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x0006B673 File Offset: 0x00069873
		public FormationDeploymentFlank GetDefaultFlank(int formationTroopCount, bool teamPlanHasAnyFootTroops, bool spawnWithHorses = false)
		{
			return DefaultFormationDeploymentPlan.GetFormationDefaultFlankAux(this._class, formationTroopCount, teamPlanHasAnyFootTroops, this.HasSignificantMountedTroops, spawnWithHorses);
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x0006B689 File Offset: 0x00069889
		public FormationDeploymentOrder GetFlankDeploymentOrder(int offset = 0)
		{
			return FormationDeploymentOrder.GetDeploymentOrder(this._class, offset);
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x0006B697 File Offset: 0x00069897
		public MatrixFrame GetFrame()
		{
			return this._spawnFrame.ToGroundMatrixFrame();
		}

		// Token: 0x06001EF0 RID: 7920 RVA: 0x0006B6A4 File Offset: 0x000698A4
		public Vec3 GetPosition()
		{
			return this._spawnFrame.Origin.GetGroundVec3();
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x0006B6B8 File Offset: 0x000698B8
		public Vec2 GetDirection()
		{
			return this._spawnFrame.Rotation.f.AsVec2.Normalized();
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x0006B6E4 File Offset: 0x000698E4
		public WorldPosition CreateNewDeploymentWorldPosition(WorldPosition.WorldPositionEnforcedCache worldPositionEnforcedCache)
		{
			if (worldPositionEnforcedCache == WorldPosition.WorldPositionEnforcedCache.NavMeshVec3)
			{
				return new WorldPosition(Mission.Current.Scene, UIntPtr.Zero, this._spawnFrame.Origin.GetNavMeshVec3(), false);
			}
			if (worldPositionEnforcedCache != WorldPosition.WorldPositionEnforcedCache.GroundVec3)
			{
				return this._spawnFrame.Origin;
			}
			return new WorldPosition(Mission.Current.Scene, UIntPtr.Zero, this._spawnFrame.Origin.GetGroundVec3(), false);
		}

		// Token: 0x06001EF3 RID: 7923 RVA: 0x0006B752 File Offset: 0x00069952
		public void Clear()
		{
			this._plannedWidth = 0f;
			this._plannedDepth = 0f;
			this._plannedFootTroopCount = 0;
			this._plannedMountedTroopCount = 0;
			this._spawnFrame = WorldFrame.Invalid;
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x0006B783 File Offset: 0x00069983
		public void SetPlannedTroopCount(int footTroopCount, int mountedTroopCount)
		{
			this._plannedFootTroopCount = footTroopCount;
			this._plannedMountedTroopCount = mountedTroopCount;
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x0006B793 File Offset: 0x00069993
		public void SetPlannedDimensions(float width, float depth)
		{
			this._plannedWidth = MathF.Max(0f, width);
			this._plannedDepth = MathF.Max(0f, depth);
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x0006B7B7 File Offset: 0x000699B7
		public void SetFrame(in WorldFrame frame)
		{
			this._spawnFrame = frame;
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x0006B7C5 File Offset: 0x000699C5
		public void SetSpawnClass(FormationClass spawnClass)
		{
			this._spawnClass = spawnClass;
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x0006B7D0 File Offset: 0x000699D0
		public static FormationDeploymentFlank GetFormationDefaultFlankAux(FormationClass formationClass, int formationTroopCount, bool teamPlanHasAnyFootTroops, bool hasSignificantMountedTroops, bool canSpawnWithHorses)
		{
			FormationDeploymentFlank result;
			if (!formationClass.IsMounted() && formationTroopCount == 0)
			{
				result = FormationDeploymentFlank.Rear;
			}
			else if (hasSignificantMountedTroops && (!canSpawnWithHorses || !teamPlanHasAnyFootTroops))
			{
				if (formationTroopCount == 0 || formationClass == FormationClass.LightCavalry || formationClass == FormationClass.HorseArcher)
				{
					result = FormationDeploymentFlank.Rear;
				}
				else
				{
					result = FormationDeploymentFlank.Front;
				}
			}
			else
			{
				switch (formationClass)
				{
				case FormationClass.Ranged:
				case FormationClass.NumberOfRegularFormations:
				case FormationClass.Bodyguard:
				case FormationClass.NumberOfAllFormations:
					return FormationDeploymentFlank.Rear;
				case FormationClass.Cavalry:
				case FormationClass.HeavyCavalry:
					return FormationDeploymentFlank.Left;
				case FormationClass.HorseArcher:
				case FormationClass.LightCavalry:
					return FormationDeploymentFlank.Right;
				}
				result = FormationDeploymentFlank.Front;
			}
			return result;
		}

		// Token: 0x04000A9C RID: 2716
		private WorldFrame _spawnFrame;

		// Token: 0x04000A9D RID: 2717
		private FormationClass _spawnClass;

		// Token: 0x04000A9E RID: 2718
		private readonly FormationClass _class;

		// Token: 0x04000A9F RID: 2719
		private float _plannedWidth;

		// Token: 0x04000AA0 RID: 2720
		private float _plannedDepth;

		// Token: 0x04000AA1 RID: 2721
		private int _plannedFootTroopCount;

		// Token: 0x04000AA2 RID: 2722
		private int _plannedMountedTroopCount;
	}
}
