using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.HUD
{
	// Token: 0x020000C6 RID: 198
	public class MoraleWidget : Widget
	{
		// Token: 0x06000A4B RID: 2635 RVA: 0x0001CFC2 File Offset: 0x0001B1C2
		public MoraleWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0001CFCB File Offset: 0x0001B1CB
		protected override void OnConnectedToRoot()
		{
			base.OnConnectedToRoot();
			this._moraleItemWidgets = this.CreateItemWidgets(this.ItemContainer);
			this.SetItemWidgetColors(this._teamColor);
			this.SetItemGlowWidgetColors(this._teamColorSecondary);
			this.RestartAnimations();
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0001D004 File Offset: 0x0001B204
		protected override void OnUpdate(float dt)
		{
			if (this._triggerAnimations)
			{
				if (this._animWaitFrame >= 1)
				{
					this.HandleAnimation();
					this._triggerAnimations = false;
					this._animWaitFrame = 0;
				}
				else
				{
					this._animWaitFrame++;
				}
			}
			if (!this._initialized)
			{
				this.FlowArrowWidget.LeftSideArrow = this.ExtendToLeft;
				this._initialized = true;
			}
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0001D066 File Offset: 0x0001B266
		private void RestartAnimations()
		{
			this._triggerAnimations = true;
			this._animWaitFrame = 0;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0001D076 File Offset: 0x0001B276
		private void UpdateArrows(int flowLevel)
		{
			if (this.Container == null || this.FlowArrowWidget == null)
			{
				return;
			}
			this.FlowArrowWidget.SetFlowLevel(flowLevel);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0001D098 File Offset: 0x0001B298
		private void UpdateMoraleMask()
		{
			int num = MathF.Floor((float)this.MoralePercentage / 100f * 10f);
			for (int i = 0; i < this._moraleItemWidgets.Length; i++)
			{
				MoraleWidget.MoraleItemWidget moraleItemWidget = this._moraleItemWidgets[i];
				float num2 = 0f;
				if (i < num)
				{
					num2 = 1f;
					if (!moraleItemWidget.ItemGlowWidget.IsVisible)
					{
						this.RestartAnimations();
					}
				}
				else if (i == num)
				{
					float num3 = 10f;
					num2 = ((float)this.MoralePercentage - (float)num * num3) / num3;
					if (!moraleItemWidget.ItemWidget.IsVisible && !MBMath.ApproximatelyEquals(num2, 0f, 1E-05f))
					{
						this.RestartAnimations();
					}
				}
				moraleItemWidget.SetFillAmount(num2, 12);
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0001D14C File Offset: 0x0001B34C
		private string GetCurrentStateName()
		{
			string result;
			if (this.MoralePercentage < 20)
			{
				result = "IsCriticalAnim";
			}
			else if (this.IncreaseLevel > 0)
			{
				result = "IncreaseAnim";
			}
			else
			{
				result = "Default";
			}
			return result;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0001D184 File Offset: 0x0001B384
		private void HandleAnimation()
		{
			for (int i = 0; i < this._moraleItemWidgets.Length; i++)
			{
				MoraleWidget.MoraleItemWidget moraleItemWidget = this._moraleItemWidgets[i];
				moraleItemWidget.ItemWidget.SetState(this._currentStateName);
				moraleItemWidget.ItemWidget.BrushRenderer.RestartAnimation();
				moraleItemWidget.ItemGlowWidget.SetState(this._currentStateName);
				moraleItemWidget.ItemGlowWidget.BrushRenderer.RestartAnimation();
			}
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0001D1F0 File Offset: 0x0001B3F0
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			this.UpdateMoraleMask();
			string currentStateName = this.GetCurrentStateName();
			if (this._currentStateName != currentStateName)
			{
				this._currentStateName = currentStateName;
				this.RestartAnimations();
			}
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0001D22C File Offset: 0x0001B42C
		private MoraleWidget.MoraleItemWidget[] CreateItemWidgets(Widget containerWidget)
		{
			MoraleWidget.MoraleItemWidget[] array = new MoraleWidget.MoraleItemWidget[10];
			for (int i = 0; i < 10; i++)
			{
				Widget widget = new Widget(base.Context);
				widget.UpdateChildrenStates = true;
				widget.WidthSizePolicy = SizePolicy.Fixed;
				widget.HeightSizePolicy = SizePolicy.Fixed;
				widget.SuggestedWidth = 39f;
				widget.SuggestedHeight = 38f;
				if (this.ExtendToLeft)
				{
					widget.HorizontalAlignment = HorizontalAlignment.Right;
					widget.MarginRight = (float)i * 28f;
				}
				else
				{
					widget.HorizontalAlignment = HorizontalAlignment.Left;
					widget.MarginLeft = (float)i * 28f;
				}
				widget.AddState("IncreaseAnim");
				widget.AddState("IsCriticalAnim");
				containerWidget.AddChild(widget);
				Widget widget2 = new Widget(base.Context);
				widget2.ClipContents = true;
				widget2.UpdateChildrenStates = true;
				widget2.WidthSizePolicy = SizePolicy.StretchToParent;
				widget2.HeightSizePolicy = SizePolicy.Fixed;
				widget2.VerticalAlignment = VerticalAlignment.Bottom;
				widget.AddChild(widget2);
				BrushWidget brushWidget = new BrushWidget(base.Context);
				brushWidget.WidthSizePolicy = SizePolicy.Fixed;
				brushWidget.HeightSizePolicy = SizePolicy.Fixed;
				brushWidget.VerticalAlignment = VerticalAlignment.Bottom;
				brushWidget.Brush = this.ItemGlowBrush;
				brushWidget.SuggestedWidth = 39f;
				brushWidget.SuggestedHeight = 38f;
				brushWidget.AddState("IncreaseAnim");
				brushWidget.AddState("IsCriticalAnim");
				widget2.AddChild(brushWidget);
				BrushWidget brushWidget2 = new BrushWidget(base.Context);
				brushWidget2.WidthSizePolicy = SizePolicy.StretchToParent;
				brushWidget2.HeightSizePolicy = SizePolicy.StretchToParent;
				brushWidget2.Brush = this.ItemBackgroundBrush;
				widget.AddChild(brushWidget2);
				BrushWidget brushWidget3 = new BrushWidget(base.Context);
				brushWidget3.WidthSizePolicy = SizePolicy.Fixed;
				brushWidget3.HeightSizePolicy = SizePolicy.Fixed;
				brushWidget3.VerticalAlignment = VerticalAlignment.Bottom;
				brushWidget3.Brush = this.ItemBrush;
				brushWidget3.SuggestedWidth = 39f;
				brushWidget3.SuggestedHeight = 38f;
				brushWidget3.AddState("IncreaseAnim");
				brushWidget3.AddState("IsCriticalAnim");
				widget2.AddChild(brushWidget3);
				array[i] = new MoraleWidget.MoraleItemWidget(widget, widget2, brushWidget3, brushWidget, brushWidget2);
			}
			return array;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0001D42C File Offset: 0x0001B62C
		private void SetItemWidgetColors(Color color)
		{
			if (this._moraleItemWidgets != null)
			{
				foreach (MoraleWidget.MoraleItemWidget widget in this._moraleItemWidgets)
				{
					this.SetSingleItemWidgetColor(widget, color);
				}
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0001D464 File Offset: 0x0001B664
		private void SetSingleItemWidgetColor(MoraleWidget.MoraleItemWidget widget, Color color)
		{
			widget.ItemWidget.Brush.Color = color;
			foreach (Style style in widget.ItemWidget.Brush.Styles)
			{
				StyleLayer[] layers = style.GetLayers();
				for (int i = 0; i < layers.Length; i++)
				{
					layers[i].Color = color;
				}
			}
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0001D4E8 File Offset: 0x0001B6E8
		private void SetItemGlowWidgetColors(Color color)
		{
			if (this._moraleItemWidgets != null)
			{
				foreach (MoraleWidget.MoraleItemWidget widget in this._moraleItemWidgets)
				{
					this.SetSingleItemGlowWidgetColor(widget, color);
				}
			}
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0001D520 File Offset: 0x0001B720
		private void SetSingleItemGlowWidgetColor(MoraleWidget.MoraleItemWidget widget, Color color)
		{
			widget.ItemGlowWidget.Brush.Color = color;
			foreach (Style style in widget.ItemGlowWidget.Brush.Styles)
			{
				StyleLayer[] layers = style.GetLayers();
				for (int i = 0; i < layers.Length; i++)
				{
					layers[i].Color = color;
				}
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x0001D5A4 File Offset: 0x0001B7A4
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x0001D5AC File Offset: 0x0001B7AC
		[DataSourceProperty]
		public int IncreaseLevel
		{
			get
			{
				return this._increaseLevel;
			}
			set
			{
				if (this._increaseLevel != value)
				{
					this._increaseLevel = value;
					base.OnPropertyChanged(value, "IncreaseLevel");
					this.UpdateArrows(this._increaseLevel);
				}
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x0001D5D6 File Offset: 0x0001B7D6
		// (set) Token: 0x06000A5C RID: 2652 RVA: 0x0001D5DE File Offset: 0x0001B7DE
		[DataSourceProperty]
		public int MoralePercentage
		{
			get
			{
				return this._moralePercentage;
			}
			set
			{
				if (this._moralePercentage != value)
				{
					this._moralePercentage = value;
					base.OnPropertyChanged(value, "MoralePercentage");
				}
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x0001D5FC File Offset: 0x0001B7FC
		// (set) Token: 0x06000A5E RID: 2654 RVA: 0x0001D604 File Offset: 0x0001B804
		[DataSourceProperty]
		public Widget Container
		{
			get
			{
				return this._container;
			}
			set
			{
				if (this._container != value)
				{
					this._container = value;
					base.OnPropertyChanged<Widget>(value, "Container");
				}
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x0001D622 File Offset: 0x0001B822
		// (set) Token: 0x06000A60 RID: 2656 RVA: 0x0001D62A File Offset: 0x0001B82A
		[DataSourceProperty]
		public Widget ItemContainer
		{
			get
			{
				return this._itemContainer;
			}
			set
			{
				if (this._itemContainer != value)
				{
					this._itemContainer = value;
					base.OnPropertyChanged<Widget>(value, "ItemContainer");
				}
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x0001D648 File Offset: 0x0001B848
		// (set) Token: 0x06000A62 RID: 2658 RVA: 0x0001D650 File Offset: 0x0001B850
		[DataSourceProperty]
		public Brush ItemBrush
		{
			get
			{
				return this._itemBrush;
			}
			set
			{
				if (this._itemBrush != value)
				{
					this._itemBrush = value;
					base.OnPropertyChanged<Brush>(value, "ItemBrush");
				}
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x0001D66E File Offset: 0x0001B86E
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x0001D676 File Offset: 0x0001B876
		[DataSourceProperty]
		public Brush ItemGlowBrush
		{
			get
			{
				return this._itemGlowBrush;
			}
			set
			{
				if (this._itemGlowBrush != value)
				{
					this._itemGlowBrush = value;
					base.OnPropertyChanged<Brush>(value, "ItemGlowBrush");
				}
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0001D694 File Offset: 0x0001B894
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x0001D69C File Offset: 0x0001B89C
		[DataSourceProperty]
		public Brush ItemBackgroundBrush
		{
			get
			{
				return this._itemBackgroundBrush;
			}
			set
			{
				if (this._itemBackgroundBrush != value)
				{
					this._itemBackgroundBrush = value;
					base.OnPropertyChanged<Brush>(value, "ItemBackgroundBrush");
				}
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x0001D6BA File Offset: 0x0001B8BA
		// (set) Token: 0x06000A68 RID: 2664 RVA: 0x0001D6C2 File Offset: 0x0001B8C2
		[DataSourceProperty]
		public string TeamColorAsStr
		{
			get
			{
				return this._teamColorAsStr;
			}
			set
			{
				if (this._teamColorAsStr != value && value != null)
				{
					this._teamColorAsStr = value;
					base.OnPropertyChanged<string>(value, "TeamColorAsStr");
					this._teamColor = Color.ConvertStringToColor(value);
					this.SetItemWidgetColors(this._teamColor);
				}
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0001D700 File Offset: 0x0001B900
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x0001D708 File Offset: 0x0001B908
		[DataSourceProperty]
		public string TeamColorAsStrSecondary
		{
			get
			{
				return this._teamColorAsStrSecondary;
			}
			set
			{
				if (this._teamColorAsStrSecondary != value && value != null)
				{
					this._teamColorAsStrSecondary = value;
					base.OnPropertyChanged<string>(value, "TeamColorAsStrSecondary");
					this._teamColorSecondary = Color.ConvertStringToColor(value);
					this.SetItemGlowWidgetColors(this._teamColorSecondary);
				}
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x0001D746 File Offset: 0x0001B946
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x0001D74E File Offset: 0x0001B94E
		[DataSourceProperty]
		public MoraleArrowBrushWidget FlowArrowWidget
		{
			get
			{
				return this._flowArrowWidget;
			}
			set
			{
				if (this._flowArrowWidget != value)
				{
					this._flowArrowWidget = value;
					base.OnPropertyChanged<MoraleArrowBrushWidget>(value, "FlowArrowWidget");
				}
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x0001D76C File Offset: 0x0001B96C
		// (set) Token: 0x06000A6E RID: 2670 RVA: 0x0001D774 File Offset: 0x0001B974
		[DataSourceProperty]
		public bool ExtendToLeft
		{
			get
			{
				return this._extendToLeft;
			}
			set
			{
				if (this._extendToLeft != value)
				{
					this._extendToLeft = value;
					base.OnPropertyChanged(value, "ExtendToLeft");
				}
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x0001D792 File Offset: 0x0001B992
		// (set) Token: 0x06000A70 RID: 2672 RVA: 0x0001D79A File Offset: 0x0001B99A
		[DataSourceProperty]
		public bool AreMoralesIndependent
		{
			get
			{
				return this._areMoralesIndependent;
			}
			set
			{
				if (this._areMoralesIndependent != value)
				{
					this._areMoralesIndependent = value;
					base.OnPropertyChanged(value, "AreMoralesIndependent");
				}
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x0001D7B8 File Offset: 0x0001B9B8
		private float PingPong(float min, float max, float time)
		{
			float num = max - min;
			bool flag = (int)(time / num) % 2 == 0;
			float num2 = time % num;
			if (!flag)
			{
				return max - num2;
			}
			return num2 + min;
		}

		// Token: 0x040004AA RID: 1194
		private const int ItemCount = 10;

		// Token: 0x040004AB RID: 1195
		private const float ItemDistance = 28f;

		// Token: 0x040004AC RID: 1196
		private const int ItemWidth = 39;

		// Token: 0x040004AD RID: 1197
		private const int ItemHeight = 38;

		// Token: 0x040004AE RID: 1198
		private const int FillMargin = 12;

		// Token: 0x040004AF RID: 1199
		private MoraleWidget.MoraleItemWidget[] _moraleItemWidgets;

		// Token: 0x040004B0 RID: 1200
		private bool _initialized;

		// Token: 0x040004B1 RID: 1201
		private bool _triggerAnimations;

		// Token: 0x040004B2 RID: 1202
		private int _animWaitFrame;

		// Token: 0x040004B3 RID: 1203
		private string _currentStateName;

		// Token: 0x040004B4 RID: 1204
		private Color _teamColor;

		// Token: 0x040004B5 RID: 1205
		private Color _teamColorSecondary;

		// Token: 0x040004B6 RID: 1206
		private int _increaseLevel;

		// Token: 0x040004B7 RID: 1207
		private int _moralePercentage;

		// Token: 0x040004B8 RID: 1208
		private Widget _container;

		// Token: 0x040004B9 RID: 1209
		private Widget _itemContainer;

		// Token: 0x040004BA RID: 1210
		private Brush _itemBrush;

		// Token: 0x040004BB RID: 1211
		private Brush _itemGlowBrush;

		// Token: 0x040004BC RID: 1212
		private Brush _itemBackgroundBrush;

		// Token: 0x040004BD RID: 1213
		private MoraleArrowBrushWidget _flowArrowWidget;

		// Token: 0x040004BE RID: 1214
		private bool _extendToLeft;

		// Token: 0x040004BF RID: 1215
		private bool _areMoralesIndependent;

		// Token: 0x040004C0 RID: 1216
		private string _teamColorAsStr;

		// Token: 0x040004C1 RID: 1217
		private string _teamColorAsStrSecondary;

		// Token: 0x020001BC RID: 444
		private class MoraleItemWidget
		{
			// Token: 0x1700076A RID: 1898
			// (get) Token: 0x06001544 RID: 5444 RVA: 0x00039DD9 File Offset: 0x00037FD9
			// (set) Token: 0x06001545 RID: 5445 RVA: 0x00039DE1 File Offset: 0x00037FE1
			public Widget ParentWidget { get; private set; }

			// Token: 0x1700076B RID: 1899
			// (get) Token: 0x06001546 RID: 5446 RVA: 0x00039DEA File Offset: 0x00037FEA
			// (set) Token: 0x06001547 RID: 5447 RVA: 0x00039DF2 File Offset: 0x00037FF2
			public Widget MaskWidget { get; private set; }

			// Token: 0x1700076C RID: 1900
			// (get) Token: 0x06001548 RID: 5448 RVA: 0x00039DFB File Offset: 0x00037FFB
			// (set) Token: 0x06001549 RID: 5449 RVA: 0x00039E03 File Offset: 0x00038003
			public BrushWidget ItemWidget { get; private set; }

			// Token: 0x1700076D RID: 1901
			// (get) Token: 0x0600154A RID: 5450 RVA: 0x00039E0C File Offset: 0x0003800C
			// (set) Token: 0x0600154B RID: 5451 RVA: 0x00039E14 File Offset: 0x00038014
			public BrushWidget ItemGlowWidget { get; private set; }

			// Token: 0x1700076E RID: 1902
			// (get) Token: 0x0600154C RID: 5452 RVA: 0x00039E1D File Offset: 0x0003801D
			// (set) Token: 0x0600154D RID: 5453 RVA: 0x00039E25 File Offset: 0x00038025
			public Widget ItemBackgroundWidget { get; private set; }

			// Token: 0x0600154E RID: 5454 RVA: 0x00039E2E File Offset: 0x0003802E
			public MoraleItemWidget(Widget parentWidget, Widget maskWidget, BrushWidget itemWidget, BrushWidget itemGlowWidget, Widget itemBackgroundWidget)
			{
				this.ParentWidget = parentWidget;
				this.MaskWidget = maskWidget;
				this.ItemWidget = itemWidget;
				this.ItemGlowWidget = itemGlowWidget;
				this.ItemBackgroundWidget = itemBackgroundWidget;
			}

			// Token: 0x0600154F RID: 5455 RVA: 0x00039E5C File Offset: 0x0003805C
			public void SetFillAmount(float fill, int fillMargin)
			{
				bool flag = MBMath.ApproximatelyEquals(fill, 0f, 1E-05f);
				bool flag2 = MBMath.ApproximatelyEquals(fill, 1f, 1E-05f);
				if (flag)
				{
					this.MaskWidget.SuggestedHeight = 0f;
				}
				else if (flag2)
				{
					this.MaskWidget.SuggestedHeight = this.ItemWidget.SuggestedHeight;
				}
				else
				{
					int num = MathF.Floor(this.ItemWidget.SuggestedHeight - (float)(fillMargin * 2));
					this.MaskWidget.SuggestedHeight = (float)fillMargin + (float)num * fill;
				}
				this.ItemWidget.IsVisible = !flag;
				this.ItemGlowWidget.IsVisible = flag2;
			}
		}
	}
}
