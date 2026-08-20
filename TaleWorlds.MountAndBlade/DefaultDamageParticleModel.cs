using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001FE RID: 510
	public class DefaultDamageParticleModel : DamageParticleModel
	{
		// Token: 0x06001DF4 RID: 7668 RVA: 0x00066584 File Offset: 0x00064784
		public DefaultDamageParticleModel()
		{
			this._bloodStartHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_game_blood_sword_enter");
			this._bloodContinueHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_game_blood_sword_inside");
			this._bloodEndHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_game_blood_sword_exit");
			this._sweatStartHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_game_sweat_sword_enter");
			this._sweatContinueHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_game_sweat_sword_enter");
			this._sweatEndHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_game_sweat_sword_enter");
			this._missileHitParticleIndex = ParticleSystemManager.GetRuntimeIdByName("psys_game_blood_sword_enter");
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x00066638 File Offset: 0x00064838
		public override void GetMeleeAttackBloodParticles(Agent attacker, Agent victim, in Blow blow, in AttackCollisionData collisionData, out HitParticleResultData particleResultData)
		{
			particleResultData.StartHitParticleIndex = this._bloodStartHitParticleIndex;
			particleResultData.ContinueHitParticleIndex = this._bloodContinueHitParticleIndex;
			particleResultData.EndHitParticleIndex = this._bloodEndHitParticleIndex;
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x00066661 File Offset: 0x00064861
		public override void GetMeleeAttackSweatParticles(Agent attacker, Agent victim, in Blow blow, in AttackCollisionData collisionData, out HitParticleResultData particleResultData)
		{
			particleResultData.StartHitParticleIndex = this._sweatStartHitParticleIndex;
			particleResultData.ContinueHitParticleIndex = this._sweatContinueHitParticleIndex;
			particleResultData.EndHitParticleIndex = this._sweatEndHitParticleIndex;
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x0006668A File Offset: 0x0006488A
		public override int GetMissileAttackParticle(Agent attacker, Agent victim, in Blow blow, in AttackCollisionData collisionData)
		{
			return this._missileHitParticleIndex;
		}

		// Token: 0x04000A56 RID: 2646
		private int _bloodStartHitParticleIndex = -1;

		// Token: 0x04000A57 RID: 2647
		private int _bloodContinueHitParticleIndex = -1;

		// Token: 0x04000A58 RID: 2648
		private int _bloodEndHitParticleIndex = -1;

		// Token: 0x04000A59 RID: 2649
		private int _sweatStartHitParticleIndex = -1;

		// Token: 0x04000A5A RID: 2650
		private int _sweatContinueHitParticleIndex = -1;

		// Token: 0x04000A5B RID: 2651
		private int _sweatEndHitParticleIndex = -1;

		// Token: 0x04000A5C RID: 2652
		private int _missileHitParticleIndex = -1;
	}
}
