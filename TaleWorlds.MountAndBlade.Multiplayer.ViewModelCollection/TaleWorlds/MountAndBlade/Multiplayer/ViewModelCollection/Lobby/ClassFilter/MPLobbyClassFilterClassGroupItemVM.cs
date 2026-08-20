using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.ClassFilter
{
	// Token: 0x02000062 RID: 98
	public class MPLobbyClassFilterClassGroupItemVM : ViewModel
	{
		// Token: 0x17000321 RID: 801
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x0001DFB5 File Offset: 0x0001C1B5
		// (set) Token: 0x0600098E RID: 2446 RVA: 0x0001DFBD File Offset: 0x0001C1BD
		public MultiplayerClassDivisions.MPHeroClassGroup ClassGroup { get; set; }

		// Token: 0x0600098F RID: 2447 RVA: 0x0001DFC6 File Offset: 0x0001C1C6
		public MPLobbyClassFilterClassGroupItemVM(MultiplayerClassDivisions.MPHeroClassGroup classGroup)
		{
			this.ClassGroup = classGroup;
			this.Classes = new MBBindingList<MPLobbyClassFilterClassItemVM>();
			this.RefreshValues();
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0001DFE8 File Offset: 0x0001C1E8
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this.ClassGroup.Name.ToString();
			this.Classes.ApplyActionOnAllItems(delegate(MPLobbyClassFilterClassItemVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0001E03B File Offset: 0x0001C23B
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.ClassGroup = null;
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0001E04C File Offset: 0x0001C24C
		public void AddClass(BasicCultureObject culture, MultiplayerClassDivisions.MPHeroClass heroClass, Action<MPLobbyClassFilterClassItemVM> onSelect)
		{
			MPLobbyClassFilterClassItemVM item = new MPLobbyClassFilterClassItemVM(culture, heroClass, onSelect);
			this.Classes.Add(item);
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x0001E06E File Offset: 0x0001C26E
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x0001E076 File Offset: 0x0001C276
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

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x0001E099 File Offset: 0x0001C299
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x0001E0A1 File Offset: 0x0001C2A1
		[DataSourceProperty]
		public MBBindingList<MPLobbyClassFilterClassItemVM> Classes
		{
			get
			{
				return this._classes;
			}
			set
			{
				if (value != this._classes)
				{
					this._classes = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPLobbyClassFilterClassItemVM>>(value, "Classes");
				}
			}
		}

		// Token: 0x04000469 RID: 1129
		private string _name;

		// Token: 0x0400046A RID: 1130
		private MBBindingList<MPLobbyClassFilterClassItemVM> _classes;
	}
}
