using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Source.Missions
{
	// Token: 0x020003D8 RID: 984
	public class HideoutPhasedMissionController : MissionLogic
	{
		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x060036DF RID: 14047 RVA: 0x000E3A47 File Offset: 0x000E1C47
		public override MissionBehaviorType BehaviorType
		{
			get
			{
				return MissionBehaviorType.Logic;
			}
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x000E3A4C File Offset: 0x000E1C4C
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			if (!this._isNewlyPopulatedFormationGivenOrder)
			{
				foreach (Team team in base.Mission.Teams)
				{
					if (team.Side == BattleSideEnum.Defender)
					{
						foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
						{
							if (formation.CountOfUnits > 0)
							{
								formation.SetMovementOrder(MovementOrder.MovementOrderMove(formation.CachedMedianPosition));
								this._isNewlyPopulatedFormationGivenOrder = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x060036E1 RID: 14049 RVA: 0x000E3B14 File Offset: 0x000E1D14
		protected override void OnEndMission()
		{
			base.Mission.AreOrderGesturesEnabled_AdditionalCondition -= this.AreOrderGesturesEnabled_AdditionalCondition;
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x000E3B2D File Offset: 0x000E1D2D
		public override void OnBehaviorInitialize()
		{
			this.ReadySpawnPointLogic();
			base.Mission.AreOrderGesturesEnabled_AdditionalCondition += this.AreOrderGesturesEnabled_AdditionalCondition;
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x000E3B4C File Offset: 0x000E1D4C
		public override void AfterStart()
		{
			base.AfterStart();
			DefaultBattleMissionAgentSpawnLogic missionBehavior = base.Mission.GetMissionBehavior<DefaultBattleMissionAgentSpawnLogic>();
			if (missionBehavior != null && this.IsPhasingInitialized)
			{
				missionBehavior.AddPhaseChangeAction(BattleSideEnum.Defender, new DefaultBattleMissionAgentSpawnLogic.OnPhaseChangedDelegate(this.OnPhaseChanged));
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x060036E4 RID: 14052 RVA: 0x000E3B89 File Offset: 0x000E1D89
		private bool IsPhasingInitialized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060036E5 RID: 14053 RVA: 0x000E3B8C File Offset: 0x000E1D8C
		private void ReadySpawnPointLogic()
		{
			List<WeakGameEntity> list = Mission.Current.GetActiveEntitiesWithScriptComponentOfType<HideoutSpawnPointGroup>().ToList<WeakGameEntity>();
			if (list.Count == 0)
			{
				return;
			}
			HideoutSpawnPointGroup[] array = new HideoutSpawnPointGroup[list.Count];
			foreach (WeakGameEntity weakGameEntity in list)
			{
				HideoutSpawnPointGroup firstScriptOfType = weakGameEntity.GetFirstScriptOfType<HideoutSpawnPointGroup>();
				array[firstScriptOfType.PhaseNumber - 1] = firstScriptOfType;
			}
			List<HideoutSpawnPointGroup> list2 = array.ToList<HideoutSpawnPointGroup>();
			list2.RemoveAt(0);
			for (int i = 0; i < 3; i++)
			{
				list2.RemoveAt(MBRandom.RandomInt(list2.Count));
			}
			this._spawnPointFrames = new Stack<MatrixFrame[]>();
			for (int j = 0; j < array.Length; j++)
			{
				if (!list2.Contains(array[j]))
				{
					this._spawnPointFrames.Push(array[j].GetSpawnPointFrames());
					Debug.Print("Spawn " + array[j].PhaseNumber + " is active.", 0, Debug.DebugColor.Green, 64UL);
				}
				array[j].RemoveWithAllChildren();
			}
			this.CreateSpawnPoints();
		}

		// Token: 0x060036E6 RID: 14054 RVA: 0x000E3CB4 File Offset: 0x000E1EB4
		private void CreateSpawnPoints()
		{
			MatrixFrame[] array = this._spawnPointFrames.Pop();
			this._spawnPoints = new GameEntity[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].IsIdentity)
				{
					this._spawnPoints[i] = GameEntity.CreateEmpty(base.Mission.Scene, true, true, true);
					this._spawnPoints[i].SetGlobalFrame(array[i], true);
					this._spawnPoints[i].AddTag("defender_" + ((FormationClass)i).GetName().ToLower());
				}
			}
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x000E3D4C File Offset: 0x000E1F4C
		private void OnPhaseChanged()
		{
			if (this._spawnPointFrames.Count == 0)
			{
				Debug.FailedAssert("No position left.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\MissionLogics\\HideoutPhasedMissionController.cs", "OnPhaseChanged", 142);
				return;
			}
			for (int i = 0; i < this._spawnPoints.Length; i++)
			{
				if (!(this._spawnPoints[i] == null))
				{
					this._spawnPoints[i].Remove(78);
				}
			}
			this.CreateSpawnPoints();
			this._isNewlyPopulatedFormationGivenOrder = false;
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x000E3DBF File Offset: 0x000E1FBF
		private bool AreOrderGesturesEnabled_AdditionalCondition()
		{
			return false;
		}

		// Token: 0x0400179B RID: 6043
		public const int PhaseCount = 4;

		// Token: 0x0400179C RID: 6044
		private GameEntity[] _spawnPoints;

		// Token: 0x0400179D RID: 6045
		private Stack<MatrixFrame[]> _spawnPointFrames;

		// Token: 0x0400179E RID: 6046
		private bool _isNewlyPopulatedFormationGivenOrder = true;
	}
}
