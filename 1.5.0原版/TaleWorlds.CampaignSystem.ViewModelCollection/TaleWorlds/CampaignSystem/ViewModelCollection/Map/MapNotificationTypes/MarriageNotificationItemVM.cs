using System;
using TaleWorlds.CampaignSystem.MapNotificationTypes;
using TaleWorlds.CampaignSystem.SceneInformationPopupTypes;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapNotificationTypes
{
	// Token: 0x0200004D RID: 77
	public class MarriageNotificationItemVM : MapNotificationItemBaseVM
	{
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x00020258 File Offset: 0x0001E458
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x00020260 File Offset: 0x0001E460
		public Hero Suitor { get; private set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x00020269 File Offset: 0x0001E469
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x00020271 File Offset: 0x0001E471
		public Hero Maiden { get; private set; }

		// Token: 0x0600063A RID: 1594 RVA: 0x0002027C File Offset: 0x0001E47C
		public MarriageNotificationItemVM(MarriageMapNotification data) : base(data)
		{
			MarriageNotificationItemVM <>4__this = this;
			this.Suitor = data.Suitor;
			this.Maiden = data.Maiden;
			base.NotificationIdentifier = "marriage";
			this._onInspect = delegate()
			{
				MBInformationManager.ShowSceneNotification(new MarriageSceneNotificationItem(data.Suitor, data.Maiden, data.CreationTime, SceneNotificationData.RelevantContextType.Any));
				<>4__this.ExecuteRemove();
			};
		}
	}
}
