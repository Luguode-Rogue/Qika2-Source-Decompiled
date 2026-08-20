using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Crafting
{
	// Token: 0x02000167 RID: 359
	public class CraftingPieceItemButtonWidget : ButtonWidget
	{
		// Token: 0x060012F9 RID: 4857 RVA: 0x000340D8 File Offset: 0x000322D8
		public CraftingPieceItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x000340E1 File Offset: 0x000322E1
		private void UpdateSelfBrush()
		{
			if (this.DontHavePieceBrush == null || this.HasPieceBrush == null)
			{
				return;
			}
			base.Brush = (this.PlayerHasPiece ? this.HasPieceBrush : this.DontHavePieceBrush);
		}

		// Token: 0x060012FB RID: 4859 RVA: 0x00034110 File Offset: 0x00032310
		private void UpdateMaterialBrush()
		{
			if (this.DontHavePieceMaterialBrush == null || this.HasPieceMaterialBrush == null || this.ImageIdentifier == null)
			{
				return;
			}
			this.ImageIdentifier.Brush = (this.PlayerHasPiece ? this.HasPieceMaterialBrush : this.DontHavePieceMaterialBrush);
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060012FC RID: 4860 RVA: 0x0003414C File Offset: 0x0003234C
		// (set) Token: 0x060012FD RID: 4861 RVA: 0x00034154 File Offset: 0x00032354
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

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060012FE RID: 4862 RVA: 0x0003416C File Offset: 0x0003236C
		// (set) Token: 0x060012FF RID: 4863 RVA: 0x00034174 File Offset: 0x00032374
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

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001300 RID: 4864 RVA: 0x00034192 File Offset: 0x00032392
		// (set) Token: 0x06001301 RID: 4865 RVA: 0x0003419A File Offset: 0x0003239A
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

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06001302 RID: 4866 RVA: 0x000341B2 File Offset: 0x000323B2
		// (set) Token: 0x06001303 RID: 4867 RVA: 0x000341BA File Offset: 0x000323BA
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

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x000341D2 File Offset: 0x000323D2
		// (set) Token: 0x06001305 RID: 4869 RVA: 0x000341DA File Offset: 0x000323DA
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

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x000341F2 File Offset: 0x000323F2
		// (set) Token: 0x06001307 RID: 4871 RVA: 0x000341FA File Offset: 0x000323FA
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

		// Token: 0x0400089C RID: 2204
		private ImageIdentifierWidget _imageIdentifier;

		// Token: 0x0400089D RID: 2205
		private bool _playerHasPiece;

		// Token: 0x0400089E RID: 2206
		private Brush _hasPieceBrush;

		// Token: 0x0400089F RID: 2207
		private Brush _dontHavePieceBrush;

		// Token: 0x040008A0 RID: 2208
		private Brush _hasPieceMaterialBrush;

		// Token: 0x040008A1 RID: 2209
		private Brush _dontHavePieceMaterialBrush;
	}
}
