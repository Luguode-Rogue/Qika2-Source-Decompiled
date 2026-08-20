using System;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.CharacterCreation
{
	// Token: 0x0200015B RID: 347
	public class CharacterCreationReviewStageItemVM : ViewModel
	{
		// Token: 0x06002147 RID: 8519 RVA: 0x0007768E File Offset: 0x0007588E
		public CharacterCreationReviewStageItemVM(BannerImageIdentifierVM imageIdentifier, string title, string text, string description) : this(title, text, description)
		{
			this.HasImage = true;
			this.ImageIdentifier = imageIdentifier;
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x000776A8 File Offset: 0x000758A8
		public CharacterCreationReviewStageItemVM(string title, string text, string description)
		{
			this.Title = title;
			this.Text = text;
			this.Description = description;
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x000776C5 File Offset: 0x000758C5
		// (set) Token: 0x0600214A RID: 8522 RVA: 0x000776CD File Offset: 0x000758CD
		[DataSourceProperty]
		public bool HasImage
		{
			get
			{
				return this._hasImage;
			}
			set
			{
				if (value != this._hasImage)
				{
					this._hasImage = value;
					base.OnPropertyChangedWithValue(value, "HasImage");
				}
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x000776EB File Offset: 0x000758EB
		// (set) Token: 0x0600214C RID: 8524 RVA: 0x000776F3 File Offset: 0x000758F3
		[DataSourceProperty]
		public BannerImageIdentifierVM ImageIdentifier
		{
			get
			{
				return this._imageIdentifier;
			}
			set
			{
				if (value != this._imageIdentifier)
				{
					this._imageIdentifier = value;
					base.OnPropertyChangedWithValue<BannerImageIdentifierVM>(value, "ImageIdentifier");
				}
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x0600214D RID: 8525 RVA: 0x00077711 File Offset: 0x00075911
		// (set) Token: 0x0600214E RID: 8526 RVA: 0x00077719 File Offset: 0x00075919
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (value != this._title)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x0007773C File Offset: 0x0007593C
		// (set) Token: 0x06002150 RID: 8528 RVA: 0x00077744 File Offset: 0x00075944
		[DataSourceProperty]
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				if (value != this._text)
				{
					this._text = value;
					base.OnPropertyChangedWithValue<string>(value, "Text");
				}
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x00077767 File Offset: 0x00075967
		// (set) Token: 0x06002152 RID: 8530 RVA: 0x0007776F File Offset: 0x0007596F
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

		// Token: 0x04000F37 RID: 3895
		private bool _hasImage;

		// Token: 0x04000F38 RID: 3896
		private BannerImageIdentifierVM _imageIdentifier;

		// Token: 0x04000F39 RID: 3897
		private string _title;

		// Token: 0x04000F3A RID: 3898
		private string _text;

		// Token: 0x04000F3B RID: 3899
		private string _description;
	}
}
