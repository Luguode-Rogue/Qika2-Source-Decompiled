using System;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Friends
{
	// Token: 0x0200005B RID: 91
	public class MPLobbyPlayerTroopClassVM : ViewModel
	{
		// Token: 0x06000892 RID: 2194 RVA: 0x0001B894 File Offset: 0x00019A94
		public MPLobbyPlayerTroopClassVM()
		{
			this.Name = "Varangian Guard";
			this.Preview = new CharacterImageIdentifierVM(null);
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x0001B8B3 File Offset: 0x00019AB3
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x0001B8BB File Offset: 0x00019ABB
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

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x0001B8DE File Offset: 0x00019ADE
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x0001B8E6 File Offset: 0x00019AE6
		[DataSourceProperty]
		public CharacterImageIdentifierVM Preview
		{
			get
			{
				return this._preview;
			}
			set
			{
				if (value != this._preview)
				{
					this._preview = value;
					base.OnPropertyChangedWithValue<CharacterImageIdentifierVM>(value, "Preview");
				}
			}
		}

		// Token: 0x040003FC RID: 1020
		private string _name;

		// Token: 0x040003FD RID: 1021
		private CharacterImageIdentifierVM _preview;
	}
}
