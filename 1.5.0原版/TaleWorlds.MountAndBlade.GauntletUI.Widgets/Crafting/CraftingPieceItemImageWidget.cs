using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Crafting
{
	// Token: 0x02000168 RID: 360
	public class CraftingPieceItemImageWidget : ImageWidget
	{
		// Token: 0x06001308 RID: 4872 RVA: 0x00034212 File Offset: 0x00032412
		public CraftingPieceItemImageWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x0003421B File Offset: 0x0003241B
		private void UpdateSelfBrush()
		{
			if (this.DontHavePieceBrush == null || this.HasPieceBrush == null)
			{
				return;
			}
			base.Brush = (this.PlayerHasPiece ? this.HasPieceBrush : this.DontHavePieceBrush);
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x0003424A File Offset: 0x0003244A
		private void UpdateMaterialBrush()
		{
			if (this.DontHavePieceMaterialBrush == null || this.HasPieceMaterialBrush == null || this.ImageIdentifier == null)
			{
				return;
			}
			this.ImageIdentifier.Brush = (this.PlayerHasPiece ? this.HasPieceMaterialBrush : this.DontHavePieceMaterialBrush);
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x0600130B RID: 4875 RVA: 0x00034286 File Offset: 0x00032486
		// (set) Token: 0x0600130C RID: 4876 RVA: 0x0003428E File Offset: 0x0003248E
		public ImageIdentifierWidget ImageIdentifier
		{
			get
			{
				return this._imageIdentifier;
			}
			set
			{
				if (this._imageIdentifier != value)
				{
					this._imageIdentifier = value;
					this.UpdateMaterialBrush();
				}
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x0600130D RID: 4877 RVA: 0x000342A6 File Offset: 0x000324A6
		// (set) Token: 0x0600130E RID: 4878 RVA: 0x000342AE File Offset: 0x000324AE
		public bool PlayerHasPiece
		{
			get
			{
				return this._playerHasPiece;
			}
			set
			{
				if (this._playerHasPiece != value)
				{
					this._playerHasPiece = value;
					this.UpdateSelfBrush();
					this.UpdateMaterialBrush();
				}
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x0600130F RID: 4879 RVA: 0x000342CC File Offset: 0x000324CC
		// (set) Token: 0x06001310 RID: 4880 RVA: 0x000342D4 File Offset: 0x000324D4
		public Brush HasPieceBrush
		{
			get
			{
				return this._hasPieceBrush;
			}
			set
			{
				if (this._hasPieceBrush != value)
				{
					this._hasPieceBrush = value;
					this.UpdateSelfBrush();
				}
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06001311 RID: 4881 RVA: 0x000342EC File Offset: 0x000324EC
		// (set) Token: 0x06001312 RID: 4882 RVA: 0x000342F4 File Offset: 0x000324F4
		public Brush DontHavePieceBrush
		{
			get
			{
				return this._dontHavePieceBrush;
			}
			set
			{
				if (this._dontHavePieceBrush != value)
				{
					this._dontHavePieceBrush = value;
					this.UpdateSelfBrush();
				}
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001313 RID: 4883 RVA: 0x0003430C File Offset: 0x0003250C
		// (set) Token: 0x06001314 RID: 4884 RVA: 0x00034314 File Offset: 0x00032514
		public Brush HasPieceMaterialBrush
		{
			get
			{
				return this._hasPieceMaterialBrush;
			}
			set
			{
				if (this._hasPieceMaterialBrush != value)
				{
					this._hasPieceMaterialBrush = value;
					this.UpdateMaterialBrush();
				}
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001315 RID: 4885 RVA: 0x0003432C File Offset: 0x0003252C
		// (set) Token: 0x06001316 RID: 4886 RVA: 0x00034334 File Offset: 0x00032534
		public Brush DontHavePieceMaterialBrush
		{
			get
			{
				return this._dontHavePieceMaterialBrush;
			}
			set
			{
				if (this._dontHavePieceMaterialBrush != value)
				{
					this._dontHavePieceMaterialBrush = value;
					this.UpdateMaterialBrush();
				}
			}
		}

		// Token: 0x040008A2 RID: 2210
		private ImageIdentifierWidget _imageIdentifier;

		// Token: 0x040008A3 RID: 2211
		private bool _playerHasPiece;

		// Token: 0x040008A4 RID: 2212
		private Brush _hasPieceBrush;

		// Token: 0x040008A5 RID: 2213
		private Brush _dontHavePieceBrush;

		// Token: 0x040008A6 RID: 2214
		private Brush _hasPieceMaterialBrush;

		// Token: 0x040008A7 RID: 2215
		private Brush _dontHavePieceMaterialBrush;
	}
}
