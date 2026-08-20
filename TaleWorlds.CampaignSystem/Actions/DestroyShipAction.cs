using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004D1 RID: 1233
	public static class DestroyShipAction
	{
		// Token: 0x06004D63 RID: 19811 RVA: 0x001872BC File Offset: 0x001854BC
		private static void ApplyInternal(Ship ship, DestroyShipAction.ShipDestroyDetail detail)
		{
			PartyBase owner = ship.Owner;
			if (owner != null)
			{
				MobileParty mobileParty = owner.MobileParty;
				if (mobileParty != null)
				{
					mobileParty.SetNavalVisualAsDirty();
				}
			}
			ship.Owner = null;
			CampaignEventDispatcher.Instance.OnShipDestroyed(owner, ship, detail);
		}

		// Token: 0x06004D64 RID: 19812 RVA: 0x001872F8 File Offset: 0x001854F8
		public static void Apply(Ship ship)
		{
			DestroyShipAction.ApplyInternal(ship, DestroyShipAction.ShipDestroyDetail.ApplyDefault);
		}

		// Token: 0x06004D65 RID: 19813 RVA: 0x00187301 File Offset: 0x00185501
		public static void ApplyByDiscard(Ship ship)
		{
			DestroyShipAction.ApplyInternal(ship, DestroyShipAction.ShipDestroyDetail.ApplyByDiscard);
		}

		// Token: 0x020008E2 RID: 2274
		public enum ShipDestroyDetail
		{
			// Token: 0x04002675 RID: 9845
			ApplyDefault,
			// Token: 0x04002676 RID: 9846
			ApplyByDiscard
		}
	}
}
