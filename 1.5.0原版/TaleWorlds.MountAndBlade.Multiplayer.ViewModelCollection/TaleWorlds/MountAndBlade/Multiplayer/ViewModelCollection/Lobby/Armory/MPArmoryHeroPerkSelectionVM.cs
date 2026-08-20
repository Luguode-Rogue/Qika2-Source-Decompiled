using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.ClassLoadout;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Armory
{
	// Token: 0x0200007A RID: 122
	public class MPArmoryHeroPerkSelectionVM : ViewModel
	{
		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x00025C07 File Offset: 0x00023E07
		// (set) Token: 0x06000C37 RID: 3127 RVA: 0x00025C0F File Offset: 0x00023E0F
		public MultiplayerClassDivisions.MPHeroClass CurrentHeroClass { get; private set; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000C38 RID: 3128 RVA: 0x00025C18 File Offset: 0x00023E18
		// (set) Token: 0x06000C39 RID: 3129 RVA: 0x00025C20 File Offset: 0x00023E20
		public List<IReadOnlyPerkObject> CurrentSelectedPerks { get; private set; }

		// Token: 0x06000C3A RID: 3130 RVA: 0x00025C2C File Offset: 0x00023E2C
		public MPArmoryHeroPerkSelectionVM(Action<HeroPerkVM, MPPerkVM> onPerkSelection, Action forceRefreshCharacter)
		{
			this._onPerkSelection = onPerkSelection;
			this._forceRefreshCharacter = forceRefreshCharacter;
			this.Perks = new MBBindingList<HeroPerkVM>();
			this.GameModes = new SelectorVM<SelectorItemVM>(0, new Action<SelectorVM<SelectorItemVM>>(this.OnGameModeSelectionChanged));
			foreach (string variation in this._availableGameModes)
			{
				this.GameModes.AddItem(new SelectorItemVM(GameTexts.FindText("str_multiplayer_official_game_type_name", variation)));
			}
			this.GameModes.SelectedIndex = 0;
			this.RefreshValues();
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x00025D20 File Offset: 0x00023F20
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.GameModes.RefreshValues();
			this.GameModes.SelectedIndex = 0;
			this.Perks.ApplyActionOnAllItems(delegate(HeroPerkVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00025D74 File Offset: 0x00023F74
		public void RefreshPerksListWithHero(MultiplayerClassDivisions.MPHeroClass heroClass)
		{
			this.Perks = new MBBindingList<HeroPerkVM>();
			this.CurrentHeroClass = heroClass;
			MBBindingList<HeroPerkVM> mbbindingList = new MBBindingList<HeroPerkVM>();
			List<HeroPerkVM> list = new List<HeroPerkVM>();
			List<List<IReadOnlyPerkObject>> allPerksForHeroClass = MultiplayerClassDivisions.GetAllPerksForHeroClass(this.CurrentHeroClass, this._availableGameModes[this.GameModes.SelectedIndex]);
			for (int i = 0; i < allPerksForHeroClass.Count; i++)
			{
				if (allPerksForHeroClass[i].Count > 0)
				{
					IReadOnlyPerkObject perk = allPerksForHeroClass[i][0];
					HeroPerkVM item = new HeroPerkVM(new Action<HeroPerkVM, MPPerkVM>(this.OnPerkSelection), perk, allPerksForHeroClass[i], i);
					mbbindingList.Add(item);
					list.Add(item);
				}
			}
			this.Perks = mbbindingList;
			if (this.CurrentSelectedPerks == null)
			{
				this.CurrentSelectedPerks = new List<IReadOnlyPerkObject>();
			}
			else
			{
				this.CurrentSelectedPerks.Clear();
			}
			foreach (HeroPerkVM heroPerkVM in list)
			{
				this.OnPerkSelection(heroPerkVM, heroPerkVM.SelectedPerkItem);
			}
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00025E90 File Offset: 0x00024090
		private void OnGameModeSelectionChanged(SelectorVM<SelectorItemVM> selector)
		{
			if (this.GameModes.SelectedIndex == -1)
			{
				this.GameModes.SelectedIndex = 0;
			}
			if (this.CurrentHeroClass != null)
			{
				this.RefreshPerksListWithHero(this.CurrentHeroClass);
				Action forceRefreshCharacter = this._forceRefreshCharacter;
				if (forceRefreshCharacter == null)
				{
					return;
				}
				forceRefreshCharacter();
			}
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00025ED0 File Offset: 0x000240D0
		private void OnPerkSelection(HeroPerkVM heroPerk, MPPerkVM candidate)
		{
			this.CurrentSelectedPerks = (from x in this.Perks
			select x.SelectedPerk).ToList<IReadOnlyPerkObject>();
			Action<HeroPerkVM, MPPerkVM> onPerkSelection = this._onPerkSelection;
			if (onPerkSelection == null)
			{
				return;
			}
			onPerkSelection(heroPerk, candidate);
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x00025F24 File Offset: 0x00024124
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x00025F2C File Offset: 0x0002412C
		[DataSourceProperty]
		public MBBindingList<HeroPerkVM> Perks
		{
			get
			{
				return this._perks;
			}
			set
			{
				if (value != this._perks)
				{
					this._perks = value;
					base.OnPropertyChangedWithValue<MBBindingList<HeroPerkVM>>(value, "Perks");
				}
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x00025F4A File Offset: 0x0002414A
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x00025F52 File Offset: 0x00024152
		[DataSourceProperty]
		public SelectorVM<SelectorItemVM> GameModes
		{
			get
			{
				return this._gameModes;
			}
			set
			{
				if (value != this._gameModes)
				{
					this._gameModes = value;
					base.OnPropertyChangedWithValue<SelectorVM<SelectorItemVM>>(value, "GameModes");
				}
			}
		}

		// Token: 0x0400058E RID: 1422
		private readonly Action<HeroPerkVM, MPPerkVM> _onPerkSelection;

		// Token: 0x0400058F RID: 1423
		private readonly Action _forceRefreshCharacter;

		// Token: 0x04000590 RID: 1424
		private List<string> _availableGameModes = new List<string>
		{
			"Skirmish",
			"Captain",
			"Siege",
			"TeamDeathmatch",
			"Duel"
		};

		// Token: 0x04000591 RID: 1425
		private MBBindingList<HeroPerkVM> _perks;

		// Token: 0x04000592 RID: 1426
		private SelectorVM<SelectorItemVM> _gameModes;
	}
}
