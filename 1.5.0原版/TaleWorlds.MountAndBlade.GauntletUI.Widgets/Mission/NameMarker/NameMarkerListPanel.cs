using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.NameMarker
{
	// Token: 0x020000F5 RID: 245
	public class NameMarkerListPanel : ListPanel
	{
		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x00022A71 File Offset: 0x00020C71
		// (set) Token: 0x06000CA4 RID: 3236 RVA: 0x00022A79 File Offset: 0x00020C79
		public float FarAlphaTarget { get; set; } = 0.2f;

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x00022A82 File Offset: 0x00020C82
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x00022A8A File Offset: 0x00020C8A
		public float FarDistanceCutoff { get; set; } = 50f;

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x00022A93 File Offset: 0x00020C93
		// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x00022A9B File Offset: 0x00020C9B
		public float CloseDistanceCutoff { get; set; } = 25f;

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x00022AA4 File Offset: 0x00020CA4
		// (set) Token: 0x06000CAA RID: 3242 RVA: 0x00022AAC File Offset: 0x00020CAC
		public bool HasTypeMarker { get; private set; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x00022AB5 File Offset: 0x00020CB5
		// (set) Token: 0x06000CAC RID: 3244 RVA: 0x00022ABD File Offset: 0x00020CBD
		public MarkerRect Rect { get; private set; }

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x00022AC6 File Offset: 0x00020CC6
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x00022ACE File Offset: 0x00020CCE
		public bool IsInScreenBoundaries { get; private set; }

		// Token: 0x06000CAF RID: 3247 RVA: 0x00022AD8 File Offset: 0x00020CD8
		public NameMarkerListPanel(UIContext context) : base(context)
		{
			this._parentScreenWidget = base.EventManager.Root.GetChild(0).GetChild(0);
			this.Rect = new MarkerRect();
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00022B4C File Offset: 0x00020D4C
		public void Update(float dt)
		{
			this._transitionDT = MathF.Clamp(dt * 12f, 0f, 1f);
			this._targetAlpha = ((this.IsMarkerEnabled || this.IsMarkerPersistent) ? this.GetDistanceRelatedAlphaTarget(this.Distance) : 0f);
			this.ApplyActionForThisAndAllChildren(new Action<Widget>(this.UpdateAlpha));
			TextWidget nameTextWidget = this.NameTextWidget;
			if ((nameTextWidget != null && nameTextWidget.IsVisible) || this.TypeVisualWidget.IsVisible)
			{
				base.ScaledPositionYOffset = this.Position.y - base.Size.Y / 2f;
				base.ScaledPositionXOffset = this.Position.x - base.Size.X / 2f;
			}
			this.UpdateRectangle();
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00022C20 File Offset: 0x00020E20
		private void UpdateAlpha(Widget item)
		{
			if ((item == this.NameTextWidget || item == this.DistanceTextWidget || item == this.DistanceIconWidget) && this.HasTypeMarker && !this.IsFocused)
			{
				return;
			}
			float alphaFactor = this.LocalLerp(item.AlphaFactor, this._targetAlpha, this._transitionDT);
			item.SetAlpha(alphaFactor);
			item.IsVisible = ((double)item.AlphaFactor > 0.05);
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00022C94 File Offset: 0x00020E94
		public void UpdateRectangle()
		{
			this.Rect.Reset();
			this.Rect.UpdatePoints(base.ScaledPositionXOffset, base.ScaledPositionXOffset + base.Size.X, base.ScaledPositionYOffset, base.ScaledPositionYOffset + base.Size.Y);
			this.IsInScreenBoundaries = (this.Rect.Left > -50f && this.Rect.Right < base.EventManager.PageSize.X + 50f && this.Rect.Top > -50f && this.Rect.Bottom < base.EventManager.PageSize.Y + 50f);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00022D5C File Offset: 0x00020F5C
		private float GetDistanceRelatedAlphaTarget(int distance)
		{
			if (this.IsFocused)
			{
				return 1f;
			}
			if ((float)distance > this.FarDistanceCutoff)
			{
				return this.FarAlphaTarget;
			}
			if ((float)distance <= this.FarDistanceCutoff && (float)distance >= this.CloseDistanceCutoff)
			{
				float amount = (float)Math.Pow((double)(((float)distance - this.CloseDistanceCutoff) / (this.FarDistanceCutoff - this.CloseDistanceCutoff)), 0.3333333333333333);
				return MathF.Clamp(MathF.Lerp(1f, this.FarAlphaTarget, amount, 1E-05f), this.FarAlphaTarget, 1f);
			}
			return 1f;
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00022DF0 File Offset: 0x00020FF0
		private float LocalLerp(float start, float end, float delta)
		{
			if (Math.Abs(start - end) > 1E-45f)
			{
				return (end - start) * delta + start;
			}
			return end;
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00022E0C File Offset: 0x0002100C
		private void OnStateChanged()
		{
			if (this.NameTextWidget != null)
			{
				this.NameTextWidget.SetState(this.NameType);
			}
			if (this.TypeVisualWidget != null)
			{
				this.TypeVisualWidget.SetState(this.IconType);
			}
			this.HasTypeMarker = (this.IconType != string.Empty);
			if (this.HasTypeMarker && this.IsFocused)
			{
				TextWidget nameTextWidget = this.NameTextWidget;
				if (nameTextWidget != null)
				{
					nameTextWidget.SetAlpha(1f);
				}
				TextWidget distanceTextWidget = this.DistanceTextWidget;
				if (distanceTextWidget != null)
				{
					distanceTextWidget.SetAlpha(1f);
				}
				BrushWidget distanceIconWidget = this.DistanceIconWidget;
				if (distanceIconWidget != null)
				{
					distanceIconWidget.SetAlpha(1f);
				}
			}
			else if (this.HasTypeMarker && !this.IsFocused)
			{
				TextWidget nameTextWidget2 = this.NameTextWidget;
				if (nameTextWidget2 != null)
				{
					nameTextWidget2.SetAlpha(0f);
				}
				TextWidget distanceTextWidget2 = this.DistanceTextWidget;
				if (distanceTextWidget2 != null)
				{
					distanceTextWidget2.SetAlpha(0f);
				}
				BrushWidget distanceIconWidget2 = this.DistanceIconWidget;
				if (distanceIconWidget2 != null)
				{
					distanceIconWidget2.SetAlpha(0f);
				}
			}
			if (this.IsEnemy)
			{
				this.TypeVisualWidget.Brush.GlobalColor = this.EnemyColor;
			}
			else if (this.IsFriendly)
			{
				this.TypeVisualWidget.Brush.GlobalColor = this.FriendlyColor;
			}
			else if (this.HasMainQuest)
			{
				this.TypeVisualWidget.Brush.GlobalColor = this.MainQuestNotificationColor;
			}
			else if (this.HasIssue)
			{
				this.TypeVisualWidget.Brush.GlobalColor = this.IssueNotificationColor;
			}
			BrushWidget typeVisualWidget = this.TypeVisualWidget;
			Sprite sprite;
			if (typeVisualWidget == null)
			{
				sprite = null;
			}
			else
			{
				Style style = typeVisualWidget.Brush.GetStyle(this.IconType);
				if (style == null)
				{
					sprite = null;
				}
				else
				{
					StyleLayer layer = style.GetLayer(0);
					sprite = ((layer != null) ? layer.Sprite : null);
				}
			}
			Sprite sprite2 = sprite;
			if (sprite2 != null)
			{
				base.SuggestedWidth = base.SuggestedHeight / (float)sprite2.Height * (float)sprite2.Width;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x00022FDB File Offset: 0x000211DB
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x00022FE3 File Offset: 0x000211E3
		[DataSourceProperty]
		public TextWidget NameTextWidget
		{
			get
			{
				return this._nameTextWidget;
			}
			set
			{
				if (this._nameTextWidget != value)
				{
					this._nameTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "NameTextWidget");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x00023007 File Offset: 0x00021207
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x0002300F File Offset: 0x0002120F
		[DataSourceProperty]
		public BrushWidget TypeVisualWidget
		{
			get
			{
				return this._typeVisualWidget;
			}
			set
			{
				if (this._typeVisualWidget != value)
				{
					this._typeVisualWidget = value;
					base.OnPropertyChanged<BrushWidget>(value, "TypeVisualWidget");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x00023033 File Offset: 0x00021233
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x0002303B File Offset: 0x0002123B
		[DataSourceProperty]
		public BrushWidget DistanceIconWidget
		{
			get
			{
				return this._distanceIconWidget;
			}
			set
			{
				if (this._distanceIconWidget != value)
				{
					this._distanceIconWidget = value;
					base.OnPropertyChanged<BrushWidget>(value, "DistanceIconWidget");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x0002305F File Offset: 0x0002125F
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x00023067 File Offset: 0x00021267
		[DataSourceProperty]
		public TextWidget DistanceTextWidget
		{
			get
			{
				return this._distanceTextWidget;
			}
			set
			{
				if (this._distanceTextWidget != value)
				{
					this._distanceTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "DistanceTextWidget");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x0002308B File Offset: 0x0002128B
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x00023093 File Offset: 0x00021293
		[DataSourceProperty]
		public Vec2 Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (this._position != value)
				{
					this._position = value;
					base.OnPropertyChanged(value, "Position");
				}
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x000230B6 File Offset: 0x000212B6
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x000230BE File Offset: 0x000212BE
		[Editor(false)]
		public Color IssueNotificationColor
		{
			get
			{
				return this._issueNotificationColor;
			}
			set
			{
				if (value != this._issueNotificationColor)
				{
					this._issueNotificationColor = value;
					base.OnPropertyChanged(value, "IssueNotificationColor");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x000230E7 File Offset: 0x000212E7
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x000230EF File Offset: 0x000212EF
		[Editor(false)]
		public Color MainQuestNotificationColor
		{
			get
			{
				return this._mainQuestNotificationColor;
			}
			set
			{
				if (value != this._mainQuestNotificationColor)
				{
					this._mainQuestNotificationColor = value;
					base.OnPropertyChanged(value, "MainQuestNotificationColor");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x00023118 File Offset: 0x00021318
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x00023120 File Offset: 0x00021320
		[Editor(false)]
		public Color EnemyColor
		{
			get
			{
				return this._enemyColor;
			}
			set
			{
				if (value != this._enemyColor)
				{
					this._enemyColor = value;
					base.OnPropertyChanged(value, "EnemyColor");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x00023149 File Offset: 0x00021349
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x00023151 File Offset: 0x00021351
		[Editor(false)]
		public Color FriendlyColor
		{
			get
			{
				return this._friendlyColor;
			}
			set
			{
				if (value != this._friendlyColor)
				{
					this._friendlyColor = value;
					base.OnPropertyChanged(value, "FriendlyColor");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0002317A File Offset: 0x0002137A
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x00023182 File Offset: 0x00021382
		[Editor(false)]
		public string IconType
		{
			get
			{
				return this._iconType;
			}
			set
			{
				if (value != this._iconType)
				{
					this._iconType = value;
					base.OnPropertyChanged<string>(value, "IconType");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x000231AB File Offset: 0x000213AB
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x000231B3 File Offset: 0x000213B3
		[Editor(false)]
		public string NameType
		{
			get
			{
				return this._nameType;
			}
			set
			{
				if (value != this._nameType)
				{
					this._nameType = value;
					base.OnPropertyChanged<string>(value, "NameType");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x000231DC File Offset: 0x000213DC
		// (set) Token: 0x06000CCD RID: 3277 RVA: 0x000231E4 File Offset: 0x000213E4
		[DataSourceProperty]
		public int Distance
		{
			get
			{
				return this._distance;
			}
			set
			{
				if (this._distance != value)
				{
					this._distance = value;
					base.OnPropertyChanged(value, "Distance");
				}
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x00023202 File Offset: 0x00021402
		// (set) Token: 0x06000CCF RID: 3279 RVA: 0x0002320A File Offset: 0x0002140A
		[DataSourceProperty]
		public bool IsMarkerEnabled
		{
			get
			{
				return this._isMarkerEnabled;
			}
			set
			{
				if (this._isMarkerEnabled != value)
				{
					this._isMarkerEnabled = value;
					base.OnPropertyChanged(value, "IsMarkerEnabled");
				}
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x00023228 File Offset: 0x00021428
		// (set) Token: 0x06000CD1 RID: 3281 RVA: 0x00023230 File Offset: 0x00021430
		[DataSourceProperty]
		public bool IsMarkerPersistent
		{
			get
			{
				return this._isMarkerPersistent;
			}
			set
			{
				if (this._isMarkerPersistent != value)
				{
					this._isMarkerPersistent = value;
					base.OnPropertyChanged(value, "IsMarkerPersistent");
				}
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x0002324E File Offset: 0x0002144E
		// (set) Token: 0x06000CD3 RID: 3283 RVA: 0x00023256 File Offset: 0x00021456
		[DataSourceProperty]
		public bool HasIssue
		{
			get
			{
				return this._hasIssue;
			}
			set
			{
				if (this._hasIssue != value)
				{
					this._hasIssue = value;
					base.OnPropertyChanged(value, "HasIssue");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x0002327A File Offset: 0x0002147A
		// (set) Token: 0x06000CD5 RID: 3285 RVA: 0x00023282 File Offset: 0x00021482
		[DataSourceProperty]
		public bool HasMainQuest
		{
			get
			{
				return this._hasMainQuest;
			}
			set
			{
				if (this._hasMainQuest != value)
				{
					this._hasMainQuest = value;
					base.OnPropertyChanged(value, "HasMainQuest");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x000232A6 File Offset: 0x000214A6
		// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x000232AE File Offset: 0x000214AE
		[DataSourceProperty]
		public bool IsEnemy
		{
			get
			{
				return this._isEnemy;
			}
			set
			{
				if (this._isEnemy != value)
				{
					this._isEnemy = value;
					base.OnPropertyChanged(value, "IsEnemy");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x000232D2 File Offset: 0x000214D2
		// (set) Token: 0x06000CD9 RID: 3289 RVA: 0x000232DA File Offset: 0x000214DA
		[DataSourceProperty]
		public bool IsFriendly
		{
			get
			{
				return this._isFriendly;
			}
			set
			{
				if (this._isFriendly != value)
				{
					this._isFriendly = value;
					base.OnPropertyChanged(value, "IsFriendly");
					this.OnStateChanged();
				}
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x000232FE File Offset: 0x000214FE
		// (set) Token: 0x06000CDB RID: 3291 RVA: 0x00023308 File Offset: 0x00021508
		[Editor(false)]
		public new bool IsFocused
		{
			get
			{
				return this._isFocused;
			}
			set
			{
				if (value != this._isFocused)
				{
					this._isFocused = value;
					base.OnPropertyChanged(value, "IsFocused");
					if (!value && (this.IsMarkerEnabled || this.IsMarkerPersistent))
					{
						TextWidget nameTextWidget = this.NameTextWidget;
						if (nameTextWidget != null)
						{
							nameTextWidget.SetAlpha(0f);
						}
						TextWidget distanceTextWidget = this.DistanceTextWidget;
						if (distanceTextWidget != null)
						{
							distanceTextWidget.SetAlpha(0f);
						}
						BrushWidget distanceIconWidget = this.DistanceIconWidget;
						if (distanceIconWidget != null)
						{
							distanceIconWidget.SetAlpha(0f);
						}
					}
					else if (value && (this.IsMarkerEnabled || this.IsMarkerPersistent))
					{
						TextWidget nameTextWidget2 = this.NameTextWidget;
						if (nameTextWidget2 != null)
						{
							nameTextWidget2.SetAlpha(1f);
						}
						TextWidget distanceTextWidget2 = this.DistanceTextWidget;
						if (distanceTextWidget2 != null)
						{
							distanceTextWidget2.SetAlpha(1f);
						}
						BrushWidget distanceIconWidget2 = this.DistanceIconWidget;
						if (distanceIconWidget2 != null)
						{
							distanceIconWidget2.SetAlpha(1f);
						}
					}
					base.RenderLate = value;
				}
			}
		}

		// Token: 0x040005B9 RID: 1465
		private Widget _parentScreenWidget;

		// Token: 0x040005BD RID: 1469
		private const float BoundaryOffset = 50f;

		// Token: 0x040005BE RID: 1470
		private float _transitionDT;

		// Token: 0x040005BF RID: 1471
		private float _targetAlpha;

		// Token: 0x040005C0 RID: 1472
		private string _iconType = string.Empty;

		// Token: 0x040005C1 RID: 1473
		private string _nameType = string.Empty;

		// Token: 0x040005C2 RID: 1474
		private int _distance;

		// Token: 0x040005C3 RID: 1475
		private TextWidget _nameTextWidget;

		// Token: 0x040005C4 RID: 1476
		private BrushWidget _typeVisualWidget;

		// Token: 0x040005C5 RID: 1477
		private BrushWidget _distanceIconWidget;

		// Token: 0x040005C6 RID: 1478
		private TextWidget _distanceTextWidget;

		// Token: 0x040005C7 RID: 1479
		private Vec2 _position;

		// Token: 0x040005C8 RID: 1480
		private Color _issueNotificationColor;

		// Token: 0x040005C9 RID: 1481
		private Color _mainQuestNotificationColor;

		// Token: 0x040005CA RID: 1482
		private Color _enemyColor;

		// Token: 0x040005CB RID: 1483
		private Color _friendlyColor;

		// Token: 0x040005CC RID: 1484
		private bool _isMarkerEnabled;

		// Token: 0x040005CD RID: 1485
		private bool _isMarkerPersistent;

		// Token: 0x040005CE RID: 1486
		private bool _hasIssue;

		// Token: 0x040005CF RID: 1487
		private bool _hasMainQuest;

		// Token: 0x040005D0 RID: 1488
		private bool _isEnemy;

		// Token: 0x040005D1 RID: 1489
		private bool _isFriendly;

		// Token: 0x040005D2 RID: 1490
		private bool _isFocused;
	}
}
