using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200033D RID: 829
	public class RandomParticleSpawner : ScriptComponentBehavior
	{
		// Token: 0x06002EAF RID: 11951 RVA: 0x000B4F66 File Offset: 0x000B3166
		private void InitScript()
		{
			this._timeUntilNextParticleSpawn = this.spawnInterval;
		}

		// Token: 0x06002EB0 RID: 11952 RVA: 0x000B4F74 File Offset: 0x000B3174
		private void CheckSpawnParticle(float dt)
		{
			this._timeUntilNextParticleSpawn -= dt;
			if (this._timeUntilNextParticleSpawn <= 0f)
			{
				int childCount = base.GameEntity.ChildCount;
				if (childCount > 0)
				{
					int index = MBRandom.RandomInt(childCount);
					WeakGameEntity child = base.GameEntity.GetChild(index);
					int componentCount = child.GetComponentCount(TaleWorlds.Engine.GameEntity.ComponentType.ParticleSystemInstanced);
					for (int i = 0; i < componentCount; i++)
					{
						((ParticleSystem)child.GetComponentAtIndex(i, TaleWorlds.Engine.GameEntity.ComponentType.ParticleSystemInstanced)).Restart();
					}
				}
				this._timeUntilNextParticleSpawn += this.spawnInterval;
			}
		}

		// Token: 0x06002EB1 RID: 11953 RVA: 0x000B5008 File Offset: 0x000B3208
		protected internal override void OnInit()
		{
			base.OnInit();
			this.InitScript();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x000B5022 File Offset: 0x000B3222
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this.OnInit();
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x000B5030 File Offset: 0x000B3230
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x000B503A File Offset: 0x000B323A
		protected internal override void OnTick(float dt)
		{
			this.CheckSpawnParticle(dt);
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x000B5043 File Offset: 0x000B3243
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.CheckSpawnParticle(dt);
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x000B5053 File Offset: 0x000B3253
		protected internal override bool MovesEntity()
		{
			return true;
		}

		// Token: 0x0400128C RID: 4748
		private float _timeUntilNextParticleSpawn;

		// Token: 0x0400128D RID: 4749
		public float spawnInterval = 3f;
	}
}
