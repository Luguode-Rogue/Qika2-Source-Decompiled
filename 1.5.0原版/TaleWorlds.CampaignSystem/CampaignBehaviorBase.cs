using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000036 RID: 54
	public abstract class CampaignBehaviorBase : ICampaignBehavior
	{
		// Token: 0x0600037F RID: 895 RVA: 0x00018656 File Offset: 0x00016856
		public CampaignBehaviorBase(string stringId)
		{
			this.StringId = stringId;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00018665 File Offset: 0x00016865
		public CampaignBehaviorBase()
		{
			this.StringId = base.GetType().Name;
		}

		// Token: 0x06000381 RID: 897
		public abstract void RegisterEvents();

		// Token: 0x06000382 RID: 898 RVA: 0x0001867E File Offset: 0x0001687E
		public static T GetCampaignBehavior<T>()
		{
			return Campaign.Current.GetCampaignBehavior<T>();
		}

		// Token: 0x06000383 RID: 899
		public abstract void SyncData(IDataStore dataStore);

		// Token: 0x040000D2 RID: 210
		public readonly string StringId;
	}
}
