using System;
using Newtonsoft.Json;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000112 RID: 274
	[Serializable]
	public struct CustomBattleId
	{
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0000748A File Offset: 0x0000568A
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x00007492 File Offset: 0x00005692
		[JsonProperty]
		public Guid Guid { get; private set; }

		// Token: 0x060005E4 RID: 1508 RVA: 0x0000749B File Offset: 0x0000569B
		public CustomBattleId(Guid guid)
		{
			this.Guid = guid;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x000074A4 File Offset: 0x000056A4
		public static CustomBattleId NewGuid()
		{
			return new CustomBattleId(Guid.NewGuid());
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x000074B0 File Offset: 0x000056B0
		public override string ToString()
		{
			return this.Guid.ToString();
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x000074D4 File Offset: 0x000056D4
		public byte[] ToByteArray()
		{
			return this.Guid.ToByteArray();
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x000074EF File Offset: 0x000056EF
		public static bool operator ==(CustomBattleId a, CustomBattleId b)
		{
			return a.Guid == b.Guid;
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00007504 File Offset: 0x00005704
		public static bool operator !=(CustomBattleId a, CustomBattleId b)
		{
			return a.Guid != b.Guid;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0000751C File Offset: 0x0000571C
		public override bool Equals(object o)
		{
			if (o != null && o is CustomBattleId)
			{
				CustomBattleId customBattleId = (CustomBattleId)o;
				return this.Guid.Equals(customBattleId.Guid);
			}
			return false;
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00007554 File Offset: 0x00005754
		public override int GetHashCode()
		{
			return this.Guid.GetHashCode();
		}

		// Token: 0x04000239 RID: 569
		[JsonIgnore]
		public static CustomBattleId Empty = new CustomBattleId(Guid.Empty);
	}
}
