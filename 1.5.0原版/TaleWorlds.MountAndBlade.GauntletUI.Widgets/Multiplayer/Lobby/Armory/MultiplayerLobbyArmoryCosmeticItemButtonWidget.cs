using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Armory
{
	// Token: 0x020000B8 RID: 184
	public class MultiplayerLobbyArmoryCosmeticItemButtonWidget : ButtonWidget
	{
		// Token: 0x060009AF RID: 2479 RVA: 0x0001B57B File Offset: 0x0001977B
		public MultiplayerLobbyArmoryCosmeticItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0001B584 File Offset: 0x00019784
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (base.EventManager.HoveredWidget == this && Input.IsKeyPressed(InputKey.ControllerRUp))
			{
				this.OnMouseAlternatePressed();
				return;
			}
			if (base.EventManager.HoveredWidget == this && Input.IsKeyReleased(InputKey.ControllerRUp))
			{
				this.OnMouseAlternateReleased(true);
			}
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0001B5DC File Offset: 0x000197DC
		private void UpdateSelectableState()
		{
			this._selectableTimer = 0f;
			base.IsDisabled = !this.IsSelectable;
			this._animationStartAlpha = (this.IsSelectable ? this.NonSelectableStateAlpha : this.SelectableStateAlpha);
			this._animationTargetAlpha = (this.IsSelectable ? this.SelectableStateAlpha : this.NonSelectableStateAlpha);
			base.EventManager.AddLateUpdateAction(this, new Action<float>(this.AnimateSelectableState), 1);
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0001B654 File Offset: 0x00019854
		private void AnimateSelectableState(float dt)
		{
			this._selectableTimer += dt;
			float amount;
			if (this._selectableTimer < this.SelectableStateAnimationDuration)
			{
				amount = this._selectableTimer / this.SelectableStateAnimationDuration;
				base.EventManager.AddLateUpdateAction(this, new Action<float>(this.AnimateSelectableState), 1);
			}
			else
			{
				amount = 1f;
			}
			float num = MathF.Lerp(this._animationStartAlpha, this._animationTargetAlpha, amount, 1E-05f);
			base.IsVisible = (num != 0f);
			this.SetGlobalAlphaRecursively(num);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0001B6DC File Offset: 0x000198DC
		protected override void HandleClick()
		{
			base.HandleClick();
			if (this.IsUnlocked)
			{
				this.HandleSoundEvent();
				return;
			}
			base.EventFired("Obtain", Array.Empty<object>());
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0001B703 File Offset: 0x00019903
		protected override void HandleAlternateClick()
		{
			base.HandleAlternateClick();
			this.HandleSoundEvent();
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0001B714 File Offset: 0x00019914
		private void HandleSoundEvent()
		{
			int itemType = this.ItemType;
			switch (itemType)
			{
			case 12:
				base.EventFired("WearHelmet", Array.Empty<object>());
				return;
			case 13:
				base.EventFired("WearArmorBig", Array.Empty<object>());
				return;
			case 14:
			case 15:
				break;
			default:
				if (itemType != 22)
				{
					base.EventFired("WearGeneric", Array.Empty<object>());
					return;
				}
				break;
			}
			base.EventFired("WearArmorSmall", Array.Empty<object>());
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x0001B78B File Offset: 0x0001998B
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x0001B793 File Offset: 0x00019993
		public int ItemType
		{
			get
			{
				return this._itemType;
			}
			set
			{
				if (value != this._itemType)
				{
					this._itemType = value;
					base.OnPropertyChanged(value, "ItemType");
				}
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0001B7B1 File Offset: 0x000199B1
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x0001B7B9 File Offset: 0x000199B9
		public bool IsUnlocked
		{
			get
			{
				return this._isUnlocked;
			}
			set
			{
				if (value != this._isUnlocked)
				{
					this._isUnlocked = value;
					base.OnPropertyChanged(value, "IsUnlocked");
				}
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x0001B7D7 File Offset: 0x000199D7
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x0001B7DF File Offset: 0x000199DF
		public float SelectableStateAnimationDuration
		{
			get
			{
				return this._selectableStateAnimationDuration;
			}
			set
			{
				if (value != this._selectableStateAnimationDuration)
				{
					this._selectableStateAnimationDuration = value;
					base.OnPropertyChanged(value, "SelectableStateAnimationDuration");
				}
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x0001B7FD File Offset: 0x000199FD
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x0001B805 File Offset: 0x00019A05
		public float SelectableStateAlpha
		{
			get
			{
				return this._selectableStateAlpha;
			}
			set
			{
				if (value != this._selectableStateAlpha)
				{
					this._selectableStateAlpha = value;
					base.OnPropertyChanged(value, "SelectableStateAlpha");
				}
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0001B823 File Offset: 0x00019A23
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x0001B82B File Offset: 0x00019A2B
		public float NonSelectableStateAlpha
		{
			get
			{
				return this._nonSelectableStateAlpha;
			}
			set
			{
				if (value != this._nonSelectableStateAlpha)
				{
					this._nonSelectableStateAlpha = value;
					base.OnPropertyChanged(value, "NonSelectableStateAlpha");
				}
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x0001B849 File Offset: 0x00019A49
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x0001B851 File Offset: 0x00019A51
		public bool IsSelectable
		{
			get
			{
				return this._isSelectable;
			}
			set
			{
				if (value != this._isSelectable)
				{
					this._isSelectable = value;
					base.OnPropertyChanged(value, "IsSelectable");
					this.UpdateSelectableState();
				}
			}
		}

		// Token: 0x0400045E RID: 1118
		private float _selectableTimer;

		// Token: 0x0400045F RID: 1119
		private float _animationTargetAlpha;

		// Token: 0x04000460 RID: 1120
		private float _animationStartAlpha;

		// Token: 0x04000461 RID: 1121
		private int _itemType;

		// Token: 0x04000462 RID: 1122
		private bool _isUnlocked;

		// Token: 0x04000463 RID: 1123
		private float _selectableStateAnimationDuration;

		// Token: 0x04000464 RID: 1124
		private float _selectableStateAlpha;

		// Token: 0x04000465 RID: 1125
		private float _nonSelectableStateAlpha;

		// Token: 0x04000466 RID: 1126
		private bool _isSelectable;
	}
}
