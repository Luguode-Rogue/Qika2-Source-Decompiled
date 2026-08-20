using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Armory
{
	// Token: 0x020000B4 RID: 180
	public class MultiplayerArmoryCosmeticCategoryButtonWidget : ButtonWidget
	{
		// Token: 0x06000967 RID: 2407 RVA: 0x0001AA49 File Offset: 0x00018C49
		public MultiplayerArmoryCosmeticCategoryButtonWidget(UIContext context) : base(context)
		{
			this.CosmeticTypeName = string.Empty;
			this.CosmeticCategoryName = string.Empty;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0001AA68 File Offset: 0x00018C68
		private void UpdateCategorySprite()
		{
			if (string.IsNullOrEmpty(this.CosmeticCategoryName) || string.IsNullOrEmpty(this.CosmeticTypeName))
			{
				return;
			}
			Sprite sprite = null;
			if (this.CosmeticTypeName == "Clothing")
			{
				sprite = this.GetClothingCategorySprite(this.CosmeticCategoryName);
			}
			else if (this.CosmeticTypeName == "Taunt")
			{
				sprite = this.GetTauntCategorySprite(this.CosmeticCategoryName);
			}
			if (sprite != null)
			{
				base.Brush.DefaultLayer.Sprite = sprite;
				base.Brush.Sprite = sprite;
			}
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0001AAF2 File Offset: 0x00018CF2
		private Sprite GetClothingCategorySprite(string clothingCategory)
		{
			Brush clothingCategorySpriteBrush = this.ClothingCategorySpriteBrush;
			if (clothingCategorySpriteBrush == null)
			{
				return null;
			}
			BrushLayer layer = clothingCategorySpriteBrush.GetLayer(clothingCategory);
			if (layer == null)
			{
				return null;
			}
			return layer.Sprite;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0001AB11 File Offset: 0x00018D11
		private Sprite GetTauntCategorySprite(string tauntCategory)
		{
			Brush tauntCategorySpriteBrush = this.TauntCategorySpriteBrush;
			if (tauntCategorySpriteBrush == null)
			{
				return null;
			}
			BrushLayer layer = tauntCategorySpriteBrush.GetLayer(tauntCategory);
			if (layer == null)
			{
				return null;
			}
			return layer.Sprite;
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x0001AB30 File Offset: 0x00018D30
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x0001AB38 File Offset: 0x00018D38
		[DataSourceProperty]
		public Brush ClothingCategorySpriteBrush
		{
			get
			{
				return this._clothingCategorySpriteBrush;
			}
			set
			{
				if (value != this._clothingCategorySpriteBrush)
				{
					this._clothingCategorySpriteBrush = value;
					base.OnPropertyChanged<Brush>(value, "ClothingCategorySpriteBrush");
					this.UpdateCategorySprite();
				}
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x0001AB5C File Offset: 0x00018D5C
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x0001AB64 File Offset: 0x00018D64
		[DataSourceProperty]
		public Brush TauntCategorySpriteBrush
		{
			get
			{
				return this._tauntCategorySpriteBrush;
			}
			set
			{
				if (value != this._tauntCategorySpriteBrush)
				{
					this._tauntCategorySpriteBrush = value;
					base.OnPropertyChanged<Brush>(value, "TauntCategorySpriteBrush");
					this.UpdateCategorySprite();
				}
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x0001AB88 File Offset: 0x00018D88
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x0001AB90 File Offset: 0x00018D90
		[DataSourceProperty]
		public string CosmeticTypeName
		{
			get
			{
				return this._cosmeticTypeName;
			}
			set
			{
				if (value != this._cosmeticTypeName)
				{
					this._cosmeticTypeName = value;
					base.OnPropertyChanged<string>(value, "CosmeticTypeName");
					this.UpdateCategorySprite();
				}
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x0001ABB9 File Offset: 0x00018DB9
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x0001ABC1 File Offset: 0x00018DC1
		[DataSourceProperty]
		public string CosmeticCategoryName
		{
			get
			{
				return this._cosmeticCategoryName;
			}
			set
			{
				if (value != this._cosmeticCategoryName)
				{
					this._cosmeticCategoryName = value;
					base.OnPropertyChanged<string>(value, "CosmeticCategoryName");
					this.UpdateCategorySprite();
				}
			}
		}

		// Token: 0x0400043B RID: 1083
		private const string _clothingTypeName = "Clothing";

		// Token: 0x0400043C RID: 1084
		private const string _tauntTypeName = "Taunt";

		// Token: 0x0400043D RID: 1085
		private Brush _clothingCategorySpriteBrush;

		// Token: 0x0400043E RID: 1086
		private Brush _tauntCategorySpriteBrush;

		// Token: 0x0400043F RID: 1087
		private string _cosmeticTypeName;

		// Token: 0x04000440 RID: 1088
		private string _cosmeticCategoryName;
	}
}
