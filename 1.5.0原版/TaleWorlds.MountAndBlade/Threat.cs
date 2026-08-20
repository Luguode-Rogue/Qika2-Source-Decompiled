using System;
using System.Diagnostics;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200018E RID: 398
	public class Threat
	{
		// Token: 0x06001546 RID: 5446 RVA: 0x0004FA38 File Offset: 0x0004DC38
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x0004FA40 File Offset: 0x0004DC40
		public string Name
		{
			get
			{
				if (this.TargetableObject != null)
				{
					return this.TargetableObject.Entity().Name;
				}
				if (this.Agent != null)
				{
					return this.Agent.Name.ToString();
				}
				if (this.Formation != null)
				{
					return this.Formation.ToString();
				}
				Debug.FailedAssert("Invalid threat", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Threat.cs", "Name", 39);
				return "Invalid";
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001548 RID: 5448 RVA: 0x0004FAB4 File Offset: 0x0004DCB4
		public Vec3 TargetingPosition
		{
			get
			{
				if (this.TargetableObject != null)
				{
					ValueTuple<Vec3, Vec3> valueTuple = this.TargetableObject.ComputeGlobalPhysicsBoundingBoxMinMax();
					Vec3 item = valueTuple.Item1;
					return (valueTuple.Item2 + item) * 0.5f + this.TargetableObject.GetTargetingOffset();
				}
				if (this.Agent != null)
				{
					return this.Agent.CollisionCapsuleCenter;
				}
				if (this.Formation != null)
				{
					return this.Formation.GetMedianAgent(false, false, this.Formation.GetAveragePositionOfUnits(false, false)).Position;
				}
				Debug.FailedAssert("Invalid threat", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Threat.cs", "TargetingPosition", 64);
				return Vec3.Invalid;
			}
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x0004FB58 File Offset: 0x0004DD58
		public ValueTuple<Vec3, Vec3> ComputeGlobalTargetingBoundingBoxMinMax()
		{
			if (this.TargetableObject != null)
			{
				ValueTuple<Vec3, Vec3> valueTuple = this.TargetableObject.ComputeGlobalPhysicsBoundingBoxMinMax();
				Vec3 item = valueTuple.Item1;
				Vec3 item2 = valueTuple.Item2;
				return new ValueTuple<Vec3, Vec3>(item + this.TargetableObject.GetTargetingOffset(), item2 + this.TargetableObject.GetTargetingOffset());
			}
			if (this.Agent != null)
			{
				return this.Agent.CollisionCapsule.GetBoxMinMax();
			}
			if (this.Formation != null)
			{
				Debug.FailedAssert("Nobody should be requesting a bounding box for a formation", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Threat.cs", "ComputeGlobalTargetingBoundingBoxMinMax", 83);
				return new ValueTuple<Vec3, Vec3>(Vec3.Invalid, Vec3.Invalid);
			}
			return new ValueTuple<Vec3, Vec3>(Vec3.Invalid, Vec3.Invalid);
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x0004FC08 File Offset: 0x0004DE08
		public Vec3 GetGlobalVelocity()
		{
			if (this.TargetableObject != null)
			{
				return this.TargetableObject.GetTargetGlobalVelocity();
			}
			if (this.Agent != null)
			{
				return new Vec3(this.Agent.GetAverageRealGlobalVelocity().AsVec2, 0f, -1f);
			}
			return Vec3.Zero;
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x0004FC5C File Offset: 0x0004DE5C
		public override bool Equals(object obj)
		{
			Threat threat;
			return (threat = (obj as Threat)) != null && this.TargetableObject == threat.TargetableObject && this.Formation == threat.Formation;
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x0004FC93 File Offset: 0x0004DE93
		[Conditional("DEBUG")]
		public void DisplayDebugInfo()
		{
		}

		// Token: 0x040005CF RID: 1487
		public ITargetable TargetableObject;

		// Token: 0x040005D0 RID: 1488
		public Formation Formation;

		// Token: 0x040005D1 RID: 1489
		public Agent Agent;

		// Token: 0x040005D2 RID: 1490
		public float ThreatValue;

		// Token: 0x040005D3 RID: 1491
		public bool ForceTarget;
	}
}
