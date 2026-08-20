using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020000FE RID: 254
	public abstract class AgentComponent
	{
		// Token: 0x06000C2F RID: 3119 RVA: 0x000171DA File Offset: 0x000153DA
		protected AgentComponent(Agent agent)
		{
			this.Agent = agent;
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x000171E9 File Offset: 0x000153E9
		public virtual void Initialize()
		{
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x000171EB File Offset: 0x000153EB
		public virtual void OnTick(float dt)
		{
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x000171ED File Offset: 0x000153ED
		public virtual void OnTickParallel(float dt)
		{
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x000171EF File Offset: 0x000153EF
		public virtual float GetMoraleAddition()
		{
			return 0f;
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x000171F6 File Offset: 0x000153F6
		public virtual float GetMoraleDecreaseConstant()
		{
			return 1f;
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x000171FD File Offset: 0x000153FD
		public virtual void OnItemPickup(SpawnedItemEntity item)
		{
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x000171FF File Offset: 0x000153FF
		public virtual void OnWeaponDrop(MissionWeapon droppedWeapon)
		{
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00017201 File Offset: 0x00015401
		public virtual void OnStopUsingGameObject()
		{
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00017203 File Offset: 0x00015403
		public virtual void OnWeaponHPChanged(ItemObject item, int hitPoints)
		{
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x00017205 File Offset: 0x00015405
		public virtual void OnRetreating()
		{
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x00017207 File Offset: 0x00015407
		public virtual void OnMount(Agent mount)
		{
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x00017209 File Offset: 0x00015409
		public virtual void OnDismount(Agent mount)
		{
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0001720B File Offset: 0x0001540B
		public virtual void OnHit(Agent affectorAgent, int damage, in MissionWeapon affectorWeapon, in Blow b, in AttackCollisionData collisionData)
		{
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0001720D File Offset: 0x0001540D
		public virtual void OnDisciplineChanged()
		{
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0001720F File Offset: 0x0001540F
		public virtual void OnAgentRemoved()
		{
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x00017211 File Offset: 0x00015411
		public virtual void OnAgentTeleported()
		{
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x00017213 File Offset: 0x00015413
		public virtual void OnAIInputSet(ref Agent.EventControlFlag eventFlag, ref Agent.MovementControlFlag movementFlag, ref Vec2 inputVector)
		{
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x00017215 File Offset: 0x00015415
		public virtual void OnComponentRemoved()
		{
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x00017217 File Offset: 0x00015417
		public virtual void OnFormationSet()
		{
		}

		// Token: 0x040002C5 RID: 709
		protected readonly Agent Agent;
	}
}
