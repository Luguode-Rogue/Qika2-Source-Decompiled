using System;
using System.Collections.Generic;
using NavalDLC.Missions.NavalPhysics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000D1 RID: 209
	public class NavalFloatsamLogic : MissionLogic
	{
		// Token: 0x06000FCC RID: 4044 RVA: 0x00078E2E File Offset: 0x0007702E
		public override void OnBehaviorInitialize()
		{
			Mission.Current.OnMissileRemovedEvent += this.OnMissileRemoved;
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x00078E47 File Offset: 0x00077047
		public override void AfterStart()
		{
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x00078E49 File Offset: 0x00077049
		public override void OnMissionTick(float dt)
		{
			this.CheckFloatsamTimers();
			this.TickFadingOutEntities();
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x00078E57 File Offset: 0x00077057
		protected override void OnEndMission()
		{
			this._orderedEntities.Clear();
			this._fadingOutEntities.Clear();
			this._orderedEntities = null;
			this._fadingOutEntities = null;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x00078E80 File Offset: 0x00077080
		public void RegisterFloatsamInstance(GameEntity entity)
		{
			if (this._orderedEntities.Count >= 40)
			{
				NavalFloatsamLogic.FloatSamRecord floatSamRecord = this._orderedEntities.Dequeue();
				NavalFloatsamLogic.FadingOutRecord fadingOutRecord = new NavalFloatsamLogic.FadingOutRecord
				{
					FloatsamEntity = floatSamRecord.FloatsamEntity
				};
				fadingOutRecord.FloatsamEntity.GetFirstScriptOfType<NavalPhysics>().ForceSink();
				fadingOutRecord.FadeOutTimer = new Timer(Mission.Current.CurrentTime, 5f, true);
				this._fadingOutEntities.Enqueue(fadingOutRecord);
			}
			NavalFloatsamLogic.FloatSamRecord item = default(NavalFloatsamLogic.FloatSamRecord);
			item.FloatsamEntity = entity;
			item.DeSpawnTimer = new Timer(Mission.Current.CurrentTime, MBRandom.RandomFloatRanged(10f, 15f), true);
			this._orderedEntities.Enqueue(item);
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x00078F38 File Offset: 0x00077138
		private void CheckFloatsamTimers()
		{
			while (this._orderedEntities.Count > 0)
			{
				NavalFloatsamLogic.FloatSamRecord floatSamRecord = this._orderedEntities.Peek();
				if (!floatSamRecord.DeSpawnTimer.Check(Mission.Current.CurrentTime))
				{
					break;
				}
				NavalFloatsamLogic.FadingOutRecord fadingOutRecord = new NavalFloatsamLogic.FadingOutRecord
				{
					FloatsamEntity = floatSamRecord.FloatsamEntity
				};
				fadingOutRecord.FloatsamEntity.GetFirstScriptOfType<NavalPhysics>().ForceSink();
				fadingOutRecord.FadeOutTimer = new Timer(Mission.Current.CurrentTime, 5f, true);
				this._fadingOutEntities.Enqueue(fadingOutRecord);
				this._orderedEntities.Dequeue();
			}
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x00078FD4 File Offset: 0x000771D4
		private void TickFadingOutEntities()
		{
			float currentTime = Mission.Current.CurrentTime;
			while (this._fadingOutEntities.Count > 0)
			{
				NavalFloatsamLogic.FadingOutRecord fadingOutRecord = this._fadingOutEntities.Peek();
				if (!fadingOutRecord.FadeOutTimer.Check(currentTime))
				{
					break;
				}
				if (fadingOutRecord.FloatsamEntity.HasScene())
				{
					Mission.Current.Scene.RemoveEntity(fadingOutRecord.FloatsamEntity, 35);
				}
				this._fadingOutEntities.Dequeue();
			}
			foreach (NavalFloatsamLogic.FadingOutRecord fadingOutRecord2 in this._fadingOutEntities)
			{
				float alpha = 1f - MBMath.ClampFloat((fadingOutRecord2.FadeOutTimer.StartTime - currentTime) / 5f, 0f, 1f);
				fadingOutRecord2.FloatsamEntity.SetAlpha(alpha);
			}
		}

		// Token: 0x040009A7 RID: 2471
		private const int MaxNumberOfFloatsam = 40;

		// Token: 0x040009A8 RID: 2472
		private const float MinFloatsamAliveDuration = 10f;

		// Token: 0x040009A9 RID: 2473
		private const float MaxFloatsamAliveDuration = 15f;

		// Token: 0x040009AA RID: 2474
		private const float FadeOutDuration = 5f;

		// Token: 0x040009AB RID: 2475
		private Queue<NavalFloatsamLogic.FloatSamRecord> _orderedEntities = new Queue<NavalFloatsamLogic.FloatSamRecord>();

		// Token: 0x040009AC RID: 2476
		private Queue<NavalFloatsamLogic.FadingOutRecord> _fadingOutEntities = new Queue<NavalFloatsamLogic.FadingOutRecord>();

		// Token: 0x02000261 RID: 609
		private struct FloatSamRecord
		{
			// Token: 0x040010EA RID: 4330
			internal GameEntity FloatsamEntity;

			// Token: 0x040010EB RID: 4331
			internal Timer DeSpawnTimer;
		}

		// Token: 0x02000262 RID: 610
		private struct FadingOutRecord
		{
			// Token: 0x040010EC RID: 4332
			internal GameEntity FloatsamEntity;

			// Token: 0x040010ED RID: 4333
			internal Timer FadeOutTimer;
		}
	}
}
