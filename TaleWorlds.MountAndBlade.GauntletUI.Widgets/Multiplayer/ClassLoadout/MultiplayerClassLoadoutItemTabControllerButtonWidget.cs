using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.ClassLoadout
{
	// Token: 0x020000CB RID: 203
	public class MultiplayerClassLoadoutItemTabControllerButtonWidget : ButtonWidget
	{
		// Token: 0x06000A9F RID: 2719 RVA: 0x0001DDA9 File Offset: 0x0001BFA9
		public MultiplayerClassLoadoutItemTabControllerButtonWidget(UIContext context) : base(context)
		{
			this._itemTabs = new List<MultiplayerItemTabButtonWidget>();
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x0001DDC0 File Offset: 0x0001BFC0
		protected override void OnConnectedToRoot()
		{
			base.OnConnectedToRoot();
			this._itemTabs.Clear();
			for (int i = 0; i < this.ItemTabList.ChildCount; i++)
			{
				MultiplayerItemTabButtonWidget multiplayerItemTabButtonWidget = (MultiplayerItemTabButtonWidget)this.ItemTabList.GetChild(i);
				multiplayerItemTabButtonWidget.boolPropertyChanged += this.TabWidgetPropertyChanged;
				this._itemTabs.Add(multiplayerItemTabButtonWidget);
			}
			this.ItemTabList.OnInitialized += this.ItemTabListInitialized;
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0001DE3C File Offset: 0x0001C03C
		protected override void OnDisconnectedFromRoot()
		{
			base.OnDisconnectedFromRoot();
			for (int i = 0; i < this._itemTabs.Count; i++)
			{
				this._itemTabs[i].boolPropertyChanged -= this.TabWidgetPropertyChanged;
			}
			this._itemTabs.Clear();
			this.ItemTabList.OnInitialized -= this.ItemTabListInitialized;
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0001DEA4 File Offset: 0x0001C0A4
		protected override void OnUpdate(float dt)
		{
			if (this.CursorWidget == null || float.IsNaN(this._targetPositionXOffset) || this.AnimationSpeed <= 0f || MathF.Abs(this.CursorWidget.PositionXOffset - this._targetPositionXOffset) <= 1E-05f)
			{
				return;
			}
			int num = MathF.Sign(this._targetPositionXOffset - this.CursorWidget.PositionXOffset);
			float amount = MathF.Min(this.AnimationSpeed * dt, 1f);
			this.CursorWidget.PositionXOffset = MathF.Lerp(this.CursorWidget.PositionXOffset, this._targetPositionXOffset, amount, 1E-05f);
			if ((num < 0 && this.CursorWidget.PositionXOffset < this._targetPositionXOffset) || (num > 0 && this.CursorWidget.PositionXOffset > this._targetPositionXOffset))
			{
				this.CursorWidget.PositionXOffset = this._targetPositionXOffset;
			}
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x0001DF83 File Offset: 0x0001C183
		private void TabWidgetPropertyChanged(PropertyOwnerObject sender, string propertyName, bool value)
		{
			if (propertyName == "IsSelected" && value)
			{
				this.SelectedTabChanged(null);
			}
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x0001DF9B File Offset: 0x0001C19B
		private void ItemTabListInitialized()
		{
			this.SelectedTabChanged(null);
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x0001DFA4 File Offset: 0x0001C1A4
		private void SelectedTabChanged(Widget widget)
		{
			if (this.CursorWidget == null || this.ItemTabList.IntValue < 0)
			{
				return;
			}
			int selectedIndex = -1;
			int num = 0;
			for (int i = 0; i < this.ItemTabList.ChildCount; i++)
			{
				ButtonWidget buttonWidget = (ButtonWidget)this.ItemTabList.GetChild(i);
				if (buttonWidget.IsVisible)
				{
					num++;
					if (buttonWidget.IsSelected)
					{
						selectedIndex = num - 1;
					}
				}
			}
			this.CalculateTargetPosition(selectedIndex, num);
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x0001E014 File Offset: 0x0001C214
		private void CalculateTargetPosition(int selectedIndex, int activeTabCount)
		{
			float num = this.ItemTabList.Size.X / base._scaleToUse;
			float num2 = num / (float)activeTabCount;
			float num3 = (float)selectedIndex * num2 + num2 / 2f;
			this._targetPositionXOffset = num3 - num / 2f;
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x0001E05A File Offset: 0x0001C25A
		// (set) Token: 0x06000AA8 RID: 2728 RVA: 0x0001E064 File Offset: 0x0001C264
		[DataSourceProperty]
		public MultiplayerClassLoadoutItemTabListPanel ItemTabList
		{
			get
			{
				return this._itemTabList;
			}
			set
			{
				if (value != this._itemTabList)
				{
					MultiplayerClassLoadoutItemTabListPanel itemTabList = this._itemTabList;
					if (itemTabList != null)
					{
						itemTabList.SelectEventHandlers.Remove(new Action<Widget>(this.SelectedTabChanged));
					}
					this._itemTabList = value;
					MultiplayerClassLoadoutItemTabListPanel itemTabList2 = this._itemTabList;
					if (itemTabList2 != null)
					{
						itemTabList2.SelectEventHandlers.Add(new Action<Widget>(this.SelectedTabChanged));
					}
					base.OnPropertyChanged<MultiplayerClassLoadoutItemTabListPanel>(value, "ItemTabList");
				}
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x0001E0D2 File Offset: 0x0001C2D2
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x0001E0DA File Offset: 0x0001C2DA
		[DataSourceProperty]
		public Widget CursorWidget
		{
			get
			{
				return this._cursorWidget;
			}
			set
			{
				if (value != this._cursorWidget)
				{
					this._cursorWidget = value;
					base.OnPropertyChanged<Widget>(value, "CursorWidget");
				}
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x0001E0F8 File Offset: 0x0001C2F8
		// (set) Token: 0x06000AAC RID: 2732 RVA: 0x0001E100 File Offset: 0x0001C300
		[DataSourceProperty]
		public float AnimationSpeed
		{
			get
			{
				return this._animationSpeed;
			}
			set
			{
				if (value != this._animationSpeed)
				{
					this._animationSpeed = value;
					base.OnPropertyChanged(value, "AnimationSpeed");
				}
			}
		}

		// Token: 0x040004D8 RID: 1240
		private readonly List<MultiplayerItemTabButtonWidget> _itemTabs;

		// Token: 0x040004D9 RID: 1241
		private float _targetPositionXOffset;

		// Token: 0x040004DA RID: 1242
		private MultiplayerClassLoadoutItemTabListPanel _itemTabList;

		// Token: 0x040004DB RID: 1243
		private Widget _cursorWidget;

		// Token: 0x040004DC RID: 1244
		private float _animationSpeed;
	}
}
