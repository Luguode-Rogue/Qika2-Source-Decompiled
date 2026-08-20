using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001E1 RID: 481
	public struct MBTeam
	{
		// Token: 0x06001C8B RID: 7307 RVA: 0x00061D87 File Offset: 0x0005FF87
		internal MBTeam(Mission mission, int index)
		{
			this._mission = mission;
			this.Index = index;
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001C8C RID: 7308 RVA: 0x00061D97 File Offset: 0x0005FF97
		public static MBTeam InvalidTeam
		{
			get
			{
				return new MBTeam(null, -1);
			}
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x00061DA0 File Offset: 0x0005FFA0
		public override int GetHashCode()
		{
			return this.Index;
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x00061DA8 File Offset: 0x0005FFA8
		public override bool Equals(object obj)
		{
			return ((MBTeam)obj).Index == this.Index;
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x00061DBD File Offset: 0x0005FFBD
		public static bool operator ==(MBTeam team1, MBTeam team2)
		{
			return team1.Index == team2.Index;
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x00061DCD File Offset: 0x0005FFCD
		public static bool operator !=(MBTeam team1, MBTeam team2)
		{
			return team1.Index != team2.Index;
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06001C91 RID: 7313 RVA: 0x00061DE0 File Offset: 0x0005FFE0
		public bool IsValid
		{
			get
			{
				return this.Index >= 0;
			}
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x00061DEE File Offset: 0x0005FFEE
		public bool IsEnemyOf(MBTeam otherTeam)
		{
			return MBAPI.IMBTeam.IsEnemy(this._mission.Pointer, this.Index, otherTeam.Index);
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x00061E11 File Offset: 0x00060011
		public void SetIsEnemyOf(MBTeam otherTeam, bool isEnemyOf)
		{
			MBAPI.IMBTeam.SetIsEnemy(this._mission.Pointer, this.Index, otherTeam.Index, isEnemyOf);
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x00061E35 File Offset: 0x00060035
		public override string ToString()
		{
			return "Mission Team: " + this.Index;
		}

		// Token: 0x040009A1 RID: 2465
		public readonly int Index;

		// Token: 0x040009A2 RID: 2466
		private readonly Mission _mission;
	}
}
