using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.SceneInformationPopupTypes
{
	// Token: 0x020000C1 RID: 193
	public class FindingFirstBannerPieceSceneNotificationItem : SceneNotificationData
	{
		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x0005FAA4 File Offset: 0x0005DCA4
		public Hero PlayerHero { get; }

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x0005FAAC File Offset: 0x0005DCAC
		public override string SceneID
		{
			get
			{
				return "scn_first_banner_piece_notification";
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x0005FAB4 File Offset: 0x0005DCB4
		public override TextObject TitleText
		{
			get
			{
				GameTexts.SetVariable("DAY_OF_YEAR", CampaignSceneNotificationHelper.GetFormalDayAndSeasonText(this._creationCampaignTime));
				GameTexts.SetVariable("YEAR", this._creationCampaignTime.GetYear);
				return GameTexts.FindText("str_first_banner_piece_found", null);
			}
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x0005FAF9 File Offset: 0x0005DCF9
		public override void OnCloseAction()
		{
			base.OnCloseAction();
			Action onCloseAction = this._onCloseAction;
			if (onCloseAction == null)
			{
				return;
			}
			onCloseAction();
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0005FB11 File Offset: 0x0005DD11
		public FindingFirstBannerPieceSceneNotificationItem(Hero playerHero, Action onCloseAction = null)
		{
			this.PlayerHero = playerHero;
			this._creationCampaignTime = CampaignTime.Now;
			this._onCloseAction = onCloseAction;
		}

		// Token: 0x040006A5 RID: 1701
		private readonly Action _onCloseAction;

		// Token: 0x040006A6 RID: 1702
		private readonly CampaignTime _creationCampaignTime;
	}
}
