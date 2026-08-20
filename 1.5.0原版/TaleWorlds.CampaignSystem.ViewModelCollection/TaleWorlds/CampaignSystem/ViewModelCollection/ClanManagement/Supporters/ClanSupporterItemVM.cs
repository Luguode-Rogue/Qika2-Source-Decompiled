using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.Supporters
{
	// Token: 0x02000134 RID: 308
	public class ClanSupporterItemVM : ViewModel
	{
		// Token: 0x06001CCD RID: 7373 RVA: 0x0006901F File Offset: 0x0006721F
		public ClanSupporterItemVM(Hero hero)
		{
			this.Hero = new HeroVM(hero, false);
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x00069034 File Offset: 0x00067234
		public void ExecuteOpenTooltip()
		{
			InformationManager.ShowTooltip(typeof(Hero), new object[]
			{
				this.Hero.Hero,
				false
			});
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x00069062 File Offset: 0x00067262
		public void ExecuteCloseTooltip()
		{
			MBInformationManager.HideInformations();
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06001CD0 RID: 7376 RVA: 0x00069069 File Offset: 0x00067269
		// (set) Token: 0x06001CD1 RID: 7377 RVA: 0x00069071 File Offset: 0x00067271
		[DataSourceProperty]
		public HeroVM Hero
		{
			get
			{
				return this._hero;
			}
			set
			{
				if (value != this._hero)
				{
					this._hero = value;
					base.OnPropertyChangedWithValue<HeroVM>(value, "Hero");
				}
			}
		}

		// Token: 0x04000D2A RID: 3370
		private HeroVM _hero;
	}
}
