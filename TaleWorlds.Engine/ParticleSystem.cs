using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000072 RID: 114
	[EngineClass("rglParticle_system_instanced")]
	public sealed class ParticleSystem : GameEntityComponent
	{
		// Token: 0x06000A78 RID: 2680 RVA: 0x0000AAA2 File Offset: 0x00008CA2
		internal ParticleSystem(UIntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0000AAAB File Offset: 0x00008CAB
		public static ParticleSystem CreateParticleSystemAttachedToBone(string systemName, Skeleton skeleton, sbyte boneIndex, ref MatrixFrame boneLocalFrame)
		{
			return ParticleSystem.CreateParticleSystemAttachedToBone(ParticleSystemManager.GetRuntimeIdByName(systemName), skeleton, boneIndex, ref boneLocalFrame);
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0000AABB File Offset: 0x00008CBB
		public static ParticleSystem CreateParticleSystemAttachedToBone(int systemRuntimeId, Skeleton skeleton, sbyte boneIndex, ref MatrixFrame boneLocalFrame)
		{
			return EngineApplicationInterface.IParticleSystem.CreateParticleSystemAttachedToBone(systemRuntimeId, skeleton.Pointer, boneIndex, ref boneLocalFrame);
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x0000AAD0 File Offset: 0x00008CD0
		public static ParticleSystem CreateParticleSystemAttachedToEntity(string systemName, GameEntity parentEntity, ref MatrixFrame boneLocalFrame)
		{
			return ParticleSystem.CreateParticleSystemAttachedToEntity(ParticleSystemManager.GetRuntimeIdByName(systemName), parentEntity, ref boneLocalFrame);
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0000AADF File Offset: 0x00008CDF
		public static ParticleSystem CreateParticleSystemAttachedToEntity(string systemName, WeakGameEntity parentEntity, ref MatrixFrame boneLocalFrame)
		{
			return ParticleSystem.CreateParticleSystemAttachedToEntity(ParticleSystemManager.GetRuntimeIdByName(systemName), parentEntity, ref boneLocalFrame);
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x0000AAEE File Offset: 0x00008CEE
		public static ParticleSystem CreateParticleSystemAttachedToEntity(int systemRuntimeId, GameEntity parentEntity, ref MatrixFrame boneLocalFrame)
		{
			return EngineApplicationInterface.IParticleSystem.CreateParticleSystemAttachedToEntity(systemRuntimeId, parentEntity.Pointer, ref boneLocalFrame);
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x0000AB02 File Offset: 0x00008D02
		public static ParticleSystem CreateParticleSystemAttachedToEntity(int systemRuntimeId, WeakGameEntity parentEntity, ref MatrixFrame boneLocalFrame)
		{
			return EngineApplicationInterface.IParticleSystem.CreateParticleSystemAttachedToEntity(systemRuntimeId, parentEntity.Pointer, ref boneLocalFrame);
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x0000AB17 File Offset: 0x00008D17
		public void AddMesh(Mesh mesh)
		{
			EngineApplicationInterface.IMetaMesh.AddMesh(base.Pointer, mesh.Pointer, 0U);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0000AB30 File Offset: 0x00008D30
		public void SetEnable(bool enable)
		{
			EngineApplicationInterface.IParticleSystem.SetEnable(base.Pointer, enable);
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x0000AB43 File Offset: 0x00008D43
		public void SetRuntimeEmissionRateMultiplier(float multiplier)
		{
			EngineApplicationInterface.IParticleSystem.SetRuntimeEmissionRateMultiplier(base.Pointer, multiplier);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x0000AB56 File Offset: 0x00008D56
		public void Restart()
		{
			EngineApplicationInterface.IParticleSystem.Restart(base.Pointer);
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x0000AB68 File Offset: 0x00008D68
		public void SetLocalFrame(in MatrixFrame newLocalFrame)
		{
			EngineApplicationInterface.IParticleSystem.SetLocalFrame(base.Pointer, newLocalFrame);
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x0000AB7B File Offset: 0x00008D7B
		public void SetPreviousGlobalFrame(in MatrixFrame globalFrame)
		{
			EngineApplicationInterface.IParticleSystem.SetPreviousGlobalFrame(base.Pointer, globalFrame);
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x0000AB90 File Offset: 0x00008D90
		public MatrixFrame GetLocalFrame()
		{
			MatrixFrame identity = MatrixFrame.Identity;
			EngineApplicationInterface.IParticleSystem.GetLocalFrame(base.Pointer, ref identity);
			return identity;
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0000ABB6 File Offset: 0x00008DB6
		public bool HasAliveParticles()
		{
			return EngineApplicationInterface.IParticleSystem.HasAliveParticles(base.Pointer);
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0000ABC8 File Offset: 0x00008DC8
		public void SetDontRemoveFromEntity(bool value)
		{
			EngineApplicationInterface.IParticleSystem.SetDontRemoveFromEntity(base.Pointer, value);
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0000ABDB File Offset: 0x00008DDB
		public void SetParticleEffectByName(string effectName)
		{
			EngineApplicationInterface.IParticleSystem.SetParticleEffectByName(base.Pointer, effectName);
		}
	}
}
