using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Friends
{
	// Token: 0x0200005A RID: 90
	public class MPLobbyPlayerStatItemVM : ViewModel
	{
		// Token: 0x0600088A RID: 2186 RVA: 0x0001B7CB File Offset: 0x000199CB
		public MPLobbyPlayerStatItemVM(string gameMode, TextObject description, string value)
		{
			this.GameMode = gameMode;
			this._descriptionText = description;
			this.Value = value;
			this.RefreshValues();
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0001B7EE File Offset: 0x000199EE
		public MPLobbyPlayerStatItemVM(string gameMode, TextObject description, float value) : this(gameMode, description, value.ToString("0.00"))
		{
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0001B804 File Offset: 0x00019A04
		public MPLobbyPlayerStatItemVM(string gameMode, TextObject description, int value) : this(gameMode, description, value.ToString())
		{
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0001B815 File Offset: 0x00019A15
		public override void RefreshValues()
		{
			base.RefreshValues();
			TextObject descriptionText = this._descriptionText;
			this.Description = (((descriptionText != null) ? descriptionText.ToString() : null) ?? "");
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x0001B83E File Offset: 0x00019A3E
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x0001B846 File Offset: 0x00019A46
		[DataSourceProperty]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				if (value != this._description)
				{
					this._description = value;
					base.OnPropertyChangedWithValue<string>(value, "Description");
				}
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x0001B869 File Offset: 0x00019A69
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x0001B871 File Offset: 0x00019A71
		[DataSourceProperty]
		public string Value
		{
			get
			{
				return this._value;
			}
			set
			{
				if (value != this._value)
				{
					this._value = value;
					base.OnPropertyChangedWithValue<string>(value, "Value");
				}
			}
		}

		// Token: 0x040003F8 RID: 1016
		public readonly string GameMode;

		// Token: 0x040003F9 RID: 1017
		private readonly TextObject _descriptionText;

		// Token: 0x040003FA RID: 1018
		private string _description;

		// Token: 0x040003FB RID: 1019
		private string _value;
	}
}
