using System;
using System.Numerics;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.BannerBuilder
{
	// Token: 0x02000191 RID: 401
	public class BannerBuilderEditableAreaWidget : Widget
	{
		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x000388D9 File Offset: 0x00036AD9
		// (set) Token: 0x060014BC RID: 5308 RVA: 0x000388E1 File Offset: 0x00036AE1
		public ButtonWidget DragWidgetTopRight { get; set; }

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x060014BD RID: 5309 RVA: 0x000388EA File Offset: 0x00036AEA
		// (set) Token: 0x060014BE RID: 5310 RVA: 0x000388F2 File Offset: 0x00036AF2
		public ButtonWidget DragWidgetRight { get; set; }

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x000388FB File Offset: 0x00036AFB
		// (set) Token: 0x060014C0 RID: 5312 RVA: 0x00038903 File Offset: 0x00036B03
		public ButtonWidget DragWidgetTop { get; set; }

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x0003890C File Offset: 0x00036B0C
		// (set) Token: 0x060014C2 RID: 5314 RVA: 0x00038914 File Offset: 0x00036B14
		public ButtonWidget RotateWidget { get; set; }

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x0003891D File Offset: 0x00036B1D
		// (set) Token: 0x060014C4 RID: 5316 RVA: 0x00038925 File Offset: 0x00036B25
		public BannerTableauWidget BannerTableauWidget { get; set; }

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x0003892E File Offset: 0x00036B2E
		// (set) Token: 0x060014C6 RID: 5318 RVA: 0x00038936 File Offset: 0x00036B36
		public Widget EditableAreaVisualWidget { get; set; }

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x0003893F File Offset: 0x00036B3F
		// (set) Token: 0x060014C8 RID: 5320 RVA: 0x00038947 File Offset: 0x00036B47
		public int LayerIndex { get; set; }

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x00038950 File Offset: 0x00036B50
		// (set) Token: 0x060014CA RID: 5322 RVA: 0x00038958 File Offset: 0x00036B58
		public bool IsMirrorActive { get; set; }

		// Token: 0x060014CB RID: 5323 RVA: 0x00038961 File Offset: 0x00036B61
		public BannerBuilderEditableAreaWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x0003896A File Offset: 0x00036B6A
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			this.BannerTableauWidget.MeshIndexToUpdate = this.LayerIndex;
			if (!this._initialized)
			{
				this.Initialize();
			}
			this.UpdateRequiredValues();
			this.UpdateEditableAreaVisual();
			this.HandleCursor();
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x000389A4 File Offset: 0x00036BA4
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!Input.IsKeyDown(InputKey.LeftMouseButton))
			{
				BannerBuilderEditableAreaWidget.BuilderMode currentMode = this._currentMode;
				if (currentMode != BannerBuilderEditableAreaWidget.BuilderMode.None && currentMode - BannerBuilderEditableAreaWidget.BuilderMode.Rotating <= 4)
				{
					base.EventFired("RefreshBanner", Array.Empty<object>());
				}
			}
			this.HandleRotation();
			this.HandlePositioning();
			this.HandleForEdge(BannerBuilderEditableAreaWidget.EdgeResizeType.Right);
			this.HandleForEdge(BannerBuilderEditableAreaWidget.EdgeResizeType.Top);
			this.HandleForCorner();
			this._latestMousePosition = base.EventManager.MousePosition;
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x00038A15 File Offset: 0x00036C15
		private void Initialize()
		{
			this._centerOfSigil = new Vec2(0f, 0f);
			this._sizeOfSigil = new Vec2(0f, 0f);
			this._initialized = true;
			this.OnIsLayerPatternChanged(false);
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x00038A50 File Offset: 0x00036C50
		private void UpdateRequiredValues()
		{
			float x = this._positionValue.X / (float)this.TotalAreaSize * base.Size.X;
			float y = this._positionValue.Y / (float)this.TotalAreaSize * base.Size.Y;
			this._centerOfSigil.x = x;
			this._centerOfSigil.y = y;
			float x2 = this._sizeValue.X / (float)this.TotalAreaSize * base.Size.X;
			float y2 = this._sizeValue.Y / (float)this.TotalAreaSize * base.Size.Y;
			this._sizeOfSigil.x = x2;
			this._sizeOfSigil.y = y2;
			this._positionLimitMin = 0f;
			this._positionLimitMax = this._positionLimitMin + (float)this.TotalAreaSize;
			this._sizeLimitMax = this.TotalAreaSize;
			this._areaScale = (float)this.TotalAreaSize / base.Size.X;
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x00038B54 File Offset: 0x00036D54
		private void HandlePositioning()
		{
			if (Input.IsKeyDown(InputKey.LeftMouseButton))
			{
				if (this._currentMode == BannerBuilderEditableAreaWidget.BuilderMode.Positioning)
				{
					Vector2 vector = base.EventManager.MousePosition - this._latestMousePosition;
					vector *= (float)this.TotalAreaSize / base.Size.X;
					Vector2 vector2 = new Vector2(this.PositionValue.X, this.PositionValue.Y);
					vector2 += vector;
					vector2 = new Vector2(MathF.Clamp(vector2.X, this._positionLimitMin, this._positionLimitMax), MathF.Clamp(vector2.Y, this._positionLimitMin, this._positionLimitMax));
					this.PositionValue = vector2;
					this.BannerTableauWidget.UpdatePositionValueManual = this.PositionValue;
				}
				if (this._currentMode != BannerBuilderEditableAreaWidget.BuilderMode.Positioning && base.EventManager.HoveredWidget == this)
				{
					this._currentMode = BannerBuilderEditableAreaWidget.BuilderMode.Positioning;
					return;
				}
			}
			else
			{
				this._currentMode = BannerBuilderEditableAreaWidget.BuilderMode.None;
			}
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x00038C50 File Offset: 0x00036E50
		private void HandleRotation()
		{
			if (Input.IsKeyDown(InputKey.LeftMouseButton))
			{
				if (this._currentMode == BannerBuilderEditableAreaWidget.BuilderMode.Rotating)
				{
					Vec2 vec = base.GlobalPosition + this._centerOfSigil;
					Vector2 vec2 = base.EventManager.MousePosition - new Vector2(vec.X, vec.y);
					vec2.Y *= -1f;
					float num = BannerBuilderEditableAreaWidget.AngleFromDir(vec2);
					this.RotationValue = (float)Math.Round((double)num, 3);
					this.BannerTableauWidget.UpdateRotationValueManualWithMirror = new ValueTuple<float, bool>(this.RotationValue, this.IsMirrorActive);
				}
				if (this._currentMode != BannerBuilderEditableAreaWidget.BuilderMode.Rotating && base.EventManager.HoveredWidget == this.RotateWidget)
				{
					this._currentMode = BannerBuilderEditableAreaWidget.BuilderMode.Rotating;
				}
			}
			else
			{
				this._currentMode = BannerBuilderEditableAreaWidget.BuilderMode.None;
			}
			this.UpdatePositionOfWidget(this.RotateWidget, BannerBuilderEditableAreaWidget.WidgetPlacementType.Vertical, this.RotationValue, 55f, 30f);
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x00038D44 File Offset: 0x00036F44
		private void HandleForEdge(BannerBuilderEditableAreaWidget.EdgeResizeType resizeType)
		{
			ButtonWidget widgetFor = this.GetWidgetFor(resizeType);
			if (Input.IsKeyDown(InputKey.LeftMouseButton))
			{
				if (this._currentMode == BannerBuilderEditableAreaWidget.BuilderMode.HorizontalResizing || this._currentMode == BannerBuilderEditableAreaWidget.BuilderMode.VerticalResizing)
				{
					Vector2 vector = base.EventManager.MousePosition - this._resizeStartMousePosition;
					vector.Y *= -1f;
					Vec2 b = BannerBuilderEditableAreaWidget.DirFromAngle(this.RotationValue);
					b.y *= -1f;
					vector = BannerBuilderEditableAreaWidget.TransformToParent(vector, b);
					vector.X *= -1f;
					vector.Y *= -1f;
					BannerBuilderEditableAreaWidget.BuilderMode currentMode = this._currentMode;
					if (currentMode != BannerBuilderEditableAreaWidget.BuilderMode.HorizontalResizing)
					{
						if (currentMode == BannerBuilderEditableAreaWidget.BuilderMode.VerticalResizing)
						{
							vector.X = 0f;
						}
					}
					else
					{
						vector.Y = 0f;
					}
					vector *= (float)this.TotalAreaSize / base.Size.X * 2f;
					Vec2 vec = new Vec2(this._resizeStartSize.X, this._resizeStartSize.Y);
					vec += vector;
					vec = new Vector2((float)((int)MathF.Clamp((float)((int)vec.X), 2f, (float)this._sizeLimitMax)), (float)((int)MathF.Clamp((float)((int)vec.Y), 2f, (float)this._sizeLimitMax)));
					Vec2 vec2 = this._resizeStartSize - vec;
					if (vec2.x != 0f || vec2.y != 0f)
					{
						this.BannerTableauWidget.UpdateSizeValueManual = vec;
						this.SizeValue = vec;
					}
				}
				if ((this._currentMode != BannerBuilderEditableAreaWidget.BuilderMode.HorizontalResizing || this._currentMode != BannerBuilderEditableAreaWidget.BuilderMode.VerticalResizing) && base.EventManager.HoveredWidget == widgetFor)
				{
					this._resizeStartMousePosition = base.EventManager.MousePosition;
					this._resizeStartWidget = base.EventManager.HoveredWidget;
					this._resizeStartSize = this.SizeValue;
					this._currentMode = ((base.EventManager.HoveredWidget == this.GetWidgetFor(BannerBuilderEditableAreaWidget.EdgeResizeType.Right)) ? BannerBuilderEditableAreaWidget.BuilderMode.HorizontalResizing : BannerBuilderEditableAreaWidget.BuilderMode.VerticalResizing);
				}
			}
			else
			{
				this._resizeStartWidget = null;
				this._resizeStartSize = Vec2.Zero;
				this._currentMode = BannerBuilderEditableAreaWidget.BuilderMode.None;
			}
			this.UpdatePositionOfWidget(widgetFor, (resizeType == BannerBuilderEditableAreaWidget.EdgeResizeType.Right) ? BannerBuilderEditableAreaWidget.WidgetPlacementType.Horizontal : BannerBuilderEditableAreaWidget.WidgetPlacementType.Vertical, this.RotationValue + BannerBuilderEditableAreaWidget.AngleOffsetForEdge(resizeType), 15f, 0f);
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x00038F8C File Offset: 0x0003718C
		private void HandleForCorner()
		{
			ButtonWidget dragWidgetTopRight = this.DragWidgetTopRight;
			if (Input.IsKeyDown(InputKey.LeftMouseButton))
			{
				bool flag = Input.IsKeyDown(InputKey.LeftShift) || Input.IsKeyDown(InputKey.RightShift);
				if (this._currentMode == BannerBuilderEditableAreaWidget.BuilderMode.RightCornerResizing)
				{
					Vector2 vector = base.EventManager.MousePosition - this._resizeStartMousePosition;
					vector.Y *= -1f;
					vector *= (float)this.TotalAreaSize / base.Size.X * 2f;
					Vec2 b = BannerBuilderEditableAreaWidget.DirFromAngle(this.RotationValue);
					b.y *= -1f;
					vector = BannerBuilderEditableAreaWidget.TransformToParent(vector, b);
					vector.X *= -1f;
					vector.Y *= -1f;
					Vec2 vec = new Vec2(this._resizeStartSize.X, this._resizeStartSize.Y);
					if (flag)
					{
						Vector2 left = new Vector2(this._centerOfSigil.X, this._centerOfSigil.Y) + base.GlobalPosition;
						float num = (left - this._resizeStartMousePosition).Length();
						bool flag2 = (left - base.EventManager.MousePosition).Length() < num;
						float num2 = vector.Length() * this._areaScale * (float)(flag2 ? -1 : 1);
						float length = this._resizeStartSize.Length;
						float f = num2 / length;
						vec += f * vec * this._areaScale / 4f;
					}
					else
					{
						vec += vector;
					}
					vec = new Vector2((float)((int)MathF.Clamp((float)((int)vec.X), 2f, (float)this._sizeLimitMax)), (float)((int)MathF.Clamp((float)((int)vec.Y), 2f, (float)this._sizeLimitMax)));
					Vec2 vec2 = this._resizeStartSize - vec;
					if (vec2.x != 0f || vec2.y != 0f)
					{
						this.BannerTableauWidget.UpdateSizeValueManual = vec;
						this.SizeValue = vec;
					}
				}
				if (this._currentMode != BannerBuilderEditableAreaWidget.BuilderMode.RightCornerResizing && base.EventManager.HoveredWidget == dragWidgetTopRight)
				{
					if (!flag || this._resizeStartWidget == null)
					{
						this._resizeStartMousePosition = base.EventManager.MousePosition;
						this._resizeStartWidget = base.EventManager.HoveredWidget;
						this._resizeStartSize = this.SizeValue;
					}
					this._currentMode = BannerBuilderEditableAreaWidget.BuilderMode.RightCornerResizing;
				}
			}
			else
			{
				this._resizeStartWidget = null;
				this._resizeStartSize = Vec2.Zero;
				this._currentMode = BannerBuilderEditableAreaWidget.BuilderMode.None;
			}
			this.UpdatePositionOfWidget(dragWidgetTopRight, BannerBuilderEditableAreaWidget.WidgetPlacementType.Max, this.RotationValue + BannerBuilderEditableAreaWidget.AngleOffsetForCorner(), 20f, 0f);
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x00039250 File Offset: 0x00037450
		private void HandleCursor()
		{
			if (this._currentMode == BannerBuilderEditableAreaWidget.BuilderMode.Rotating || base.EventManager.HoveredWidget == this.RotateWidget)
			{
				base.Context.ActiveCursorOfContext = UIContext.MouseCursors.Rotate;
				return;
			}
			if (this._currentMode == BannerBuilderEditableAreaWidget.BuilderMode.Positioning || base.EventManager.HoveredWidget == this)
			{
				base.Context.ActiveCursorOfContext = UIContext.MouseCursors.Move;
				return;
			}
			if (this._currentMode == BannerBuilderEditableAreaWidget.BuilderMode.HorizontalResizing || base.EventManager.HoveredWidget == this.GetWidgetFor(BannerBuilderEditableAreaWidget.EdgeResizeType.Right))
			{
				base.Context.ActiveCursorOfContext = UIContext.MouseCursors.HorizontalResize;
				return;
			}
			if (this._currentMode == BannerBuilderEditableAreaWidget.BuilderMode.VerticalResizing || base.EventManager.HoveredWidget == this.GetWidgetFor(BannerBuilderEditableAreaWidget.EdgeResizeType.Top))
			{
				base.Context.ActiveCursorOfContext = UIContext.MouseCursors.VerticalResize;
				return;
			}
			if (this._currentMode == BannerBuilderEditableAreaWidget.BuilderMode.RightCornerResizing || base.EventManager.HoveredWidget == this.DragWidgetTopRight)
			{
				base.Context.ActiveCursorOfContext = UIContext.MouseCursors.DiagonalRightResize;
				return;
			}
			base.Context.ActiveCursorOfContext = UIContext.MouseCursors.Default;
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x00039334 File Offset: 0x00037534
		private void UpdateEditableAreaVisual()
		{
			this.EditableAreaVisualWidget.HorizontalAlignment = HorizontalAlignment.Center;
			this.EditableAreaVisualWidget.VerticalAlignment = VerticalAlignment.Center;
			this.EditableAreaVisualWidget.WidthSizePolicy = SizePolicy.Fixed;
			this.EditableAreaVisualWidget.HeightSizePolicy = SizePolicy.Fixed;
			float num = (float)this.EditableAreaSize / (float)this.TotalAreaSize;
			this.EditableAreaVisualWidget.ScaledSuggestedWidth = base.Size.X * num;
			this.EditableAreaVisualWidget.ScaledSuggestedHeight = base.Size.Y * num;
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x000393B1 File Offset: 0x000375B1
		private ButtonWidget GetWidgetFor(BannerBuilderEditableAreaWidget.EdgeResizeType edgeResizeType)
		{
			if (edgeResizeType != BannerBuilderEditableAreaWidget.EdgeResizeType.Top)
			{
				return this.DragWidgetRight;
			}
			return this.DragWidgetTop;
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x000393C4 File Offset: 0x000375C4
		private void UpdatePositionOfWidget(Widget widget, BannerBuilderEditableAreaWidget.WidgetPlacementType placementType, float directionFromCenter, float distanceFromCenterModifier, float distanceFromEdgesModifier = 0f)
		{
			Vec2 v = BannerBuilderEditableAreaWidget.DirFromAngle(directionFromCenter);
			v.y *= -1f;
			float num = 0f;
			switch (placementType)
			{
			case BannerBuilderEditableAreaWidget.WidgetPlacementType.Horizontal:
				num = this._sizeOfSigil.X;
				break;
			case BannerBuilderEditableAreaWidget.WidgetPlacementType.Vertical:
				num = this._sizeOfSigil.Y;
				break;
			case BannerBuilderEditableAreaWidget.WidgetPlacementType.Max:
				num = this._sizeOfSigil.Length;
				break;
			}
			float f = (num * base._inverseScaleToUse + distanceFromCenterModifier) * 0.5f * base._scaleToUse;
			Vec2 pos = this._centerOfSigil + v * f;
			pos.x -= widget.Size.X / 2f;
			pos.y -= widget.Size.Y / 2f;
			this.ApplyPositionOffsetToWidget(widget, pos, distanceFromEdgesModifier * base._scaleToUse);
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x000394A0 File Offset: 0x000376A0
		private void ApplyPositionOffsetToWidget(Widget widget, Vec2 pos, float additionalModifier = 0f)
		{
			widget.ScaledPositionXOffset = MathF.Clamp(pos.x, 12f + additionalModifier, base.Size.X - (12f + additionalModifier));
			widget.ScaledPositionYOffset = MathF.Clamp(pos.y, 12f + additionalModifier, base.Size.Y - (12f + additionalModifier));
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x00039503 File Offset: 0x00037703
		private void OnIsLayerPatternChanged(bool isLayerPattern)
		{
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x00039505 File Offset: 0x00037705
		private void OnPositionChanged(Vec2 newPosition)
		{
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x00039507 File Offset: 0x00037707
		private void OnSizeChanged(Vec2 newSize)
		{
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x00039509 File Offset: 0x00037709
		private void OnRotationChanged(float newRotation)
		{
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060014DD RID: 5341 RVA: 0x0003950B File Offset: 0x0003770B
		// (set) Token: 0x060014DE RID: 5342 RVA: 0x00039513 File Offset: 0x00037713
		[Editor(false)]
		public bool IsLayerPattern
		{
			get
			{
				return this._isLayerPattern;
			}
			set
			{
				if (this._isLayerPattern != value)
				{
					this._isLayerPattern = value;
					base.OnPropertyChanged(value, "IsLayerPattern");
					this.OnIsLayerPatternChanged(value);
				}
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x00039538 File Offset: 0x00037738
		// (set) Token: 0x060014E0 RID: 5344 RVA: 0x00039540 File Offset: 0x00037740
		[Editor(false)]
		public Vec2 PositionValue
		{
			get
			{
				return this._positionValue;
			}
			set
			{
				if (this._positionValue != value)
				{
					this._positionValue = value;
					base.OnPropertyChanged(value, "PositionValue");
					this.OnPositionChanged(value);
				}
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x0003956A File Offset: 0x0003776A
		// (set) Token: 0x060014E2 RID: 5346 RVA: 0x00039572 File Offset: 0x00037772
		[Editor(false)]
		public Vec2 SizeValue
		{
			get
			{
				return this._sizeValue;
			}
			set
			{
				if (this._sizeValue != value)
				{
					this._sizeValue = value;
					base.OnPropertyChanged(value, "SizeValue");
					this.OnSizeChanged(value);
				}
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x0003959C File Offset: 0x0003779C
		// (set) Token: 0x060014E4 RID: 5348 RVA: 0x000395A4 File Offset: 0x000377A4
		[Editor(false)]
		public float RotationValue
		{
			get
			{
				return this._rotationValue;
			}
			set
			{
				if (this._rotationValue != value)
				{
					this._rotationValue = value;
					base.OnPropertyChanged(value, "RotationValue");
					this.OnRotationChanged(value);
				}
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x000395C9 File Offset: 0x000377C9
		// (set) Token: 0x060014E6 RID: 5350 RVA: 0x000395D1 File Offset: 0x000377D1
		[Editor(false)]
		public int EditableAreaSize
		{
			get
			{
				return this._editableAreaSize;
			}
			set
			{
				if (this._editableAreaSize != value)
				{
					this._editableAreaSize = value;
					base.OnPropertyChanged(value, "EditableAreaSize");
				}
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x060014E7 RID: 5351 RVA: 0x000395EF File Offset: 0x000377EF
		// (set) Token: 0x060014E8 RID: 5352 RVA: 0x000395F7 File Offset: 0x000377F7
		[Editor(false)]
		public int TotalAreaSize
		{
			get
			{
				return this._totalAreaSize;
			}
			set
			{
				if (this._totalAreaSize != value)
				{
					this._totalAreaSize = value;
					base.OnPropertyChanged(value, "TotalAreaSize");
				}
			}
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x00039618 File Offset: 0x00037818
		private static Vec2 DirFromAngle(float angle)
		{
			float x = angle * 6.2831855f;
			return new Vec2(-MathF.Sin(x), MathF.Cos(x));
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x00039644 File Offset: 0x00037844
		private static float AngleFromDir(Vec2 directionVector)
		{
			float num;
			if (directionVector.X < 0f)
			{
				num = (float)Math.Atan2((double)directionVector.X, (double)directionVector.Y) * 57.29578f * -1f;
			}
			else
			{
				num = 360f - (float)Math.Atan2((double)directionVector.X, (double)directionVector.Y) * 57.29578f;
			}
			return num / 360f;
		}

		// Token: 0x060014EB RID: 5355 RVA: 0x000396AE File Offset: 0x000378AE
		private static float AngleOffsetForEdge(BannerBuilderEditableAreaWidget.EdgeResizeType edge)
		{
			return 1f - (float)edge * 0.25f;
		}

		// Token: 0x060014EC RID: 5356 RVA: 0x000396BE File Offset: 0x000378BE
		private static float AngleOffsetForCorner()
		{
			return 0.875f;
		}

		// Token: 0x060014ED RID: 5357 RVA: 0x000396C8 File Offset: 0x000378C8
		private static Vec2 TransformToParent(Vec2 a, Vec2 b)
		{
			return new Vec2(b.Y * a.X + b.X * a.Y, -b.X * a.X + b.Y * a.Y);
		}

		// Token: 0x060014EE RID: 5358 RVA: 0x0003971C File Offset: 0x0003791C
		private static Vector2 TransformToParent(Vector2 a, Vec2 b)
		{
			return new Vector2(b.Y * a.X + b.X * a.Y, -b.X * a.X + b.Y * a.Y);
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x0003976C File Offset: 0x0003796C
		private static Vector2 TransformToParent(Vec2 a, Vector2 b)
		{
			return new Vector2(b.Y * a.X + b.X * a.Y, -b.X * a.X + b.Y * a.Y);
		}

		// Token: 0x060014F0 RID: 5360 RVA: 0x000397B9 File Offset: 0x000379B9
		private static Vector2 TransformToParent(Vector2 a, Vector2 b)
		{
			return new Vector2(b.Y * a.X + b.X * a.Y, -b.X * a.Y + b.Y * a.Y);
		}

		// Token: 0x0400096F RID: 2415
		private bool _initialized;

		// Token: 0x04000970 RID: 2416
		private Vec2 _centerOfSigil;

		// Token: 0x04000971 RID: 2417
		private Vec2 _sizeOfSigil;

		// Token: 0x04000972 RID: 2418
		private float _positionLimitMin;

		// Token: 0x04000973 RID: 2419
		private float _positionLimitMax;

		// Token: 0x04000974 RID: 2420
		private float _areaScale;

		// Token: 0x04000975 RID: 2421
		private const int _sizeLimitMin = 2;

		// Token: 0x04000976 RID: 2422
		private int _sizeLimitMax;

		// Token: 0x04000977 RID: 2423
		private BannerBuilderEditableAreaWidget.BuilderMode _currentMode;

		// Token: 0x04000978 RID: 2424
		private Vector2 _latestMousePosition;

		// Token: 0x04000979 RID: 2425
		private Vector2 _resizeStartMousePosition;

		// Token: 0x0400097A RID: 2426
		private Widget _resizeStartWidget;

		// Token: 0x0400097B RID: 2427
		private Vec2 _resizeStartSize;

		// Token: 0x0400097C RID: 2428
		private bool _isLayerPattern;

		// Token: 0x0400097D RID: 2429
		private Vec2 _positionValue;

		// Token: 0x0400097E RID: 2430
		private Vec2 _sizeValue;

		// Token: 0x0400097F RID: 2431
		private float _rotationValue;

		// Token: 0x04000980 RID: 2432
		private int _editableAreaSize;

		// Token: 0x04000981 RID: 2433
		private int _totalAreaSize;

		// Token: 0x020001D6 RID: 470
		private enum BuilderMode
		{
			// Token: 0x04000A62 RID: 2658
			None,
			// Token: 0x04000A63 RID: 2659
			Rotating,
			// Token: 0x04000A64 RID: 2660
			Positioning,
			// Token: 0x04000A65 RID: 2661
			HorizontalResizing,
			// Token: 0x04000A66 RID: 2662
			VerticalResizing,
			// Token: 0x04000A67 RID: 2663
			RightCornerResizing
		}

		// Token: 0x020001D7 RID: 471
		private enum WidgetPlacementType
		{
			// Token: 0x04000A69 RID: 2665
			Horizontal,
			// Token: 0x04000A6A RID: 2666
			Vertical,
			// Token: 0x04000A6B RID: 2667
			Max
		}

		// Token: 0x020001D8 RID: 472
		private enum EdgeResizeType
		{
			// Token: 0x04000A6D RID: 2669
			Top,
			// Token: 0x04000A6E RID: 2670
			Right
		}
	}
}
