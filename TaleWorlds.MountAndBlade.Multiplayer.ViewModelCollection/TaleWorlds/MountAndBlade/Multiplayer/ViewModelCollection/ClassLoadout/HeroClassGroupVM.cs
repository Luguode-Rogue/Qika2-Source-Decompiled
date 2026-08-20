using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Missions.Multiplayer;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.ClassLoadout
{
	// Token: 0x020000A2 RID: 162
	public class HeroClassGroupVM : ViewModel
	{
		// Token: 0x06000F77 RID: 3959 RVA: 0x0002FAB4 File Offset: 0x0002DCB4
		public HeroClassGroupVM(Action<HeroClassVM> onSelect, Action<HeroPerkVM, MPPerkVM> onPerkSelect, MultiplayerClassDivisions.MPHeroClassGroup heroClassGroup, MultiplayerBattleColors.MultiplayerCultureColorInfo colorInfo)
		{
			this.HeroClassGroup = heroClassGroup;
			this._onPerkSelect = onPerkSelect;
			this.IconType = heroClassGroup.StringId;
			this.SubClasses = new MBBindingList<HeroClassVM>();
			Team team = GameNetwork.MyPeer.GetComponent<MissionPeer>().Team;
			IEnumerable<MultiplayerClassDivisions.MPHeroClass> mpheroClasses = MultiplayerClassDivisions.GetMPHeroClasses(GameNetwork.MyPeer.GetComponent<MissionPeer>().Culture);
			Func<MultiplayerClassDivisions.MPHeroClass, bool> <>9__0;
			Func<MultiplayerClassDivisions.MPHeroClass, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((MultiplayerClassDivisions.MPHeroClass h) => h.ClassGroup.Equals(heroClassGroup)));
			}
			foreach (MultiplayerClassDivisions.MPHeroClass heroClass in mpheroClasses.Where(predicate))
			{
				this.SubClasses.Add(new HeroClassVM(onSelect, this._onPerkSelect, heroClass, colorInfo));
			}
			this.RefreshValues();
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x0002FBA0 File Offset: 0x0002DDA0
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this.HeroClassGroup.Name.ToString();
			this.SubClasses.ApplyActionOnAllItems(delegate(HeroClassVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x0002FBF3 File Offset: 0x0002DDF3
		public bool IsValid
		{
			get
			{
				return this.SubClasses.Count > 0;
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x0002FC03 File Offset: 0x0002DE03
		// (set) Token: 0x06000F7B RID: 3963 RVA: 0x0002FC0B File Offset: 0x0002DE0B
		[DataSourceProperty]
		public MBBindingList<HeroClassVM> SubClasses
		{
			get
			{
				return this._subClasses;
			}
			set
			{
				if (value != this._subClasses)
				{
					this._subClasses = value;
					base.OnPropertyChangedWithValue<MBBindingList<HeroClassVM>>(value, "SubClasses");
				}
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x0002FC29 File Offset: 0x0002DE29
		// (set) Token: 0x06000F7D RID: 3965 RVA: 0x0002FC31 File Offset: 0x0002DE31
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x0002FC54 File Offset: 0x0002DE54
		// (set) Token: 0x06000F7F RID: 3967 RVA: 0x0002FC5C File Offset: 0x0002DE5C
		[DataSourceProperty]
		public string IconType
		{
			get
			{
				return this._iconType;
			}
			set
			{
				if (value != this._iconType)
				{
					this._iconType = value;
					base.OnPropertyChangedWithValue<string>(value, "IconType");
					this.IconPath = "TroopBanners\\ClassType_" + value;
				}
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x0002FC90 File Offset: 0x0002DE90
		// (set) Token: 0x06000F81 RID: 3969 RVA: 0x0002FC98 File Offset: 0x0002DE98
		[DataSourceProperty]
		public string IconPath
		{
			get
			{
				return this._iconPath;
			}
			set
			{
				if (value != this._iconPath)
				{
					this._iconPath = value;
					base.OnPropertyChangedWithValue<string>(value, "IconPath");
				}
			}
		}

		// Token: 0x0400072D RID: 1837
		public readonly MultiplayerClassDivisions.MPHeroClassGroup HeroClassGroup;

		// Token: 0x0400072E RID: 1838
		private readonly Action<HeroPerkVM, MPPerkVM> _onPerkSelect;

		// Token: 0x0400072F RID: 1839
		private string _name;

		// Token: 0x04000730 RID: 1840
		private string _iconType;

		// Token: 0x04000731 RID: 1841
		private string _iconPath;

		// Token: 0x04000732 RID: 1842
		private MBBindingList<HeroClassVM> _subClasses;
	}
}
