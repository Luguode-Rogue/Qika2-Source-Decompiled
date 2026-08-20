using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Encyclopedia
{
	// Token: 0x0200015B RID: 347
	public class EncyclopediaListWidget : Widget
	{
		// Token: 0x0600126C RID: 4716 RVA: 0x00032D02 File Offset: 0x00030F02
		public EncyclopediaListWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x00032D0C File Offset: 0x00030F0C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._isListSizeInitialized && this.ItemListScroll != null && this.ItemListScroll.Size.Y != 0f)
			{
				this._isListSizeInitialized = true;
				this._isDirty = true;
			}
			if (this._isDirty)
			{
				this._isDirty = false;
				this.UpdateScrollPosition();
			}
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x00032D6C File Offset: 0x00030F6C
		private void UpdateScrollPosition()
		{
			if (!string.IsNullOrEmpty(this.LastSelectedItemId) && this.ItemList != null && this.ItemListScroll != null)
			{
				Widget firstInChildrenRecursive = this.ItemList.GetFirstInChildrenRecursive(delegate(Widget x)
				{
					EncyclopediaListItemButtonWidget encyclopediaListItemButtonWidget;
					return (encyclopediaListItemButtonWidget = (x as EncyclopediaListItemButtonWidget)) != null && encyclopediaListItemButtonWidget.ListItemId == this.LastSelectedItemId;
				});
				if (firstInChildrenRecursive != null && firstInChildrenRecursive.IsVisible)
				{
					float num = firstInChildrenRecursive.ScaledSuggestedHeight + firstInChildrenRecursive.ScaledMarginTop + firstInChildrenRecursive.ScaledMarginBottom - 2f * base._scaleToUse;
					int visibleSiblingIndex = firstInChildrenRecursive.GetVisibleSiblingIndex();
					float valueForced = num * (float)visibleSiblingIndex - this.ItemListScroll.Size.Y / 2f;
					this.ItemListScroll.SetValueForced(valueForced);
				}
			}
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x00032E0B File Offset: 0x0003100B
		private void OnListItemAdded(Widget widget, string eventName, object[] eventArgs)
		{
			if (eventName == "ItemAdd" && eventArgs.Length != 0 && eventArgs[0] is EncyclopediaListItemButtonWidget)
			{
				this._isDirty = true;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x00032E2F File Offset: 0x0003102F
		// (set) Token: 0x06001271 RID: 4721 RVA: 0x00032E37 File Offset: 0x00031037
		[Editor(false)]
		public string LastSelectedItemId
		{
			get
			{
				return this._lastSelectedItemId;
			}
			set
			{
				if (this._lastSelectedItemId != value)
				{
					this._lastSelectedItemId = value;
					base.OnPropertyChanged<string>(value, "LastSelectedItemId");
					this._isDirty = true;
				}
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x00032E61 File Offset: 0x00031061
		// (set) Token: 0x06001273 RID: 4723 RVA: 0x00032E69 File Offset: 0x00031069
		public ListPanel ItemList
		{
			get
			{
				return this._itemList;
			}
			set
			{
				if (this._itemList != value)
				{
					this._itemList = value;
					this._isDirty = true;
					this._itemList.EventFire += this.OnListItemAdded;
				}
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06001274 RID: 4724 RVA: 0x00032E99 File Offset: 0x00031099
		// (set) Token: 0x06001275 RID: 4725 RVA: 0x00032EA1 File Offset: 0x000310A1
		public ScrollbarWidget ItemListScroll
		{
			get
			{
				return this._itemListScroll;
			}
			set
			{
				if (this._itemListScroll != value)
				{
					this._itemListScroll = value;
					this._isDirty = true;
				}
			}
		}

		// Token: 0x0400085D RID: 2141
		private bool _isDirty;

		// Token: 0x0400085E RID: 2142
		private bool _isListSizeInitialized;

		// Token: 0x0400085F RID: 2143
		private string _lastSelectedItemId;

		// Token: 0x04000860 RID: 2144
		private ListPanel _itemList;

		// Token: 0x04000861 RID: 2145
		private ScrollbarWidget _itemListScroll;
	}
}
