using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.HUD.DamageFeed
{
	// Token: 0x02000066 RID: 102
	public class MissionAgentDamageFeedVM : ViewModel
	{
		// Token: 0x060007F1 RID: 2033 RVA: 0x0001B987 File Offset: 0x00019B87
		public MissionAgentDamageFeedVM()
		{
			this._takenDamageText = new TextObject("{=meFS5F4V}-{DAMAGE}", null);
			this.FeedList = new MBBindingList<MissionAgentDamageFeedItemVM>();
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0001B9AC File Offset: 0x00019BAC
		public void OnMainAgentHit(float damage)
		{
			if (damage > 0f)
			{
				this._takenDamageText.SetTextVariable("DAMAGE", damage, 2);
				MissionAgentDamageFeedItemVM item = new MissionAgentDamageFeedItemVM(this._takenDamageText.ToString(), new Action<MissionAgentDamageFeedItemVM>(this.RemoveItem));
				this.FeedList.Add(item);
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0001B9FD File Offset: 0x00019BFD
		private void RemoveItem(MissionAgentDamageFeedItemVM item)
		{
			this.FeedList.Remove(item);
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0001BA0C File Offset: 0x00019C0C
		// (set) Token: 0x060007F5 RID: 2037 RVA: 0x0001BA14 File Offset: 0x00019C14
		[DataSourceProperty]
		public MBBindingList<MissionAgentDamageFeedItemVM> FeedList
		{
			get
			{
				return this._feedList;
			}
			set
			{
				if (value != this._feedList)
				{
					this._feedList = value;
					base.OnPropertyChangedWithValue<MBBindingList<MissionAgentDamageFeedItemVM>>(value, "FeedList");
				}
			}
		}

		// Token: 0x04000399 RID: 921
		private readonly TextObject _takenDamageText;

		// Token: 0x0400039A RID: 922
		private MBBindingList<MissionAgentDamageFeedItemVM> _feedList;
	}
}
