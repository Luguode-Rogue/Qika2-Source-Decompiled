using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000338 RID: 824
	public class Lightning : ScriptComponentBehavior
	{
		// Token: 0x06002E86 RID: 11910 RVA: 0x000B42AE File Offset: 0x000B24AE
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x000B42B8 File Offset: 0x000B24B8
		protected internal override void OnInit()
		{
			base.OnInit();
			this._lightningTimer = MBRandom.RandomFloat * this.LightningRate;
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x000B42DE File Offset: 0x000B24DE
		protected internal override bool MovesEntity()
		{
			return false;
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x000B42E1 File Offset: 0x000B24E1
		protected internal override void OnEditorTick(float dt)
		{
			this.TickAux(dt);
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x000B42EA File Offset: 0x000B24EA
		protected internal override void OnTick(float dt)
		{
			this.TickAux(dt);
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x000B42F4 File Offset: 0x000B24F4
		private void SpawnBolt()
		{
			this._boltIntensity = 1f;
			Random random = new Random();
			float x = (random.NextFloat() * 2f - 1f) * this.LightTravelRadius;
			float y = (random.NextFloat() * 2f - 1f) * this.LightTravelRadius;
			Vec3 localPosition = new Vec3(x, y, 0f, -1f);
			base.GameEntity.SetLocalPosition(localPosition);
			string eventFullName = "event:/map/ambient/node/thunder";
			Vec3 globalPosition = base.GameEntity.GlobalPosition;
			SoundManager.StartOneShotEvent(eventFullName, globalPosition);
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x000B4384 File Offset: 0x000B2584
		private void SetLightIntensity(float intensity)
		{
			Light light = base.GameEntity.GetComponentAtIndex(0, TaleWorlds.Engine.GameEntity.ComponentType.Light) as Light;
			Light light2 = base.GameEntity.GetComponentAtIndex(1, TaleWorlds.Engine.GameEntity.ComponentType.Light) as Light;
			float timeOfDay = base.Scene.TimeOfDay;
			if (light != null && light2 != null)
			{
				if (timeOfDay < 3.5f || timeOfDay > 21f)
				{
					float num = (timeOfDay > 20f) ? MBMath.Map(timeOfDay, 20f, 24f, 4f, 1f) : MBMath.Map(timeOfDay, 0f, 6f, 1f, 4f);
					light.Intensity = this.LightIntensity * intensity * num;
					light2.Intensity = this.LightIntensity * intensity * num / 4f;
					return;
				}
				float num2 = (timeOfDay < 12f) ? MBMath.Map(timeOfDay, 6f, 12f, 100f, 200f) : MBMath.Map(timeOfDay, 12f, 20f, 200f, 100f);
				light.Intensity = this.LightIntensity * intensity * num2;
				light2.Intensity = this.LightIntensity * intensity * num2 / 2f;
			}
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x000B44C2 File Offset: 0x000B26C2
		private float CalculateBoltIntensity(float dt)
		{
			this._boltIntensity -= dt * this.BoltSpeed;
			if (this._boltIntensity < 0f)
			{
				this._boltIntensity = 0f;
			}
			return this._boltIntensity;
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x000B44F8 File Offset: 0x000B26F8
		private void TickAux(float dt)
		{
			this._lightningTimer += dt;
			if (this.IsBoltEnabled)
			{
				base.GameEntity.ResumeParticleSystem(true);
			}
			if (this._lightningTimer > this.LightningRate)
			{
				this._lightningTimer = 0f;
				this._spawnLightning = true;
			}
			if (this._spawnLightning)
			{
				this._boltTimer += dt * this.BoltSpeed;
				this.SetLightIntensity(this.CalculateBoltIntensity(dt));
				if (this._boltTimer > this.BoltLife)
				{
					if (this.IsBoltEnabled)
					{
						base.GameEntity.PauseParticleSystem(false);
					}
					this.SpawnBolt();
					if (this.IsBoltEnabled)
					{
						base.GameEntity.BurstEntityParticle(false);
					}
					this.SetLightIntensity(0f);
					this._currentNumberOfLightning++;
					if (this._currentNumberOfLightning == 2)
					{
						this._spawnLightning = false;
						this._currentNumberOfLightning = 0;
					}
					this._boltTimer = 0f;
				}
			}
		}

		// Token: 0x0400126C RID: 4716
		public float LightIntensity = 1000f;

		// Token: 0x0400126D RID: 4717
		public float LightningRate = 5f;

		// Token: 0x0400126E RID: 4718
		public float BoltSpeed = 1f;

		// Token: 0x0400126F RID: 4719
		public float LightTravelRadius = 5f;

		// Token: 0x04001270 RID: 4720
		public float BoltLife = 1f;

		// Token: 0x04001271 RID: 4721
		public bool IsBoltEnabled = true;

		// Token: 0x04001272 RID: 4722
		private float _boltTimer;

		// Token: 0x04001273 RID: 4723
		private float _lightningTimer;

		// Token: 0x04001274 RID: 4724
		private bool _spawnLightning;

		// Token: 0x04001275 RID: 4725
		private float _boltIntensity = 1f;

		// Token: 0x04001276 RID: 4726
		private int _currentNumberOfLightning;
	}
}
