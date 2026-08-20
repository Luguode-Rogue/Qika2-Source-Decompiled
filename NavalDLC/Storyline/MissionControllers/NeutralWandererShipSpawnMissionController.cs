using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions;
using NavalDLC.Missions.AI.Tactics;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x0200006D RID: 109
	public class NeutralWandererShipSpawnMissionController : MissionLogic
	{
		// Token: 0x06000699 RID: 1689 RVA: 0x00027F19 File Offset: 0x00026119
		public override void OnAfterMissionCreated()
		{
			base.OnAfterMissionCreated();
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00027F24 File Offset: 0x00026124
		public override void AfterStart()
		{
			base.AfterStart();
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			Team playerAllyTeam = base.Mission.PlayerAllyTeam;
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(FormationClass.Infantry));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(FormationClass.Ranged));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(FormationClass.Cavalry));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(FormationClass.HorseArcher));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(FormationClass.NumberOfDefaultFormations));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(FormationClass.HeavyInfantry));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(FormationClass.LightCavalry));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(FormationClass.HeavyCavalry));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(FormationClass.NumberOfRegularFormations));
			this._availableNeutralFormations.Enqueue(playerAllyTeam.GetFormation(FormationClass.Bodyguard));
			playerAllyTeam.SetIsEnemyOf(Mission.GetTeam(TeamSideEnum.EnemyTeam), false);
			playerAllyTeam.SetIsEnemyOf(Mission.GetTeam(TeamSideEnum.PlayerTeam), false);
			this.CollectWandererShipData();
			this._currentState = NeutralWandererShipSpawnMissionController.WandererShipControllerState.SpawnShips;
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00028044 File Offset: 0x00026244
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			switch (this._currentState)
			{
			case NeutralWandererShipSpawnMissionController.WandererShipControllerState.None:
			case NeutralWandererShipSpawnMissionController.WandererShipControllerState.End:
				break;
			case NeutralWandererShipSpawnMissionController.WandererShipControllerState.SpawnShips:
				this.SpawnWandererShips();
				this._currentState = NeutralWandererShipSpawnMissionController.WandererShipControllerState.SpawnTroops;
				return;
			case NeutralWandererShipSpawnMissionController.WandererShipControllerState.SpawnTroops:
				this.SpawnWandererShipTroops();
				this._currentState = NeutralWandererShipSpawnMissionController.WandererShipControllerState.MoveShips;
				return;
			case NeutralWandererShipSpawnMissionController.WandererShipControllerState.MoveShips:
				this.HandleWandererShipMovements();
				break;
			default:
				return;
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0002809C File Offset: 0x0002629C
		private void CollectWandererShipData()
		{
			foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTagExpression("wanderer_ship(_\\d+)*_spawnpoint"))
			{
				int tagNumber = int.Parse(gameEntity.Tags.FirstOrDefault<string>().Split(new char[]
				{
					'_'
				})[2]);
				this._wandererShipData.Add(new NeutralWandererShipSpawnMissionController.WandererShipData(tagNumber, gameEntity));
			}
			Dictionary<int, List<GameEntity>> dictionary = new Dictionary<int, List<GameEntity>>();
			foreach (GameEntity gameEntity2 in Mission.Current.Scene.FindEntitiesWithTagExpression("wanderer_ship(_\\d+)*_target(_\\d+)*"))
			{
				int key = int.Parse(gameEntity2.Tags.FirstOrDefault<string>().Split(new char[]
				{
					'_'
				})[2]);
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = new List<GameEntity>();
				}
				dictionary[key].Add(gameEntity2);
			}
			using (Dictionary<int, List<GameEntity>>.Enumerator enumerator2 = dictionary.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					KeyValuePair<int, List<GameEntity>> targetKvp = enumerator2.Current;
					GameEntity[] array = new GameEntity[targetKvp.Value.Count];
					foreach (GameEntity gameEntity3 in targetKvp.Value)
					{
						string[] array2 = gameEntity3.Tags.FirstOrDefault<string>().Split(new char[]
						{
							'_'
						});
						int num = int.Parse(array2[array2.Length - 1]);
						array[num - 1] = gameEntity3;
					}
					NeutralWandererShipSpawnMissionController.WandererShipData wandererShipData = this._wandererShipData.First((NeutralWandererShipSpawnMissionController.WandererShipData d) => d.TagNumber == targetKvp.Key);
					foreach (GameEntity targetPoint in array)
					{
						wandererShipData.AddTargetPoint(targetPoint);
					}
				}
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x000282D4 File Offset: 0x000264D4
		private void SpawnWandererShips()
		{
			foreach (NeutralWandererShipSpawnMissionController.WandererShipData wandererShipData in this._wandererShipData)
			{
				if (!this._availableNeutralFormations.IsEmpty<Formation>())
				{
					MissionShip wandererShip = this.CreateShip(this._wandererShipIdList.GetRandomElement<string>(), wandererShipData.SpawnPointEntity, this._availableNeutralFormations.Dequeue());
					wandererShipData.SetWandererShip(wandererShip);
				}
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00028358 File Offset: 0x00026558
		private MissionShip CreateShip(string shipHullId, GameEntity spawnPoint, Formation formation)
		{
			MatrixFrame globalFrame = spawnPoint.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(spawnPoint.GlobalPosition.AsVec2, false, false);
			globalFrame.origin = new Vec3(spawnPoint.GlobalPosition.x, spawnPoint.GlobalPosition.y, waterLevelAtPosition, -1f);
			Ship shipOrigin = new Ship(Campaign.Current.ObjectManager.GetObject<ShipHull>(shipHullId));
			MissionShip missionShip = this._navalShipsLogic.SpawnShip(shipOrigin, globalFrame, formation.Team, formation, false, FormationClass.NumberOfRegularFormations, true);
			missionShip.ShipOrder.FormationJoinShip(formation);
			return missionShip;
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x000283F0 File Offset: 0x000265F0
		private void SpawnWandererShipTroops()
		{
			Team playerAllyTeam = base.Mission.PlayerAllyTeam;
			TeamAINavalComponent teamAI = new TeamAINavalComponent(base.Mission, playerAllyTeam, 5f, 1f);
			playerAllyTeam.AddTeamAI(teamAI, false);
			playerAllyTeam.AddTacticOption(new TacticNavalBalancedOffense(playerAllyTeam));
			this._navalAgentsLogic.SetDeploymentMode(true);
			this._navalShipsLogic.SetDeploymentMode(true);
			foreach (NeutralWandererShipSpawnMissionController.WandererShipData wandererShipData in this._wandererShipData)
			{
				CharacterObject @object = MBObjectManager.Instance.GetObject<CharacterObject>(this._wandererShipTroopIdList.GetRandomElement<string>());
				int num = MBRandom.RandomInt(7, 13);
				this._navalAgentsLogic.SetDesiredTroopCountOfShip(wandererShipData.WandererShip, num);
				for (int i = 0; i < num; i++)
				{
					this._navalAgentsLogic.AddReservedTroopToShip(new SimpleAgentOrigin(@object, -1, null, default(UniqueTroopDescriptor)), wandererShipData.WandererShip);
				}
			}
			this._navalAgentsLogic.SetDeploymentMode(false);
			this._navalShipsLogic.SetDeploymentMode(false);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00028510 File Offset: 0x00026710
		private void HandleWandererShipMovements()
		{
			foreach (NeutralWandererShipSpawnMissionController.WandererShipData wandererShipData in this._wandererShipData)
			{
				if (wandererShipData.CurrentTarget == null || wandererShipData.WandererShip.GlobalFrame.origin.Distance(wandererShipData.CurrentTarget.GlobalPosition) <= 100f)
				{
					wandererShipData.ChangeToNextTarget();
				}
				else
				{
					ShipOrder shipOrder = wandererShipData.WandererShip.ShipOrder;
					Vec2 asVec = wandererShipData.CurrentTarget.GlobalPosition.AsVec2;
					shipOrder.SetShipMovementOrder(asVec);
				}
			}
		}

		// Token: 0x04000357 RID: 855
		private const string WandererShipSpawnPointTagExpression = "wanderer_ship(_\\d+)*_spawnpoint";

		// Token: 0x04000358 RID: 856
		private const string WandererShipTargetPointTagExpression = "wanderer_ship(_\\d+)*_target(_\\d+)*";

		// Token: 0x04000359 RID: 857
		private readonly List<string> _wandererShipIdList = new List<string>
		{
			"western_trade_ship_storyline",
			"sturgia_heavy_ship",
			"ship_lodya_storyline",
			"ship_birlinn_storyline"
		};

		// Token: 0x0400035A RID: 858
		private readonly List<string> _wandererShipTroopIdList = new List<string>
		{
			"sea_hounds",
			"gangradirs_kin_melee"
		};

		// Token: 0x0400035B RID: 859
		private readonly List<NeutralWandererShipSpawnMissionController.WandererShipData> _wandererShipData = new List<NeutralWandererShipSpawnMissionController.WandererShipData>();

		// Token: 0x0400035C RID: 860
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400035D RID: 861
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x0400035E RID: 862
		private Queue<Formation> _availableNeutralFormations = new Queue<Formation>();

		// Token: 0x0400035F RID: 863
		private NeutralWandererShipSpawnMissionController.WandererShipControllerState _currentState;

		// Token: 0x020001E8 RID: 488
		private class WandererShipData
		{
			// Token: 0x17000404 RID: 1028
			// (get) Token: 0x06001B11 RID: 6929 RVA: 0x000B75E6 File Offset: 0x000B57E6
			// (set) Token: 0x06001B12 RID: 6930 RVA: 0x000B75EE File Offset: 0x000B57EE
			public MissionShip WandererShip { get; private set; }

			// Token: 0x17000405 RID: 1029
			// (get) Token: 0x06001B13 RID: 6931 RVA: 0x000B75F7 File Offset: 0x000B57F7
			// (set) Token: 0x06001B14 RID: 6932 RVA: 0x000B75FF File Offset: 0x000B57FF
			public GameEntity CurrentTarget { get; private set; }

			// Token: 0x06001B15 RID: 6933 RVA: 0x000B7608 File Offset: 0x000B5808
			public WandererShipData(int tagNumber, GameEntity spawnPointEntity)
			{
				this.TagNumber = tagNumber;
				this.SpawnPointEntity = spawnPointEntity;
			}

			// Token: 0x06001B16 RID: 6934 RVA: 0x000B7629 File Offset: 0x000B5829
			public void AddTargetPoint(GameEntity targetPoint)
			{
				this._targetPoints.Add(targetPoint);
			}

			// Token: 0x06001B17 RID: 6935 RVA: 0x000B7637 File Offset: 0x000B5837
			public void SetWandererShip(MissionShip ship)
			{
				this.WandererShip = ship;
			}

			// Token: 0x06001B18 RID: 6936 RVA: 0x000B7640 File Offset: 0x000B5840
			public void ChangeToNextTarget()
			{
				if (this.CurrentTarget == null)
				{
					this.CurrentTarget = this._targetPoints[0];
					return;
				}
				if (this._isTargetReversed)
				{
					int i = this._targetPoints.Count - 1;
					while (i >= 0)
					{
						if (this._targetPoints[i] == this.CurrentTarget)
						{
							if (i == 0)
							{
								this._isTargetReversed = false;
								this.CurrentTarget = this._targetPoints[i + 1];
								return;
							}
							this.CurrentTarget = this._targetPoints[i - 1];
							return;
						}
						else
						{
							i--;
						}
					}
					return;
				}
				int j = 0;
				while (j < this._targetPoints.Count)
				{
					if (this._targetPoints[j] == this.CurrentTarget)
					{
						if (j == this._targetPoints.Count - 1)
						{
							this._isTargetReversed = true;
							this.CurrentTarget = this._targetPoints[j - 1];
							return;
						}
						this.CurrentTarget = this._targetPoints[j + 1];
						return;
					}
					else
					{
						j++;
					}
				}
			}

			// Token: 0x04000DF3 RID: 3571
			public readonly int TagNumber;

			// Token: 0x04000DF4 RID: 3572
			public readonly GameEntity SpawnPointEntity;

			// Token: 0x04000DF5 RID: 3573
			private readonly List<GameEntity> _targetPoints = new List<GameEntity>();

			// Token: 0x04000DF8 RID: 3576
			private bool _isTargetReversed;
		}

		// Token: 0x020001E9 RID: 489
		private enum WandererShipControllerState
		{
			// Token: 0x04000DFA RID: 3578
			None,
			// Token: 0x04000DFB RID: 3579
			SpawnShips,
			// Token: 0x04000DFC RID: 3580
			SpawnTroops,
			// Token: 0x04000DFD RID: 3581
			MoveShips,
			// Token: 0x04000DFE RID: 3582
			End
		}
	}
}
