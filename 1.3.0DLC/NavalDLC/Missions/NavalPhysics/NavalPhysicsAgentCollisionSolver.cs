using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.NavalPhysics
{
	// Token: 0x020000C4 RID: 196
	public class NavalPhysicsAgentCollisionSolver : ScriptComponentBehavior
	{
		// Token: 0x06000F05 RID: 3845 RVA: 0x00075028 File Offset: 0x00073228
		protected override void OnInit()
		{
			this._nearbyAgentsCache = new MBList<Agent>(5);
			this._floatableEntityNavalPhysicsScript = base.GameEntity.GetFirstScriptOfType<NavalPhysics>();
			this._floatableMeshBoundingBoxGlobalVertices = new Vec3[8];
			this._forceToBeAppliedOnFixedTick = Vec3.Zero;
			this._torqueToBeAppliedOnFixedTick = Vec3.Zero;
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00075077 File Offset: 0x00073277
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.FixedTick | ScriptComponentBehavior.TickRequirement.FixedParallelTick | base.GetTickRequirement();
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00075084 File Offset: 0x00073284
		private bool IsPointInsideLocalBoundingBox(MatrixFrame globalFrame, Vec3 point, float margin)
		{
			Vec3 vec = globalFrame.TransformToLocal(point);
			BoundingBox physicsBoundingBoxWithChildren = this._floatableEntityNavalPhysicsScript.PhysicsBoundingBoxWithChildren;
			return vec.x > physicsBoundingBoxWithChildren.min.x - margin && vec.y > physicsBoundingBoxWithChildren.min.y - margin && vec.z > physicsBoundingBoxWithChildren.min.z - margin && vec.x - margin < physicsBoundingBoxWithChildren.max.x && vec.y - margin < physicsBoundingBoxWithChildren.max.y && vec.z - margin < physicsBoundingBoxWithChildren.max.z;
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00075128 File Offset: 0x00073328
		private void UpdateFloatableMeshBoundingBoxGlobalVertices(MatrixFrame globalFrame)
		{
			BoundingBox physicsBoundingBoxWithChildren = this._floatableEntityNavalPhysicsScript.PhysicsBoundingBoxWithChildren;
			Vec3[] floatableMeshBoundingBoxGlobalVertices = this._floatableMeshBoundingBoxGlobalVertices;
			int num = 0;
			Vec3 vec = new Vec3(physicsBoundingBoxWithChildren.min.x, physicsBoundingBoxWithChildren.min.y, physicsBoundingBoxWithChildren.min.z, -1f);
			floatableMeshBoundingBoxGlobalVertices[num] = globalFrame.TransformToParent(vec);
			Vec3[] floatableMeshBoundingBoxGlobalVertices2 = this._floatableMeshBoundingBoxGlobalVertices;
			int num2 = 1;
			vec = new Vec3(physicsBoundingBoxWithChildren.min.x, physicsBoundingBoxWithChildren.max.y, physicsBoundingBoxWithChildren.min.z, -1f);
			floatableMeshBoundingBoxGlobalVertices2[num2] = globalFrame.TransformToParent(vec);
			Vec3[] floatableMeshBoundingBoxGlobalVertices3 = this._floatableMeshBoundingBoxGlobalVertices;
			int num3 = 2;
			vec = new Vec3(physicsBoundingBoxWithChildren.max.x, physicsBoundingBoxWithChildren.max.y, physicsBoundingBoxWithChildren.min.z, -1f);
			floatableMeshBoundingBoxGlobalVertices3[num3] = globalFrame.TransformToParent(vec);
			Vec3[] floatableMeshBoundingBoxGlobalVertices4 = this._floatableMeshBoundingBoxGlobalVertices;
			int num4 = 3;
			vec = new Vec3(physicsBoundingBoxWithChildren.max.x, physicsBoundingBoxWithChildren.min.y, physicsBoundingBoxWithChildren.min.z, -1f);
			floatableMeshBoundingBoxGlobalVertices4[num4] = globalFrame.TransformToParent(vec);
			Vec3[] floatableMeshBoundingBoxGlobalVertices5 = this._floatableMeshBoundingBoxGlobalVertices;
			int num5 = 4;
			vec = new Vec3(physicsBoundingBoxWithChildren.min.x, physicsBoundingBoxWithChildren.min.y, physicsBoundingBoxWithChildren.max.z, -1f);
			floatableMeshBoundingBoxGlobalVertices5[num5] = globalFrame.TransformToParent(vec);
			Vec3[] floatableMeshBoundingBoxGlobalVertices6 = this._floatableMeshBoundingBoxGlobalVertices;
			int num6 = 5;
			vec = new Vec3(physicsBoundingBoxWithChildren.min.x, physicsBoundingBoxWithChildren.max.y, physicsBoundingBoxWithChildren.max.z, -1f);
			floatableMeshBoundingBoxGlobalVertices6[num6] = globalFrame.TransformToParent(vec);
			Vec3[] floatableMeshBoundingBoxGlobalVertices7 = this._floatableMeshBoundingBoxGlobalVertices;
			int num7 = 6;
			vec = new Vec3(physicsBoundingBoxWithChildren.max.x, physicsBoundingBoxWithChildren.max.y, physicsBoundingBoxWithChildren.max.z, -1f);
			floatableMeshBoundingBoxGlobalVertices7[num7] = globalFrame.TransformToParent(vec);
			Vec3[] floatableMeshBoundingBoxGlobalVertices8 = this._floatableMeshBoundingBoxGlobalVertices;
			int num8 = 7;
			vec = new Vec3(physicsBoundingBoxWithChildren.max.x, physicsBoundingBoxWithChildren.min.y, physicsBoundingBoxWithChildren.max.z, -1f);
			floatableMeshBoundingBoxGlobalVertices8[num8] = globalFrame.TransformToParent(vec);
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x00075349 File Offset: 0x00073549
		protected override void OnFixedTick(float fixedDt)
		{
			if (this._forceToBeAppliedOnFixedTick.LengthSquared > 0f)
			{
				this._floatableEntityNavalPhysicsScript.ApplyForceToDynamicBody(this._forceToBeAppliedOnFixedTick, GameEntityPhysicsExtensions.ForceMode.Force);
				this._floatableEntityNavalPhysicsScript.ApplyTorque(this._torqueToBeAppliedOnFixedTick, GameEntityPhysicsExtensions.ForceMode.Force);
			}
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x00075384 File Offset: 0x00073584
		protected override void OnParallelFixedTick(float fixedDt)
		{
			this._forceToBeAppliedOnFixedTick = Vec3.Zero;
			this._torqueToBeAppliedOnFixedTick = Vec3.Zero;
			BoundingBox physicsBoundingBoxWithChildren = this._floatableEntityNavalPhysicsScript.PhysicsBoundingBoxWithChildren;
			MatrixFrame globalMassFrame = this._floatableEntityNavalPhysicsScript.GetGlobalMassFrame();
			MatrixFrame bodyWorldTransform = base.GameEntity.GetBodyWorldTransform();
			this.UpdateFloatableMeshBoundingBoxGlobalVertices(bodyWorldTransform);
			Vec3 vec = Vec3.Vec3Max(physicsBoundingBoxWithChildren.min, physicsBoundingBoxWithChildren.max);
			Mission.Current.GetNearbyAgents(bodyWorldTransform.origin.AsVec2, vec.Length + 0.6f, this._nearbyAgentsCache);
			foreach (Agent agent in this._nearbyAgentsCache)
			{
				if (agent.IsInWater())
				{
					Vec3 eyeGlobalPosition = agent.GetEyeGlobalPosition();
					Vec3 v = Vec3.Invalid;
					float num = float.MaxValue;
					if (this.IsPointInsideLocalBoundingBox(bodyWorldTransform, eyeGlobalPosition, -0.05f))
					{
						Vec3 v2 = -agent.Frame.rotation.f;
						float f = MathF.Min(this._floatableEntityNavalPhysicsScript.Mass, agent.GetTotalMass());
						Vec3 v3 = v2 * f * 2f * 5f;
						this._forceToBeAppliedOnFixedTick += v3;
					}
					else
					{
						for (int i = 0; i < 4; i++)
						{
							Vec3 vec2 = this._floatableMeshBoundingBoxGlobalVertices[i];
							Vec3 vec3 = this._floatableMeshBoundingBoxGlobalVertices[(i + 1) % 4];
							Vec3 closestPointOnLineSegmentToPoint = MBMath.GetClosestPointOnLineSegmentToPoint(vec2, vec3, eyeGlobalPosition);
							float num2 = closestPointOnLineSegmentToPoint.DistanceSquared(eyeGlobalPosition);
							if (num2 < num)
							{
								num = num2;
								v = closestPointOnLineSegmentToPoint;
							}
							Vec3 vec4 = this._floatableMeshBoundingBoxGlobalVertices[i + 4];
							Vec3 vec5 = this._floatableMeshBoundingBoxGlobalVertices[(i + 1) % 4 + 4];
							Vec3 closestPointOnLineSegmentToPoint2 = MBMath.GetClosestPointOnLineSegmentToPoint(vec4, vec5, eyeGlobalPosition);
							float num3 = closestPointOnLineSegmentToPoint2.DistanceSquared(eyeGlobalPosition);
							if (num3 < num)
							{
								num = num3;
								v = closestPointOnLineSegmentToPoint2;
							}
							Vec3 closestPointOnLineSegmentToPoint3 = MBMath.GetClosestPointOnLineSegmentToPoint(vec2, vec4, eyeGlobalPosition);
							float num4 = closestPointOnLineSegmentToPoint3.DistanceSquared(eyeGlobalPosition);
							if (num4 < num)
							{
								num = num4;
								v = closestPointOnLineSegmentToPoint3;
							}
						}
						if (num < 0.36f)
						{
							Vec3 v4 = v - eyeGlobalPosition;
							float num5 = v4.Normalize();
							float b = 0.6f - num5;
							float f2 = MathF.Min(this._floatableEntityNavalPhysicsScript.Mass, agent.GetTotalMass());
							Vec3 vec6 = v4 * f2 * 2f / MathF.Max(0.25f, b);
							Vec3 v5 = Vec3.CrossProduct(v - globalMassFrame.origin, vec6);
							this._forceToBeAppliedOnFixedTick += vec6;
							this._torqueToBeAppliedOnFixedTick += v5;
						}
					}
				}
			}
		}

		// Token: 0x04000971 RID: 2417
		private const float CutoffDistance = 0.6f;

		// Token: 0x04000972 RID: 2418
		private const float CollisionAcceleration = 2f;

		// Token: 0x04000973 RID: 2419
		private NavalPhysics _floatableEntityNavalPhysicsScript;

		// Token: 0x04000974 RID: 2420
		private MBList<Agent> _nearbyAgentsCache;

		// Token: 0x04000975 RID: 2421
		private Vec3[] _floatableMeshBoundingBoxGlobalVertices;

		// Token: 0x04000976 RID: 2422
		private Vec3 _forceToBeAppliedOnFixedTick;

		// Token: 0x04000977 RID: 2423
		private Vec3 _torqueToBeAppliedOnFixedTick;
	}
}
