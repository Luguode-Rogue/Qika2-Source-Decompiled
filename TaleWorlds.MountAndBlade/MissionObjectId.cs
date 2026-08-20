using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200025C RID: 604
	public struct MissionObjectId
	{
		// Token: 0x0600229A RID: 8858 RVA: 0x0007A542 File Offset: 0x00078742
		public MissionObjectId(int id, bool createdAtRuntime = false)
		{
			this.Id = id;
			this.CreatedAtRuntime = createdAtRuntime;
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x0007A552 File Offset: 0x00078752
		public static bool operator ==(MissionObjectId a, MissionObjectId b)
		{
			return a.Id == b.Id && a.CreatedAtRuntime == b.CreatedAtRuntime;
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x0007A572 File Offset: 0x00078772
		public static bool operator !=(MissionObjectId a, MissionObjectId b)
		{
			return a.Id != b.Id || a.CreatedAtRuntime != b.CreatedAtRuntime;
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x0007A598 File Offset: 0x00078798
		public override bool Equals(object obj)
		{
			if (!(obj is MissionObjectId))
			{
				return false;
			}
			MissionObjectId missionObjectId = (MissionObjectId)obj;
			return missionObjectId.Id == this.Id && missionObjectId.CreatedAtRuntime == this.CreatedAtRuntime;
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x0007A5D4 File Offset: 0x000787D4
		public override int GetHashCode()
		{
			int num = this.Id;
			if (this.CreatedAtRuntime)
			{
				num |= 1073741824;
			}
			return num.GetHashCode();
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x0007A600 File Offset: 0x00078800
		public override string ToString()
		{
			return this.Id + " - " + this.CreatedAtRuntime.ToString();
		}

		// Token: 0x04000D73 RID: 3443
		public readonly int Id;

		// Token: 0x04000D74 RID: 3444
		public readonly bool CreatedAtRuntime;

		// Token: 0x04000D75 RID: 3445
		public static readonly MissionObjectId Invalid = new MissionObjectId(-1, false);
	}
}
