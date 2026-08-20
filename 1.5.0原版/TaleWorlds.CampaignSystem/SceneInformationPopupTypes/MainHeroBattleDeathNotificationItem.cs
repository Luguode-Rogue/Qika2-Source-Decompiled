using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.SceneInformationPopupTypes
{
	// Token: 0x020000CA RID: 202
	public class MainHeroBattleDeathNotificationItem : SceneNotificationData
	{
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060014AC RID: 5292 RVA: 0x00060CA1 File Offset: 0x0005EEA1
		public Hero DeadHero { get; }

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x00060CA9 File Offset: 0x0005EEA9
		public CultureObject KillerCulture { get; }

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x00060CB1 File Offset: 0x0005EEB1
		public override string SceneID
		{
			get
			{
				return "scn_cutscene_main_hero_battle_death";
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x00060CB8 File Offset: 0x0005EEB8
		public override TextObject TitleText
		{
			get
			{
				GameTexts.SetVariable("DAY_OF_YEAR", CampaignSceneNotificationHelper.GetFormalDayAndSeasonText(this._creationCampaignTime));
				GameTexts.SetVariable("YEAR", this._creationCampaignTime.GetYear);
				GameTexts.SetVariable("NAME", this.DeadHero.Name);
				return GameTexts.FindText("str_main_hero_battle_death", null);
			}
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x00060D14 File Offset: 0x0005EF14
		public override SceneNotificationData.SceneNotificationCharacter[] GetSceneNotificationCharacters()
		{
			List<SceneNotificationData.SceneNotificationCharacter> list = new List<SceneNotificationData.SceneNotificationCharacter>();
			Equipment overridenEquipment = this.DeadHero.BattleEquipment.Clone(false);
			CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref overridenEquipment, true, false);
			list.Add(CampaignSceneNotificationHelper.CreateNotificationCharacterFromHero(this.DeadHero, overridenEquipment, false, default(BodyProperties), uint.MaxValue, uint.MaxValue, false));
			for (int i = 0; i < 23; i++)
			{
				CharacterObject randomTroopForCulture = CampaignSceneNotificationHelper.GetRandomTroopForCulture((this.KillerCulture != null && (float)i > 11.5f) ? this.KillerCulture : this.DeadHero.MapFaction.Culture);
				Equipment equipment = randomTroopForCulture.FirstBattleEquipment.Clone(false);
				CampaignSceneNotificationHelper.RemoveWeaponsFromEquipment(ref equipment, false, false);
				BodyProperties bodyProperties = randomTroopForCulture.GetBodyProperties(equipment, MBRandom.RandomInt(100));
				list.Add(new SceneNotificationData.SceneNotificationCharacter(randomTroopForCulture, equipment, bodyProperties, false, uint.MaxValue, uint.MaxValue, false));
			}
			return list.ToArray();
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x00060DE3 File Offset: 0x0005EFE3
		public MainHeroBattleDeathNotificationItem(Hero deadHero, CultureObject killerCulture = null)
		{
			this.DeadHero = deadHero;
			this.KillerCulture = killerCulture;
			this._creationCampaignTime = CampaignTime.Now;
		}

		// Token: 0x040006CE RID: 1742
		private const int NumberOfCorpses = 23;

		// Token: 0x040006D1 RID: 1745
		private readonly CampaignTime _creationCampaignTime;
	}
}
