using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.ClassLoadout;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Perks
{
	// Token: 0x02000098 RID: 152
	public class MultiplayerPerkContainerPanelWidget : Widget
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x00017D0D File Offset: 0x00015F0D
		public MultiplayerPerkContainerPanelWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00017D18 File Offset: 0x00015F18
		protected override void OnUpdate(float dt)
		{
			Widget latestMouseUpWidget = base.EventManager.LatestMouseUpWidget;
			if (this.TroopTupleBodyWidget != null)
			{
				MultiplayerClassLoadoutTroopSubclassButtonWidget troopTupleBodyWidget = this.TroopTupleBodyWidget;
				if (troopTupleBodyWidget == null || !troopTupleBodyWidget.IsSelected)
				{
					goto IL_5E;
				}
			}
			if (!base.CheckIsMyChildRecursive(latestMouseUpWidget) && (this.PopupWidgetFirst.IsVisible || this.PopupWidgetSecond.IsVisible || this.PopupWidgetThird.IsVisible))
			{
				this.ClosePanel();
			}
			IL_5E:
			MultiplayerClassLoadoutTroopSubclassButtonWidget troopTupleBodyWidget2 = this.TroopTupleBodyWidget;
			if ((troopTupleBodyWidget2 == null || !troopTupleBodyWidget2.IsSelected) && this._currentSelectedItem != null)
			{
				this._currentSelectedItem.IsSelected = false;
				this._currentSelectedItem = null;
			}
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x00017DB8 File Offset: 0x00015FB8
		public void PerkSelected(MultiplayerPerkItemToggleWidget selectedItem)
		{
			if (selectedItem == this._currentSelectedItem || selectedItem == null)
			{
				this.ClosePanel();
				return;
			}
			if (selectedItem != null && selectedItem.ParentWidget != null)
			{
				if (this._currentSelectedItem != null)
				{
					this._currentSelectedItem.IsSelected = false;
				}
				int childIndex = selectedItem.ParentWidget.GetChildIndex(selectedItem);
				this.PopupWidgetFirst.IsVisible = (childIndex == 0);
				this.PopupWidgetFirst.IsEnabled = (childIndex == 0);
				this.PopupWidgetSecond.IsVisible = (childIndex == 1);
				this.PopupWidgetSecond.IsEnabled = (childIndex == 1);
				this.PopupWidgetThird.IsVisible = (childIndex == 2);
				this.PopupWidgetThird.IsEnabled = (childIndex == 2);
				this.PopupWidgetFirst.SetPopupPerksContainer(this);
				this.PopupWidgetSecond.SetPopupPerksContainer(this);
				this.PopupWidgetThird.SetPopupPerksContainer(this);
				this._currentSelectedItem = selectedItem;
				this._currentSelectedItem.IsSelected = true;
			}
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00017E9C File Offset: 0x0001609C
		private void ClosePanel()
		{
			if (this._currentSelectedItem != null)
			{
				this._currentSelectedItem.IsSelected = false;
			}
			this._currentSelectedItem = null;
			this.PopupWidgetFirst.IsVisible = false;
			this.PopupWidgetSecond.IsVisible = false;
			this.PopupWidgetThird.IsVisible = false;
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x00017EE8 File Offset: 0x000160E8
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x00017EF0 File Offset: 0x000160F0
		public MultiplayerPerkPopupWidget PopupWidgetFirst
		{
			get
			{
				return this._popupWidgetFirst;
			}
			set
			{
				if (value != this._popupWidgetFirst)
				{
					this._popupWidgetFirst = value;
					base.OnPropertyChanged<MultiplayerPerkPopupWidget>(value, "PopupWidgetFirst");
				}
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x00017F0E File Offset: 0x0001610E
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x00017F16 File Offset: 0x00016116
		public MultiplayerPerkPopupWidget PopupWidgetSecond
		{
			get
			{
				return this._popupWidgetSecond;
			}
			set
			{
				if (value != this._popupWidgetSecond)
				{
					this._popupWidgetSecond = value;
					base.OnPropertyChanged<MultiplayerPerkPopupWidget>(value, "PopupWidgetSecond");
				}
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x00017F34 File Offset: 0x00016134
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x00017F3C File Offset: 0x0001613C
		public MultiplayerPerkPopupWidget PopupWidgetThird
		{
			get
			{
				return this._popupWidgetThird;
			}
			set
			{
				if (value != this._popupWidgetThird)
				{
					this._popupWidgetThird = value;
					base.OnPropertyChanged<MultiplayerPerkPopupWidget>(value, "PopupWidgetThird");
				}
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x00017F5A File Offset: 0x0001615A
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x00017F62 File Offset: 0x00016162
		public MultiplayerClassLoadoutTroopSubclassButtonWidget TroopTupleBodyWidget
		{
			get
			{
				return this._troopTupleBodyWidget;
			}
			set
			{
				if (value != this._troopTupleBodyWidget)
				{
					this._troopTupleBodyWidget = value;
					base.OnPropertyChanged<MultiplayerClassLoadoutTroopSubclassButtonWidget>(value, "TroopTupleBodyWidget");
				}
			}
		}

		// Token: 0x040003AA RID: 938
		private MultiplayerPerkItemToggleWidget _currentSelectedItem;

		// Token: 0x040003AB RID: 939
		private MultiplayerPerkPopupWidget _popupWidgetFirst;

		// Token: 0x040003AC RID: 940
		private MultiplayerPerkPopupWidget _popupWidgetSecond;

		// Token: 0x040003AD RID: 941
		private MultiplayerPerkPopupWidget _popupWidgetThird;

		// Token: 0x040003AE RID: 942
		private MultiplayerClassLoadoutTroopSubclassButtonWidget _troopTupleBodyWidget;
	}
}
