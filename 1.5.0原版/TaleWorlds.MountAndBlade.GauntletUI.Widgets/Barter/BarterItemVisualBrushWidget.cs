using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Barter
{
	// Token: 0x0200018F RID: 399
	public class BarterItemVisualBrushWidget : BrushWidget
	{
		// Token: 0x0600149D RID: 5277 RVA: 0x000381EF File Offset: 0x000363EF
		public BarterItemVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x00038204 File Offset: 0x00036404
		protected override void OnParallelUpdate(float dt)
		{
			base.OnParallelUpdate(dt);
			if (!this._imageDetermined)
			{
				this.RegisterStatesOfWidgetFromBrush(this.SpriteWidget);
				this.UpdateVisual();
				this._imageDetermined = true;
			}
			if (this._imageDetermined && this.Type == "fief_barterable")
			{
				this.SpriteClipWidget.ClipContents = true;
				this.SpriteWidget.WidthSizePolicy = SizePolicy.Fixed;
				this.SpriteWidget.HeightSizePolicy = SizePolicy.Fixed;
				this.SpriteWidget.ScaledSuggestedHeight = this.SpriteClipWidget.Size.X;
				this.SpriteWidget.ScaledSuggestedWidth = this.SpriteClipWidget.Size.X;
				this.SpriteWidget.PositionYOffset = 18f;
				this.SpriteWidget.VerticalAlignment = VerticalAlignment.Center;
			}
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x000382CC File Offset: 0x000364CC
		private void RegisterStatesOfWidgetFromBrush(BrushWidget widget)
		{
			if (widget != null)
			{
				foreach (BrushLayer brushLayer in widget.ReadOnlyBrush.Layers)
				{
					widget.AddState(brushLayer.Name);
				}
			}
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x0003832C File Offset: 0x0003652C
		private void UpdateVisual()
		{
			Sprite sprite = null;
			this.SpriteWidget.IsVisible = false;
			this.MaskedTextureWidget.IsVisible = false;
			this.ImageIdentifierWidget.IsVisible = false;
			string type = this.Type;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(type);
			if (num <= 1654682144U)
			{
				if (num <= 403518212U)
				{
					if (num != 189982571U)
					{
						if (num != 284088421U)
						{
							if (num != 403518212U)
							{
								goto IL_2C1;
							}
							if (!(type == "fief_barterable"))
							{
								goto IL_2C1;
							}
							sprite = base.EventManager.Context.SpriteData.GetSprite(this.FiefImagePath + "_t");
							this.SpriteWidget.Brush = base.EventManager.Context.DefaultBrush;
							this.SpriteWidget.IsVisible = true;
							goto IL_2CD;
						}
						else
						{
							if (!(type == "lift_siege_barterable"))
							{
								goto IL_2C1;
							}
							goto IL_2C1;
						}
					}
					else if (!(type == "join_faction_barterable"))
					{
						goto IL_2C1;
					}
				}
				else if (num <= 806661062U)
				{
					if (num != 535704800U)
					{
						if (num != 806661062U)
						{
							goto IL_2C1;
						}
						if (!(type == "war_barterable"))
						{
							goto IL_2C1;
						}
						goto IL_2C1;
					}
					else
					{
						if (!(type == "no_attack_barterable"))
						{
							goto IL_2C1;
						}
						goto IL_2C1;
					}
				}
				else if (num != 1289251258U)
				{
					if (num != 1654682144U)
					{
						goto IL_2C1;
					}
					if (!(type == "start_siege_barterable"))
					{
						goto IL_2C1;
					}
					goto IL_2C1;
				}
				else
				{
					if (!(type == "marriage_barterable"))
					{
						goto IL_2C1;
					}
					goto IL_2B3;
				}
			}
			else if (num <= 2639715379U)
			{
				if (num <= 2166136261U)
				{
					if (num != 2080743372U)
					{
						if (num != 2166136261U)
						{
							goto IL_2C1;
						}
						if (type != null && type.Length != 0)
						{
							goto IL_2C1;
						}
						goto IL_2C1;
					}
					else if (!(type == "leave_faction_barterable"))
					{
						goto IL_2C1;
					}
				}
				else if (num != 2342284176U)
				{
					if (num != 2639715379U)
					{
						goto IL_2C1;
					}
					if (!(type == "item_barterable"))
					{
						goto IL_2C1;
					}
					goto IL_2B3;
				}
				else
				{
					if (!(type == "set_prisoner_free_barterable"))
					{
						goto IL_2C1;
					}
					goto IL_2B3;
				}
			}
			else if (num <= 3787227692U)
			{
				if (num != 3249789840U)
				{
					if (num != 3787227692U)
					{
						goto IL_2C1;
					}
					if (!(type == "safe_passage_barterable"))
					{
						goto IL_2C1;
					}
					goto IL_2C1;
				}
				else if (!(type == "mercenary_join_faction_barterable"))
				{
					goto IL_2C1;
				}
			}
			else if (num != 3835993774U)
			{
				if (num != 3957684540U)
				{
					goto IL_2C1;
				}
				if (!(type == "gold_barterable"))
				{
					goto IL_2C1;
				}
				goto IL_2C1;
			}
			else
			{
				if (!(type == "peace_barterable"))
				{
					goto IL_2C1;
				}
				goto IL_2C1;
			}
			this.MaskedTextureWidget.IsVisible = true;
			goto IL_2CD;
			IL_2B3:
			this.ImageIdentifierWidget.IsVisible = true;
			goto IL_2CD;
			IL_2C1:
			this.SpriteWidget.IsVisible = true;
			IL_2CD:
			if (this.SpriteWidget.ContainsState(this.Type))
			{
				this.SpriteWidget.SetState(this.Type);
			}
			if (sprite != null)
			{
				this.SetWidgetSpriteForAllStyles(this.SpriteWidget, sprite);
			}
			this.SpriteClipWidget.IsVisible = this.SpriteWidget.IsVisible;
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x00038650 File Offset: 0x00036850
		private void SetWidgetSpriteForAllStyles(BrushWidget widget, Sprite sprite)
		{
			widget.Sprite = sprite;
			foreach (Style style in widget.Brush.Styles)
			{
				StyleLayer[] layers = style.GetLayers();
				for (int i = 0; i < layers.Length; i++)
				{
					layers[i].Sprite = sprite;
				}
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x060014A2 RID: 5282 RVA: 0x000386C4 File Offset: 0x000368C4
		// (set) Token: 0x060014A3 RID: 5283 RVA: 0x000386CC File Offset: 0x000368CC
		[Editor(false)]
		public BrushWidget SpriteWidget
		{
			get
			{
				return this._spriteWidget;
			}
			set
			{
				if (this._spriteWidget != value)
				{
					this._spriteWidget = value;
					base.OnPropertyChanged<BrushWidget>(value, "SpriteWidget");
				}
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x060014A4 RID: 5284 RVA: 0x000386EA File Offset: 0x000368EA
		// (set) Token: 0x060014A5 RID: 5285 RVA: 0x000386F2 File Offset: 0x000368F2
		[Editor(false)]
		public Widget SpriteClipWidget
		{
			get
			{
				return this._spriteClipWidget;
			}
			set
			{
				if (this._spriteClipWidget != value)
				{
					this._spriteClipWidget = value;
					base.OnPropertyChanged<Widget>(value, "SpriteClipWidget");
				}
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x060014A6 RID: 5286 RVA: 0x00038710 File Offset: 0x00036910
		// (set) Token: 0x060014A7 RID: 5287 RVA: 0x00038718 File Offset: 0x00036918
		[Editor(false)]
		public ImageIdentifierWidget ImageIdentifierWidget
		{
			get
			{
				return this._imageIdentifierWidget;
			}
			set
			{
				if (this._imageIdentifierWidget != value)
				{
					this._imageIdentifierWidget = value;
					base.OnPropertyChanged<ImageIdentifierWidget>(value, "ImageIdentifierWidget");
				}
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x060014A8 RID: 5288 RVA: 0x00038736 File Offset: 0x00036936
		// (set) Token: 0x060014A9 RID: 5289 RVA: 0x0003873E File Offset: 0x0003693E
		[Editor(false)]
		public MaskedTextureWidget MaskedTextureWidget
		{
			get
			{
				return this._maskedTextureWidget;
			}
			set
			{
				if (this._maskedTextureWidget != value)
				{
					this._maskedTextureWidget = value;
					base.OnPropertyChanged<MaskedTextureWidget>(value, "MaskedTextureWidget");
				}
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x060014AA RID: 5290 RVA: 0x0003875C File Offset: 0x0003695C
		// (set) Token: 0x060014AB RID: 5291 RVA: 0x00038764 File Offset: 0x00036964
		[Editor(false)]
		public bool HasVisualIdentifier
		{
			get
			{
				return this._hasVisualIdentifier;
			}
			set
			{
				if (this._hasVisualIdentifier != value)
				{
					this._hasVisualIdentifier = value;
					base.OnPropertyChanged(value, "HasVisualIdentifier");
				}
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x060014AC RID: 5292 RVA: 0x00038782 File Offset: 0x00036982
		// (set) Token: 0x060014AD RID: 5293 RVA: 0x0003878A File Offset: 0x0003698A
		[Editor(false)]
		public string Type
		{
			get
			{
				return this._type;
			}
			set
			{
				if (this._type != value)
				{
					this._type = value;
					base.OnPropertyChanged<string>(value, "Type");
				}
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x000387AD File Offset: 0x000369AD
		// (set) Token: 0x060014AF RID: 5295 RVA: 0x000387B5 File Offset: 0x000369B5
		[Editor(false)]
		public string FiefImagePath
		{
			get
			{
				return this._fiefImagePath;
			}
			set
			{
				if (this._fiefImagePath != value)
				{
					this._fiefImagePath = value;
					base.OnPropertyChanged<string>(value, "FiefImagePath");
				}
			}
		}

		// Token: 0x0400095A RID: 2394
		private bool _imageDetermined;

		// Token: 0x0400095B RID: 2395
		private string _type = "";

		// Token: 0x0400095C RID: 2396
		private string _fiefImagePath;

		// Token: 0x0400095D RID: 2397
		private bool _hasVisualIdentifier;

		// Token: 0x0400095E RID: 2398
		private BrushWidget _spriteWidget;

		// Token: 0x0400095F RID: 2399
		private MaskedTextureWidget _maskedTextureWidget;

		// Token: 0x04000960 RID: 2400
		private ImageIdentifierWidget _imageIdentifierWidget;

		// Token: 0x04000961 RID: 2401
		private Widget _spriteClipWidget;
	}
}
