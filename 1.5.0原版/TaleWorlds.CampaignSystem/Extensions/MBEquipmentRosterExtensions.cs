using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Extensions
{
	// Token: 0x0200017A RID: 378
	public static class MBEquipmentRosterExtensions
	{
		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001BDB RID: 7131 RVA: 0x000901F6 File Offset: 0x0008E3F6
		public static MBReadOnlyList<MBEquipmentRoster> All
		{
			get
			{
				return Campaign.Current.AllEquipmentRosters;
			}
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x00090202 File Offset: 0x0008E402
		public static IEnumerable<Equipment> GetCivilianEquipments(this MBEquipmentRoster instance)
		{
			return from x in instance.AllEquipments
			where x.IsCivilian
			select x;
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x0009022E File Offset: 0x0008E42E
		public static IEnumerable<Equipment> GetStealthEquipments(this MBEquipmentRoster instance)
		{
			return from x in instance.AllEquipments
			where x.IsStealth
			select x;
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x0009025A File Offset: 0x0008E45A
		public static IEnumerable<Equipment> GetBattleEquipments(this MBEquipmentRoster instance)
		{
			return from x in instance.AllEquipments
			where x.IsBattle
			select x;
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x00090286 File Offset: 0x0008E486
		public static Equipment GetRandomCivilianEquipment(this MBEquipmentRoster instance)
		{
			return instance.AllEquipments.GetRandomElementWithPredicate((Equipment x) => x.IsCivilian);
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x000902B2 File Offset: 0x0008E4B2
		public static Equipment GetRandomStealthEquipment(this MBEquipmentRoster instance)
		{
			return instance.AllEquipments.GetRandomElementWithPredicate((Equipment x) => x.IsStealth);
		}
	}
}
