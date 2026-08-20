using System;
using System.Collections.Generic;
using System.Xml;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.Network.Gameplay.Perks.Conditions
{
	// Token: 0x020003C5 RID: 965
	public class BannerBearerCondition : MPPerkCondition
	{
		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x0600366B RID: 13931 RVA: 0x000E0A99 File Offset: 0x000DEC99
		public override MPPerkCondition.PerkEventFlags EventFlags
		{
			get
			{
				return MPPerkCondition.PerkEventFlags.AliveBotCountChange | MPPerkCondition.PerkEventFlags.BannerPickUp | MPPerkCondition.PerkEventFlags.BannerDrop | MPPerkCondition.PerkEventFlags.SpawnEnd;
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x0600366C RID: 13932 RVA: 0x000E0AA0 File Offset: 0x000DECA0
		public override bool IsPeerCondition
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600366D RID: 13933 RVA: 0x000E0AA3 File Offset: 0x000DECA3
		protected BannerBearerCondition()
		{
		}

		// Token: 0x0600366E RID: 13934 RVA: 0x000E0AAB File Offset: 0x000DECAB
		protected override void Deserialize(XmlNode node)
		{
		}

		// Token: 0x0600366F RID: 13935 RVA: 0x000E0AB0 File Offset: 0x000DECB0
		public override bool Check(MissionPeer peer)
		{
			Formation formation = (peer != null) ? peer.ControlledFormation : null;
			if (formation != null && MultiplayerOptions.OptionType.NumberOfBotsPerFormation.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) > 0)
			{
				using (List<IFormationUnit>.Enumerator enumerator = formation.Arrangement.GetAllUnits().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Agent agent;
						if ((agent = (enumerator.Current as Agent)) != null && agent.IsActive())
						{
							MissionWeapon missionWeapon = agent.Equipment[EquipmentIndex.ExtraWeaponSlot];
							if (!missionWeapon.IsEmpty && missionWeapon.Item.ItemType == ItemObject.ItemTypeEnum.Banner && new Banner(formation.BannerCode, peer.Team.Color, peer.Team.Color2).Serialize() == missionWeapon.Banner.Serialize())
							{
								return true;
							}
						}
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06003670 RID: 13936 RVA: 0x000E0BA0 File Offset: 0x000DEDA0
		public override bool Check(Agent agent)
		{
			agent = ((agent != null && agent.IsMount) ? agent.RiderAgent : agent);
			MissionPeer peer = ((agent != null) ? agent.MissionPeer : null) ?? ((agent != null) ? agent.OwningAgentMissionPeer : null);
			return this.Check(peer);
		}

		// Token: 0x04001741 RID: 5953
		protected static string StringType = "BannerBearer";
	}
}
