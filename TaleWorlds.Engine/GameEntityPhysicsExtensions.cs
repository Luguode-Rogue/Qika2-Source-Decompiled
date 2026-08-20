using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x0200004E RID: 78
	public static class GameEntityPhysicsExtensions
	{
		// Token: 0x060007F3 RID: 2035 RVA: 0x00005DD6 File Offset: 0x00003FD6
		public static bool HasBody(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasBody(gameEntity.Pointer);
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00005DE8 File Offset: 0x00003FE8
		public static bool HasBody(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasBody(gameEntity.Pointer);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00005DFB File Offset: 0x00003FFB
		public static void AddSphereAsBody(this GameEntity gameEntity, Vec3 sphere, float radius, BodyFlags bodyFlags)
		{
			EngineApplicationInterface.IGameEntity.AddSphereAsBody(gameEntity.Pointer, sphere, radius, (uint)bodyFlags);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00005E10 File Offset: 0x00004010
		public static void AddCapsuleAsBody(this GameEntity gameEntity, Vec3 p1, Vec3 p2, float radius, BodyFlags bodyFlags, string physicsMaterialName = "")
		{
			EngineApplicationInterface.IGameEntity.AddCapsuleAsBody(gameEntity.Pointer, p1, p2, radius, (uint)bodyFlags, physicsMaterialName);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00005E29 File Offset: 0x00004029
		public static void UpdateBodyRestOffset(this WeakGameEntity gameEntity, float restOffset)
		{
			EngineApplicationInterface.IGameEntity.UpdateBodyRestOffset(gameEntity.Pointer, restOffset);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00005E3D File Offset: 0x0000403D
		public static void PushCapsuleShapeToEntityBody(this WeakGameEntity gameEntity, Vec3 p1, Vec3 p2, float radius, string physicsMaterialName)
		{
			EngineApplicationInterface.IGameEntity.PushCapsuleShapeToEntityBody(gameEntity.Pointer, p1, p2, radius, physicsMaterialName);
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00005E55 File Offset: 0x00004055
		public static void AddSphereAsBody(this WeakGameEntity gameEntity, Vec3 sphere, float radius, BodyFlags bodyFlags)
		{
			EngineApplicationInterface.IGameEntity.AddSphereAsBody(gameEntity.Pointer, sphere, radius, (uint)bodyFlags);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00005E6B File Offset: 0x0000406B
		public static void AddCapsuleAsBody(this WeakGameEntity gameEntity, Vec3 p1, Vec3 p2, float radius, BodyFlags bodyFlags, string physicsMaterialName = "")
		{
			EngineApplicationInterface.IGameEntity.AddCapsuleAsBody(gameEntity.Pointer, p1, p2, radius, (uint)bodyFlags, physicsMaterialName);
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00005E85 File Offset: 0x00004085
		public static void PopCapsuleShapeFromEntityBody(this WeakGameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.PopCapsuleShapeFromEntityBody(gameEntity.Pointer);
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00005E98 File Offset: 0x00004098
		public static void RemovePhysics(this GameEntity gameEntity, bool clearingTheScene = false)
		{
			EngineApplicationInterface.IGameEntity.RemovePhysics(gameEntity.Pointer, clearingTheScene);
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00005EAB File Offset: 0x000040AB
		public static void RemovePhysics(this WeakGameEntity gameEntity, bool clearingTheScene = false)
		{
			EngineApplicationInterface.IGameEntity.RemovePhysics(gameEntity.Pointer, clearingTheScene);
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00005EBF File Offset: 0x000040BF
		public static bool GetPhysicsState(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetPhysicsState(gameEntity.Pointer);
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00005ED1 File Offset: 0x000040D1
		public static bool GetPhysicsState(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetPhysicsState(gameEntity.Pointer);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00005EE4 File Offset: 0x000040E4
		public static int GetPhysicsTriangleCount(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetPhysicsTriangleCount(gameEntity.Pointer);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00005EF7 File Offset: 0x000040F7
		public static int GetPhysicsTriangleCount(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetPhysicsTriangleCount(gameEntity.Pointer);
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00005F09 File Offset: 0x00004109
		public static bool HasPhysicsDefinitionWithoutFlags(this GameEntity gameEntity, int excludeFlags)
		{
			return EngineApplicationInterface.IGameEntity.HasPhysicsDefinition(gameEntity.Pointer, excludeFlags);
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00005F1C File Offset: 0x0000411C
		public static bool HasPhysicsDefinitionWithoutFlags(this WeakGameEntity gameEntity, int excludeFlags)
		{
			return EngineApplicationInterface.IGameEntity.HasPhysicsDefinition(gameEntity.Pointer, excludeFlags);
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00005F30 File Offset: 0x00004130
		public static bool HasPhysicsBody(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasPhysicsBody(gameEntity.Pointer);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00005F42 File Offset: 0x00004142
		public static bool HasPhysicsBody(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasPhysicsBody(gameEntity.Pointer);
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00005F55 File Offset: 0x00004155
		public static bool HasDynamicRigidBody(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasDynamicRigidBody(gameEntity.Pointer);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00005F67 File Offset: 0x00004167
		public static bool HasDynamicRigidBody(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasDynamicRigidBody(gameEntity.Pointer);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00005F7A File Offset: 0x0000417A
		public static bool HasKinematicRigidBody(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasKinematicRigidBody(gameEntity.Pointer);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00005F8C File Offset: 0x0000418C
		public static bool HasKinematicRigidBody(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasKinematicRigidBody(gameEntity.Pointer);
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00005F9F File Offset: 0x0000419F
		public static bool HasStaticPhysicsBody(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasStaticPhysicsBody(gameEntity.Pointer);
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00005FB1 File Offset: 0x000041B1
		public static bool HasStaticPhysicsBody(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasStaticPhysicsBody(gameEntity.Pointer);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00005FC4 File Offset: 0x000041C4
		public static bool HasDynamicRigidBodyAndActiveSimulation(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasDynamicRigidBodyAndActiveSimulation(gameEntity.Pointer);
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00005FD6 File Offset: 0x000041D6
		public static bool HasDynamicRigidBodyAndActiveSimulation(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.HasDynamicRigidBodyAndActiveSimulation(gameEntity.Pointer);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00005FE9 File Offset: 0x000041E9
		public static void CreateVariableRatePhysics(this GameEntity gameEntity, bool forChildren)
		{
			EngineApplicationInterface.IGameEntity.CreateVariableRatePhysics(gameEntity.Pointer, forChildren);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00005FFC File Offset: 0x000041FC
		public static void CreateVariableRatePhysics(this WeakGameEntity gameEntity, bool forChildren)
		{
			EngineApplicationInterface.IGameEntity.CreateVariableRatePhysics(gameEntity.Pointer, forChildren);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00006010 File Offset: 0x00004210
		public static void SetPhysicsState(this GameEntity gameEntity, bool isEnabled, bool setChildren)
		{
			EngineApplicationInterface.IGameEntity.SetPhysicsState(gameEntity.Pointer, isEnabled, setChildren);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00006024 File Offset: 0x00004224
		public static void SetPhysicsState(this WeakGameEntity gameEntity, bool isEnabled, bool setChildren)
		{
			EngineApplicationInterface.IGameEntity.SetPhysicsState(gameEntity.Pointer, isEnabled, setChildren);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00006039 File Offset: 0x00004239
		public static void SetPhysicsStateOnlyVariable(this GameEntity gameEntity, bool isEnabled, bool setChildren)
		{
			EngineApplicationInterface.IGameEntity.SetPhysicsStateOnlyVariable(gameEntity.Pointer, isEnabled, setChildren);
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0000604D File Offset: 0x0000424D
		public static void SetPhysicsStateOnlyVariable(this WeakGameEntity gameEntity, bool isEnabled, bool setChildren)
		{
			EngineApplicationInterface.IGameEntity.SetPhysicsStateOnlyVariable(gameEntity.Pointer, isEnabled, setChildren);
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00006062 File Offset: 0x00004262
		public static void RemoveEnginePhysics(this GameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.RemoveEnginePhysics(gameEntity.Pointer);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00006074 File Offset: 0x00004274
		public static void RemoveEnginePhysics(this WeakGameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.RemoveEnginePhysics(gameEntity.Pointer);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00006087 File Offset: 0x00004287
		public static bool IsEngineBodySleeping(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.IsEngineBodySleeping(gameEntity.Pointer);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00006099 File Offset: 0x00004299
		public static bool IsEngineBodySleeping(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.IsEngineBodySleeping(gameEntity.Pointer);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x000060AC File Offset: 0x000042AC
		public static bool IsDynamicBodyStationary(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.IsDynamicBodyStationary(gameEntity.Pointer);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x000060BE File Offset: 0x000042BE
		public static bool IsDynamicBodyStationary(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.IsDynamicBodyStationary(gameEntity.Pointer);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x000060D1 File Offset: 0x000042D1
		public static bool IsDynamicBodyStationaryMT(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.IsDynamicBodyStationary(gameEntity.Pointer);
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x000060E3 File Offset: 0x000042E3
		public static bool IsDynamicBodyStationaryMT(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.IsDynamicBodyStationary(gameEntity.Pointer);
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x000060F8 File Offset: 0x000042F8
		public static void ReplacePhysicsBodyWithQuadPhysicsBody(this GameEntity gameEntity, UIntPtr vertices, int numberOfVertices, PhysicsMaterial physicsMaterial, BodyFlags bodyFlags, UIntPtr indices, int numberOfIndices, bool replaceTrianglemeshDescriptions = false)
		{
			EngineApplicationInterface.IGameEntity.ReplacePhysicsBodyWithQuadPhysicsBody(gameEntity.Pointer, vertices, physicsMaterial.Index, bodyFlags, numberOfVertices, indices, numberOfIndices, replaceTrianglemeshDescriptions);
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00006128 File Offset: 0x00004328
		public static void ReplacePhysicsBodyWithQuadPhysicsBody(this WeakGameEntity gameEntity, UIntPtr vertices, int numberOfVertices, PhysicsMaterial physicsMaterial, BodyFlags bodyFlags, UIntPtr indices, int numberOfIndices, bool replaceTrianglemeshDescriptions = false)
		{
			EngineApplicationInterface.IGameEntity.ReplacePhysicsBodyWithQuadPhysicsBody(gameEntity.Pointer, vertices, physicsMaterial.Index, bodyFlags, numberOfVertices, indices, numberOfIndices, replaceTrianglemeshDescriptions);
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00006156 File Offset: 0x00004356
		public static PhysicsShape GetBodyShape(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetBodyShape(gameEntity.Pointer);
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00006168 File Offset: 0x00004368
		public static PhysicsShape GetBodyShape(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetBodyShape(gameEntity.Pointer);
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0000617B File Offset: 0x0000437B
		public static void SetBodyShape(this GameEntity gameEntity, PhysicsShape shape)
		{
			EngineApplicationInterface.IGameEntity.SetBodyShape(gameEntity.Pointer, (shape == null) ? ((UIntPtr)0UL) : shape.Pointer);
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x000061A5 File Offset: 0x000043A5
		public static void SetBodyShape(this WeakGameEntity gameEntity, PhysicsShape shape)
		{
			EngineApplicationInterface.IGameEntity.SetBodyShape(gameEntity.Pointer, (shape == null) ? ((UIntPtr)0UL) : shape.Pointer);
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x000061D0 File Offset: 0x000043D0
		public static void AddPhysics(this GameEntity gameEntity, float mass, Vec3 localCenterOfMass, PhysicsShape body, Vec3 initialGlobalVelocity, Vec3 angularGlobalVelocity, PhysicsMaterial physicsMaterial, bool isStatic, int collisionGroupID)
		{
			EngineApplicationInterface.IGameEntity.AddPhysics(gameEntity.Pointer, (body != null) ? body.Pointer : UIntPtr.Zero, mass, ref localCenterOfMass, ref initialGlobalVelocity, ref angularGlobalVelocity, physicsMaterial.Index, isStatic, collisionGroupID);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00006218 File Offset: 0x00004418
		public static void AddPhysics(this WeakGameEntity gameEntity, float mass, Vec3 localCenterOfMass, PhysicsShape body, Vec3 initialVelocity, Vec3 angularVelocity, PhysicsMaterial physicsMaterial, bool isStatic, int collisionGroupID)
		{
			EngineApplicationInterface.IGameEntity.AddPhysics(gameEntity.Pointer, (body != null) ? body.Pointer : UIntPtr.Zero, mass, ref localCenterOfMass, ref initialVelocity, ref angularVelocity, physicsMaterial.Index, isStatic, collisionGroupID);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0000625E File Offset: 0x0000445E
		public static void SetVelocityLimits(this GameEntity gameEntity, float maxLinearVelocity, float maxAngularVelocity)
		{
			EngineApplicationInterface.IGameEntity.SetVelocityLimits(gameEntity.Pointer, maxLinearVelocity, maxAngularVelocity);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00006272 File Offset: 0x00004472
		public static void SetVelocityLimits(this WeakGameEntity gameEntity, float maxLinearVelocity, float maxAngularVelocity)
		{
			EngineApplicationInterface.IGameEntity.SetVelocityLimits(gameEntity.Pointer, maxLinearVelocity, maxAngularVelocity);
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00006287 File Offset: 0x00004487
		public static void SetMaxDepenetrationVelocity(this GameEntity gameEntity, float maxDepenetrationVelocity)
		{
			EngineApplicationInterface.IGameEntity.SetMaxDepenetrationVelocity(gameEntity.Pointer, maxDepenetrationVelocity);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0000629A File Offset: 0x0000449A
		public static void SetMaxDepenetrationVelocity(this WeakGameEntity gameEntity, float maxDepenetrationVelocity)
		{
			EngineApplicationInterface.IGameEntity.SetMaxDepenetrationVelocity(gameEntity.Pointer, maxDepenetrationVelocity);
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x000062AE File Offset: 0x000044AE
		public static void SetSolverIterationCounts(this GameEntity gameEntity, int positionIterationCount, int velocityIterationCount)
		{
			EngineApplicationInterface.IGameEntity.SetSolverIterationCounts(gameEntity.Pointer, positionIterationCount, velocityIterationCount);
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x000062C2 File Offset: 0x000044C2
		public static void SetSolverIterationCounts(this WeakGameEntity gameEntity, int positionIterationCount, int velocityIterationCount)
		{
			EngineApplicationInterface.IGameEntity.SetSolverIterationCounts(gameEntity.Pointer, positionIterationCount, velocityIterationCount);
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x000062D7 File Offset: 0x000044D7
		public static void ApplyLocalImpulseToDynamicBody(this GameEntity gameEntity, Vec3 localPosition, Vec3 impulse)
		{
			EngineApplicationInterface.IGameEntity.ApplyLocalImpulseToDynamicBody(gameEntity.Pointer, ref localPosition, ref impulse);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x000062ED File Offset: 0x000044ED
		public static void ApplyLocalImpulseToDynamicBody(this WeakGameEntity gameEntity, Vec3 localPosition, Vec3 impulse)
		{
			EngineApplicationInterface.IGameEntity.ApplyLocalImpulseToDynamicBody(gameEntity.Pointer, ref localPosition, ref impulse);
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00006304 File Offset: 0x00004504
		public static void ApplyForceToDynamicBody(this GameEntity gameEntity, Vec3 force, GameEntityPhysicsExtensions.ForceMode forceMode)
		{
			EngineApplicationInterface.IGameEntity.ApplyForceToDynamicBody(gameEntity.Pointer, ref force, forceMode);
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00006319 File Offset: 0x00004519
		public static void ApplyForceToDynamicBody(this WeakGameEntity gameEntity, Vec3 force, GameEntityPhysicsExtensions.ForceMode forceMode)
		{
			EngineApplicationInterface.IGameEntity.ApplyForceToDynamicBody(gameEntity.Pointer, ref force, forceMode);
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x0000632F File Offset: 0x0000452F
		public static void ApplyGlobalForceAtLocalPosToDynamicBody(this GameEntity gameEntity, Vec3 localPosition, Vec3 globalForce, GameEntityPhysicsExtensions.ForceMode forceMode)
		{
			EngineApplicationInterface.IGameEntity.ApplyGlobalForceAtLocalPosToDynamicBody(gameEntity.Pointer, ref localPosition, ref globalForce, forceMode);
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00006346 File Offset: 0x00004546
		public static void ApplyGlobalForceAtLocalPosToDynamicBody(this WeakGameEntity gameEntity, Vec3 localPosition, Vec3 globalForce, GameEntityPhysicsExtensions.ForceMode forceMode)
		{
			EngineApplicationInterface.IGameEntity.ApplyGlobalForceAtLocalPosToDynamicBody(gameEntity.Pointer, ref localPosition, ref globalForce, forceMode);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0000635E File Offset: 0x0000455E
		public static void ApplyTorqueToDynamicBody(this GameEntity gameEntity, Vec3 torque, GameEntityPhysicsExtensions.ForceMode forceMode)
		{
			EngineApplicationInterface.IGameEntity.ApplyTorqueToDynamicBody(gameEntity.Pointer, ref torque, forceMode);
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00006373 File Offset: 0x00004573
		public static void ApplyTorqueToDynamicBody(this WeakGameEntity gameEntity, Vec3 torque, GameEntityPhysicsExtensions.ForceMode forceMode)
		{
			EngineApplicationInterface.IGameEntity.ApplyTorqueToDynamicBody(gameEntity.Pointer, ref torque, forceMode);
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00006389 File Offset: 0x00004589
		public static void ApplyLocalForceAtLocalPosToDynamicBody(this GameEntity gameEntity, Vec3 localPosition, Vec3 localForce, GameEntityPhysicsExtensions.ForceMode forceMode)
		{
			EngineApplicationInterface.IGameEntity.ApplyLocalForceAtLocalPosToDynamicBody(gameEntity.Pointer, ref localPosition, ref localForce, forceMode);
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x000063A0 File Offset: 0x000045A0
		public static void ApplyLocalForceAtLocalPosToDynamicBody(this WeakGameEntity gameEntity, Vec3 localPosition, Vec3 localForce, GameEntityPhysicsExtensions.ForceMode forceMode)
		{
			EngineApplicationInterface.IGameEntity.ApplyLocalForceAtLocalPosToDynamicBody(gameEntity.Pointer, ref localPosition, ref localForce, forceMode);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x000063B8 File Offset: 0x000045B8
		public static void ApplyAccelerationToDynamicBody(this GameEntity gameEntity, Vec3 acceleration)
		{
			EngineApplicationInterface.IGameEntity.ApplyAccelerationToDynamicBody(gameEntity.Pointer, ref acceleration);
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x000063CC File Offset: 0x000045CC
		public static void ApplyAccelerationToDynamicBody(this WeakGameEntity gameEntity, Vec3 acceleration)
		{
			EngineApplicationInterface.IGameEntity.ApplyAccelerationToDynamicBody(gameEntity.Pointer, ref acceleration);
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x000063E1 File Offset: 0x000045E1
		public static void DisableDynamicBodySimulation(this GameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.DisableDynamicBodySimulation(gameEntity.Pointer);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x000063F3 File Offset: 0x000045F3
		public static void DisableDynamicBodySimulation(this WeakGameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.DisableDynamicBodySimulation(gameEntity.Pointer);
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x00006406 File Offset: 0x00004606
		public static void DisableDynamicBodySimulationMT(this GameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.DisableDynamicBodySimulation(gameEntity.Pointer);
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00006418 File Offset: 0x00004618
		public static void DisableDynamicBodySimulationMT(this WeakGameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.DisableDynamicBodySimulation(gameEntity.Pointer);
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0000642B File Offset: 0x0000462B
		public static void ConvertDynamicBodyToRayCast(this GameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.ConvertDynamicBodyToRayCast(gameEntity.Pointer);
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0000643D File Offset: 0x0000463D
		public static void ConvertDynamicBodyToRayCast(this WeakGameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.ConvertDynamicBodyToRayCast(gameEntity.Pointer);
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00006450 File Offset: 0x00004650
		public static void SetPhysicsMoveToBatched(this GameEntity gameEntity, bool value)
		{
			EngineApplicationInterface.IGameEntity.SetPhysicsMoveToBatched(gameEntity.Pointer, value);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00006463 File Offset: 0x00004663
		public static void SetPhysicsMoveToBatched(this WeakGameEntity gameEntity, bool value)
		{
			EngineApplicationInterface.IGameEntity.SetPhysicsMoveToBatched(gameEntity.Pointer, value);
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00006477 File Offset: 0x00004677
		public static void EnableDynamicBody(this GameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.EnableDynamicBody(gameEntity.Pointer);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00006489 File Offset: 0x00004689
		public static void EnableDynamicBody(this WeakGameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.EnableDynamicBody(gameEntity.Pointer);
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0000649C File Offset: 0x0000469C
		public static float GetMass(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetMass(gameEntity.Pointer);
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x000064AE File Offset: 0x000046AE
		public static float GetMass(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetMass(gameEntity.Pointer);
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x000064C1 File Offset: 0x000046C1
		public static void SetMassAndUpdateInertiaAndCenterOfMass(this GameEntity gameEntity, float mass)
		{
			EngineApplicationInterface.IGameEntity.SetMassAndUpdateInertiaAndCenterOfMass(gameEntity.Pointer, mass);
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x000064D4 File Offset: 0x000046D4
		public static void SetMassAndUpdateInertiaAndCenterOfMass(this WeakGameEntity gameEntity, float mass)
		{
			EngineApplicationInterface.IGameEntity.SetMassAndUpdateInertiaAndCenterOfMass(gameEntity.Pointer, mass);
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x000064E8 File Offset: 0x000046E8
		public static void SetCenterOfMass(this GameEntity gameEntity, Vec3 localCenterOfMass)
		{
			EngineApplicationInterface.IGameEntity.SetCenterOfMass(gameEntity.Pointer, ref localCenterOfMass);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x000064FC File Offset: 0x000046FC
		public static void SetCenterOfMass(this WeakGameEntity gameEntity, Vec3 centerOfMass)
		{
			EngineApplicationInterface.IGameEntity.SetCenterOfMass(gameEntity.Pointer, ref centerOfMass);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00006511 File Offset: 0x00004711
		public static Vec3 GetMassSpaceInertia(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetMassSpaceInertia(gameEntity.Pointer);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00006523 File Offset: 0x00004723
		public static Vec3 GetMassSpaceInertia(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetMassSpaceInertia(gameEntity.Pointer);
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00006536 File Offset: 0x00004736
		public static Vec3 GetMassSpaceInverseInertia(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetMassSpaceInverseInertia(gameEntity.Pointer);
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00006548 File Offset: 0x00004748
		public static Vec3 GetMassSpaceInverseInertia(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetMassSpaceInverseInertia(gameEntity.Pointer);
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x0000655B File Offset: 0x0000475B
		public static void SetMassSpaceInertia(this GameEntity gameEntity, Vec3 inertia)
		{
			EngineApplicationInterface.IGameEntity.SetMassSpaceInertia(gameEntity.Pointer, ref inertia);
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0000656F File Offset: 0x0000476F
		public static void SetMassSpaceInertia(this WeakGameEntity gameEntity, Vec3 inertia)
		{
			EngineApplicationInterface.IGameEntity.SetMassSpaceInertia(gameEntity.Pointer, ref inertia);
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00006584 File Offset: 0x00004784
		public static void SetDamping(this GameEntity gameEntity, float linearDamping, float angularDamping)
		{
			EngineApplicationInterface.IGameEntity.SetDamping(gameEntity.Pointer, linearDamping, angularDamping);
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00006598 File Offset: 0x00004798
		public static void SetDamping(this WeakGameEntity gameEntity, float linearDamping, float angularDamping)
		{
			EngineApplicationInterface.IGameEntity.SetDamping(gameEntity.Pointer, linearDamping, angularDamping);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x000065AD File Offset: 0x000047AD
		public static void SetDampingMT(this GameEntity gameEntity, float linearDamping, float angularDamping)
		{
			EngineApplicationInterface.IGameEntity.SetDamping(gameEntity.Pointer, linearDamping, angularDamping);
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x000065C1 File Offset: 0x000047C1
		public static void SetDampingMT(this WeakGameEntity gameEntity, float linearDamping, float angularDamping)
		{
			EngineApplicationInterface.IGameEntity.SetDamping(gameEntity.Pointer, linearDamping, angularDamping);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x000065D6 File Offset: 0x000047D6
		public static void DisableGravity(this GameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.DisableGravity(gameEntity.Pointer);
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x000065E8 File Offset: 0x000047E8
		public static void DisableGravity(this WeakGameEntity gameEntity)
		{
			EngineApplicationInterface.IGameEntity.DisableGravity(gameEntity.Pointer);
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x000065FB File Offset: 0x000047FB
		public static bool IsGravityDisabled(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.IsGravityDisabled(gameEntity.Pointer);
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x0000660D File Offset: 0x0000480D
		public static bool IsGravityDisabled(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.IsGravityDisabled(gameEntity.Pointer);
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00006620 File Offset: 0x00004820
		public static Vec3 GetLinearVelocity(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetLinearVelocity(gameEntity.Pointer);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00006632 File Offset: 0x00004832
		public static Vec3 GetLinearVelocity(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetLinearVelocity(gameEntity.Pointer);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00006645 File Offset: 0x00004845
		public static void SetLinearVelocity(this GameEntity gameEntity, Vec3 newLinearVelocity)
		{
			EngineApplicationInterface.IGameEntity.SetLinearVelocity(gameEntity.Pointer, newLinearVelocity);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00006658 File Offset: 0x00004858
		public static void SetLinearVelocity(this WeakGameEntity gameEntity, Vec3 newLinearVelocity)
		{
			EngineApplicationInterface.IGameEntity.SetLinearVelocity(gameEntity.Pointer, newLinearVelocity);
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x0000666C File Offset: 0x0000486C
		public static Vec3 GetLinearVelocityMT(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetLinearVelocity(gameEntity.Pointer);
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x0000667E File Offset: 0x0000487E
		public static Vec3 GetLinearVelocityMT(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetLinearVelocity(gameEntity.Pointer);
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00006691 File Offset: 0x00004891
		public static Vec3 GetAngularVelocity(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetAngularVelocity(gameEntity.Pointer);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x000066A3 File Offset: 0x000048A3
		public static Vec3 GetAngularVelocity(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetAngularVelocity(gameEntity.Pointer);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x000066B6 File Offset: 0x000048B6
		public static Vec3 GetAngularVelocityMT(this GameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetAngularVelocity(gameEntity.Pointer);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x000066C8 File Offset: 0x000048C8
		public static Vec3 GetAngularVelocityMT(this WeakGameEntity gameEntity)
		{
			return EngineApplicationInterface.IGameEntity.GetAngularVelocity(gameEntity.Pointer);
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x000066DB File Offset: 0x000048DB
		public static void SetAngularVelocity(this GameEntity gameEntity, Vec3 newAngularVelocity)
		{
			EngineApplicationInterface.IGameEntity.SetAngularVelocity(gameEntity.Pointer, newAngularVelocity);
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x000066EF File Offset: 0x000048EF
		public static void SetAngularVelocity(this WeakGameEntity gameEntity, Vec3 newAngularVelocity)
		{
			EngineApplicationInterface.IGameEntity.SetAngularVelocity(gameEntity.Pointer, newAngularVelocity);
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00006704 File Offset: 0x00004904
		public static void GetPhysicsMinMax(this GameEntity gameEntity, bool includeChildren, out Vec3 bbmin, out Vec3 bbmax, bool returnLocal)
		{
			bbmin = Vec3.Zero;
			bbmax = Vec3.Zero;
			EngineApplicationInterface.IGameEntity.GetPhysicsMinMax(gameEntity.Pointer, includeChildren, ref bbmin, ref bbmax, returnLocal);
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00006731 File Offset: 0x00004931
		public static void GetPhysicsMinMax(this WeakGameEntity gameEntity, bool includeChildren, out Vec3 bbmin, out Vec3 bbmax, bool returnLocal)
		{
			bbmin = Vec3.Zero;
			bbmax = Vec3.Zero;
			EngineApplicationInterface.IGameEntity.GetPhysicsMinMax(gameEntity.Pointer, includeChildren, ref bbmin, ref bbmax, returnLocal);
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00006760 File Offset: 0x00004960
		public static BoundingBox GetLocalPhysicsBoundingBox(this GameEntity gameEntity, bool includeChildren)
		{
			BoundingBox result;
			EngineApplicationInterface.IGameEntity.GetLocalPhysicsBoundingBox(gameEntity.Pointer, includeChildren, out result);
			return result;
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00006784 File Offset: 0x00004984
		public static BoundingBox GetLocalPhysicsBoundingBox(this WeakGameEntity gameEntity, bool includeChildren)
		{
			BoundingBox result;
			EngineApplicationInterface.IGameEntity.GetLocalPhysicsBoundingBox(gameEntity.Pointer, includeChildren, out result);
			return result;
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x000067A8 File Offset: 0x000049A8
		public static Vec3 GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(this WeakGameEntity entity, Vec3 globalPoint)
		{
			MatrixFrame bodyWorldTransform = entity.GetBodyWorldTransform();
			Vec3 centerOfMass = entity.CenterOfMass;
			Vec3 vb = globalPoint - bodyWorldTransform.TransformToParent(centerOfMass);
			Vec3 v = Vec3.CrossProduct(entity.GetAngularVelocity(), vb);
			return entity.GetLinearVelocity() + v;
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x000067F0 File Offset: 0x000049F0
		public static Vec3 GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(this GameEntity entity, Vec3 globalPoint)
		{
			MatrixFrame bodyWorldTransform = entity.GetBodyWorldTransform();
			Vec3 centerOfMass = entity.CenterOfMass;
			Vec3 vb = globalPoint - bodyWorldTransform.TransformToParent(centerOfMass);
			Vec3 v = Vec3.CrossProduct(entity.GetAngularVelocity(), vb);
			return entity.GetLinearVelocity() + v;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00006834 File Offset: 0x00004A34
		public static void ComputeVelocityDeltaFromImpulse(this WeakGameEntity gameEntity, in Vec3 impulseGlobal, in Vec3 impulsiveTorqueGlobal, out Vec3 deltaGlobalLinearVelocity, out Vec3 deltaGlobalAngularVelocity)
		{
			EngineApplicationInterface.IGameEntity.ComputeVelocityDeltaFromImpulse(gameEntity.Pointer, impulseGlobal, impulsiveTorqueGlobal, out deltaGlobalLinearVelocity, out deltaGlobalAngularVelocity);
		}

		// Token: 0x020000BE RID: 190
		[EngineStruct("rglPhysics_engine_body::Force_mode", false, null)]
		public enum ForceMode : sbyte
		{
			// Token: 0x040003A5 RID: 933
			Force,
			// Token: 0x040003A6 RID: 934
			Impulse,
			// Token: 0x040003A7 RID: 935
			VelocityChange,
			// Token: 0x040003A8 RID: 936
			Acceleration
		}
	}
}
