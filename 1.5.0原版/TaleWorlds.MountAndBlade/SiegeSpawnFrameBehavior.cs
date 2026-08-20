using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Objects;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002D2 RID: 722
	public class SiegeSpawnFrameBehavior : SpawnFrameBehaviorBase
	{
		// Token: 0x060029E3 RID: 10723 RVA: 0x0009E2B8 File Offset: 0x0009C4B8
		public override void Initialize()
		{
			base.Initialize();
			this._spawnPointsByTeam = new List<GameEntity>[2];
			this._spawnZonesByTeam = new List<GameEntity>[2];
			this._spawnPointsByTeam[1] = (from x in this.SpawnPoints
			where x.HasTag("attacker")
			select x).ToList<GameEntity>();
			this._spawnPointsByTeam[0] = (from x in this.SpawnPoints
			where x.HasTag("defender")
			select x).ToList<GameEntity>();
			this._spawnZonesByTeam[1] = (from sz in (from sp in this._spawnPointsByTeam[1]
			select sp.Parent).Distinct<GameEntity>()
			where sz != null
			select sz).ToList<GameEntity>();
			this._spawnZonesByTeam[0] = (from sz in (from sp in this._spawnPointsByTeam[0]
			select sp.Parent).Distinct<GameEntity>()
			where sz != null
			select sz).ToList<GameEntity>();
			this._activeSpawnZoneIndex = 0;
		}

		// Token: 0x060029E4 RID: 10724 RVA: 0x0009E41C File Offset: 0x0009C61C
		public override MatrixFrame GetSpawnFrame(Team team, bool hasMount, bool isInitialSpawn)
		{
			List<GameEntity> list = new List<GameEntity>();
			GameEntity gameEntity = this._spawnZonesByTeam[(int)team.Side].First((GameEntity sz) => sz.HasTag(string.Format("{0}{1}", "sp_zone_", this._activeSpawnZoneIndex)));
			list.AddRange(from sp in gameEntity.GetChildren()
			where sp.HasTag("spawnpoint")
			select sp);
			return base.GetSpawnFrameFromSpawnPoints(list, team, hasMount);
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x0009E487 File Offset: 0x0009C687
		public void OnFlagDeactivated(FlagCapturePoint flag)
		{
			this._activeSpawnZoneIndex++;
		}

		// Token: 0x04001011 RID: 4113
		public const string SpawnZoneTagAffix = "sp_zone_";

		// Token: 0x04001012 RID: 4114
		public const string SpawnZoneEnableTagAffix = "enable_";

		// Token: 0x04001013 RID: 4115
		public const string SpawnZoneDisableTagAffix = "disable_";

		// Token: 0x04001014 RID: 4116
		public const int StartingActiveSpawnZoneIndex = 0;

		// Token: 0x04001015 RID: 4117
		private List<GameEntity>[] _spawnPointsByTeam;

		// Token: 0x04001016 RID: 4118
		private List<GameEntity>[] _spawnZonesByTeam;

		// Token: 0x04001017 RID: 4119
		private int _activeSpawnZoneIndex;
	}
}
