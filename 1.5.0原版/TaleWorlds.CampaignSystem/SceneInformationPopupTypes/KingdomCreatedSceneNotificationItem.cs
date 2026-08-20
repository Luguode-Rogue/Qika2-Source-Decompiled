using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.SceneInformationPopupTypes
{
	// Token: 0x020000C8 RID: 200
	public class KingdomCreatedSceneNotificationItem : SceneNotificationData
	{
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x0600149E RID: 5278 RVA: 0x000609F1 File Offset: 0x0005EBF1
		public Kingdom NewKingdom { get; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x000609F9 File Offset: 0x0005EBF9
		public override string SceneID
		{
			get
			{
				return "scn_kingdom_made";
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x00060A00 File Offset: 0x0005EC00
		public override bool PauseActiveState
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060014A1 RID: 5281 RVA: 0x00060A04 File Offset: 0x0005EC04
		public override TextObject TitleText
		{
			get
			{
				GameTexts.SetVariable("KINGDOM_NAME", this.NewKingdom.Name);
				GameTexts.SetVariable("DAY_OF_YEAR", CampaignSceneNotificationHelper.GetFormalDayAndSeasonText(this._creationCampaignTime));
				GameTexts.SetVariable("YEAR", this._creationCampaignTime.GetYear);
				GameTexts.SetVariable("LEADER_NAME", this.NewKingdom.Leader.Name);
				return GameTexts.FindText("str_kingdom_created", null);
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060014A2 RID: 5282 RVA: 0x00060A78 File Offset: 0x0005EC78
		public override TextObject AffirmativeText
		{
			get
			{
				return GameTexts.FindText("str_ok", null);
			}
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x00060A85 File Offset: 0x0005EC85
		public override Banner[] GetBanners()
		{
			return new Banner[]
			{
				this.NewKingdom.Banner,
				this.NewKingdom.Banner
			};
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x00060AAC File Offset: 0x0005ECAC
		public override SceneNotificationData.SceneNotificationCharacter[] GetSceneNotificationCharacters()
		{
			List<SceneNotificationData.SceneNotificationCharacter> list = new List<SceneNotificationData.SceneNotificationCharacter>();
			Hero leader = this.NewKingdom.Leader;
			Equipment overridenEquipment = leader.BattleEquipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overridenEquipment, true, false);
			list.Add(CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(leader, overridenEquipment, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false));
			foreach (Hero hero in CampaignSceneNotificationHelper.GetMilitaryAudienceForKingdom(this.NewKingdom, false).Take(5))
			{
				Equipment overridenEquipment2 = hero.CivilianEquipment.Clone(false);
				CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overridenEquipment2, true, false);
				list.Add(CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(hero, overridenEquipment2, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false));
			}
			return list.ToArray();
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x00060B80 File Offset: 0x0005ED80
		public KingdomCreatedSceneNotificationItem(Kingdom newKingdom)
		{
			this.NewKingdom = newKingdom;
			this._creationCampaignTime = CampaignTime.Now;
		}

		// Token: 0x040006C8 RID: 1736
		private const int NumberOfKingdomMemberAudience = 5;

		// Token: 0x040006CA RID: 1738
		private readonly CampaignTime _creationCampaignTime;
	}
}
