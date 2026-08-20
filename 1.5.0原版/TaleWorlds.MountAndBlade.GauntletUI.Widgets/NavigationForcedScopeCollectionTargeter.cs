using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.GamepadNavigation;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x02000031 RID: 49
	public class NavigationForcedScopeCollectionTargeter : Widget
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00008F22 File Offset: 0x00007122
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x00008F2A File Offset: 0x0000712A
		public bool UseRootAsTarget
		{
			get
			{
				return this._useRootAsTarget;
			}
			set
			{
				if (this._useRootAsTarget != value)
				{
					this._useRootAsTarget = value;
					if (base.Context.Root != null && this._useRootAsTarget)
					{
						this.CollectionParent = base.Context.Root;
					}
				}
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00008F62 File Offset: 0x00007162
		public NavigationForcedScopeCollectionTargeter(UIContext context) : base(context)
		{
			this._collection = new GamepadNavigationForcedScopeCollection();
			base.WidthSizePolicy = SizePolicy.Fixed;
			base.HeightSizePolicy = SizePolicy.Fixed;
			base.SuggestedHeight = 0f;
			base.SuggestedWidth = 0f;
			base.IsVisible = false;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00008FA1 File Offset: 0x000071A1
		protected override void OnConnectedToRoot()
		{
			base.OnConnectedToRoot();
			if (this.UseRootAsTarget)
			{
				this.CollectionParent = base.Context.Root;
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00008FC2 File Offset: 0x000071C2
		protected override void OnDisconnectedFromRoot()
		{
			this.CollectionParent = null;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00008FCB File Offset: 0x000071CB
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x00008FD8 File Offset: 0x000071D8
		public bool IsCollectionEnabled
		{
			get
			{
				return this._collection.IsEnabled;
			}
			set
			{
				if (value != this._collection.IsEnabled)
				{
					this._collection.IsEnabled = value;
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x00008FF4 File Offset: 0x000071F4
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00009001 File Offset: 0x00007201
		public bool IsCollectionDisabled
		{
			get
			{
				return this._collection.IsDisabled;
			}
			set
			{
				if (value != this._collection.IsDisabled)
				{
					this._collection.IsDisabled = value;
				}
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0000901D File Offset: 0x0000721D
		// (set) Token: 0x060002AC RID: 684 RVA: 0x0000902A File Offset: 0x0000722A
		public string CollectionID
		{
			get
			{
				return this._collection.CollectionID;
			}
			set
			{
				if (value != this._collection.CollectionID)
				{
					this._collection.CollectionID = value;
				}
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000904B File Offset: 0x0000724B
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00009058 File Offset: 0x00007258
		public int CollectionOrder
		{
			get
			{
				return this._collection.CollectionOrder;
			}
			set
			{
				if (value != this._collection.CollectionOrder)
				{
					this._collection.CollectionOrder = value;
				}
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002AF RID: 687 RVA: 0x00009074 File Offset: 0x00007274
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x00009084 File Offset: 0x00007284
		public Widget CollectionParent
		{
			get
			{
				return this._collection.ParentWidget;
			}
			set
			{
				if (this._collection.ParentWidget != value)
				{
					if (this._collection.ParentWidget != null)
					{
						base.GamepadNavigationContext.RemoveForcedScopeCollection(this._collection);
					}
					if (!this.UseRootAsTarget || value == base.Context.Root)
					{
						this._collection.ParentWidget = value;
					}
					if (this._collection.ParentWidget != null)
					{
						base.GamepadNavigationContext.AddForcedScopeCollection(this._collection);
					}
				}
			}
		}

		// Token: 0x0400012F RID: 303
		private bool _useRootAsTarget;

		// Token: 0x04000130 RID: 304
		private readonly GamepadNavigationForcedScopeCollection _collection;
	}
}
