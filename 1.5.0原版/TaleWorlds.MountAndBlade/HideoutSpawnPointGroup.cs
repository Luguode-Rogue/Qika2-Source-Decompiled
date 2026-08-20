using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000336 RID: 822
	public class HideoutSpawnPointGroup : SynchedMissionObject
	{
		// Token: 0x06002E7D RID: 11901 RVA: 0x000B3FC8 File Offset: 0x000B21C8
		protected internal override void OnInit()
		{
			base.OnInit();
			this._spawnPoints = new GameEntity[4];
			string spawnPointTagAffix = this.Side.ToString().ToLower() + "_";
			string[] array = new string[4];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = spawnPointTagAffix + ((FormationClass)i).GetName().ToLower();
			}
			IEnumerable<WeakGameEntity> children = base.GameEntity.GetChildren();
			Func<WeakGameEntity, bool> <>9__0;
			Func<WeakGameEntity, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				Func<string, bool> <>9__1;
				predicate = (<>9__0 = delegate(WeakGameEntity ce)
				{
					IEnumerable<string> tags = ce.Tags;
					Func<string, bool> predicate2;
					if ((predicate2 = <>9__1) == null)
					{
						predicate2 = (<>9__1 = ((string t) => t.StartsWith(spawnPointTagAffix)));
					}
					return tags.Any(predicate2);
				});
			}
			foreach (WeakGameEntity weakEntity in children.Where(predicate))
			{
				for (int j = 0; j < array.Length; j++)
				{
					if (weakEntity.HasTag(array[j]))
					{
						this._spawnPoints[j] = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(weakEntity);
						break;
					}
				}
			}
		}

		// Token: 0x06002E7E RID: 11902 RVA: 0x000B40DC File Offset: 0x000B22DC
		public MatrixFrame[] GetSpawnPointFrames()
		{
			MatrixFrame[] array = new MatrixFrame[this._spawnPoints.Length];
			for (int i = 0; i < this._spawnPoints.Length; i++)
			{
				array[i] = ((this._spawnPoints[i] != null) ? this._spawnPoints[i].GetGlobalFrame() : MatrixFrame.Identity);
			}
			return array;
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x000B4138 File Offset: 0x000B2338
		public void RemoveWithAllChildren()
		{
			base.GameEntity.RemoveAllChildren();
			base.GameEntity.Remove(83);
		}

		// Token: 0x04001266 RID: 4710
		private const int NumberOfDefaultFormations = 4;

		// Token: 0x04001267 RID: 4711
		public BattleSideEnum Side;

		// Token: 0x04001268 RID: 4712
		public int PhaseNumber;

		// Token: 0x04001269 RID: 4713
		private GameEntity[] _spawnPoints;
	}
}
