using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Objects.Siege;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200035A RID: 858
	public class SpawnerEntityMissionHelper
	{
		// Token: 0x06003179 RID: 12665 RVA: 0x000C98B8 File Offset: 0x000C7AB8
		public SpawnerEntityMissionHelper(SpawnerBase spawner, bool fireVersion = false)
		{
			this._spawner = spawner;
			this._fireVersion = fireVersion;
			this._ownerEntity = GameEntity.CreateFromWeakEntity(this._spawner.GameEntity);
			this._gameEntityName = this._ownerEntity.Name;
			if (this.SpawnPrefab(this._ownerEntity, this.GetPrefabName()) != null)
			{
				this.SyncMatrixFrames();
			}
			else
			{
				Debug.FailedAssert("Spawner couldn't spawn a proper entity.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\Siege\\SpawnerEntityMissionHelper.cs", ".ctor", 34);
			}
			this._spawner.AssignParameters(this);
			this.CallSetSpawnedFromSpawnerOfScripts();
		}

		// Token: 0x0600317A RID: 12666 RVA: 0x000C994C File Offset: 0x000C7B4C
		private GameEntity SpawnPrefab(GameEntity parent, string entityName)
		{
			this.InstantiateEntity(parent, entityName);
			this.SpawnedEntity.SetMobility(GameEntity.Mobility.Dynamic);
			this.SpawnedEntity.EntityFlags = (this.SpawnedEntity.EntityFlags | EntityFlags.DontSaveToScene);
			parent.AddChild(this.SpawnedEntity, false);
			MatrixFrame identity = MatrixFrame.Identity;
			this.SpawnedEntity.SetFrame(ref identity, true);
			foreach (string tag in this._ownerEntity.Tags)
			{
				this.SpawnedEntity.AddTag(tag);
			}
			return this.SpawnedEntity;
		}

		// Token: 0x0600317B RID: 12667 RVA: 0x000C99DA File Offset: 0x000C7BDA
		protected virtual void InstantiateEntity(GameEntity parent, string entityName)
		{
			this.SpawnedEntity = GameEntity.Instantiate(parent.Scene, entityName, false, true, "");
		}

		// Token: 0x0600317C RID: 12668 RVA: 0x000C99F5 File Offset: 0x000C7BF5
		private void RemoveChildEntity(GameEntity child)
		{
			child.CallScriptCallbacks(false);
			child.Remove(85);
		}

		// Token: 0x0600317D RID: 12669 RVA: 0x000C9A08 File Offset: 0x000C7C08
		private void SyncMatrixFrames()
		{
			List<GameEntity> list = new List<GameEntity>();
			this.SpawnedEntity.GetChildrenRecursive(ref list);
			foreach (GameEntity gameEntity in list)
			{
				if (SpawnerEntityMissionHelper.HasField(this._spawner, gameEntity.Name))
				{
					MatrixFrame matrixFrame = (MatrixFrame)SpawnerEntityMissionHelper.GetFieldValue(this._spawner, gameEntity.Name);
					gameEntity.SetFrame(ref matrixFrame, true);
				}
				if (SpawnerEntityMissionHelper.HasField(this._spawner, gameEntity.Name + "_enabled") && !(bool)SpawnerEntityMissionHelper.GetFieldValue(this._spawner, gameEntity.Name + "_enabled"))
				{
					this.RemoveChildEntity(gameEntity);
				}
			}
		}

		// Token: 0x0600317E RID: 12670 RVA: 0x000C9AE4 File Offset: 0x000C7CE4
		private void CallSetSpawnedFromSpawnerOfScripts()
		{
			foreach (GameEntity gameEntity in this.SpawnedEntity.GetEntityAndChildren())
			{
				foreach (ScriptComponentBehavior scriptComponentBehavior in from x in gameEntity.GetScriptComponents()
				where x is ISpawnable
				select x)
				{
					(scriptComponentBehavior as ISpawnable).SetSpawnedFromSpawner();
				}
			}
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x000C9B90 File Offset: 0x000C7D90
		private string GetPrefabName()
		{
			string text;
			if (this._spawner.ToBeSpawnedOverrideName != "")
			{
				text = this._spawner.ToBeSpawnedOverrideName;
			}
			else
			{
				text = this._gameEntityName;
				text = text.Remove(this._gameEntityName.Length - this._gameEntityName.Split(new char[]
				{
					'_'
				}).Last<string>().Length - 1);
			}
			if (this._fireVersion)
			{
				if (this._spawner.ToBeSpawnedOverrideNameForFireVersion != "")
				{
					text = this._spawner.ToBeSpawnedOverrideNameForFireVersion;
				}
				else
				{
					text += "_fire";
				}
			}
			return text;
		}

		// Token: 0x06003180 RID: 12672 RVA: 0x000C9C38 File Offset: 0x000C7E38
		private static object GetFieldValue(object src, string propName)
		{
			return src.GetType().GetField(propName).GetValue(src);
		}

		// Token: 0x06003181 RID: 12673 RVA: 0x000C9C4C File Offset: 0x000C7E4C
		private static bool HasField(object obj, string propertyName)
		{
			return obj.GetType().GetField(propertyName) != null;
		}

		// Token: 0x040014C0 RID: 5312
		private const string EnabledSuffix = "_enabled";

		// Token: 0x040014C1 RID: 5313
		public GameEntity SpawnedEntity;

		// Token: 0x040014C2 RID: 5314
		private GameEntity _ownerEntity;

		// Token: 0x040014C3 RID: 5315
		private SpawnerBase _spawner;

		// Token: 0x040014C4 RID: 5316
		private string _gameEntityName;

		// Token: 0x040014C5 RID: 5317
		private bool _fireVersion;
	}
}
