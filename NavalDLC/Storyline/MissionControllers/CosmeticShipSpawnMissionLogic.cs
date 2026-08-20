using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Objects;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline.MissionControllers
{
	// Token: 0x0200006B RID: 107
	public class CosmeticShipSpawnMissionLogic : MissionLogic
	{
		// Token: 0x0600068D RID: 1677 RVA: 0x00027A00 File Offset: 0x00025C00
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			foreach (GameEntity item in Mission.Current.Scene.FindEntitiesWithTag("cosmetic_ship_spawn_point"))
			{
				this._cosmeticShipSpawnPointEntities.Enqueue(item);
			}
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00027A68 File Offset: 0x00025C68
		public override void AfterStart()
		{
			base.AfterStart();
			while (!this._cosmeticShipSpawnPointEntities.IsEmpty<GameEntity>())
			{
				ShipHull @object = MBObjectManager.Instance.GetObject<ShipHull>(this._cosmeticShipIdList.GetRandomElement<string>());
				this.SpawnShip(@object);
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00027AA8 File Offset: 0x00025CA8
		private void SpawnShip(ShipHull shipHull)
		{
			MissionShipObject @object = MBObjectManager.Instance.GetObject<MissionShipObject>(shipHull.MissionShipObjectId);
			uint sailColor = 4291609515U;
			uint sailColor2 = 4291609515U;
			GameEntity gameEntity = VisualShipFactory.CreateVisualShip(@object.Prefab, base.Mission.Scene, new List<ShipVisualSlotInfo>(), MBRandom.RandomInt(), 1f, sailColor, sailColor2, true, shipHull.FloatingForceMultiplier, true);
			MatrixFrame globalFrame = this._cosmeticShipSpawnPointEntities.Dequeue().GetGlobalFrame();
			globalFrame.rotation.MakeUnit();
			float waterLevelAtPosition = base.Mission.Scene.GetWaterLevelAtPosition(globalFrame.origin.AsVec2, true, true);
			globalFrame.origin.z = waterLevelAtPosition;
			gameEntity.SetFrame(ref globalFrame, true);
			List<SailVisual> sailVisuals = new List<SailVisual>();
			this.CollectSailVisuals(gameEntity.WeakEntity, sailVisuals);
			this.FoldSails(sailVisuals);
			this._spawnedShipVisuals.Add(gameEntity, globalFrame);
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00027B80 File Offset: 0x00025D80
		private void CollectSailVisuals(WeakGameEntity shipEntity, List<SailVisual> sailVisuals)
		{
			sailVisuals.Clear();
			ShipVisual firstScriptOfType = shipEntity.GetFirstScriptOfType<ShipVisual>();
			if (firstScriptOfType != null)
			{
				using (List<ScriptComponentBehavior>.Enumerator enumerator = firstScriptOfType.SailVisuals.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SailVisual sailVisual;
						if ((sailVisual = (enumerator.Current as SailVisual)) != null)
						{
							sailVisual.SailEnabled = false;
							sailVisual.SetFoldSailStepMultiplier(0.3f);
							sailVisual.SetFoldSailDuration(0.4f);
							sailVisual.SetUnfoldSailDuration(0.2f);
							sailVisual.FoldAnimationEnabled = false;
							sailVisuals.Add(sailVisual);
						}
					}
				}
			}
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00027C1C File Offset: 0x00025E1C
		private void FoldSails(List<SailVisual> sailVisuals)
		{
			foreach (SailVisual sailVisual in sailVisuals)
			{
				sailVisual.SailEnabled = false;
			}
		}

		// Token: 0x0400034D RID: 845
		private const string CosmeticShipSpawnPointTag = "cosmetic_ship_spawn_point";

		// Token: 0x0400034E RID: 846
		private const float AnimationSpeedMultiplier = 0.1f;

		// Token: 0x0400034F RID: 847
		private List<string> _cosmeticShipIdList = new List<string>
		{
			"nord_medium_ship",
			"khuzait_heavy_ship",
			"eastern_medium_ship",
			"empire_trade_ship"
		};

		// Token: 0x04000350 RID: 848
		private Queue<GameEntity> _cosmeticShipSpawnPointEntities = new Queue<GameEntity>();

		// Token: 0x04000351 RID: 849
		private Dictionary<GameEntity, MatrixFrame> _spawnedShipVisuals = new Dictionary<GameEntity, MatrixFrame>();
	}
}
