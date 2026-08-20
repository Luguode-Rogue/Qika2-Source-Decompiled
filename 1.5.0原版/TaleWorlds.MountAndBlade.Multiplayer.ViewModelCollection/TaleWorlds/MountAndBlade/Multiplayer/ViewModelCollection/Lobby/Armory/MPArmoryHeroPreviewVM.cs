using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Armory
{
	// Token: 0x0200007B RID: 123
	public class MPArmoryHeroPreviewVM : ViewModel
	{
		// Token: 0x06000C43 RID: 3139 RVA: 0x00025F70 File Offset: 0x00024170
		public MPArmoryHeroPreviewVM()
		{
			this.HeroVisual = new CharacterViewModel();
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00025F83 File Offset: 0x00024183
		public override void RefreshValues()
		{
			base.RefreshValues();
			BasicCharacterObject character = this._character;
			this.ClassName = (((character != null) ? character.Name.ToString() : null) ?? "");
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00025FB4 File Offset: 0x000241B4
		public void SetCharacter(BasicCharacterObject character, DynamicBodyProperties dynamicBodyProperties, int race, bool isFemale)
		{
			this._character = character;
			this.HeroVisual.FillFrom(character, -1, null);
			this.HeroVisual.BodyProperties = new BodyProperties(dynamicBodyProperties, character.BodyPropertyRange.BodyPropertyMin.StaticProperties).ToString();
			this.HeroVisual.IsFemale = isFemale;
			this.HeroVisual.Race = race;
			this.ClassName = character.Name.ToString();
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00026034 File Offset: 0x00024234
		public void SetCharacterClass(BasicCharacterObject classCharacter)
		{
			this._character = classCharacter;
			this._orgEquipmentWithoutPerks = classCharacter.Equipment;
			this.HeroVisual.SetEquipment(this._orgEquipmentWithoutPerks);
			this.HeroVisual.ArmorColor1 = classCharacter.Culture.Color;
			this.HeroVisual.ArmorColor2 = classCharacter.Culture.Color2;
			if (NetworkMain.GameClient.PlayerData != null)
			{
				string sigil = NetworkMain.GameClient.PlayerData.Sigil;
				if (NetworkMain.GameClient.PlayerData.IsUsingClanSigil && NetworkMain.GameClient.ClanInfo != null)
				{
					sigil = NetworkMain.GameClient.ClanInfo.Sigil;
				}
				Banner banner = new Banner(sigil, classCharacter.Culture.BackgroundColor1, classCharacter.Culture.ForegroundColor1);
				this.HeroVisual.BannerCodeText = banner.BannerCode;
			}
			this.ClassName = classCharacter.Name.ToString();
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0002611C File Offset: 0x0002431C
		public void SetCharacterPerks(List<IReadOnlyPerkObject> selectedPerks)
		{
			Equipment equipment = this._orgEquipmentWithoutPerks.Clone(false);
			MPArmoryVM.ApplyPerkEffectsToEquipment(ref equipment, selectedPerks);
			this.HeroVisual.SetEquipment(equipment);
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x0002614A File Offset: 0x0002434A
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x00026152 File Offset: 0x00024352
		[DataSourceProperty]
		public CharacterViewModel HeroVisual
		{
			get
			{
				return this._heroVisual;
			}
			set
			{
				if (value != this._heroVisual)
				{
					this._heroVisual = value;
					base.OnPropertyChangedWithValue<CharacterViewModel>(value, "HeroVisual");
				}
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00026170 File Offset: 0x00024370
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x00026178 File Offset: 0x00024378
		[DataSourceProperty]
		public string ClassName
		{
			get
			{
				return this._className;
			}
			set
			{
				if (value != this._className)
				{
					this._className = value;
					base.OnPropertyChangedWithValue<string>(value, "ClassName");
				}
			}
		}

		// Token: 0x04000593 RID: 1427
		private BasicCharacterObject _character;

		// Token: 0x04000594 RID: 1428
		private Equipment _orgEquipmentWithoutPerks;

		// Token: 0x04000595 RID: 1429
		private CharacterViewModel _heroVisual;

		// Token: 0x04000596 RID: 1430
		private string _className;
	}
}
