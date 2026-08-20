using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000291 RID: 657
	public abstract class MissionDeploymentPlanningLogic : MissionLogic, IMissionDeploymentPlan
	{
		// Token: 0x060024BC RID: 9404 RVA: 0x000868F4 File Offset: 0x00084AF4
		public virtual void Initialize()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x000868FB File Offset: 0x00084AFB
		public virtual void ClearAll()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x00086902 File Offset: 0x00084B02
		public virtual void MakeDefaultDeploymentPlans()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024BF RID: 9407 RVA: 0x00086909 File Offset: 0x00084B09
		public virtual void MakeDeploymentPlan(Team team, float spawnPathOffset = 0f, float targetPathOffset = 0f)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x00086910 File Offset: 0x00084B10
		public virtual bool RemakeDeploymentPlan(Team team)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x00086917 File Offset: 0x00084B17
		public virtual void ClearDeploymentPlan(Team team)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x0008691E File Offset: 0x00084B1E
		public virtual bool IsPlanMade(Team team)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x00086925 File Offset: 0x00084B25
		public virtual bool IsPlanMade(Team team, out bool isFirstPlan)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024C4 RID: 9412 RVA: 0x0008692C File Offset: 0x00084B2C
		public virtual bool IsPositionInsideDeploymentBoundaries(Team team, in Vec2 position)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x00086933 File Offset: 0x00084B33
		public virtual bool HasDeploymentBoundaries(Team team)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x0008693A File Offset: 0x00084B3A
		[return: TupleElementNames(new string[]
		{
			"id",
			"points"
		})]
		public virtual MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries(Team team)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x00086941 File Offset: 0x00084B41
		public virtual bool SupportsReinforcements()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x00086948 File Offset: 0x00084B48
		public virtual void UpdateReinforcementPlan(Team team)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x0008694F File Offset: 0x00084B4F
		public virtual bool SupportsNavmesh(Team team)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x00086956 File Offset: 0x00084B56
		public virtual bool HasPlayerSpawnFrame(BattleSideEnum battleSide)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x0008695D File Offset: 0x00084B5D
		public virtual bool GetPlayerSpawnFrame(BattleSideEnum battleSide, out WorldPosition position, out Vec2 direction)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024CC RID: 9420 RVA: 0x00086964 File Offset: 0x00084B64
		public virtual Vec2 GetClosestDeploymentBoundaryPosition(Team team, in Vec2 position)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024CD RID: 9421 RVA: 0x0008696B File Offset: 0x00084B6B
		public virtual void ProjectPositionToDeploymentBoundaries(Team team, ref WorldPosition position)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x00086972 File Offset: 0x00084B72
		public virtual bool GetPathDeploymentBoundaryIntersection(Team team, in WorldPosition startPosition, in WorldPosition endPosition, out WorldPosition foundPosition)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x00086979 File Offset: 0x00084B79
		public virtual MatrixFrame GetDeploymentZoneFrame(Team team)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024D0 RID: 9424 RVA: 0x00086980 File Offset: 0x00084B80
		public virtual MatrixFrame GetFormationsCenterFrameAndExtents(Team team, out Vec2 halfExtents, bool ignoreDimensionlessFormations = true)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024D1 RID: 9425 RVA: 0x00086987 File Offset: 0x00084B87
		public virtual IFormationDeploymentPlan GetFormationPlan(Team team, FormationClass fClass, bool isReinforcement = false)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x0008698E File Offset: 0x00084B8E
		public virtual float GetSpawnPathOffset(Team team)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x00086995 File Offset: 0x00084B95
		public virtual MatrixFrame GetZoomFocusFrame(Team team)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x0008699C File Offset: 0x00084B9C
		public virtual float GetZoomOffset(Team team, float fovAngle)
		{
			throw new NotImplementedException();
		}
	}
}
