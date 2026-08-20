using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.HUD.DamageFeed
{
	// Token: 0x02000065 RID: 101
	public class MissionAgentDamageFeedItemVM : ViewModel
	{
		// Token: 0x060007ED RID: 2029 RVA: 0x0001B938 File Offset: 0x00019B38
		public MissionAgentDamageFeedItemVM(string feedText, Action<MissionAgentDamageFeedItemVM> onRemove)
		{
			this._onRemove = onRemove;
			this.FeedText = feedText;
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0001B94E File Offset: 0x00019B4E
		public void ExecuteRemove()
		{
			this._onRemove(this);
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x0001B95C File Offset: 0x00019B5C
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x0001B964 File Offset: 0x00019B64
		[DataSourceProperty]
		public string FeedText
		{
			get
			{
				return this._feedText;
			}
			set
			{
				if (value != this._feedText)
				{
					this._feedText = value;
					base.OnPropertyChangedWithValue<string>(value, "FeedText");
				}
			}
		}

		// Token: 0x04000397 RID: 919
		private readonly Action<MissionAgentDamageFeedItemVM> _onRemove;

		// Token: 0x04000398 RID: 920
		private string _feedText;
	}
}
