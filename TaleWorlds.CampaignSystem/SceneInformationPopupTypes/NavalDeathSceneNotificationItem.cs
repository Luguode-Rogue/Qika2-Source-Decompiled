using System;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.SceneInformationPopupTypes
{
	// Token: 0x020000CD RID: 205
	public class NavalDeathSceneNotificationItem : SceneNotificationData
	{
		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x000617E4 File Offset: 0x0005F9E4
		public Hero DeadHero { get; }

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x000617EC File Offset: 0x0005F9EC
		public override string SceneID
		{
			get
			{
				return "scn_cutscene_main_hero_naval_battle_death";
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x000617F3 File Offset: 0x0005F9F3
		// (set) Token: 0x060014C4 RID: 5316 RVA: 0x000617FB File Offset: 0x0005F9FB
		public KillCharacterAction.KillCharacterActionDetail KillDetail { get; private set; }

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x00061804 File Offset: 0x0005FA04
		public override SceneNotificationData.NotificationSceneProperties SceneProperties
		{
			get
			{
				return new SceneNotificationData.NotificationSceneProperties
				{
					InitializePhysics = true,
					DisableStaticShadows = true,
					OverriddenWaterStrength = null
				};
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x00061838 File Offset: 0x0005FA38
		public override TextObject TitleText
		{
			get
			{
				GameTexts.SetVariable("DAY_OF_YEAR", CampaignSceneNotificationHelper.GetFormalDayAndSeasonText(this._creationCampaignTime));
				GameTexts.SetVariable("YEAR", this._creationCampaignTime.GetYear);
				GameTexts.SetVariable("NAME", this.DeadHero.Name);
				if (this.KillDetail == KillCharacterAction.KillCharacterActionDetail.DiedInBattle)
				{
					return GameTexts.FindText("str_main_hero_battle_death", null);
				}
				if (this.KillDetail == KillCharacterAction.KillCharacterActionDetail.DiedInLabor)
				{
					return GameTexts.FindText("str_main_hero_battle_death_in_labor", null);
				}
				if (this.KillDetail == KillCharacterAction.KillCharacterActionDetail.Executed)
				{
					return GameTexts.FindText("str_main_hero_battle_executed", null);
				}
				if (this.KillDetail == KillCharacterAction.KillCharacterActionDetail.Murdered)
				{
					return GameTexts.FindText("str_main_hero_battle_murdered", null);
				}
				return GameTexts.FindText("str_family_member_death", null);
			}
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x000618E6 File Offset: 0x0005FAE6
		public override SceneNotificationData.SceneNotificationCharacter[] GetSceneNotificationCharacters()
		{
			return Array.Empty<SceneNotificationData.SceneNotificationCharacter>();
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x000618ED File Offset: 0x0005FAED
		public override SceneNotificationData.SceneNotificationShip[] GetShips()
		{
			return Array.Empty<SceneNotificationData.SceneNotificationShip>();
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x000618F4 File Offset: 0x0005FAF4
		public NavalDeathSceneNotificationItem(Hero deadHero, CampaignTime creationTime, KillCharacterAction.KillCharacterActionDetail killDetail)
		{
			this.DeadHero = deadHero;
			this._creationCampaignTime = creationTime;
			this.KillDetail = killDetail;
		}

		// Token: 0x040006DE RID: 1758
		private readonly CampaignTime _creationCampaignTime;
	}
}
