using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.SceneInformationPopupTypes
{
	// Token: 0x020000C7 RID: 199
	public class JoinKingdomSceneNotificationItem : SceneNotificationData
	{
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001496 RID: 5270 RVA: 0x0006084C File Offset: 0x0005EA4C
		public Clan NewMemberClan { get; }

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001497 RID: 5271 RVA: 0x00060854 File Offset: 0x0005EA54
		public Kingdom KingdomToUse { get; }

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x0006085C File Offset: 0x0005EA5C
		public override string SceneID
		{
			get
			{
				return "scn_cutscene_factionjoin";
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001499 RID: 5273 RVA: 0x00060863 File Offset: 0x0005EA63
		public override SceneNotificationData.RelevantContextType RelevantContext
		{
			get
			{
				return SceneNotificationData.RelevantContextType.Any;
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x00060868 File Offset: 0x0005EA68
		public override TextObject TitleText
		{
			get
			{
				GameTexts.SetVariable("CLAN_NAME", this.NewMemberClan.Name);
				GameTexts.SetVariable("DAY_OF_YEAR", CampaignSceneNotificationHelper.GetFormalDayAndSeasonText(this._creationCampaignTime));
				GameTexts.SetVariable("YEAR", this._creationCampaignTime.GetYear);
				GameTexts.SetVariable("KINGDOM_FORMALNAME", this.KingdomToUse.FormalName);
				return GameTexts.FindText("str_new_faction_member", null);
			}
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x000608D7 File Offset: 0x0005EAD7
		public override Banner[] GetBanners()
		{
			return new Banner[]
			{
				this.KingdomToUse.Banner,
				this.KingdomToUse.Banner
			};
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x000608FC File Offset: 0x0005EAFC
		public override SceneNotificationData.SceneNotificationCharacter[] GetSceneNotificationCharacters()
		{
			List<SceneNotificationData.SceneNotificationCharacter> list = new List<SceneNotificationData.SceneNotificationCharacter>();
			Hero leader = this.NewMemberClan.Leader;
			Equipment overridenEquipment = leader.CivilianEquipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overridenEquipment, true, false);
			list.Add(CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(leader, overridenEquipment, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false));
			foreach (Hero hero in CampaignSceneNotificationHelper.GetMilitaryAudienceForKingdom(this.KingdomToUse, true).Take(5))
			{
				Equipment overridenEquipment2 = hero.CivilianEquipment.Clone(false);
				CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overridenEquipment2, true, false);
				list.Add(CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(hero, overridenEquipment2, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false));
			}
			return list.ToArray();
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x000609D0 File Offset: 0x0005EBD0
		public JoinKingdomSceneNotificationItem(Clan newMember, Kingdom kingdom)
		{
			this.NewMemberClan = newMember;
			this.KingdomToUse = kingdom;
			this._creationCampaignTime = CampaignTime.Now;
		}

		// Token: 0x040006C4 RID: 1732
		private const int NumberOfKingdomMembers = 5;

		// Token: 0x040006C7 RID: 1735
		private readonly CampaignTime _creationCampaignTime;
	}
}
