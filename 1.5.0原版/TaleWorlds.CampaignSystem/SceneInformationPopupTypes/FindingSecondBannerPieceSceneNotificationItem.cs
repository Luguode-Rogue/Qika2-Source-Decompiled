using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.SceneInformationPopupTypes
{
	// Token: 0x020000C2 RID: 194
	public class FindingSecondBannerPieceSceneNotificationItem : SceneNotificationData
	{
		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x0005FB32 File Offset: 0x0005DD32
		public Hero PlayerHero { get; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001461 RID: 5217 RVA: 0x0005FB3A File Offset: 0x0005DD3A
		public override string SceneID
		{
			get
			{
				return "scn_second_banner_piece_notification";
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x0005FB44 File Offset: 0x0005DD44
		public override TextObject TitleText
		{
			get
			{
				GameTexts.SetVariable("DAY_OF_YEAR", CampaignSceneNotificationHelper.GetFormalDayAndSeasonText(this._creationCampaignTime));
				GameTexts.SetVariable("YEAR", this._creationCampaignTime.GetYear);
				return GameTexts.FindText("str_second_banner_piece_found", null);
			}
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x0005FB89 File Offset: 0x0005DD89
		public override Banner[] GetBanners()
		{
			return new Banner[]
			{
				this.PlayerHero.ClanBanner
			};
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x0005FB9F File Offset: 0x0005DD9F
		public FindingSecondBannerPieceSceneNotificationItem(Hero playerHero)
		{
			this.PlayerHero = playerHero;
			this._creationCampaignTime = CampaignTime.Now;
		}

		// Token: 0x040006A8 RID: 1704
		private readonly CampaignTime _creationCampaignTime;
	}
}
