using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x0200006C RID: 108
	public class LightScriptedFiresMissionController : MissionLogic
	{
		// Token: 0x06000693 RID: 1683 RVA: 0x00027CC8 File Offset: 0x00025EC8
		public override void AfterStart()
		{
			base.AfterStart();
			List<GameEntity> list = Mission.Current.Scene.FindEntitiesWithTagExpression("light_scripted_fire(_\\d+)*").ToList<GameEntity>();
			GameEntity[] array = new GameEntity[list.Count];
			foreach (GameEntity gameEntity in list)
			{
				gameEntity.SetVisibilityExcludeParents(false);
				string[] array2 = gameEntity.Tags.FirstOrDefault<string>().Split(new char[]
				{
					'_'
				});
				int num = int.Parse(array2[array2.Length - 1]);
				array[num - 1] = gameEntity;
			}
			foreach (GameEntity item in array)
			{
				this._fireEntities.Enqueue(item);
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00027D98 File Offset: 0x00025F98
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			if (this._isFiringTriggered)
			{
				if (this._fireTimer == null)
				{
					this._fireTimer = new MissionTimer(3f);
					return;
				}
				if (this._fireTimer.Check(false))
				{
					this._fireTimer = null;
					this._fireEntities.Dequeue().SetVisibilityExcludeParents(true);
					if (this._fireEntities.IsEmpty<GameEntity>())
					{
						this._isFiringTriggered = false;
					}
				}
			}
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00027E07 File Offset: 0x00026007
		public void TriggerFiring()
		{
			if (!this._fireEntities.IsEmpty<GameEntity>())
			{
				this._isFiringTriggered = true;
			}
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00027E20 File Offset: 0x00026020
		public void PutOutFires()
		{
			foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTagExpression("light_scripted_fire(_\\d+)*").ToList<GameEntity>())
			{
				gameEntity.SetVisibilityExcludeParents(false);
			}
		}

		// Token: 0x04000352 RID: 850
		private const string FireTagExpression = "light_scripted_fire(_\\d+)*";

		// Token: 0x04000353 RID: 851
		private const float FireTimerAsSeconds = 3f;

		// Token: 0x04000354 RID: 852
		private Queue<GameEntity> _fireEntities = new Queue<GameEntity>();

		// Token: 0x04000355 RID: 853
		private MissionTimer _fireTimer;

		// Token: 0x04000356 RID: 854
		private bool _isFiringTriggered;
	}
}
