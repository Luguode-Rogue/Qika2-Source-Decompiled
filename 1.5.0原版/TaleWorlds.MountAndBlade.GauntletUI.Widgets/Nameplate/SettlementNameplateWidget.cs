using System;
using System.Numerics;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate
{
	// Token: 0x02000083 RID: 131
	public class SettlementNameplateWidget : Widget, IComparable<SettlementNameplateWidget>
	{
		// Token: 0x0600074F RID: 1871 RVA: 0x0001561E File Offset: 0x0001381E
		public SettlementNameplateWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00015644 File Offset: 0x00013844
		private float _screenEdgeAlphaTarget
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x0001564B File Offset: 0x0001384B
		private float _normalNeutralAlphaTarget
		{
			get
			{
				return 0.35f;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00015652 File Offset: 0x00013852
		private float _normalAllyAlphaTarget
		{
			get
			{
				return 0.5f;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x00015659 File Offset: 0x00013859
		private float _normalEnemyAlphaTarget
		{
			get
			{
				return 0.35f;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x00015660 File Offset: 0x00013860
		private float _trackedAlphaTarget
		{
			get
			{
				return 0.8f;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00015667 File Offset: 0x00013867
		private float _trackedColorFactorTarget
		{
			get
			{
				return 1.3f;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x0001566E File Offset: 0x0001386E
		private float _normalColorFactorTarget
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00015678 File Offset: 0x00013878
		protected override void OnParallelUpdate(float dt)
		{
			base.OnParallelUpdate(dt);
			SettlementNameplateItemWidget nameplateItem = this.NameplateItem;
			if (nameplateItem != null)
			{
				nameplateItem.ParallelUpdate(dt);
			}
			if (nameplateItem != null && this._cachedItemSize != nameplateItem.Size)
			{
				this._cachedItemSize = nameplateItem.Size;
				ListPanel eventsListPanel = this._eventsListPanel;
				ListPanel notificationListPanel = this._notificationListPanel;
				if (eventsListPanel != null)
				{
					eventsListPanel.ScaledPositionXOffset = this._cachedItemSize.X;
				}
				if (notificationListPanel != null)
				{
					notificationListPanel.ScaledPositionYOffset = -this._cachedItemSize.Y;
				}
				base.SuggestedWidth = this._cachedItemSize.X * base._inverseScaleToUse;
				base.SuggestedHeight = this._cachedItemSize.Y * base._inverseScaleToUse;
				base.ScaledSuggestedWidth = this._cachedItemSize.X;
				base.ScaledSuggestedHeight = this._cachedItemSize.Y;
			}
			base.IsEnabled = this.IsVisibleOnMap;
			this.UpdateNameplateTransparencyAndBrightness(dt);
			this.UpdatePosition(dt);
			this.UpdateTutorialState();
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00015770 File Offset: 0x00013970
		private void UpdatePosition(float dt)
		{
			SettlementNameplateItemWidget nameplateItem = this.NameplateItem;
			MapEventVisualBrushWidget mapEventVisualBrushWidget = (nameplateItem != null) ? nameplateItem.MapEventVisualWidget : null;
			if (nameplateItem == null || mapEventVisualBrushWidget == null)
			{
				Debug.FailedAssert("Related widget null on UpdatePosition!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Nameplate\\SettlementNameplateWidget.cs", "UpdatePosition", 104);
				return;
			}
			bool flag = false;
			this._positionTimer += dt;
			if (this.IsVisibleOnMap || this._positionTimer < 2f)
			{
				float num = this.Position.X - base.Size.X / 2f - base.ScaledMarginLeft;
				float num2 = this.Position.X + base.Size.X / 2f + base.ScaledMarginRight;
				float num3 = this.Position.Y - base.Size.Y - base.ScaledMarginTop;
				float num4 = this.Position.Y + base.ScaledMarginBottom;
				bool flag2 = this.WSign > 0 && num > 0f && num2 < base.Context.EventManager.PageSize.X && num3 > 0f && num4 < base.Context.EventManager.PageSize.Y;
				if (this.IsTracked && !flag2)
				{
					Vec2 vec = new Vec2(num, num3);
					Vector2 vector = base.Context.EventManager.PageSize - base.Size;
					vector.X -= base.ScaledMarginLeft + base.ScaledMarginRight;
					vector.Y -= base.ScaledMarginTop + base.ScaledMarginBottom;
					Vec2 vec2 = vector / 2f;
					vec -= vec2;
					if (this.WSign < 0)
					{
						vec *= -1f;
					}
					float radian = Mathf.Atan2(vec.y, vec.x) - 1.5707964f;
					float num5 = Mathf.Cos(radian);
					float num6 = Mathf.Sin(radian);
					float num7 = num5 / num6;
					Vec2 vec3 = vec2 * 1f;
					vec = ((num5 > 0f) ? new Vec2(-vec3.y / num7, vec2.y) : new Vec2(vec3.y / num7, -vec2.y));
					if (vec.x > vec3.x)
					{
						vec = new Vec2(vec3.x, -vec3.x * num7);
					}
					else if (vec.x < -vec3.x)
					{
						vec = new Vec2(-vec3.x, vec3.x * num7);
					}
					vec += vec2;
					base.ScaledPositionXOffset = Mathf.Clamp(vec.x, 0f, vector.X);
					base.ScaledPositionYOffset = Mathf.Clamp(vec.y, 0f, vector.Y);
				}
				else
				{
					base.ScaledPositionXOffset = num;
					base.ScaledPositionYOffset = num3;
				}
				flag = (base.ScaledPositionYOffset - mapEventVisualBrushWidget.Size.Y < 0f);
			}
			if (flag)
			{
				mapEventVisualBrushWidget.VerticalAlignment = VerticalAlignment.Bottom;
				mapEventVisualBrushWidget.ScaledPositionYOffset = mapEventVisualBrushWidget.Size.Y;
				return;
			}
			mapEventVisualBrushWidget.VerticalAlignment = VerticalAlignment.Top;
			mapEventVisualBrushWidget.ScaledPositionYOffset = -mapEventVisualBrushWidget.Size.Y;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00015AC5 File Offset: 0x00013CC5
		private void OnNotificationListUpdated(Widget widget)
		{
			this._updatePositionNextFrame = true;
			this.AddLateUpdateAction();
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00015AD4 File Offset: 0x00013CD4
		private void OnNotificationListUpdated(Widget parentWidget, Widget addedWidget)
		{
			this._updatePositionNextFrame = true;
			this.AddLateUpdateAction();
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00015AE3 File Offset: 0x00013CE3
		private void AddLateUpdateAction()
		{
			if (!this._lateUpdateActionAdded)
			{
				base.EventManager.AddLateUpdateAction(this, new Action<float>(this.CustomLateUpdate), 1);
				this._lateUpdateActionAdded = true;
			}
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00015B0D File Offset: 0x00013D0D
		private void CustomLateUpdate(float dt)
		{
			if (this._updatePositionNextFrame)
			{
				this.UpdatePosition(dt);
				this._updatePositionNextFrame = false;
			}
			this._lateUpdateActionAdded = false;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00015B2C File Offset: 0x00013D2C
		private void UpdateTutorialState()
		{
			if (this._tutorialAnimState == SettlementNameplateWidget.TutorialAnimState.Start)
			{
				this._tutorialAnimState = SettlementNameplateWidget.TutorialAnimState.FirstFrame;
			}
			else
			{
				SettlementNameplateWidget.TutorialAnimState tutorialAnimState = this._tutorialAnimState;
			}
			if (this.IsTargetedByTutorial)
			{
				this.SetState("Default");
				return;
			}
			this.SetState("Disabled");
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00015B68 File Offset: 0x00013D68
		private void SetNameplateRelationType(int type)
		{
			if (this.NameplateItem != null)
			{
				switch (type)
				{
				case 0:
					this.NameplateItem.Color = Color.Black;
					return;
				case 1:
					this.NameplateItem.Color = Color.ConvertStringToColor("#245E05FF");
					return;
				case 2:
					this.NameplateItem.Color = Color.ConvertStringToColor("#870707FF");
					return;
				case 3:
					this.NameplateItem.Color = Color.ConvertStringToColor("#2986CCFF");
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00015BE8 File Offset: 0x00013DE8
		private void UpdateNameplateTransparencyAndBrightness(float dt)
		{
			SettlementNameplateItemWidget nameplateItem = this.NameplateItem;
			TextWidget textWidget = (nameplateItem != null) ? nameplateItem.SettlementNameTextWidget : null;
			MaskedTextureWidget maskedTextureWidget = (nameplateItem != null) ? nameplateItem.SettlementBannerWidget : null;
			GridWidget gridWidget = (nameplateItem != null) ? nameplateItem.SettlementPartiesGridWidget : null;
			Widget widget = (nameplateItem != null) ? nameplateItem.InspectedIconWidget : null;
			Widget widget2 = (nameplateItem != null) ? nameplateItem.PortIconWidget : null;
			Widget widget3 = (nameplateItem != null) ? nameplateItem.ParleyIconWidget : null;
			ListPanel eventsListPanel = this._eventsListPanel;
			if (nameplateItem == null || textWidget == null || maskedTextureWidget == null || gridWidget == null || widget == null || widget2 == null || widget3 == null || eventsListPanel == null)
			{
				Debug.FailedAssert("Related widget null on UpdateNameplateTransparencyAndBrightness!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Nameplate\\SettlementNameplateWidget.cs", "UpdateNameplateTransparencyAndBrightness", 302);
				return;
			}
			widget2.IsVisible = this.HasPort;
			float amount = dt * this._lerpModifier;
			if (this.IsVisibleOnMap)
			{
				base.IsVisible = true;
				float valueTo = this.DetermineTargetAlphaValue();
				float valueTo2 = this.DetermineTargetColorFactor();
				float alphaFactor = MathF.Lerp(nameplateItem.AlphaFactor, valueTo, amount, 1E-05f);
				float colorFactor = MathF.Lerp(nameplateItem.ColorFactor, valueTo2, amount, 1E-05f);
				float num = MathF.Lerp(textWidget.ReadOnlyBrush.GlobalAlphaFactor, 1f, amount, 1E-05f);
				nameplateItem.AlphaFactor = alphaFactor;
				nameplateItem.ColorFactor = colorFactor;
				textWidget.Brush.GlobalAlphaFactor = num;
				maskedTextureWidget.Brush.GlobalAlphaFactor = num;
				gridWidget.SetGlobalAlphaRecursively(num);
				widget3.AlphaFactor = MathF.Lerp(widget3.AlphaFactor, (float)(this.CanParley ? 1 : 0), amount, 1E-05f);
				eventsListPanel.SetGlobalAlphaRecursively(num);
			}
			else if (nameplateItem.AlphaFactor > this._lerpThreshold)
			{
				float num2 = MathF.Lerp(nameplateItem.AlphaFactor, 0f, amount, 1E-05f);
				nameplateItem.AlphaFactor = num2;
				textWidget.Brush.GlobalAlphaFactor = num2;
				maskedTextureWidget.Brush.GlobalAlphaFactor = num2;
				gridWidget.SetGlobalAlphaRecursively(num2);
				widget3.AlphaFactor = num2;
				eventsListPanel.SetGlobalAlphaRecursively(num2);
			}
			else
			{
				base.IsVisible = false;
			}
			if (this.IsInRange && this.IsVisibleOnMap)
			{
				if (Math.Abs(widget.AlphaFactor - 1f) > this._lerpThreshold)
				{
					widget.AlphaFactor = MathF.Lerp(widget.AlphaFactor, 1f, amount, 1E-05f);
					return;
				}
			}
			else if (nameplateItem.AlphaFactor - 0f > this._lerpThreshold)
			{
				widget.AlphaFactor = MathF.Lerp(widget.AlphaFactor, 0f, amount, 1E-05f);
			}
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00015E5C File Offset: 0x0001405C
		private float DetermineTargetAlphaValue()
		{
			if (this.IsInsideWindow)
			{
				if (this.IsTracked)
				{
					return this._trackedAlphaTarget;
				}
				if (this.RelationType == 0)
				{
					return this._normalNeutralAlphaTarget;
				}
				if (this.RelationType == 1)
				{
					return this._normalAllyAlphaTarget;
				}
				return this._normalEnemyAlphaTarget;
			}
			else
			{
				if (this.IsTracked)
				{
					return this._screenEdgeAlphaTarget;
				}
				return 0f;
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00015EBA File Offset: 0x000140BA
		private float DetermineTargetColorFactor()
		{
			if (this.IsTracked)
			{
				return this._trackedColorFactorTarget;
			}
			return this._normalColorFactorTarget;
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00015ED4 File Offset: 0x000140D4
		public int CompareTo(SettlementNameplateWidget other)
		{
			return other.DistanceToCamera.CompareTo(this.DistanceToCamera);
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x00015EF5 File Offset: 0x000140F5
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x00015EFD File Offset: 0x000140FD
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

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x00015F20 File Offset: 0x00014120
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x00015F28 File Offset: 0x00014128
		public bool IsVisibleOnMap
		{
			get
			{
				return this._isVisibleOnMap;
			}
			set
			{
				if (this._isVisibleOnMap != value)
				{
					if (this._isVisibleOnMap && !value)
					{
						this._positionTimer = 0f;
					}
					this._isVisibleOnMap = value;
					base.OnPropertyChanged(value, "IsVisibleOnMap");
				}
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x00015F5C File Offset: 0x0001415C
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x00015F64 File Offset: 0x00014164
		public bool IsTracked
		{
			get
			{
				return this._isTracked;
			}
			set
			{
				if (this._isTracked != value)
				{
					this._isTracked = value;
					base.OnPropertyChanged(value, "IsTracked");
				}
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00015F82 File Offset: 0x00014182
		// (set) Token: 0x0600076A RID: 1898 RVA: 0x00015F8A File Offset: 0x0001418A
		public bool IsTargetedByTutorial
		{
			get
			{
				return this._isTargetedByTutorial;
			}
			set
			{
				if (this._isTargetedByTutorial != value)
				{
					this._isTargetedByTutorial = value;
					base.OnPropertyChanged(value, "IsTargetedByTutorial");
					if (value)
					{
						this._tutorialAnimState = SettlementNameplateWidget.TutorialAnimState.Start;
					}
				}
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00015FB2 File Offset: 0x000141B2
		// (set) Token: 0x0600076C RID: 1900 RVA: 0x00015FBA File Offset: 0x000141BA
		public bool IsInsideWindow
		{
			get
			{
				return this._isInsideWindow;
			}
			set
			{
				if (this._isInsideWindow != value)
				{
					this._isInsideWindow = value;
					base.OnPropertyChanged(value, "IsInsideWindow");
				}
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00015FD8 File Offset: 0x000141D8
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x00015FE0 File Offset: 0x000141E0
		public bool IsInRange
		{
			get
			{
				return this._isInRange;
			}
			set
			{
				if (this._isInRange != value)
				{
					this._isInRange = value;
				}
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00015FF2 File Offset: 0x000141F2
		// (set) Token: 0x06000770 RID: 1904 RVA: 0x00015FFA File Offset: 0x000141FA
		public bool CanParley
		{
			get
			{
				return this._canParley;
			}
			set
			{
				if (this._canParley != value)
				{
					this._canParley = value;
					base.OnPropertyChanged(value, "CanParley");
				}
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x00016018 File Offset: 0x00014218
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x00016020 File Offset: 0x00014220
		public bool HasPort
		{
			get
			{
				return this._hasPort;
			}
			set
			{
				if (value != this._hasPort)
				{
					this._hasPort = value;
					base.OnPropertyChanged(value, "HasPort");
				}
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x0001603E File Offset: 0x0001423E
		// (set) Token: 0x06000774 RID: 1908 RVA: 0x00016046 File Offset: 0x00014246
		public int RelationType
		{
			get
			{
				return this._relationType;
			}
			set
			{
				if (this._relationType != value)
				{
					this._relationType = value;
					base.OnPropertyChanged(value, "RelationType");
					this.SetNameplateRelationType(value);
				}
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x0001606B File Offset: 0x0001426B
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x00016073 File Offset: 0x00014273
		public int WSign
		{
			get
			{
				return this._wSign;
			}
			set
			{
				if (this._wSign != value)
				{
					this._wSign = value;
					base.OnPropertyChanged(value, "WSign");
				}
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x00016091 File Offset: 0x00014291
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x00016099 File Offset: 0x00014299
		public float WPos
		{
			get
			{
				return this._wPos;
			}
			set
			{
				if (this._wPos != value)
				{
					this._wPos = value;
					base.OnPropertyChanged(value, "WPos");
				}
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x000160B7 File Offset: 0x000142B7
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x000160BF File Offset: 0x000142BF
		public float DistanceToCamera
		{
			get
			{
				return this._distanceToCamera;
			}
			set
			{
				if (this._distanceToCamera != value)
				{
					this._distanceToCamera = value;
					base.OnPropertyChanged(value, "DistanceToCamera");
				}
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x000160DD File Offset: 0x000142DD
		// (set) Token: 0x0600077C RID: 1916 RVA: 0x000160E5 File Offset: 0x000142E5
		public SettlementNameplateItemWidget NameplateItem
		{
			get
			{
				return this._nameplateItem;
			}
			set
			{
				if (this._nameplateItem != value)
				{
					this._nameplateItem = value;
					base.OnPropertyChanged<SettlementNameplateItemWidget>(value, "NameplateItem");
				}
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00016103 File Offset: 0x00014303
		// (set) Token: 0x0600077E RID: 1918 RVA: 0x0001610C File Offset: 0x0001430C
		public ListPanel NotificationListPanel
		{
			get
			{
				return this._notificationListPanel;
			}
			set
			{
				if (this._notificationListPanel != value)
				{
					this._notificationListPanel = value;
					base.OnPropertyChanged<ListPanel>(value, "NotificationListPanel");
					this._notificationListPanel.ItemAddEventHandlers.Add(new Action<Widget, Widget>(this.OnNotificationListUpdated));
					this._notificationListPanel.ItemAfterRemoveEventHandlers.Add(new Action<Widget>(this.OnNotificationListUpdated));
				}
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x0001616D File Offset: 0x0001436D
		// (set) Token: 0x06000780 RID: 1920 RVA: 0x00016175 File Offset: 0x00014375
		public ListPanel EventsListPanel
		{
			get
			{
				return this._eventsListPanel;
			}
			set
			{
				if (value != this._eventsListPanel)
				{
					this._eventsListPanel = value;
					base.OnPropertyChanged<ListPanel>(value, "EventsListPanel");
				}
			}
		}

		// Token: 0x0400032B RID: 811
		private float _positionTimer;

		// Token: 0x0400032C RID: 812
		private bool _updatePositionNextFrame;

		// Token: 0x0400032D RID: 813
		private SettlementNameplateWidget.TutorialAnimState _tutorialAnimState;

		// Token: 0x0400032E RID: 814
		private float _lerpThreshold = 5E-05f;

		// Token: 0x0400032F RID: 815
		private float _lerpModifier = 10f;

		// Token: 0x04000330 RID: 816
		private Vector2 _cachedItemSize;

		// Token: 0x04000331 RID: 817
		private bool _lateUpdateActionAdded;

		// Token: 0x04000332 RID: 818
		private Vec2 _position;

		// Token: 0x04000333 RID: 819
		private bool _isVisibleOnMap;

		// Token: 0x04000334 RID: 820
		private bool _isTracked;

		// Token: 0x04000335 RID: 821
		private bool _isInsideWindow;

		// Token: 0x04000336 RID: 822
		private bool _isTargetedByTutorial;

		// Token: 0x04000337 RID: 823
		private int _relationType = -1;

		// Token: 0x04000338 RID: 824
		private int _wSign;

		// Token: 0x04000339 RID: 825
		private float _wPos;

		// Token: 0x0400033A RID: 826
		private float _distanceToCamera;

		// Token: 0x0400033B RID: 827
		private bool _isInRange;

		// Token: 0x0400033C RID: 828
		private bool _canParley;

		// Token: 0x0400033D RID: 829
		private bool _hasPort;

		// Token: 0x0400033E RID: 830
		private SettlementNameplateItemWidget _nameplateItem;

		// Token: 0x0400033F RID: 831
		private ListPanel _notificationListPanel;

		// Token: 0x04000340 RID: 832
		private ListPanel _eventsListPanel;

		// Token: 0x020001B4 RID: 436
		public enum TutorialAnimState
		{
			// Token: 0x040009F1 RID: 2545
			Idle,
			// Token: 0x040009F2 RID: 2546
			Start,
			// Token: 0x040009F3 RID: 2547
			FirstFrame,
			// Token: 0x040009F4 RID: 2548
			Playing
		}
	}
}
